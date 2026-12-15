using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserCosmicImprintsRepository : IUserCosmicImprintsRepository
{
    public async Task<UserCosmicImprints> GetUserCosmicImprintsAsync(string userId, string id)
    {
        UserCosmicImprints userCosmicImprint = new UserCosmicImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.cosmic_imprint_level * c.base_multiplier) AS current_multiplier
                FROM user_cosmic_imprints uc INNER JOIN cosmic_imprints c ON c.id = uc.cosmic_imprint_id
                WHERE uc.user_id = @user_id AND uc.cosmic_imprint_id = @cosmic_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@cosmic_imprint_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userCosmicImprint.Id = reader.GetStringSafe("cosmic_imprint_id");
                            userCosmicImprint.Level = reader.GetIntSafe("cosmic_imprint_level");
                            userCosmicImprint.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userCosmicImprint;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserCosmicImprints>> InsertOrUpdateUserCosmicImprintsAsync(string userId, UserCosmicImprints userCosmicImprint, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userCosmicImprint == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserCosmicImprints>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserCosmicImprints>.Failure(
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
                            return DatabaseResponseResultDTO<UserCosmicImprints>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_cosmic_imprints (
                user_id, cosmic_imprint_id, cosmic_imprint_level
            )
            SELECT 
                @user_id, c.id, @cosmic_imprint_level
            FROM cosmic_imprints c
            WHERE c.id = @cosmic_imprint_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                cosmic_imprint_level = VALUES(cosmic_imprint_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userCosmicImprint, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserCosmicImprints>.Failure("Thất bại: CosmicImprint không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserCosmicImprints>.Inserted(userCosmicImprint);
            }
            else
            {
                return DatabaseResponseResultDTO<UserCosmicImprints>.Updated(userCosmicImprint);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserCosmicImprintsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserCosmicImprints>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserCosmicImprintsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserCosmicImprints>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserCosmicImprints> GetSumUserCosmicImprintsAsync(string userId)
    {
        UserCosmicImprints userCosmicImprints = new UserCosmicImprints();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.cosmic_imprint_level * c.base_multiplier)) AS current_multiplier
                FROM user_cosmic_imprints uc INNER JOIN cosmic_imprints c ON c.id = uc.cosmic_imprint_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userCosmicImprints.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userCosmicImprints;
    }
    private void AddAllParameters(MySqlCommand command, UserCosmicImprints userCosmicImprint, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@cosmic_imprint_id", type);

        command.Parameters.AddWithValue("@cosmic_imprint_level", userCosmicImprint.Level == 0 ? 1 : userCosmicImprint.Level);
        // command.Parameters.AddWithValue("@power", userCosmicImprint.Power);
        // command.Parameters.AddWithValue("@health", userCosmicImprint.Health);
        // command.Parameters.AddWithValue("@vital_energy", userCosmicImprint.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userCosmicImprint.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userCosmicImprint.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userCosmicImprint.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userCosmicImprint.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userCosmicImprint.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userCosmicImprint.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userCosmicImprint.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userCosmicImprint.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userCosmicImprint.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userCosmicImprint.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userCosmicImprint.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userCosmicImprint.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userCosmicImprint.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userCosmicImprint.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userCosmicImprint.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userCosmicImprint.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userCosmicImprint.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userCosmicImprint.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userCosmicImprint.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userCosmicImprint.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userCosmicImprint.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userCosmicImprint.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userCosmicImprint.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userCosmicImprint.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userCosmicImprint.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userCosmicImprint.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userCosmicImprint.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userCosmicImprint.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userCosmicImprint.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userCosmicImprint.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userCosmicImprint.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userCosmicImprint.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userCosmicImprint.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userCosmicImprint.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userCosmicImprint.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userCosmicImprint.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userCosmicImprint.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userCosmicImprint.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userCosmicImprint.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userCosmicImprint.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userCosmicImprint.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userCosmicImprint.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userCosmicImprint.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userCosmicImprint.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userCosmicImprint.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userCosmicImprint.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userCosmicImprint.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userCosmicImprint.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userCosmicImprint.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userCosmicImprint.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userCosmicImprint.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userCosmicImprint.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userCosmicImprint.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userCosmicImprint.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userCosmicImprint.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userCosmicImprint.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userCosmicImprint.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userCosmicImprint.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userCosmicImprint.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userCosmicImprint.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userCosmicImprint.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userCosmicImprint.PercentAllMentalDefense);
    }
}
