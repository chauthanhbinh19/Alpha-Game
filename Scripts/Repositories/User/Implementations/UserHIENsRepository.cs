using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHIENsRepository : IUserHIENsRepository
{
    public async Task<UserHIENs> GetUserHIENsAsync(string userId, string id)
    {
        UserHIENs userHIEN = new UserHIENs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hien_level * c.base_multiplier) AS current_multiplier
                FROM user_hiens uc INNER JOIN hiens c ON c.id = uc.hien_id
                WHERE uc.user_id = @user_id AND uc.hien_id = @hien_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hien_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIEN.Id = reader.GetStringSafe("hien_id");
                            userHIEN.Level = reader.GetIntSafe("hien_level");
                            userHIEN.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHIEN;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHIENs>> InsertOrUpdateUserHIENsAsync(string userId, UserHIENs userHIEN, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHIEN == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHIENs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHIENs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHIENs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hiens (
                user_id, hien_id, hien_level
            )
            SELECT 
                @user_id, c.id, @hien_level
            FROM hiens c
            WHERE c.id = @hien_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hien_level = VALUES(hien_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHIEN, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHIENs>.Failure("Thất bại: HIEN không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHIENs>.Inserted(userHIEN);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHIENs>.Updated(userHIEN);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIENsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIENs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHIENsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHIENs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHIENs> GetSumUserHIENsAsync(string userId)
    {
        UserHIENs userHIENs = new UserHIENs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.hien_level * c.base_multiplier) AS current_multiplier
                FROM user_hiens uc INNER JOIN hiens c ON c.id = uc.hien_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHIENs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHIENs;
    }
    private void AddAllParameters(MySqlCommand command, UserHIENs userHIEN, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hien_id", type);

        command.Parameters.AddWithValue("@hien_level", userHIEN.Level == 0 ? 1 : userHIEN.Level);
        // command.Parameters.AddWithValue("@power", userHIEN.Power);
        // command.Parameters.AddWithValue("@health", userHIEN.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHIEN.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHIEN.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHIEN.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHIEN.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHIEN.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHIEN.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHIEN.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHIEN.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHIEN.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHIEN.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHIEN.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHIEN.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHIEN.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHIEN.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHIEN.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHIEN.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHIEN.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHIEN.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHIEN.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHIEN.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHIEN.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHIEN.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHIEN.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHIEN.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHIEN.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHIEN.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHIEN.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHIEN.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHIEN.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHIEN.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHIEN.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHIEN.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHIEN.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHIEN.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHIEN.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHIEN.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHIEN.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHIEN.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHIEN.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHIEN.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHIEN.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHIEN.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHIEN.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHIEN.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHIEN.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHIEN.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHIEN.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHIEN.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHIEN.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHIEN.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHIEN.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHIEN.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHIEN.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHIEN.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHIEN.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHIEN.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHIEN.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHIEN.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHIEN.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHIEN.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHIEN.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHIEN.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHIEN.PercentAllMentalDefense);
    }
}
