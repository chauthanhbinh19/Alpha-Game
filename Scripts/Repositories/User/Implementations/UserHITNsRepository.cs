using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHITNsRepository : IUserHITNsRepository
{
    public async Task<UserHITNs> GetUserHITNsAsync(string userId, string id)
    {
        UserHITNs userHITN = new UserHITNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hitn_level * c.base_multiplier) AS current_multiplier
                FROM user_hitns uc INNER JOIN hitns c ON c.id = uc.hitn_id
                WHERE uc.user_id = @user_id AND uc.hitn_id = @hitn_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hitn_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHITN.Id = reader.GetStringSafe("hitn_id");
                            userHITN.Level = reader.GetIntSafe("hitn_level");
                            userHITN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHITN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHITNs>> InsertOrUpdateUserHITNsAsync(string userId, UserHITNs userHITN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHITN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHITNs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHITNs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHITNs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hitns (
                user_id, hitn_id, hitn_level
            )
            SELECT 
                @user_id, c.id, @hitn_level
            FROM hitns c
            WHERE c.id = @hitn_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hitn_level = VALUES(hitn_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHITN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHITNs>.Failure("Thất bại: HITN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHITNs>.Inserted(userHITN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHITNs>.Updated(userHITN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHITNsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHITNs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHITNsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHITNs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHITNs> GetSumUserHITNsAsync(string userId)
    {
        UserHITNs userHITNs = new UserHITNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.hitn_level * c.base_multiplier) AS current_multiplier
                FROM user_hitns uc INNER JOIN hitns c ON c.id = uc.hitn_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHITNs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHITNs;
    }
    private void AddAllParameters(MySqlCommand command, UserHITNs userHITN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hitn_id", type);

        command.Parameters.AddWithValue("@hitn_level", userHITN.Level == 0 ? 1 : userHITN.Level);
        // command.Parameters.AddWithValue("@power", userHITN.Power);
        // command.Parameters.AddWithValue("@health", userHITN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHITN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHITN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHITN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHITN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHITN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHITN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHITN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHITN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHITN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHITN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHITN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHITN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHITN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHITN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHITN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHITN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHITN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHITN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHITN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHITN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHITN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHITN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHITN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHITN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHITN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHITN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHITN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHITN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHITN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHITN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHITN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHITN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHITN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHITN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHITN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHITN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHITN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHITN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHITN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHITN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHITN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHITN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHITN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHITN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHITN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHITN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHITN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHITN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHITN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHITN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHITN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHITN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHITN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHITN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHITN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHITN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHITN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHITN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHITN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHITN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHITN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHITN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHITN.PercentAllMentalDefense);
    }
}
