using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserUniversesRepository : IUserUniversesRepository
{
    public async Task<UserUniverses> GetUserUniversesAsync(string userId, string id)
    {
        UserUniverses userUniverse = new UserUniverses();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.universe_level * c.base_multiplier) AS current_multiplier
                FROM user_universes uc INNER JOIN universes c ON c.id = uc.universe_id
                WHERE uc.user_id = @user_id AND uc.universe_id = @universe_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@universe_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userUniverse.Id = reader.GetStringSafe("universe_id");
                            userUniverse.Level = reader.GetIntSafe("universe_level");
                            userUniverse.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userUniverse;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserUniverses>> InsertOrUpdateUserUniversesAsync(string userId, UserUniverses userUniverse, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userUniverse == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserUniverses>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserUniverses>.Failure(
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
                            return DatabaseResponseResultDTO<UserUniverses>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_universes (
                user_id, universe_id, universe_level
            )
            SELECT 
                @user_id, c.id, @universe_level
            FROM universes c
            WHERE c.id = @universe_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                universe_level = VALUES(universe_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userUniverse, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserUniverses>.Failure("Thất bại: Universe không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserUniverses>.Inserted(userUniverse);
            }
            else
            {
                return DatabaseResponseResultDTO<UserUniverses>.Updated(userUniverse);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserUniversesAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserUniverses>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserUniversesAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserUniverses>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserUniverses> GetSumUserUniversesAsync(string userId)
    {
        UserUniverses userUniverses = new UserUniverses();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.universe_level * c.base_multiplier) AS current_multiplier
                FROM user_universes uc INNER JOIN universes c ON c.id = uc.universe_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userUniverses.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userUniverses;
    }
    private void AddAllParameters(MySqlCommand command, UserUniverses userUniverse, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@universe_id", type);

        command.Parameters.AddWithValue("@universe_level", userUniverse.Level == 0 ? 1 : userUniverse.Level);
        // command.Parameters.AddWithValue("@power", userUniverse.Power);
        // command.Parameters.AddWithValue("@health", userUniverse.Health);
        // command.Parameters.AddWithValue("@vital_energy", userUniverse.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userUniverse.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userUniverse.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userUniverse.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userUniverse.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userUniverse.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userUniverse.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userUniverse.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userUniverse.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userUniverse.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userUniverse.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userUniverse.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userUniverse.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userUniverse.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userUniverse.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userUniverse.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userUniverse.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userUniverse.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userUniverse.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userUniverse.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userUniverse.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userUniverse.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userUniverse.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userUniverse.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userUniverse.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userUniverse.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userUniverse.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userUniverse.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userUniverse.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userUniverse.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userUniverse.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userUniverse.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userUniverse.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userUniverse.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userUniverse.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userUniverse.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userUniverse.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userUniverse.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userUniverse.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userUniverse.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userUniverse.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userUniverse.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userUniverse.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userUniverse.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userUniverse.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userUniverse.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userUniverse.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userUniverse.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userUniverse.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userUniverse.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userUniverse.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userUniverse.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userUniverse.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userUniverse.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userUniverse.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userUniverse.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userUniverse.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userUniverse.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userUniverse.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userUniverse.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userUniverse.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userUniverse.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userUniverse.PercentAllMentalDefense);
    }
}
