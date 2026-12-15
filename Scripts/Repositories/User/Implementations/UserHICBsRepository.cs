using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserHICBsRepository : IUserHICBsRepository
{
    public async Task<UserHICBs> GetUserHICBsAsync(string userId, string id)
    {
        UserHICBs userHICB = new UserHICBs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT uc.*, (uc.hicb_level * c.base_multiplier) AS current_multiplier
                FROM user_hicbs uc INNER JOIN hicbs c ON c.id = uc.hicb_id
                WHERE uc.user_id = @user_id AND uc.hicb_id = @hicb_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@hicb_id", id);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHICB.Id = reader.GetStringSafe("hicb_id");
                            userHICB.Level = reader.GetIntSafe("hicb_level");
                            userHICB.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
                return userHICB;
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return null;
    }
    public async Task<DatabaseResponseResultDTO<UserHICBs>> InsertOrUpdateUserHICBsAsync(string userId, UserHICBs userHICB, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (userHICB == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(type))
        {
            return DatabaseResponseResultDTO<UserHICBs>.Failure("Dữ liệu đầu vào không hợp lệ.");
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
                            return DatabaseResponseResultDTO<UserHICBs>.Failure(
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
                            return DatabaseResponseResultDTO<UserHICBs>.Failure($"Thất bại khi cập nhật số lượng cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT BẢNG USER_UNIVERSES
            // -------------------------------------------------------------------------------------
            string upsertSQL = @"
            INSERT INTO user_hicbs (
                user_id, hicb_id, hicb_level
            )
            SELECT 
                @user_id, c.id, @hicb_level
            FROM hicbs c
            WHERE c.id = @hicb_id AND c.is_active = TRUE AND c.is_deleted = FALSE
            ON DUPLICATE KEY UPDATE
                hicb_level = VALUES(hicb_level);";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertSQL, connection, transaction))
            {
                AddAllParameters(command, userHICB, userId, type);
                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<UserHICBs>.Failure("Thất bại: HICB không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<UserHICBs>.Inserted(userHICB);
            }
            else
            {
                return DatabaseResponseResultDTO<UserHICBs>.Updated(userHICB);
            }
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHICBsAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHICBs>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (System.Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[InsertOrUpdateUserHICBsAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<UserHICBs>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<UserHICBs> GetSumUserHICBsAsync(string userId)
    {
        UserHICBs userHICBs = new UserHICBs();
        string connectionString = DatabaseConfig.ConnectionString;

        using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM((uc.hicb_level * c.base_multiplier)) AS current_multiplier
                FROM user_hicbs uc INNER JOIN hicbs c ON c.id = uc.hicb_id 
                WHERE uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userHICBs.CurrentMultiplier = reader.IsDBNull(reader.GetOrdinal("current_multiplier")) ? 0 : reader.GetDoubleSafe("current_multiplier");
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return userHICBs;
    }
    private void AddAllParameters(MySqlCommand command, UserHICBs userHICB, string userId, string type)
    {
        command.Parameters.AddWithValue("@user_id", userId);
        command.Parameters.AddWithValue("@hicb_id", type);

        command.Parameters.AddWithValue("@hicb_level", userHICB.Level == 0 ? 1 : userHICB.Level);
        // command.Parameters.AddWithValue("@power", userHICB.Power);
        // command.Parameters.AddWithValue("@health", userHICB.Health);
        // command.Parameters.AddWithValue("@vital_energy", userHICB.VitalEnergy);
        // command.Parameters.AddWithValue("@spirit_energy", userHICB.SpiritEnergy);
        // command.Parameters.AddWithValue("@arcane_energy", userHICB.ArcaneEnergy);
        // command.Parameters.AddWithValue("@speed", userHICB.Speed);

        // command.Parameters.AddWithValue("@physical_attack", userHICB.PhysicalAttack);
        // command.Parameters.AddWithValue("@physical_defense", userHICB.PhysicalDefense);
        // command.Parameters.AddWithValue("@magical_attack", userHICB.MagicalAttack);
        // command.Parameters.AddWithValue("@magical_defense", userHICB.MagicalDefense);

        // command.Parameters.AddWithValue("@chemical_attack", userHICB.ChemicalAttack);
        // command.Parameters.AddWithValue("@chemical_defense", userHICB.ChemicalDefense);
        // command.Parameters.AddWithValue("@atomic_attack", userHICB.AtomicAttack);
        // command.Parameters.AddWithValue("@atomic_defense", userHICB.AtomicDefense);
        // command.Parameters.AddWithValue("@mental_attack", userHICB.MentalAttack);
        // command.Parameters.AddWithValue("@mental_defense", userHICB.MentalDefense);

        // command.Parameters.AddWithValue("@critical_damage_rate", userHICB.CriticalDamageRate);
        // command.Parameters.AddWithValue("@critical_rate", userHICB.CriticalRate);
        // command.Parameters.AddWithValue("@critical_resistance_rate", userHICB.CriticalResistanceRate);
        // command.Parameters.AddWithValue("@ignore_critical_rate", userHICB.IgnoreCriticalRate);
        // command.Parameters.AddWithValue("@penetration_resistance_rate", userHICB.PenetrationResistanceRate);
        // command.Parameters.AddWithValue("@penetration_rate", userHICB.PenetrationRate);
        // command.Parameters.AddWithValue("@evasion_rate", userHICB.EvasionRate);
        // command.Parameters.AddWithValue("@damage_absorption_rate", userHICB.DamageAbsorptionRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_rate", userHICB.VitalityRegenerationRate);
        // command.Parameters.AddWithValue("@ignore_damage_absorption_rate", userHICB.IgnoreDamageAbsorptionRate);
        // command.Parameters.AddWithValue("@absorbed_damage_rate", userHICB.AbsorbedDamageRate);
        // command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userHICB.VitalityRegenerationResistanceRate);

        // command.Parameters.AddWithValue("@accuracy_rate", userHICB.AccuracyRate);
        // command.Parameters.AddWithValue("@lifesteal_rate", userHICB.LifestealRate);
        // command.Parameters.AddWithValue("@shield_strength", userHICB.ShieldStrength);
        // command.Parameters.AddWithValue("@tenacity", userHICB.Tenacity);
        // command.Parameters.AddWithValue("@resistance_rate", userHICB.ResistanceRate);
        // command.Parameters.AddWithValue("@combo_rate", userHICB.ComboRate);
        // command.Parameters.AddWithValue("@reflection_rate", userHICB.ReflectionRate);
        // command.Parameters.AddWithValue("@ignore_combo_rate", userHICB.IgnoreComboRate);
        // command.Parameters.AddWithValue("@combo_damage_rate", userHICB.ComboDamageRate);
        // command.Parameters.AddWithValue("@combo_resistance_rate", userHICB.ComboResistanceRate);
        // command.Parameters.AddWithValue("@stun_rate", userHICB.StunRate);
        // command.Parameters.AddWithValue("@ignore_stun_rate", userHICB.IgnoreStunRate);
        // command.Parameters.AddWithValue("@ignore_reflection_rate", userHICB.IgnoreReflectionRate);
        // command.Parameters.AddWithValue("@reflection_damage_rate", userHICB.ReflectionDamageRate);
        // command.Parameters.AddWithValue("@reflection_resistance_rate", userHICB.ReflectionResistanceRate);

        // command.Parameters.AddWithValue("@vital_energy_regeneration_rate", userHICB.VitalEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userHICB.SpiritEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userHICB.ArcaneEnergyRegenerationRate);
        // command.Parameters.AddWithValue("@damage_to_different_faction_rate", userHICB.DamageToDifferentFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_different_faction_rate", userHICB.ResistanceToDifferentFactionRate);
        // command.Parameters.AddWithValue("@damage_to_same_faction_rate", userHICB.DamageToSameFactionRate);
        // command.Parameters.AddWithValue("@resistance_to_same_faction_rate", userHICB.ResistanceToSameFactionRate);
        // command.Parameters.AddWithValue("@normal_damage_rate", userHICB.NormalDamageRate);
        // command.Parameters.AddWithValue("@normal_resistance_rate", userHICB.NormalResistanceRate);
        // command.Parameters.AddWithValue("@skill_damage_rate", userHICB.SkillDamageRate);
        // command.Parameters.AddWithValue("@skill_resistance_rate", userHICB.SkillResistanceRate);

        // command.Parameters.AddWithValue("@percent_all_health", userHICB.PercentAllHealth);
        // command.Parameters.AddWithValue("@percent_all_physical_attack", userHICB.PercentAllPhysicalAttack);
        // command.Parameters.AddWithValue("@percent_all_physical_defense", userHICB.PercentAllPhysicalDefense);
        // command.Parameters.AddWithValue("@percent_all_magical_attack", userHICB.PercentAllMagicalAttack);
        // command.Parameters.AddWithValue("@percent_all_magical_defense", userHICB.PercentAllMagicalDefense);
        // command.Parameters.AddWithValue("@percent_all_chemical_attack", userHICB.PercentAllChemicalAttack);
        // command.Parameters.AddWithValue("@percent_all_chemical_defense", userHICB.PercentAllChemicalDefense);
        // command.Parameters.AddWithValue("@percent_all_atomic_attack", userHICB.PercentAllAtomicAttack);
        // command.Parameters.AddWithValue("@percent_all_atomic_defense", userHICB.PercentAllAtomicDefense);
        // command.Parameters.AddWithValue("@percent_all_mental_attack", userHICB.PercentAllMentalAttack);
        // command.Parameters.AddWithValue("@percent_all_mental_defense", userHICB.PercentAllMentalDefense);
    }
}
