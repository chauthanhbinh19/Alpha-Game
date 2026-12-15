using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHIHNsRepository : IUserHIHNsRepository
{
    public async Task<UserHIHNs> GetUserHIHNsAsync(string userId, string id)
    {
        UserHIHNs userHIHN = new UserHIHNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hihn_level * c.base_multiplier) AS current_multiplier
                FROM user_hihns uc INNER JOIN hihns c ON c.id = uc.hihn_id
                WHERE uc.user_id = @user_id AND uc.hihn_id = @hihn_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hihn_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIHN.Id = reader.GetStringSafe("hihn_id");
                            userHIHN.Level = reader.GetIntSafe("hihn_level");
                            userHIHN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHIHN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHIHNs>> InsertOrUpdateUserHIHNsAsync(string userId, UserHIHNs userHIHN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHIHN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHIHNs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHIHNs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHIHNs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hihns (
                user_id, hihn_id, hihn_level
            )
            SELECT 
                @user_id, c.id, @hihn_level
            FROM hihns c
            WHERE c.id = @hihn_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hihn_level = VALUES(hihn_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHIHN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHIHNs>.Failure("Thất bại: HIHN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHIHNs>.Inserted(userHIHN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHIHNs>.Updated(userHIHN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIHNsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIHNs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIHNsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIHNs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHIHNs> GetSumUserHIHNsAsync(string userId)
    {
        UserHIHNs userHIHNs = new UserHIHNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.hihn_level * c.base_multiplier) AS current_multiplier
                FROM user_hihns uc INNER JOIN hihns c ON c.id = uc.hihn_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIHNs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHIHNs;
    }
    private void AddAllParameters(MySqlCommand command, UserHIHNs userHIHN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hihn_id", type);

        command.Parameters.AddWithValue("@hihn_level", userHIHN.Level == 0 ? 1 : userHIHN.Level);
        // command.Parameters.AddWithValue("@power", userHIHN.Power);
        // command.Parameters.AddWithValue("@health", userHIHN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHIHN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHIHN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHIHN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHIHN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHIHN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHIHN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHIHN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHIHN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHIHN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHIHN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHIHN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHIHN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHIHN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHIHN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHIHN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHIHN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHIHN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHIHN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHIHN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHIHN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHIHN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHIHN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHIHN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHIHN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHIHN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHIHN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHIHN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHIHN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHIHN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHIHN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHIHN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHIHN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHIHN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHIHN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHIHN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHIHN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHIHN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHIHN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHIHN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHIHN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHIHN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHIHN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHIHN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHIHN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHIHN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHIHN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHIHN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHIHN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHIHN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHIHN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHIHN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHIHN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHIHN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHIHN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHIHN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHIHN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHIHN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHIHN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHIHN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHIHN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHIHN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHIHN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHIHN.PercentAllMentalDefense);
    }
}
