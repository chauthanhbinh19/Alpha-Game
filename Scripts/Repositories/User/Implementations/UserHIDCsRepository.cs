using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHIDCsRepository : IUserHIDCsRepository
{
    public async Task<UserHIDCs> GetUserHIDCsAsync(string userId, string id)
    {
        UserHIDCs userHIDC = new UserHIDCs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hidc_level * c.base_multiplier) AS current_multiplier
                FROM user_hidcs uc INNER JOIN hidcs c ON c.id = uc.hidc_id
                WHERE uc.user_id = @user_id AND uc.hidc_id = @hidc_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hidc_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIDC.Id = reader.GetStringSafe("hidc_id");
                            userHIDC.Level = reader.GetIntSafe("hidc_level");
                            userHIDC.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHIDC;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHIDCs>> InsertOrUpdateUserHIDCsAsync(string userId, UserHIDCs userHIDC, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHIDC == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHIDCs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHIDCs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHIDCs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hidcs (
                user_id, hidc_id, hidc_level
            )
            SELECT 
                @user_id, c.id, @hidc_level
            FROM hidcs c
            WHERE c.id = @hidc_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hidc_level = VALUES(hidc_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHIDC, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHIDCs>.Failure("Thất bại: HIDC không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHIDCs>.Inserted(userHIDC);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHIDCs>.Updated(userHIDC);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIDCsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIDCs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIDCsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIDCs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHIDCs> GetSumUserHIDCsAsync(string userId)
    {
        UserHIDCs userHIDCs = new UserHIDCs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.hidc_level * c.base_multiplier) AS current_multiplier
                FROM user_hidcs uc INNER JOIN hidcs c ON c.id = uc.hidc_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIDCs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHIDCs;
    }
    private void AddAllParameters(MySqlCommand command, UserHIDCs userHIDC, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hidc_id", type);

        command.Parameters.AddWithValue("@hidc_level", userHIDC.Level == 0 ? 1 : userHIDC.Level);
        // command.Parameters.AddWithValue("@power", userHIDC.Power);
        // command.Parameters.AddWithValue("@health", userHIDC.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHIDC.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHIDC.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHIDC.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHIDC.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHIDC.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHIDC.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHIDC.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHIDC.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHIDC.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHIDC.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHIDC.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHIDC.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHIDC.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHIDC.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHIDC.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHIDC.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHIDC.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHIDC.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHIDC.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHIDC.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHIDC.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHIDC.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHIDC.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHIDC.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHIDC.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHIDC.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHIDC.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHIDC.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHIDC.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHIDC.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHIDC.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHIDC.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHIDC.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHIDC.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHIDC.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHIDC.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHIDC.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHIDC.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHIDC.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHIDC.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHIDC.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHIDC.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHIDC.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHIDC.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHIDC.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHIDC.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHIDC.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHIDC.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHIDC.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHIDC.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHIDC.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHIDC.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHIDC.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHIDC.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHIDC.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHIDC.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHIDC.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHIDC.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHIDC.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHIDC.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHIDC.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHIDC.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHIDC.PercentAllMentalDefense);
    }
}
