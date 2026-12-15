using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserSSWNsRepository : IUserSSWNsRepository
{
    public async Task<UserSSWNs> GetUserSSWNsAsync(string userId, string id)
    {
        UserSSWNs userSSWN = new UserSSWNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.sswn_level * c.base_multiplier) AS current_multiplier
                FROM user_sswns uc INNER JOIN sswns c ON c.id = uc.sswn_id
                WHERE uc.user_id = @user_id AND uc.sswn_id = @sswn_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@sswn_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userSSWN.Id = reader.GetStringSafe("sswn_id");
                            userSSWN.Level = reader.GetIntSafe("sswn_level");
                            userSSWN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userSSWN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserSSWNs>> InsertOrUpdateUserSSWNsAsync(string userId, UserSSWNs userSSWN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userSSWN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserSSWNs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserSSWNs>.Failure(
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
                            return DatabaseResponseResultDTO<UserSSWNs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_sswns (
                user_id, sswn_id, sswn_level
            )
            SELECT 
                @user_id, c.id, @sswn_level
            FROM sswns c
            WHERE c.id = @sswn_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                sswn_level = VALUES(sswn_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userSSWN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserSSWNs>.Failure("Thất bại: SSWN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserSSWNs>.Inserted(userSSWN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserSSWNs>.Updated(userSSWN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserSSWNsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserSSWNs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserSSWNsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserSSWNs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserSSWNs> GetSumUserSSWNsAsync(string userId)
    {
        UserSSWNs userSSWNs = new UserSSWNs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.sswn_level * c.base_multiplier) AS current_multiplier
                FROM user_sswns uc INNER JOIN sswns c ON c.id = uc.sswn_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userSSWNs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userSSWNs;
    }
    private void AddAllParameters(MySqlCommand command, UserSSWNs userSSWN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@sswn_id", type);

        command.Parameters.AddWithValue("@sswn_level", userSSWN.Level == 0 ? 1 : userSSWN.Level);
        // command.Parameters.AddWithValue("@power", userSSWN.Power);
        // command.Parameters.AddWithValue("@health", userSSWN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userSSWN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userSSWN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userSSWN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userSSWN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userSSWN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userSSWN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userSSWN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userSSWN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userSSWN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userSSWN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userSSWN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userSSWN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userSSWN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userSSWN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userSSWN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userSSWN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userSSWN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userSSWN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userSSWN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userSSWN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userSSWN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userSSWN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userSSWN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userSSWN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userSSWN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userSSWN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userSSWN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userSSWN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userSSWN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userSSWN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userSSWN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userSSWN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userSSWN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userSSWN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userSSWN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userSSWN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userSSWN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userSSWN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userSSWN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userSSWN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userSSWN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userSSWN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userSSWN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userSSWN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userSSWN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userSSWN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userSSWN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userSSWN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userSSWN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userSSWN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userSSWN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userSSWN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userSSWN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userSSWN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userSSWN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userSSWN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userSSWN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userSSWN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userSSWN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userSSWN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userSSWN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userSSWN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userSSWN.PercentAllMentalDefense);
    }
}
