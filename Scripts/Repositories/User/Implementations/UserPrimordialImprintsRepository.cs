using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserPrimordialImprintsRepository : IUserPrimordialImprintsRepository
{
    public async Task<UserPrimordialImprints> GetUserPrimordialImprintsAsync(string userId, string id)
    {
        UserPrimordialImprints userPrimordialImprint = new UserPrimordialImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.primordial_imprint_level * c.base_multiplier) AS current_multiplier
                FROM user_primordial_imprints uc INNER JOIN primordial_imprints c ON c.id = uc.primordial_imprint_id
                WHERE uc.user_id = @user_id AND uc.primordial_imprint_id = @primordial_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@primordial_imprint_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userPrimordialImprint.Id = reader.GetStringSafe("primordial_imprint_id");
                            userPrimordialImprint.Level = reader.GetIntSafe("primordial_imprint_level");
                            userPrimordialImprint.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userPrimordialImprint;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserPrimordialImprints>> InsertOrUpdateUserPrimordialImprintsAsync(string userId, UserPrimordialImprints userPrimordialImprint, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userPrimordialImprint == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure(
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
                            return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_primordial_imprints (
                user_id, primordial_imprint_id, primordial_imprint_level
            )
            SELECT 
                @user_id, c.id, @primordial_imprint_level
            FROM primordial_imprints c
            WHERE c.id = @primordial_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                primordial_imprint_level = VALUES(primordial_imprint_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userPrimordialImprint, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure("Thất bại: PrimordialImprint không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserPrimordialImprints>.Inserted(userPrimordialImprint);
            }
            else
            {
                return DatabaseResponseResultDTO<UserPrimordialImprints>.Updated(userPrimordialImprint);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserPrimordialImprintsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserPrimordialImprintsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserPrimordialImprints>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserPrimordialImprints> GetSumUserPrimordialImprintsAsync(string userId)
    {
        UserPrimordialImprints userPrimordialImprints = new UserPrimordialImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.primordial_imprint_level * c.base_multiplier) AS current_multiplier
                FROM user_primordial_imprints uc INNER JOIN primordial_imprints c ON c.id = uc.primordial_imprint_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userPrimordialImprints.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userPrimordialImprints;
    }
    private void AddAllParameters(MySqlCommand command, UserPrimordialImprints userPrimordialImprint, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@primordial_imprint_id", type);

        command.Parameters.AddWithValue("@primordial_imprint_level", userPrimordialImprint.Level == 0 ? 1 : userPrimordialImprint.Level);
        // command.Parameters.AddWithValue("@power", userPrimordialImprint.Power);
        // command.Parameters.AddWithValue("@health", userPrimordialImprint.Health);
        // command.Parameters.AddWithValue("@vital_energy", userPrimordialImprint.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userPrimordialImprint.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userPrimordialImprint.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userPrimordialImprint.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userPrimordialImprint.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userPrimordialImprint.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userPrimordialImprint.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userPrimordialImprint.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userPrimordialImprint.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userPrimordialImprint.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userPrimordialImprint.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userPrimordialImprint.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userPrimordialImprint.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userPrimordialImprint.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userPrimordialImprint.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userPrimordialImprint.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userPrimordialImprint.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userPrimordialImprint.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userPrimordialImprint.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userPrimordialImprint.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userPrimordialImprint.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userPrimordialImprint.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userPrimordialImprint.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userPrimordialImprint.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userPrimordialImprint.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userPrimordialImprint.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userPrimordialImprint.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userPrimordialImprint.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userPrimordialImprint.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userPrimordialImprint.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userPrimordialImprint.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userPrimordialImprint.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userPrimordialImprint.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userPrimordialImprint.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userPrimordialImprint.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userPrimordialImprint.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userPrimordialImprint.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userPrimordialImprint.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userPrimordialImprint.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userPrimordialImprint.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userPrimordialImprint.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userPrimordialImprint.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userPrimordialImprint.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userPrimordialImprint.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userPrimordialImprint.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userPrimordialImprint.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userPrimordialImprint.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userPrimordialImprint.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userPrimordialImprint.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userPrimordialImprint.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userPrimordialImprint.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userPrimordialImprint.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userPrimordialImprint.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userPrimordialImprint.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userPrimordialImprint.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userPrimordialImprint.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userPrimordialImprint.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userPrimordialImprint.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userPrimordialImprint.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userPrimordialImprint.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userPrimordialImprint.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userPrimordialImprint.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userPrimordialImprint.PercentAllMentalDefense);
    }
}
