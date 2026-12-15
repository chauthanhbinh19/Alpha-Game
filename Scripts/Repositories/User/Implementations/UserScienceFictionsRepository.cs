using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserScienceFictionsRepository : IUserScienceFictionsRepository
{
    public async Task<UserScienceFictions> GetUserScienceFictionsAsync(string userId, string id)
    {
        UserScienceFictions userScienceFiction = new UserScienceFictions();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.science_fiction_level * c.base_multiplier) AS current_multiplier
                FROM user_science_fictions uc
                INNER JOIN science_fictions c ON c.id = uc.science_fiction_id
                WHERE uc.user_id = @user_id AND uc.science_fiction_id = @type
                    AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@type", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userScienceFiction.Id = reader.GetStringSafe("science_fiction_id");
                            userScienceFiction.Level = reader.GetIntSafe("science_fiction_level");
                            userScienceFiction.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userScienceFiction;
    }
    public async Task<DatabaseResponseResultDTO<UserScienceFictions>> InsertOrUpdateUserScienceFictionsAsync(string userId, UserScienceFictions userScienceFiction, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userScienceFiction == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserScienceFictions>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserScienceFictions>.Failure(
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
                            return DatabaseResponseResultDTO<UserScienceFictions>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_science_fictions (
                user_id, science_fiction_id, science_fiction_level
            )
            SELECT 
                @user_id, c.id, @science_fiction_level
            FROM science_fictions c
            WHERE c.id = @science_fiction_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                science_fiction_level = VALUES(science_fiction_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userScienceFiction, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserScienceFictions>.Failure("Thất bại: ScienceFiction không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserScienceFictions>.Inserted(userScienceFiction);
            }
            else
            {
                return DatabaseResponseResultDTO<UserScienceFictions>.Updated(userScienceFiction);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserScienceFictionsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserScienceFictions>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserScienceFictionsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserScienceFictions>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserScienceFictions> GetSumUserScienceFictionsAsync(string userId)
    {
        UserScienceFictions userScienceFictions = new UserScienceFictions();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.science_fiction_level * c.base_multiplier) AS current_multiplier
                FROM user_science_fictions uc
                INNER JOIN science_fictions c ON c.id = uc.science_fiction_id
                WHERE uc.user_id = @user_id
                    AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userScienceFictions.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userScienceFictions;
    }
    private void AddAllParameters(MySqlCommand command, UserScienceFictions a, string user_id, string type)
    {
        command.Parameters.AddWithValue("@user_id", user_id);
        command.Parameters.AddWithValue("@science_fiction_id", type);

        command.Parameters.AddWithValue("@science_fiction_level", a.Level == 0 ? 1 : a.Level);
        // command.Parameters.AddWithValue("@power", a.Power);
        // command.Parameters.AddWithValue("@health", a.Health);
        // command.Parameters.AddWithValue("@vital_energy", a.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", a.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", a.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", a.Speed);

        // command.Parameters.AddWithValue("@physical_attack", a.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", a.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", a.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", a.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", a.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", a.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", a.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", a.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", a.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", a.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", a.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", a.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", a.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", a.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", a.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", a.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", a.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", a.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", a.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", a.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", a.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", a.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", a.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", a.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", a.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", a.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", a.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", a.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", a.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", a.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", a.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", a.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", a.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", a.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", a.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", a.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", a.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", a.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", a.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", a.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", a.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", a.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", a.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", a.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", a.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", a.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", a.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", a.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", a.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", a.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", a.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", a.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", a.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", a.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", a.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", a.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", a.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", a.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", a.PercentAllMentalDefense);
    }
}
