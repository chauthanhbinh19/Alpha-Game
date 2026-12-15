using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserAnimesRepository : IUserAnimesRepository
{
    public async Task<UserAnimes> GetUserAnimesAsync(string userId, string id)
    {
        UserAnimes userAnime = new UserAnimes();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.anime_level * c.base_multiplier) AS current_multiplier
                FROM user_animes uc INNER JOIN animes c ON c.id = uc.anime_id
                WHERE uc.user_id = @user_id AND uc.anime_id = @anime_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@anime_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userAnime.Id = reader.GetStringSafe("anime_id");
                            userAnime.Level = reader.GetIntSafe("anime_level");
                            userAnime.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userAnime;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserAnimes>> InsertOrUpdateUserAnimesAsync(string userId, UserAnimes userAnime, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userAnime == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserAnimes>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserAnimes>.Failure(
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
                            return DatabaseResponseResultDTO<UserAnimes>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_animes (
                user_id, anime_id, anime_level
            )
            SELECT 
                @user_id, c.id, @anime_level
            FROM animes c
            WHERE c.id = @anime_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                anime_level = VALUES(anime_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userAnime, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserAnimes>.Failure("Thất bại: Anime không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserAnimes>.Inserted(userAnime);
            }
            else
            {
                return DatabaseResponseResultDTO<UserAnimes>.Updated(userAnime);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserAnimesAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserAnimes>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserAnimesAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserAnimes>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserAnimes> GetSumUserAnimesAsync(string userId)
    {
        UserAnimes userAnimes = new UserAnimes();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.anime_level * c.base_multiplier)) AS current_multiplier
                FROM user_animes uc INNER JOIN animes c ON c.id = uc.anime_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userAnimes.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userAnimes;
    }
    private void AddAllParameters(MySqlCommand command, UserAnimes userAnime, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@anime_id", type);

        command.Parameters.AddWithValue("@anime_level", userAnime.Level == 0 ? 1 : userAnime.Level);
        // command.Parameters.AddWithValue("@power", userAnime.Power);
        // command.Parameters.AddWithValue("@health", userAnime.Health);
        // command.Parameters.AddWithValue("@vital_energy", userAnime.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userAnime.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userAnime.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userAnime.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userAnime.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userAnime.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userAnime.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userAnime.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userAnime.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userAnime.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userAnime.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userAnime.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userAnime.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userAnime.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userAnime.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userAnime.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userAnime.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userAnime.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userAnime.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userAnime.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userAnime.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userAnime.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userAnime.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userAnime.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userAnime.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userAnime.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userAnime.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userAnime.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userAnime.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userAnime.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userAnime.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userAnime.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userAnime.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userAnime.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userAnime.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userAnime.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userAnime.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userAnime.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userAnime.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userAnime.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userAnime.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userAnime.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userAnime.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userAnime.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userAnime.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userAnime.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userAnime.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userAnime.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userAnime.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userAnime.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userAnime.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userAnime.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userAnime.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userAnime.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userAnime.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userAnime.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userAnime.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userAnime.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userAnime.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userAnime.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userAnime.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userAnime.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userAnime.PercentAllMentalDefense);
    }
    
}
