using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHIRNsRepository : IUserHIRNsRepository
{
    public async Task<UserHIRNs> GetUserHIRNsAsync(string userId, string id)
    {
        UserHIRNs userHIRN = new UserHIRNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hirn_level * c.base_multiplier) AS current_multiplier
                FROM user_hirns uc INNER JOIN hirns c ON c.id = uc.hirn_id
                WHERE uc.user_id = @user_id AND uc.hirn_id = @hirn_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hirn_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIRN.Id = reader.GetStringSafe("hirn_id");
                            userHIRN.Level = reader.GetIntSafe("hirn_level");
                            userHIRN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHIRN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHIRNs>> InsertOrUpdateUserHIRNsAsync(string userId, UserHIRNs userHIRN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHIRN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHIRNs>.Failure("Dữ liệu đầu vào không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // -------------------------------------------------------------------------------------
            if (totalDeductions != null && totalDeductions.Count > 0)
            {
                // Lọc các vật phẩm có số lượng > 0 và gom nhóm theo ObjectType
                var validDeductions = totalDeductions.Where(d => d.RequiredQuantity > 0).ToList();
                var groupedDeductions = validDeductions.GroupBy(d => d.ObjectType.ToUpper());

                foreach (var group in groupedDeductions)
                {
                    string objectType = group.Key;
                    var itemList = group.ToList();

                    string tableName = DatabaseHelper.GetUserTableNameByObjectType(objectType);
                    string idColumnName = DatabaseHelper.GetIdColumnNameByObjectType(objectType);

                    if (string.IsNullOrEmpty(tableName)) continue;

                    // 1.1 Tạo IN Clause để SELECT FOR UPDATE 1 lần cho ObjectType này
                    var objectIds = itemList.Select(i => i.ObjectId).Distinct().ToList();
                    string inClause = string.Join(",", objectIds.Select((_, idx) => $"@id{idx}"));

                    string checkStockSQL = $@"
                    SELECT {idColumnName} AS object_id, quantity 
                    FROM {tableName} 
                    WHERE user_id = @userId AND {idColumnName} IN ({inClause})
                    FOR UPDATE;";

                    var currentStockMap = new Dictionary<string, double>();

                    await using (var checkCommand = new MySqlCommand(checkStockSQL, connection, transaction))
                    {
                        checkCommand.Parameters.AddWithValue("@userId", userId);
                        for (int i = 0; i < objectIds.Count; i++)
                        {
                            checkCommand.Parameters.AddWithValue($"@id{i}", objectIds[i]);
                        }

                        await using var reader = await checkCommand.ExecuteReaderAsync();
                        while (await reader.ReadAsync())
                        {
                            string objId = reader.GetStringSafe("object_id");
                            double qty = reader.GetDoubleSafe("quantity");
                            currentStockMap[objId] = qty;
                        }
                    }

                    // 1.2 Kiểm tra xem người dùng có đủ số lượng cho tất cả vật phẩm thuộc ObjectType này không
                    foreach (var item in itemList)
                    {
                        if (!currentStockMap.TryGetValue(item.ObjectId, out double ownedQty) || ownedQty < item.RequiredQuantity)
                        {
                            await transaction.RollbackAsync();
                            return DatabaseResponseResultDTO<UserHIRNs>.Failure(
                                $"Thất bại: Không đủ nguyên liệu '{item.ObjectId}' ({objectType}). " +
                                $"Cần: {item.RequiredQuantity}, Hiện có: {(currentStockMap.ContainsKey(item.ObjectId) ? currentStockMap[item.ObjectId] : 0)}.");
                        }
                    }

                    // 1.3 Dùng CASE WHEN để UPDATE Bulk 1 lần duy nhất cho toàn bộ ObjectType này
                    var caseStatements = new List<string>();
                    for (int i = 0; i < itemList.Count; i++)
                    {
                        caseStatements.Add($"WHEN {idColumnName} = @updId{i} THEN quantity - @updQty{i}");
                    }

                    string bulkUpdateSQL = $@"
                    UPDATE {tableName}
                    SET quantity = CASE 
                        {string.Join(" ", caseStatements)}
                        ELSE quantity 
                    END
                    WHERE user_id = @userId AND {idColumnName} IN ({inClause});";

                    await using (var updateCommand = new MySqlCommand(bulkUpdateSQL, connection, transaction))
                    {
                        updateCommand.Parameters.AddWithValue("@userId", userId);
                        for (int i = 0; i < itemList.Count; i++)
                        {
                            updateCommand.Parameters.AddWithValue($"@updId{i}", itemList[i].ObjectId);
                            updateCommand.Parameters.AddWithValue($"@updQty{i}", itemList[i].RequiredQuantity);
                        }

                        // Re-bind tham số cho IN Clause
                        for (int i = 0; i < objectIds.Count; i++)
                        {
                            updateCommand.Parameters.AddWithValue($"@id{i}", objectIds[i]);
                        }

                        int affectedRows = await updateCommand.ExecuteNonQueryAsync();
                        if (affectedRows == 0)
                        {
                            await transaction.RollbackAsync();
                            return DatabaseResponseResultDTO<UserHIRNs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hirns (
                user_id, hirn_id, hirn_level
            )
            SELECT 
                @user_id, c.id, @hirn_level
            FROM hirns c
            WHERE c.id = @hirn_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hirn_level = VALUES(hirn_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHIRN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHIRNs>.Failure("Thất bại: HIRN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHIRNs>.Inserted(userHIRN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHIRNs>.Updated(userHIRN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIRNsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIRNs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIRNsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIRNs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHIRNs> GetSumUserHIRNsAsync(string userId)
    {
        UserHIRNs userHIRNs = new UserHIRNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.hirn_level * c.base_multiplier) AS current_multiplier
                FROM user_hirns uc INNER JOIN hirns c ON c.id = uc.hirn_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIRNs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHIRNs;
    }
    private void AddAllParameters(MySqlCommand command, UserHIRNs userHIRN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hirn_id", type);

        command.Parameters.AddWithValue("@hirn_level", userHIRN.Level == 0 ? 1 : userHIRN.Level);
        // command.Parameters.AddWithValue("@power", userHIRN.Power);
        // command.Parameters.AddWithValue("@health", userHIRN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHIRN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHIRN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHIRN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHIRN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHIRN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHIRN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHIRN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHIRN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHIRN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHIRN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHIRN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHIRN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHIRN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHIRN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHIRN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHIRN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHIRN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHIRN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHIRN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHIRN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHIRN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHIRN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHIRN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHIRN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHIRN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHIRN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHIRN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHIRN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHIRN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHIRN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHIRN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHIRN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHIRN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHIRN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHIRN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHIRN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHIRN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHIRN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHIRN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHIRN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHIRN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHIRN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHIRN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHIRN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHIRN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHIRN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHIRN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHIRN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHIRN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHIRN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHIRN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHIRN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHIRN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHIRN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHIRN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHIRN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHIRN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHIRN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHIRN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHIRN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHIRN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHIRN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHIRN.PercentAllMentalDefense);
    }
}
