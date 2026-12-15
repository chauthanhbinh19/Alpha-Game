using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserArchivesRepository : IUserArchivesRepository
{
    public async Task<UserArchives> GetUserArchivesAsync(string userId, string id)
    {
        UserArchives userArchive = new UserArchives();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.archive_level * c.base_multiplier) AS current_multiplier
                FROM user_archives uc INNER JOIN archives c ON c.id = uc.archive_id
                WHERE uc.user_id = @user_id AND uc.archive_id = @archive_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@archive_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userArchive.Id = reader.GetStringSafe("archive_id");
                            userArchive.Level = reader.GetIntSafe("archive_level");
                            userArchive.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userArchive;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserArchives>> InsertOrUpdateUserArchivesAsync(string userId, UserArchives userArchive, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userArchive == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserArchives>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserArchives>.Failure(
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
                            return DatabaseResponseResultDTO<UserArchives>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_archives (
                user_id, archive_id, archive_level
            )
            SELECT 
                @user_id, c.id, @archive_level
            FROM archives c
            WHERE c.id = @archive_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                archive_level = VALUES(archive_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userArchive, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserArchives>.Failure("Thất bại: Archive không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserArchives>.Inserted(userArchive);
            }
            else
            {
                return DatabaseResponseResultDTO<UserArchives>.Updated(userArchive);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserArchivesAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserArchives>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserArchivesAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserArchives>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserArchives> GetSumUserArchivesAsync(string userId)
    {
        UserArchives userArchives = new UserArchives();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.archive_level * c.base_multiplier)) AS current_multiplier
                FROM user_archives uc INNER JOIN archives c ON c.id = uc.archive_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userArchives.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userArchives;
    }
    private void AddAllParameters(MySqlCommand command, UserArchives userArchive, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@archive_id", type);

        command.Parameters.AddWithValue("@archive_level", userArchive.Level == 0 ? 1 : userArchive.Level);
        // command.Parameters.AddWithValue("@power", userArchive.Power);
        // command.Parameters.AddWithValue("@health", userArchive.Health);
        // command.Parameters.AddWithValue("@vital_energy", userArchive.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userArchive.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userArchive.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userArchive.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userArchive.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userArchive.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userArchive.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userArchive.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userArchive.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userArchive.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userArchive.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userArchive.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userArchive.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userArchive.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userArchive.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userArchive.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userArchive.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userArchive.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userArchive.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userArchive.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userArchive.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userArchive.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userArchive.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userArchive.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userArchive.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userArchive.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userArchive.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userArchive.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userArchive.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userArchive.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userArchive.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userArchive.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userArchive.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userArchive.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userArchive.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userArchive.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userArchive.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userArchive.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userArchive.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userArchive.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userArchive.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userArchive.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userArchive.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userArchive.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userArchive.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userArchive.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userArchive.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userArchive.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userArchive.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userArchive.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userArchive.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userArchive.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userArchive.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userArchive.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userArchive.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userArchive.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userArchive.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userArchive.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userArchive.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userArchive.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userArchive.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userArchive.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userArchive.PercentAllMentalDefense);
    }
}
