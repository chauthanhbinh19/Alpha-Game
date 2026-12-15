using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserResearchsRepository : IUserResearchsRepository
{
    public async Task<UserResearchs> GetUserResearchsAsync(string userId, string id)
    {
        UserResearchs userResearch = new UserResearchs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.research_level * c.base_multiplier) AS current_multiplier
                FROM user_researchs uc INNER JOIN researchs c ON c.id = uc.research_id
                WHERE uc.user_id = @user_id AND uc.research_id = @research_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@research_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userResearch.Id = reader.GetStringSafe("research_id");
                            userResearch.Level = reader.GetIntSafe("research_level");
                            userResearch.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userResearch;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserResearchs>> InsertOrUpdateUserResearchsAsync(string userId, UserResearchs userResearch, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userResearch == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserResearchs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserResearchs>.Failure(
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
                            return DatabaseResponseResultDTO<UserResearchs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_researchs (
                user_id, research_id, research_level
            )
            SELECT 
                @user_id, c.id, @research_level
            FROM researchs c
            WHERE c.id = @research_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                research_level = VALUES(research_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userResearch, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserResearchs>.Failure("Thất bại: Research không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserResearchs>.Inserted(userResearch);
            }
            else
            {
                return DatabaseResponseResultDTO<UserResearchs>.Updated(userResearch);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserResearchsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserResearchs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserResearchsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserResearchs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserResearchs> GetSumUserResearchsAsync(string userId)
    {
        UserResearchs userResearchs = new UserResearchs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(uc.research_level * c.base_multiplier) AS current_multiplier
                FROM user_researchs uc INNER JOIN researchs c ON c.id = uc.research_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userResearchs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userResearchs;
    }
    private void AddAllParameters(MySqlCommand command, UserResearchs userResearch, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@research_id", type);

        command.Parameters.AddWithValue("@research_level", userResearch.Level == 0 ? 1 : userResearch.Level);
        // command.Parameters.AddWithValue("@power", userResearch.Power);
        // command.Parameters.AddWithValue("@health", userResearch.Health);
        // command.Parameters.AddWithValue("@vital_energy", userResearch.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userResearch.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userResearch.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userResearch.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userResearch.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userResearch.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userResearch.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userResearch.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userResearch.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userResearch.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userResearch.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userResearch.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userResearch.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userResearch.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userResearch.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userResearch.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userResearch.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userResearch.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userResearch.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userResearch.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userResearch.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userResearch.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userResearch.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userResearch.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userResearch.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userResearch.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userResearch.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userResearch.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userResearch.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userResearch.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userResearch.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userResearch.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userResearch.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userResearch.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userResearch.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userResearch.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userResearch.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userResearch.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userResearch.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userResearch.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userResearch.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userResearch.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userResearch.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userResearch.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userResearch.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userResearch.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userResearch.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userResearch.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userResearch.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userResearch.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userResearch.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userResearch.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userResearch.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userResearch.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userResearch.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userResearch.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userResearch.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userResearch.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userResearch.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userResearch.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userResearch.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userResearch.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userResearch.PercentAllMentalDefense);
    }

}
