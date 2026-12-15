using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHIINsRepository : IUserHIINsRepository
{
    public async Task<UserHIINs> GetUserHIINsAsync(string userId, string id)
    {
        UserHIINs userHIIN = new UserHIINs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hiin_level * c.base_multiplier) AS current_multiplier
                FROM user_hiins uc INNER JOIN hiins c ON c.id = uc.hiin_id
                WHERE uc.user_id = @user_id AND uc.hiin_id = @hiin_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hiin_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIIN.Id = reader.GetStringSafe("hiin_id");
                            userHIIN.Level = reader.GetIntSafe("hiin_level");
                            userHIIN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHIIN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHIINs>> InsertOrUpdateUserHIINsAsync(string userId, UserHIINs userHIIN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHIIN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHIINs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHIINs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHIINs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hiins (
                user_id, hiin_id, hiin_level
            )
            SELECT 
                @user_id, c.id, @hiin_level
            FROM hiins c
            WHERE c.id = @hiin_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hiin_level = VALUES(hiin_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHIIN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHIINs>.Failure("Thất bại: HIIN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHIINs>.Inserted(userHIIN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHIINs>.Updated(userHIIN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIINsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIINs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIINsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIINs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHIINs> GetSumUserHIINsAsync(string userId)
    {
        UserHIINs userHIINs = new UserHIINs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.hiin_level * c.base_multiplier)) AS current_multiplier
                FROM user_hiins uc INNER JOIN hiins c ON c.id = uc.hiin_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIINs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHIINs;
    }
    private void AddAllParameters(MySqlCommand command, UserHIINs userHIIN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hiin_id", type);

        command.Parameters.AddWithValue("@hiin_level", userHIIN.Level == 0 ? 1 : userHIIN.Level);
        // command.Parameters.AddWithValue("@power", userHIIN.Power);
        // command.Parameters.AddWithValue("@health", userHIIN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHIIN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHIIN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHIIN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHIIN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHIIN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHIIN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHIIN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHIIN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHIIN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHIIN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHIIN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHIIN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHIIN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHIIN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHIIN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHIIN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHIIN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHIIN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHIIN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHIIN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHIIN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHIIN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHIIN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHIIN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHIIN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHIIN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHIIN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHIIN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHIIN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHIIN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHIIN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHIIN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHIIN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHIIN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHIIN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHIIN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHIIN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHIIN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHIIN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHIIN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHIIN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHIIN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHIIN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHIIN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHIIN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHIIN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHIIN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHIIN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHIIN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHIIN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHIIN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHIIN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHIIN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHIIN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHIIN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHIIN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHIIN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHIIN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHIIN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHIIN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHIIN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHIIN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHIIN.PercentAllMentalDefense);
    }
}
