using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserPathOfLordImprintsRepository : IUserPathOfLordImprintsRepository
{
    public async Task<UserPathOfLordImprints> GetUserPathOfLordImprintsAsync(string userId, string id)
    {
        UserPathOfLordImprints userPathOfLordImprint = new UserPathOfLordImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.path_of_lord_imprint_level * c.base_multiplier) AS current_multiplier
                FROM user_path_of_lord_imprints uc INNER JOIN path_of_lord_imprints c ON c.id = uc.path_of_lord_imprint_id
                WHERE uc.user_id = @user_id AND uc.path_of_lord_imprint_id = @path_of_lord_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@path_of_lord_imprint_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userPathOfLordImprint.Id = reader.GetStringSafe("path_of_lord_imprint_id");
                            userPathOfLordImprint.Level = reader.GetIntSafe("path_of_lord_imprint_level");
                            userPathOfLordImprint.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userPathOfLordImprint;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserPathOfLordImprints>> InsertOrUpdateUserPathOfLordImprintsAsync(string userId, UserPathOfLordImprints userPathOfLordImprint, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userPathOfLordImprint == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure(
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
                            return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_path_of_lord_imprints (
                user_id, path_of_lord_imprint_id, path_of_lord_imprint_level
            )
            SELECT 
                @user_id, c.id, @path_of_lord_imprint_level
            FROM path_of_lord_imprints c
            WHERE c.id = @path_of_lord_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                path_of_lord_imprint_level = VALUES(path_of_lord_imprint_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userPathOfLordImprint, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure("Thất bại: PathOfLordImprint không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserPathOfLordImprints>.Inserted(userPathOfLordImprint);
            }
            else
            {
                return DatabaseResponseResultDTO<UserPathOfLordImprints>.Updated(userPathOfLordImprint);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserPathOfLordImprintsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserPathOfLordImprintsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserPathOfLordImprints>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserPathOfLordImprints> GetSumUserPathOfLordImprintsAsync(string userId)
    {
        UserPathOfLordImprints userPathOfLordImprints = new UserPathOfLordImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.path_of_lord_imprint_level * c.base_multiplier) AS current_multiplier
                FROM user_path_of_lord_imprints uc INNER JOIN path_of_lord_imprints c ON c.id = uc.path_of_lord_imprint_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userPathOfLordImprints.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userPathOfLordImprints;
    }
    private void AddAllParameters(MySqlCommand command, UserPathOfLordImprints userPathOfLordImprint, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@path_of_lord_imprint_id", type);

        command.Parameters.AddWithValue("@path_of_lord_imprint_level", userPathOfLordImprint.Level == 0 ? 1 : userPathOfLordImprint.Level);
        // command.Parameters.AddWithValue("@power", userPathOfLordImprint.Power);
        // command.Parameters.AddWithValue("@health", userPathOfLordImprint.Health);
        // command.Parameters.AddWithValue("@vital_energy", userPathOfLordImprint.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userPathOfLordImprint.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userPathOfLordImprint.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userPathOfLordImprint.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userPathOfLordImprint.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userPathOfLordImprint.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userPathOfLordImprint.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userPathOfLordImprint.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userPathOfLordImprint.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userPathOfLordImprint.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userPathOfLordImprint.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userPathOfLordImprint.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userPathOfLordImprint.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userPathOfLordImprint.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userPathOfLordImprint.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userPathOfLordImprint.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userPathOfLordImprint.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userPathOfLordImprint.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userPathOfLordImprint.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userPathOfLordImprint.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userPathOfLordImprint.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userPathOfLordImprint.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userPathOfLordImprint.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userPathOfLordImprint.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userPathOfLordImprint.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userPathOfLordImprint.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userPathOfLordImprint.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userPathOfLordImprint.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userPathOfLordImprint.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userPathOfLordImprint.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userPathOfLordImprint.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userPathOfLordImprint.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userPathOfLordImprint.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userPathOfLordImprint.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userPathOfLordImprint.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userPathOfLordImprint.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userPathOfLordImprint.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userPathOfLordImprint.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userPathOfLordImprint.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userPathOfLordImprint.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userPathOfLordImprint.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userPathOfLordImprint.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userPathOfLordImprint.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userPathOfLordImprint.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userPathOfLordImprint.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userPathOfLordImprint.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userPathOfLordImprint.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userPathOfLordImprint.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userPathOfLordImprint.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userPathOfLordImprint.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userPathOfLordImprint.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userPathOfLordImprint.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userPathOfLordImprint.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userPathOfLordImprint.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userPathOfLordImprint.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userPathOfLordImprint.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userPathOfLordImprint.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userPathOfLordImprint.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userPathOfLordImprint.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userPathOfLordImprint.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userPathOfLordImprint.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userPathOfLordImprint.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userPathOfLordImprint.PercentAllMentalDefense);
    }
}
