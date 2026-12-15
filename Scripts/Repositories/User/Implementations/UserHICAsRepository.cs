using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHICAsRepository : IUserHICAsRepository
{
    public async Task<UserHICAs> GetUserHICAsAsync(string userId, string id)
    {
        UserHICAs userHICA = new UserHICAs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hica_level * c.base_multiplier) AS current_multiplier
                FROM user_hicas uc INNER JOIN hicas c ON c.id = uc.hica_id
                WHERE uc.user_id = @user_id AND uc.hica_id = @hica_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hica_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHICA.Id = reader.GetStringSafe("hica_id");
                            userHICA.Level = reader.GetIntSafe("hica_level");
                            userHICA.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHICA;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHICAs>> InsertOrUpdateUserHICAsAsync(string userId, UserHICAs userHICA, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHICA == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHICAs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHICAs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHICAs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hicas (
                user_id, hica_id, hica_level
            )
            SELECT 
                @user_id, c.id, @hica_level
            FROM hicas c
            WHERE c.id = @hica_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hica_level = VALUES(hica_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHICA, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHICAs>.Failure("Thất bại: HICA không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHICAs>.Inserted(userHICA);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHICAs>.Updated(userHICA);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHICAsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHICAs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHICAsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHICAs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHICAs> GetSumUserHICAsAsync(string userId)
    {
        UserHICAs userHICAs = new UserHICAs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.hica_level * c.base_multiplier)) AS current_multiplier
                FROM user_hicas uc INNER JOIN hicas c ON c.id = uc.hica_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHICAs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHICAs;
    }
    private void AddAllParameters(MySqlCommand command, UserHICAs userHICA, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hica_id", type);

        command.Parameters.AddWithValue("@hica_level", userHICA.Level == 0 ? 1 : userHICA.Level);
        // command.Parameters.AddWithValue("@power", userHICA.Power);
        // command.Parameters.AddWithValue("@health", userHICA.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHICA.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHICA.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHICA.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHICA.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHICA.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHICA.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHICA.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHICA.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHICA.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHICA.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHICA.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHICA.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHICA.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHICA.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHICA.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHICA.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHICA.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHICA.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHICA.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHICA.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHICA.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHICA.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHICA.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHICA.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHICA.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHICA.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHICA.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHICA.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHICA.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHICA.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHICA.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHICA.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHICA.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHICA.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHICA.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHICA.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHICA.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHICA.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHICA.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHICA.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHICA.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHICA.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHICA.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHICA.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHICA.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHICA.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHICA.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHICA.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHICA.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHICA.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHICA.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHICA.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHICA.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHICA.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHICA.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHICA.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHICA.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHICA.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHICA.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHICA.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHICA.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHICA.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHICA.PercentAllMentalDefense);
    }
}
