using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

public class AchievementsGalleryRepository : IAchievementsGalleryRepository
{
    public async Task<List<Achievements>> GetAchievementsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<Achievements> achievements = new List<Achievements>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                    SELECT c.*, 
                        CASE 
                            WHEN cg.achievement_id IS NULL THEN 'block' 
                            WHEN cg.status = 'pending' THEN 'pending' 
                            WHEN cg.status = 'available' THEN 'available' 
                        END AS status 
                    FROM achievements c 
                    LEFT JOIN achievements_gallery cg 
                        ON c.id = cg.achievement_id AND cg.user_id = @userId 
                    WHERE 1=1 AND c.is_active = TRUE AND c.is_deleted = FALSE
                ";
                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += @"LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }
                    selectCommand.Parameters.AddWithValue("@limit", pageSize);
                    selectCommand.Parameters.AddWithValue("@offset", offset);

                    await using (MySqlDataReader reader = (MySqlDataReader)await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Achievements achievement = new Achievements
                            {
                                Id = reader.GetStringSafe("id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Quality = reader.GetDoubleSafe("quality"),
                                Power = reader.GetDoubleSafe("power"),
                                Health = reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate"),
                                PercentAllHealth = reader.GetDoubleSafe("percent_all_health"),
                                PercentAllPhysicalAttack = reader.GetDoubleSafe("percent_all_physical_attack"),
                                PercentAllPhysicalDefense = reader.GetDoubleSafe("percent_all_physical_defense"),
                                PercentAllMagicalAttack = reader.GetDoubleSafe("percent_all_magical_attack"),
                                PercentAllMagicalDefense = reader.GetDoubleSafe("percent_all_magical_defense"),
                                PercentAllChemicalAttack = reader.GetDoubleSafe("percent_all_chemical_attack"),
                                PercentAllChemicalDefense = reader.GetDoubleSafe("percent_all_chemical_defense"),
                                PercentAllAtomicAttack = reader.GetDoubleSafe("percent_all_atomic_attack"),
                                PercentAllAtomicDefense = reader.GetDoubleSafe("percent_all_atomic_defense"),
                                PercentAllMentalAttack = reader.GetDoubleSafe("percent_all_mental_attack"),
                                PercentAllMentalDefense = reader.GetDoubleSafe("percent_all_mental_defense"),
                                Description = reader.GetStringSafe("description"),
                                Status = reader.GetStringSafe("status"),
                            };

                            achievements.Add(achievement);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        return achievements;
    }
    public async Task<int> GetAchievementsCountAsync(string search, string rare)
    {
        int count = 0;
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"SELECT COUNT(*) FROM achievements c WHERE 1=1 AND c.is_active = TRUE AND c.is_deleted = FALSE";

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    object result = await selectCommand.ExecuteScalarAsync();
                    count = Convert.ToInt32(result);
                }

                await connection.CloseAsync();
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        return count;
    }
    public async Task<DatabaseResponseResultDTO<Achievements>> InsertAchievementGalleryAsync(string userId, string id, Achievements achievement)
    {
        int percent = QualityEvaluatorHelper.CheckQuality(achievement.Rarity);
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Kiểm tra xem đã có trong Gallery chưa
            string checkSQL = @"
            SELECT COUNT(*) 
            FROM achievements_gallery 
            WHERE user_id = @user_id AND achievement_id = @achievement_id;
        ";

            await using MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection);
            checkCommand.Parameters.AddWithValue("@user_id", userId);
            checkCommand.Parameters.AddWithValue("@achievement_id", id);

            int recordCount = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            // 2. Nếu ĐÃ TỒN TẠI: Bỏ qua, trả về OperationType = None (hoặc custom message)
            if (recordCount > 0)
            {
                return new DatabaseResponseResultDTO<Achievements>
                {
                    Data = achievement,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.THIS_RECORD_ALREADY_EXISTS_IN_GALLERY
                };
            }

            // 3. Nếu CHƯA CÓ: Thực hiện INSERT
            string insertSQL = @"
            INSERT INTO achievements_gallery (
                user_id, achievement_id, status, current_star, temp_star, power, health, 
                physical_attack, physical_defense, magical_attack, magical_defense, 
                chemical_attack, chemical_defense, atomic_attack, atomic_defense, 
                mental_attack, mental_defense, speed, critical_damage_rate, critical_rate,
                critical_resistance_rate, ignore_critical_rate, penetration_rate, 
                penetration_resistance_rate, evasion_rate, damage_absorption_rate, 
                ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, 
                vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, 
                shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate, 
                combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, 
                reflection_rate, ignore_reflection_rate, reflection_damage_rate, 
                reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, 
                damage_to_different_faction_rate, resistance_to_different_faction_rate, 
                damage_to_same_faction_rate, resistance_to_same_faction_rate, 
                normal_damage_rate, normal_resistance_rate, skill_damage_rate, 
                skill_resistance_rate, percent_all_health, percent_all_physical_attack, 
                percent_all_physical_defense, percent_all_magical_attack, 
                percent_all_magical_defense, percent_all_chemical_attack, 
                percent_all_chemical_defense, percent_all_atomic_attack, 
                percent_all_atomic_defense, percent_all_mental_attack, 
                percent_all_mental_defense
            )
            VALUES (
                @user_id, @achievement_id, @status, @current_star, @temp_star, @power, @health,
                @physical_attack, @physical_defense, @magical_attack, @magical_defense,
                @chemical_attack, @chemical_defense, @atomic_attack, @atomic_defense,
                @mental_attack, @mental_defense, @speed, @critical_damage_rate, @critical_rate,
                @critical_resistance_rate, @ignore_critical_rate, @penetration_rate,
                @penetration_resistance_rate, @evasion_rate, @damage_absorption_rate,
                @ignore_damage_absorption_rate, @absorbed_damage_rate, @vitality_regeneration_rate,
                @vitality_regeneration_resistance_rate, @accuracy_rate, @lifesteal_rate,
                @shield_strength, @tenacity, @resistance_rate, @combo_rate, @ignore_combo_rate,
                @combo_damage_rate, @combo_resistance_rate, @stun_rate, @ignore_stun_rate,
                @reflection_rate, @ignore_reflection_rate, @reflection_damage_rate,
                @reflection_resistance_rate, @vital_energy, @vital_energy_regeneration_rate, @spirit_energy, @spirit_energy_regeneration_rate, @arcane_energy, @arcane_energy_regeneration_rate,
                @damage_to_different_faction_rate, @resistance_to_different_faction_rate,
                @damage_to_same_faction_rate, @resistance_to_same_faction_rate,
                @normal_damage_rate, @normal_resistance_rate, @skill_damage_rate,
                @skill_resistance_rate, @percent_all_health, @percent_all_physical_attack,
                @percent_all_physical_defense, @percent_all_magical_attack,
                @percent_all_magical_defense, @percent_all_chemical_attack,
                @percent_all_chemical_defense, @percent_all_atomic_attack,
                @percent_all_atomic_defense, @percent_all_mental_attack,
                @percent_all_mental_defense
            );";

            await using MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection);

            // Parameters
            insertCommand.Parameters.AddWithValue("@user_id", userId);
            insertCommand.Parameters.AddWithValue("@achievement_id", id);
            insertCommand.Parameters.AddWithValue("@status", "pending");
            insertCommand.Parameters.AddWithValue("@current_star", 0);
            insertCommand.Parameters.AddWithValue("@temp_star", 0);

            insertCommand.Parameters.AddWithValue("@power", achievement.Power);
            insertCommand.Parameters.AddWithValue("@health", achievement.Health);
            insertCommand.Parameters.AddWithValue("@physical_attack", achievement.PhysicalAttack);
            insertCommand.Parameters.AddWithValue("@physical_defense", achievement.PhysicalDefense);
            insertCommand.Parameters.AddWithValue("@magical_attack", achievement.MagicalAttack);
            insertCommand.Parameters.AddWithValue("@magical_defense", achievement.MagicalDefense);
            insertCommand.Parameters.AddWithValue("@chemical_attack", achievement.ChemicalAttack);
            insertCommand.Parameters.AddWithValue("@chemical_defense", achievement.ChemicalDefense);
            insertCommand.Parameters.AddWithValue("@atomic_attack", achievement.AtomicAttack);
            insertCommand.Parameters.AddWithValue("@atomic_defense", achievement.AtomicDefense);
            insertCommand.Parameters.AddWithValue("@mental_attack", achievement.MentalAttack);
            insertCommand.Parameters.AddWithValue("@mental_defense", achievement.MentalDefense);
            insertCommand.Parameters.AddWithValue("@speed", achievement.Speed);
            insertCommand.Parameters.AddWithValue("@critical_damage_rate", achievement.CriticalDamageRate);
            insertCommand.Parameters.AddWithValue("@critical_rate", achievement.CriticalRate);
            insertCommand.Parameters.AddWithValue("@critical_resistance_rate", achievement.CriticalResistanceRate);
            insertCommand.Parameters.AddWithValue("@ignore_critical_rate", achievement.IgnoreCriticalRate);
            insertCommand.Parameters.AddWithValue("@penetration_rate", achievement.PenetrationRate);
            insertCommand.Parameters.AddWithValue("@penetration_resistance_rate", achievement.PenetrationResistanceRate);
            insertCommand.Parameters.AddWithValue("@evasion_rate", achievement.EvasionRate);
            insertCommand.Parameters.AddWithValue("@damage_absorption_rate", achievement.DamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", achievement.IgnoreDamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@absorbed_damage_rate", achievement.AbsorbedDamageRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_rate", achievement.VitalityRegenerationRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", achievement.VitalityRegenerationResistanceRate);
            insertCommand.Parameters.AddWithValue("@accuracy_rate", achievement.AccuracyRate);
            insertCommand.Parameters.AddWithValue("@lifesteal_rate", achievement.LifestealRate);
            insertCommand.Parameters.AddWithValue("@shield_strength", achievement.ShieldStrength);
            insertCommand.Parameters.AddWithValue("@tenacity", achievement.Tenacity);
            insertCommand.Parameters.AddWithValue("@resistance_rate", achievement.ResistanceRate);
            insertCommand.Parameters.AddWithValue("@combo_rate", achievement.ComboRate);
            insertCommand.Parameters.AddWithValue("@ignore_combo_rate", achievement.IgnoreComboRate);
            insertCommand.Parameters.AddWithValue("@combo_damage_rate", achievement.ComboDamageRate);
            insertCommand.Parameters.AddWithValue("@combo_resistance_rate", achievement.ComboResistanceRate);
            insertCommand.Parameters.AddWithValue("@stun_rate", achievement.StunRate);
            insertCommand.Parameters.AddWithValue("@ignore_stun_rate", achievement.IgnoreStunRate);
            insertCommand.Parameters.AddWithValue("@reflection_rate", achievement.ReflectionRate);
            insertCommand.Parameters.AddWithValue("@ignore_reflection_rate", achievement.IgnoreReflectionRate);
            insertCommand.Parameters.AddWithValue("@reflection_damage_rate", achievement.ReflectionDamageRate);
            insertCommand.Parameters.AddWithValue("@reflection_resistance_rate", achievement.ReflectionResistanceRate);
            insertCommand.Parameters.AddWithValue("@vital_energy", achievement.VitalEnergy);
            insertCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", achievement.VitalEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@spirit_energy", achievement.SpiritEnergy);
            insertCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", achievement.SpiritEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@arcane_energy", achievement.ArcaneEnergy);
            insertCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", achievement.ArcaneEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", achievement.DamageToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", achievement.ResistanceToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", achievement.DamageToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", achievement.ResistanceToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@normal_damage_rate", achievement.NormalDamageRate);
            insertCommand.Parameters.AddWithValue("@normal_resistance_rate", achievement.NormalResistanceRate);
            insertCommand.Parameters.AddWithValue("@skill_damage_rate", achievement.SkillDamageRate);
            insertCommand.Parameters.AddWithValue("@skill_resistance_rate", achievement.SkillResistanceRate);

            // Buff percent
            insertCommand.Parameters.AddWithValue("@percent_all_health", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_physical_attack", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_physical_defense", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_magical_attack", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_magical_defense", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_chemical_attack", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_chemical_defense", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_atomic_attack", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_atomic_defense", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_mental_attack", percent);
            insertCommand.Parameters.AddWithValue("@percent_all_mental_defense", percent);

            await insertCommand.ExecuteNonQueryAsync();

            // TRẢ VỀ INSERTED THÀNH CÔNG
            return DatabaseResponseResultDTO<Achievements>.Inserted(achievement);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<Achievements>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<List<Achievements>>> InsertBatchAchievementsGalleryAsync(string userId, List<Achievements> achievements)
    {
        if (achievements == null || achievements.Count == 0)
        {
            return DatabaseResponseResultDTO<List<Achievements>>.Inserted(new List<Achievements>());
        }

        string connectionString = DatabaseConfig.ConnectionString;
        var insertedList = new List<Achievements>();
        int batchSize = 300;
        int timeoutSeconds = 120;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Chia danh sách thành từng Chunk/Batch nhỏ để tránh bị quá giới hạn max_allowed_packet của MySQL
            for (int i = 0; i < achievements.Count; i += batchSize)
            {
                var chunk = achievements.Skip(i).Take(batchSize).ToList();

                // Sử dụng Transaction để đảm bảo tính toàn vẹn cho mỗi Batch
                await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

                try
                {
                    var sb = new StringBuilder();

                    // INSERT IGNORE: Tự động bỏ qua các dòng đã trùng Primary Key (user_id, achievement_id)
                    sb.Append(@"
                    INSERT IGNORE INTO achievements_gallery (
                        user_id, achievement_id, status, current_star, temp_star, power, health, 
                        physical_attack, physical_defense, magical_attack, magical_defense, 
                        chemical_attack, chemical_defense, atomic_attack, atomic_defense, 
                        mental_attack, mental_defense, speed, critical_damage_rate, critical_rate,
                        critical_resistance_rate, ignore_critical_rate, penetration_rate, 
                        penetration_resistance_rate, evasion_rate, damage_absorption_rate, 
                        ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, 
                        vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, 
                        shield_strength, tenacity, resistance_rate, combo_rate, ignore_combo_rate, 
                        combo_damage_rate, combo_resistance_rate, stun_rate, ignore_stun_rate, 
                        reflection_rate, ignore_reflection_rate, reflection_damage_rate, 
                        reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, 
                        damage_to_different_faction_rate, resistance_to_different_faction_rate, 
                        damage_to_same_faction_rate, resistance_to_same_faction_rate, 
                        normal_damage_rate, normal_resistance_rate, skill_damage_rate, 
                        skill_resistance_rate, percent_all_health, percent_all_physical_attack, 
                        percent_all_physical_defense, percent_all_magical_attack, 
                        percent_all_magical_defense, percent_all_chemical_attack, 
                        percent_all_chemical_defense, percent_all_atomic_attack, 
                        percent_all_atomic_defense, percent_all_mental_attack, 
                        percent_all_mental_defense
                    ) VALUES ");

                    await using MySqlCommand command = new MySqlCommand();
                    command.Connection = connection;
                    command.Transaction = transaction;
                    command.CommandTimeout = timeoutSeconds; // Tăng timeout cho batch lớn

                    var valueSqls = new List<string>();

                    for (int j = 0; j < chunk.Count; j++)
                    {
                        var item = chunk[j];
                        int percent = QualityEvaluatorHelper.CheckQuality(item.Rarity);
                        string suffix = $"_{i}_{j}"; // Tránh trùng tên tham số giữa các phần tử

                        valueSqls.Add($@"
                        (@user_id{suffix}, @achievement_id{suffix}, 'pending', 0, 0, @power{suffix}, @health{suffix},
                         @physical_attack{suffix}, @physical_defense{suffix}, @magical_attack{suffix}, @magical_defense{suffix},
                         @chemical_attack{suffix}, @chemical_defense{suffix}, @atomic_attack{suffix}, @atomic_defense{suffix},
                         @mental_attack{suffix}, @mental_defense{suffix}, @speed{suffix}, @critical_damage_rate{suffix}, @critical_rate{suffix},
                         @critical_resistance_rate{suffix}, @ignore_critical_rate{suffix}, @penetration_rate{suffix},
                         @penetration_resistance_rate{suffix}, @evasion_rate{suffix}, @damage_absorption_rate{suffix},
                         @ignore_damage_absorption_rate{suffix}, @absorbed_damage_rate{suffix}, @vitality_regeneration_rate{suffix},
                         @vitality_regeneration_resistance_rate{suffix}, @accuracy_rate{suffix}, @lifesteal_rate{suffix},
                         @shield_strength{suffix}, @tenacity{suffix}, @resistance_rate{suffix}, @combo_rate{suffix}, @ignore_combo_rate{suffix},
                         @combo_damage_rate{suffix}, @combo_resistance_rate{suffix}, @stun_rate{suffix}, @ignore_stun_rate{suffix},
                         @reflection_rate{suffix}, @ignore_reflection_rate{suffix}, @reflection_damage_rate{suffix},
                         @reflection_resistance_rate{suffix}, @vital_energy{suffix}, @vital_energy_regeneration_rate{suffix}, @spirit_energy{suffix}, @spirit_energy_regeneration_rate{suffix}, @arcane_energy{suffix}, @arcane_energy_regeneration_rate{suffix},
                         @damage_to_different_faction_rate{suffix}, @resistance_to_different_faction_rate{suffix},
                         @damage_to_same_faction_rate{suffix}, @resistance_to_same_faction_rate{suffix},
                         @normal_damage_rate{suffix}, @normal_resistance_rate{suffix}, @skill_damage_rate{suffix},
                         @skill_resistance_rate{suffix}, @percent_all_health{suffix}, @percent_all_physical_attack{suffix},
                         @percent_all_physical_defense{suffix}, @percent_all_magical_attack{suffix},
                         @percent_all_magical_defense{suffix}, @percent_all_chemical_attack{suffix},
                         @percent_all_chemical_defense{suffix}, @percent_all_atomic_attack{suffix},
                         @percent_all_atomic_defense{suffix}, @percent_all_mental_attack{suffix},
                         @percent_all_mental_defense{suffix})");

                        // Bind Parameters
                        command.Parameters.AddWithValue($"@user_id{suffix}", userId);
                        command.Parameters.AddWithValue($"@achievement_id{suffix}", item.Id);

                        command.Parameters.AddWithValue($"@power{suffix}", item.Power);
                        command.Parameters.AddWithValue($"@health{suffix}", item.Health);
                        command.Parameters.AddWithValue($"@physical_attack{suffix}", item.PhysicalAttack);
                        command.Parameters.AddWithValue($"@physical_defense{suffix}", item.PhysicalDefense);
                        command.Parameters.AddWithValue($"@magical_attack{suffix}", item.MagicalAttack);
                        command.Parameters.AddWithValue($"@magical_defense{suffix}", item.MagicalDefense);
                        command.Parameters.AddWithValue($"@chemical_attack{suffix}", item.ChemicalAttack);
                        command.Parameters.AddWithValue($"@chemical_defense{suffix}", item.ChemicalDefense);
                        command.Parameters.AddWithValue($"@atomic_attack{suffix}", item.AtomicAttack);
                        command.Parameters.AddWithValue($"@atomic_defense{suffix}", item.AtomicDefense);
                        command.Parameters.AddWithValue($"@mental_attack{suffix}", item.MentalAttack);
                        command.Parameters.AddWithValue($"@mental_defense{suffix}", item.MentalDefense);
                        command.Parameters.AddWithValue($"@speed{suffix}", item.Speed);
                        command.Parameters.AddWithValue($"@critical_damage_rate{suffix}", item.CriticalDamageRate);
                        command.Parameters.AddWithValue($"@critical_rate{suffix}", item.CriticalRate);
                        command.Parameters.AddWithValue($"@critical_resistance_rate{suffix}", item.CriticalResistanceRate);
                        command.Parameters.AddWithValue($"@ignore_critical_rate{suffix}", item.IgnoreCriticalRate);
                        command.Parameters.AddWithValue($"@penetration_rate{suffix}", item.PenetrationRate);
                        command.Parameters.AddWithValue($"@penetration_resistance_rate{suffix}", item.PenetrationResistanceRate);
                        command.Parameters.AddWithValue($"@evasion_rate{suffix}", item.EvasionRate);
                        command.Parameters.AddWithValue($"@damage_absorption_rate{suffix}", item.DamageAbsorptionRate);
                        command.Parameters.AddWithValue($"@ignore_damage_absorption_rate{suffix}", item.IgnoreDamageAbsorptionRate);
                        command.Parameters.AddWithValue($"@absorbed_damage_rate{suffix}", item.AbsorbedDamageRate);
                        command.Parameters.AddWithValue($"@vitality_regeneration_rate{suffix}", item.VitalityRegenerationRate);
                        command.Parameters.AddWithValue($"@vitality_regeneration_resistance_rate{suffix}", item.VitalityRegenerationResistanceRate);
                        command.Parameters.AddWithValue($"@accuracy_rate{suffix}", item.AccuracyRate);
                        command.Parameters.AddWithValue($"@lifesteal_rate{suffix}", item.LifestealRate);
                        command.Parameters.AddWithValue($"@shield_strength{suffix}", item.ShieldStrength);
                        command.Parameters.AddWithValue($"@tenacity{suffix}", item.Tenacity);
                        command.Parameters.AddWithValue($"@resistance_rate{suffix}", item.ResistanceRate);
                        command.Parameters.AddWithValue($"@combo_rate{suffix}", item.ComboRate);
                        command.Parameters.AddWithValue($"@ignore_combo_rate{suffix}", item.IgnoreComboRate);
                        command.Parameters.AddWithValue($"@combo_damage_rate{suffix}", item.ComboDamageRate);
                        command.Parameters.AddWithValue($"@combo_resistance_rate{suffix}", item.ComboResistanceRate);
                        command.Parameters.AddWithValue($"@stun_rate{suffix}", item.StunRate);
                        command.Parameters.AddWithValue($"@ignore_stun_rate{suffix}", item.IgnoreStunRate);
                        command.Parameters.AddWithValue($"@reflection_rate{suffix}", item.ReflectionRate);
                        command.Parameters.AddWithValue($"@ignore_reflection_rate{suffix}", item.IgnoreReflectionRate);
                        command.Parameters.AddWithValue($"@reflection_damage_rate{suffix}", item.ReflectionDamageRate);
                        command.Parameters.AddWithValue($"@reflection_resistance_rate{suffix}", item.ReflectionResistanceRate);
                        command.Parameters.AddWithValue($"@vital_energy{suffix}", item.VitalEnergy);
                        command.Parameters.AddWithValue($"@vital_energy_regeneration_rate{suffix}", item.VitalEnergyRegenerationRate);
                        command.Parameters.AddWithValue($"@spirit_energy{suffix}", item.SpiritEnergy);
                        command.Parameters.AddWithValue($"@spirit_energy_regeneration_rate{suffix}", item.SpiritEnergyRegenerationRate);
                        command.Parameters.AddWithValue($"@arcane_energy{suffix}", item.ArcaneEnergy);
                        command.Parameters.AddWithValue($"@arcane_energy_regeneration_rate{suffix}", item.ArcaneEnergyRegenerationRate);
                        command.Parameters.AddWithValue($"@damage_to_different_faction_rate{suffix}", item.DamageToDifferentFactionRate);
                        command.Parameters.AddWithValue($"@resistance_to_different_faction_rate{suffix}", item.ResistanceToDifferentFactionRate);
                        command.Parameters.AddWithValue($"@damage_to_same_faction_rate{suffix}", item.DamageToSameFactionRate);
                        command.Parameters.AddWithValue($"@resistance_to_same_faction_rate{suffix}", item.ResistanceToSameFactionRate);
                        command.Parameters.AddWithValue($"@normal_damage_rate{suffix}", item.NormalDamageRate);
                        command.Parameters.AddWithValue($"@normal_resistance_rate{suffix}", item.NormalResistanceRate);
                        command.Parameters.AddWithValue($"@skill_damage_rate{suffix}", item.SkillDamageRate);
                        command.Parameters.AddWithValue($"@skill_resistance_rate{suffix}", item.SkillResistanceRate);

                        // Percent buff
                        command.Parameters.AddWithValue($"@percent_all_health{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_physical_attack{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_physical_defense{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_magical_attack{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_magical_defense{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_chemical_attack{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_chemical_defense{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_atomic_attack{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_atomic_defense{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_mental_attack{suffix}", percent);
                        command.Parameters.AddWithValue($"@percent_all_mental_defense{suffix}", percent);
                    }

                    sb.Append(string.Join(",", valueSqls));
                    sb.Append(";");

                    command.CommandText = sb.ToString();
                    await command.ExecuteNonQueryAsync();

                    await transaction.CommitAsync();
                    insertedList.AddRange(chunk);
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }

            return DatabaseResponseResultDTO<List<Achievements>>.Inserted(insertedList);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error Batch Insert: " + ex.Message);
            return DatabaseResponseResultDTO<List<Achievements>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusAchievementGalleryAsync(string userId, string id, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Thêm điều kiện (status IS NULL OR status != @status) để tránh update thừa khi status đã đúng sẵn
            string updateSQL = @"UPDATE achievements_gallery 
                             SET status = @status 
                             WHERE user_id = @user_id 
                               AND achievement_id = @achievement_id
                               AND (status IS NULL OR status != @status);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@achievement_id", id);
            updateCommand.Parameters.AddWithValue("@status", status);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Cập nhật thành công từ status cũ sang status mới
                return DatabaseResponseResultDTO<bool>.Updated(true);
            }
            else
            {
                // Không tìm thấy bản ghi hoặc status đã là 'available' từ trước
                return new DatabaseResponseResultDTO<bool>
                {
                    Data = false,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.NOTHING_WAS_UPDATED
                };
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error UpdateStatusAchievementGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAchievementsGalleryAsync(string userId, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Cập nhật tất cả bản ghi của user_id có status khác với status mới (tránh update thừa)
            string updateSQL = @"UPDATE achievements_gallery 
                             SET status = @status 
                             WHERE user_id = @user_id 
                               AND (status IS NULL OR status != @status);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@status", status);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Cập nhật thành công các bản ghi đủ điều kiện
                return DatabaseResponseResultDTO<bool>.Updated(true);
            }
            else
            {
                // Không tìm thấy bản ghi nào cần cập nhật (hoặc tất cả đã ở status này rồi)
                return new DatabaseResponseResultDTO<bool>
                {
                    Data = false,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.NOTHING_WAS_UPDATED
                };
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error UpdateBatchStatusAchievementsGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<double>> UpdateTempStarAchievementGalleryAsync(string userId, string achievementId, double star)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            string updateSQL = @"
            UPDATE achievements_gallery 
            SET temp_star = @temp_star 
            WHERE user_id = @user_id 
              AND achievement_id = @achievement_id 
              AND (temp_star IS NULL OR temp_star < @temp_star);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@achievement_id", achievementId);
            updateCommand.Parameters.AddWithValue("@temp_star", star);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Trả về UPDATED nếu số sao mới thực sự cập nhật thành công
                return DatabaseResponseResultDTO<double>.Updated(star);
            }
            else
            {
                // Trả về NONE nếu sao mới <= sao cũ hoặc không tìm thấy bản ghi
                return new DatabaseResponseResultDTO<double>
                {
                    Data = star,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.NOTHING_WAS_UPDATED
                };
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<double>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarAchievementGalleryAsync(string userId, string achievementId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Update current_star = temp_star
            string updateSQL = @"
            UPDATE achievements_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND achievement_id = @achievement_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@achievement_id", achievementId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy current_star mới ra để trả về cho Client / Service tính Stats
                string selectSQL = @"
                SELECT current_star 
                FROM achievements_gallery 
                WHERE user_id = @user_id AND achievement_id = @achievement_id;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);
                selectCommand.Parameters.AddWithValue("@achievement_id", achievementId);

                double newCurrentStar = Convert.ToDouble(await selectCommand.ExecuteScalarAsync());

                return DatabaseResponseResultDTO<double>.Updated(newCurrentStar);
            }

            return new DatabaseResponseResultDTO<double>
            {
                Data = 0,
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<double>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<List<(string AchievementId, double CurrentStar)>>> UpdateBatchCurrentStarAchievementsGalleryAsync(string userId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Cập nhật tất cả bản ghi có temp_star > current_star của userId
            string updateSQL = @"
            UPDATE achievements_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy danh sách achievement_id và current_star vừa được cập nhật (current_star == temp_star)
                string selectSQL = @"
                SELECT achievement_id, current_star 
                FROM achievements_gallery 
                WHERE user_id = @user_id 
                  AND current_star = temp_star;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                var updatedList = new List<(string AchievementId, double CurrentStar)>();

                while (await reader.ReadAsync())
                {
                    string id = reader.GetString("achievement_id");
                    double star = reader.GetDouble("current_star");
                    updatedList.Add((id, star));
                }

                return DatabaseResponseResultDTO<List<(string AchievementId, double CurrentStar)>>.Updated(updatedList);
            }

            return new DatabaseResponseResultDTO<List<(string AchievementId, double CurrentStar)>>
            {
                Data = new List<(string AchievementId, double CurrentStar)>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<List<(string AchievementId, double CurrentStar)>>.Failure(ex.Message);
        }
    }
    public async Task<Achievements> GetAchievementCollectionByIdAsync(string userId, string objectId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using MySqlConnection connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT cg.* 
            FROM achievements_gallery cg, achievements c 
            WHERE cg.user_id = @userId 
                AND cg.achievement_id = @objectId 
                AND cg.status = 'available'
                AND cg.achievement_id = c.id
                AND c.is_active = TRUE 
                AND c.is_deleted = FALSE;";

            await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@userId", userId);
            selectCommand.Parameters.AddWithValue("@objectId", objectId);

            await using var reader = await selectCommand.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                // Trả về object đã map
                return new Achievements
                {
                    Id = reader.GetStringSafe("achievement_id"),
                    CurrentStar = reader.IsDBNull(reader.GetOrdinal("current_star")) ? 0 : reader.GetIntSafe("current_star"),
                    TempStar = reader.IsDBNull(reader.GetOrdinal("temp_star")) ? 0 : reader.GetIntSafe("temp_star"),
                    Power = reader.GetDoubleSafe("power"),
                    Health = reader.GetDoubleSafe("health"),
                    PhysicalAttack = reader.GetDoubleSafe("physical_attack"),
                    PhysicalDefense = reader.GetDoubleSafe("physical_defense"),
                    MagicalAttack = reader.GetDoubleSafe("magical_attack"),
                    MagicalDefense = reader.GetDoubleSafe("magical_defense"),
                    ChemicalAttack = reader.GetDoubleSafe("chemical_attack"),
                    ChemicalDefense = reader.GetDoubleSafe("chemical_defense"),
                    AtomicAttack = reader.GetDoubleSafe("atomic_attack"),
                    AtomicDefense = reader.GetDoubleSafe("atomic_defense"),
                    MentalAttack = reader.GetDoubleSafe("mental_attack"),
                    MentalDefense = reader.GetDoubleSafe("mental_defense"),
                    Speed = reader.GetDoubleSafe("speed"),
                    CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate"),
                    CriticalRate = reader.GetDoubleSafe("critical_rate"),
                    CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate"),
                    IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate"),
                    PenetrationRate = reader.GetDoubleSafe("penetration_rate"),
                    PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate"),
                    EvasionRate = reader.GetDoubleSafe("evasion_rate"),
                    DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate"),
                    IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                    AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate"),
                    VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate"),
                    VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                    AccuracyRate = reader.GetDoubleSafe("accuracy_rate"),
                    LifestealRate = reader.GetDoubleSafe("lifesteal_rate"),
                    ShieldStrength = reader.GetDoubleSafe("shield_strength"),
                    Tenacity = reader.GetDoubleSafe("tenacity"),
                    ResistanceRate = reader.GetDoubleSafe("resistance_rate"),
                    ComboRate = reader.GetDoubleSafe("combo_rate"),
                    IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate"),
                    ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate"),
                    ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate"),
                    StunRate = reader.GetDoubleSafe("stun_rate"),
                    IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate"),
                    ReflectionRate = reader.GetDoubleSafe("reflection_rate"),
                    IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate"),
                    ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate"),
                    ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate"),
                    VitalEnergy = reader.GetDoubleSafe("vital_energy"),
                    VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                    SpiritEnergy = reader.GetDoubleSafe("spirit_energy"),
                    SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                    ArcaneEnergy = reader.GetDoubleSafe("arcane_energy"),
                    ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                    DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate"),
                    ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                    DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate"),
                    ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                    NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate"),
                    NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate"),
                    SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate"),
                    SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate"),

                    PercentAllHealth = reader.GetDoubleSafe("percent_all_health"),
                    PercentAllPhysicalAttack = reader.GetDoubleSafe("percent_all_physical_attack"),
                    PercentAllPhysicalDefense = reader.GetDoubleSafe("percent_all_physical_defense"),
                    PercentAllMagicalAttack = reader.GetDoubleSafe("percent_all_magical_attack"),
                    PercentAllMagicalDefense = reader.GetDoubleSafe("percent_all_magical_defense"),
                    PercentAllChemicalAttack = reader.GetDoubleSafe("percent_all_chemical_attack"),
                    PercentAllChemicalDefense = reader.GetDoubleSafe("percent_all_chemical_defense"),
                    PercentAllAtomicAttack = reader.GetDoubleSafe("percent_all_atomic_attack"),
                    PercentAllAtomicDefense = reader.GetDoubleSafe("percent_all_atomic_defense"),
                    PercentAllMentalAttack = reader.GetDoubleSafe("percent_all_mental_attack"),
                    PercentAllMentalDefense = reader.GetDoubleSafe("percent_all_mental_defense"),
                };
            }

            // Không tìm thấy record
            return null;
        }
        catch (Exception ex)
        {
            Debug.LogError($"Error: {ex.Message}");
            throw; // Throw lại exception để phía Gọi hàm biết có lỗi DB
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateAchievementGalleryPowerAsync(string userId, string id, Achievements achievement)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"UPDATE achievements_gallery
                SET 
                    status = @status,
                    current_star = @current_star,
                    power = @power,
                    health = health + @health,
                    physical_attack = physical_attack + @physical_attack,
                    physical_defense = physical_defense + @physical_defense,
                    magical_attack = magical_attack + @magical_attack,
                    magical_defense = magical_defense + @magical_defense,
                    chemical_attack = chemical_attack + @chemical_attack,
                    chemical_defense = chemical_defense + @chemical_defense,
                    atomic_attack = atomic_attack + @atomic_attack,
                    atomic_defense = atomic_defense + @atomic_defense,
                    mental_attack = mental_attack + @mental_attack,
                    mental_defense = mental_defense + @mental_defense,
                    speed = speed + @speed,
                    critical_damage_rate = critical_damage_rate + @critical_damage_rate,
                    critical_rate = critical_rate + @critical_rate,
                    critical_resistance_rate = critical_resistance_rate + @critical_resistance_rate,
                    ignore_critical_rate = ignore_critical_rate + @ignore_critical_rate,
                    penetration_rate = penetration_rate + @penetration_rate,
                    penetration_resistance_rate = penetration_resistance_rate + @penetration_resistance_rate,
                    evasion_rate = evasion_rate + @evasion_rate,
                    damage_absorption_rate = damage_absorption_rate + @damage_absorption_rate,
                    ignore_damage_absorption_rate = ignore_damage_absorption_rate + @ignore_damage_absorption_rate,
                    absorbed_damage_rate = absorbed_damage_rate + @absorbed_damage_rate,
                    vitality_regeneration_rate = vitality_regeneration_rate + @vitality_regeneration_rate,
                    vitality_regeneration_resistance_rate = vitality_regeneration_resistance_rate + @vitality_regeneration_resistance_rate,
                    accuracy_rate = accuracy_rate + @accuracy_rate,
                    lifesteal_rate = lifesteal_rate + @lifesteal_rate,
                    shield_strength = shield_strength + @shield_strength,
                    tenacity = tenacity + @tenacity,
                    resistance_rate = resistance_rate + @resistance_rate,
                    combo_rate = combo_rate + @combo_rate,
                    ignore_combo_rate = ignore_combo_rate + @ignore_combo_rate,
                    combo_damage_rate = combo_damage_rate + @combo_damage_rate,
                    combo_resistance_rate = combo_resistance_rate + @combo_resistance_rate,
                    stun_rate = stun_rate + @stun_rate,
                    ignore_stun_rate = ignore_stun_rate + @ignore_stun_rate,
                    reflection_rate = reflection_rate + @reflection_rate,
                    ignore_reflection_rate = ignore_reflection_rate + @ignore_reflection_rate,
                    reflection_damage_rate = reflection_damage_rate + @reflection_damage_rate,
                    reflection_resistance_rate = reflection_resistance_rate + @reflection_resistance_rate,
                    vital_energy = vital_energy + @vital_energy,
                    vital_energy_regeneration_rate = vital_energy_regeneration_rate + @vital_energy_regeneration_rate,
                    spirit_energy = spirit_energy + @spirit_energy,
                    spirit_energy_regeneration_rate = spirit_energy_regeneration_rate + @spirit_energy_regeneration_rate,
                    arcane_energy = arcane_energy + @arcane_energy,
                    arcane_energy_regeneration_rate = arcane_energy_regeneration_rate + @arcane_energy_regeneration_rate,
                    damage_to_different_faction_rate = damage_to_different_faction_rate + @damage_to_different_faction_rate,
                    resistance_to_different_faction_rate = resistance_to_different_faction_rate + @resistance_to_different_faction_rate,
                    damage_to_same_faction_rate = damage_to_same_faction_rate + @damage_to_same_faction_rate,
                    resistance_to_same_faction_rate = resistance_to_same_faction_rate + @resistance_to_same_faction_rate,
                    normal_damage_rate = normal_damage_rate + @normal_damage_rate,
                    normal_resistance_rate = normal_resistance_rate + @normal_resistance_rate,
                    skill_damage_rate = skill_damage_rate + @skill_damage_rate,
                    skill_resistance_rate = skill_resistance_rate + @skill_resistance_rate,
                    percent_all_health = percent_all_health + @percent_all_health,
                    percent_all_physical_attack = percent_all_physical_attack + @percent_all_physical_attack,
                    percent_all_physical_defense = percent_all_physical_defense + @percent_all_physical_defense,
                    percent_all_magical_attack = percent_all_magical_attack + @percent_all_magical_attack,
                    percent_all_magical_defense = percent_all_magical_defense + @percent_all_magical_defense,
                    percent_all_chemical_attack = percent_all_chemical_attack + @percent_all_chemical_attack,
                    percent_all_chemical_defense = percent_all_chemical_defense + @percent_all_chemical_defense,
                    percent_all_atomic_attack = percent_all_atomic_attack + @percent_all_atomic_attack,
                    percent_all_atomic_defense = percent_all_atomic_defense + @percent_all_atomic_defense,
                    percent_all_mental_attack = percent_all_mental_attack + @percent_all_mental_attack,
                    percent_all_mental_defense = percent_all_mental_defense + @percent_all_mental_defense
                WHERE user_id = @user_id
                AND achievement_id = @achievement_id;
            ";

                await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                {
                    // IDs
                    updateCommand.Parameters.AddWithValue("@user_id", userId);
                    updateCommand.Parameters.AddWithValue("@achievement_id", id);

                    // Base flags
                    updateCommand.Parameters.AddWithValue("@status", "pending");
                    updateCommand.Parameters.AddWithValue("@current_star", 0);

                    // Stats
                    updateCommand.Parameters.AddWithValue("@power", achievement.Power);
                    updateCommand.Parameters.AddWithValue("@health", achievement.Health);
                    updateCommand.Parameters.AddWithValue("@physical_attack", achievement.PhysicalAttack);
                    updateCommand.Parameters.AddWithValue("@physical_defense", achievement.PhysicalDefense);
                    updateCommand.Parameters.AddWithValue("@magical_attack", achievement.MagicalAttack);
                    updateCommand.Parameters.AddWithValue("@magical_defense", achievement.MagicalDefense);
                    updateCommand.Parameters.AddWithValue("@chemical_attack", achievement.ChemicalAttack);
                    updateCommand.Parameters.AddWithValue("@chemical_defense", achievement.ChemicalDefense);
                    updateCommand.Parameters.AddWithValue("@atomic_attack", achievement.AtomicAttack);
                    updateCommand.Parameters.AddWithValue("@atomic_defense", achievement.AtomicDefense);
                    updateCommand.Parameters.AddWithValue("@mental_attack", achievement.MagicalAttack);
                    updateCommand.Parameters.AddWithValue("@mental_defense", achievement.MagicalDefense);
                    updateCommand.Parameters.AddWithValue("@speed", achievement.Speed);
                    updateCommand.Parameters.AddWithValue("@critical_damage_rate", achievement.CriticalDamageRate);
                    updateCommand.Parameters.AddWithValue("@critical_rate", achievement.CriticalRate);
                    updateCommand.Parameters.AddWithValue("@critical_resistance_rate", achievement.CriticalResistanceRate);
                    updateCommand.Parameters.AddWithValue("@ignore_critical_rate", achievement.IgnoreCriticalRate);
                    updateCommand.Parameters.AddWithValue("@penetration_rate", achievement.PenetrationRate);
                    updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", achievement.PenetrationResistanceRate);
                    updateCommand.Parameters.AddWithValue("@evasion_rate", achievement.EvasionRate);
                    updateCommand.Parameters.AddWithValue("@damage_absorption_rate", achievement.DamageAbsorptionRate);
                    updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", achievement.IgnoreDamageAbsorptionRate);
                    updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", achievement.AbsorbedDamageRate);
                    updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", achievement.VitalityRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", achievement.VitalityRegenerationResistanceRate);
                    updateCommand.Parameters.AddWithValue("@accuracy_rate", achievement.AccuracyRate);
                    updateCommand.Parameters.AddWithValue("@lifesteal_rate", achievement.LifestealRate);
                    updateCommand.Parameters.AddWithValue("@shield_strength", achievement.ShieldStrength);
                    updateCommand.Parameters.AddWithValue("@tenacity", achievement.Tenacity);
                    updateCommand.Parameters.AddWithValue("@resistance_rate", achievement.ResistanceRate);
                    updateCommand.Parameters.AddWithValue("@combo_rate", achievement.ComboRate);
                    updateCommand.Parameters.AddWithValue("@ignore_combo_rate", achievement.IgnoreComboRate);
                    updateCommand.Parameters.AddWithValue("@combo_damage_rate", achievement.ComboDamageRate);
                    updateCommand.Parameters.AddWithValue("@combo_resistance_rate", achievement.ComboResistanceRate);
                    updateCommand.Parameters.AddWithValue("@stun_rate", achievement.StunRate);
                    updateCommand.Parameters.AddWithValue("@ignore_stun_rate", achievement.IgnoreStunRate);
                    updateCommand.Parameters.AddWithValue("@reflection_rate", achievement.ReflectionRate);
                    updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", achievement.IgnoreReflectionRate);
                    updateCommand.Parameters.AddWithValue("@reflection_damage_rate", achievement.ReflectionDamageRate);
                    updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", achievement.ReflectionResistanceRate);
                    updateCommand.Parameters.AddWithValue("@vital_energy", achievement.VitalEnergy);
                    updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", achievement.VitalEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@spirit_energy", achievement.SpiritEnergy);
                    updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", achievement.SpiritEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@arcane_energy", achievement.ArcaneEnergy);
                    updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", achievement.ArcaneEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", achievement.DamageToDifferentFactionRate);
                    updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", achievement.ResistanceToDifferentFactionRate);
                    updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", achievement.DamageToSameFactionRate);
                    updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", achievement.ResistanceToSameFactionRate);
                    updateCommand.Parameters.AddWithValue("@normal_damage_rate", achievement.NormalDamageRate);
                    updateCommand.Parameters.AddWithValue("@normal_resistance_rate", achievement.NormalResistanceRate);
                    updateCommand.Parameters.AddWithValue("@skill_damage_rate", achievement.SkillDamageRate);
                    updateCommand.Parameters.AddWithValue("@skill_resistance_rate", achievement.SkillResistanceRate);

                    // Percent bonuses (hard-coded)
                    updateCommand.Parameters.AddWithValue("@percent_all_health", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_physical_attack", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_physical_defense", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_magical_attack", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_magical_defense", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_chemical_attack", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_chemical_defense", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_atomic_attack", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_atomic_defense", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_mental_attack", 5);
                    updateCommand.Parameters.AddWithValue("@percent_all_mental_defense", 5);

                    int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

                    if (rowsAffected > 0)
                    {
                        // Cập nhật thành công các bản ghi đủ điều kiện
                        return DatabaseResponseResultDTO<bool>.Updated(true);
                    }
                    else
                    {
                        // Không tìm thấy bản ghi nào cần cập nhật (hoặc tất cả đã ở status này rồi)
                        return new DatabaseResponseResultDTO<bool>
                        {
                            Data = false,
                            OperationType = DatabaseOperationType.None,
                            Message = MessageConstants.NOTHING_WAS_UPDATED
                        };
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
                return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
            }
        }
    }
    public async Task<Achievements> SumPowerAchievementsGalleryAsync(string userId)
    {
        Achievements sumAchievements = new Achievements();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(cg.power * (1 + cg.current_star)) AS total_power,
                    SUM(cg.health * (1 + cg.current_star)) AS total_health,
                    SUM(cg.vital_energy * (1 + cg.current_star)) AS total_vital_energy,
                    SUM(cg.spirit_energy * (1 + cg.current_star)) AS total_spirit_energy,
                    SUM(cg.arcane_energy * (1 + cg.current_star)) AS total_arcane_energy,
                    SUM(cg.physical_attack * (1 + cg.current_star)) AS total_physical_attack,
                    SUM(cg.physical_defense * (1 + cg.current_star)) AS total_physical_defense,
                    SUM(cg.magical_attack * (1 + cg.current_star)) AS total_magical_attack,
                    SUM(cg.magical_defense * (1 + cg.current_star)) AS total_magical_defense,
                    SUM(cg.chemical_attack * (1 + cg.current_star)) AS total_chemical_attack,
                    SUM(cg.chemical_defense * (1 + cg.current_star)) AS total_chemical_defense,
                    SUM(cg.atomic_attack * (1 + cg.current_star)) AS total_atomic_attack,
                    SUM(cg.atomic_defense * (1 + cg.current_star)) AS total_atomic_defense,
                    SUM(cg.mental_attack * (1 + cg.current_star)) AS total_mental_attack,
                    SUM(cg.mental_defense * (1 + cg.current_star)) AS total_mental_defense,
                    SUM(cg.speed * (1 + cg.current_star)) AS total_speed,
                    SUM(cg.critical_damage_rate * (1 + cg.current_star)) AS total_critical_damage_rate,
                    SUM(cg.critical_rate * (1 + cg.current_star)) AS total_critical_rate,
                    SUM(cg.critical_resistance_rate * (1 + cg.current_star)) AS total_critical_resistance_rate,
                    SUM(cg.ignore_critical_rate * (1 + cg.current_star)) AS total_ignore_critical_rate,
                    SUM(cg.penetration_rate * (1 + cg.current_star)) AS total_penetration_rate,
                    SUM(cg.penetration_resistance_rate * (1 + cg.current_star)) AS total_penetration_resistance_rate,
                    SUM(cg.evasion_rate * (1 + cg.current_star)) AS total_evasion_rate,
                    SUM(cg.damage_absorption_rate * (1 + cg.current_star)) AS total_damage_absorption_rate,
                    SUM(cg.ignore_damage_absorption_rate * (1 + cg.current_star)) AS total_ignore_damage_absorption_rate,
                    SUM(cg.absorbed_damage_rate * (1 + cg.current_star)) AS total_absorbed_damage_rate,
                    SUM(cg.vitality_regeneration_rate * (1 + cg.current_star)) AS total_vitality_regeneration_rate,
                    SUM(cg.vitality_regeneration_resistance_rate * (1 + cg.current_star)) AS total_vitality_regeneration_resistance_rate,
                    SUM(cg.accuracy_rate * (1 + cg.current_star)) AS total_accuracy_rate,
                    SUM(cg.lifesteal_rate * (1 + cg.current_star)) AS total_lifesteal_rate,
                    SUM(cg.shield_strength * (1 + cg.current_star)) AS total_shield_strength,
                    SUM(cg.tenacity * (1 + cg.current_star)) AS total_tenacity,
                    SUM(cg.resistance_rate * (1 + cg.current_star)) AS total_resistance_rate,
                    SUM(cg.combo_rate * (1 + cg.current_star)) AS total_combo_rate,
                    SUM(cg.ignore_combo_rate * (1 + cg.current_star)) AS total_ignore_combo_rate,
                    SUM(cg.combo_damage_rate * (1 + cg.current_star)) AS total_combo_damage_rate,
                    SUM(cg.combo_resistance_rate * (1 + cg.current_star)) AS total_combo_resistance_rate,
                    SUM(cg.stun_rate * (1 + cg.current_star)) AS total_stun_rate,
                    SUM(cg.ignore_stun_rate * (1 + cg.current_star)) AS total_ignore_stun_rate,
                    SUM(cg.reflection_rate * (1 + cg.current_star)) AS total_reflection_rate,
                    SUM(cg.ignore_reflection_rate * (1 + cg.current_star)) AS total_ignore_reflection_rate,
                    SUM(cg.reflection_damage_rate * (1 + cg.current_star)) AS total_reflection_damage_rate,
                    SUM(cg.reflection_resistance_rate * (1 + cg.current_star)) AS total_reflection_resistance_rate,
                    SUM(cg.vital_energy_regeneration_rate * (1 + cg.current_star)) AS total_vital_energy_regeneration_rate,
                    SUM(cg.spirit_energy_regeneration_rate * (1 + cg.current_star)) AS total_spirit_energy_regeneration_rate,
                    SUM(cg.arcane_energy_regeneration_rate * (1 + cg.current_star)) AS total_arcane_energy_regeneration_rate,
                    SUM(cg.damage_to_different_faction_rate * (1 + cg.current_star)) AS total_damage_to_different_faction_rate,
                    SUM(cg.resistance_to_different_faction_rate * (1 + cg.current_star)) AS total_resistance_to_different_faction_rate,
                    SUM(cg.damage_to_same_faction_rate * (1 + cg.current_star)) AS total_damage_to_same_faction_rate,
                    SUM(cg.resistance_to_same_faction_rate * (1 + cg.current_star)) AS total_resistance_to_same_faction_rate,
                    SUM(cg.normal_damage_rate * (1 + cg.current_star)) AS total_normal_damage_rate,
                    SUM(cg.normal_resistance_rate * (1 + cg.current_star)) AS total_normal_resistance_rate,
                    SUM(cg.skill_damage_rate * (1 + cg.current_star)) AS total_skill_damage_rate,
                    SUM(cg.skill_resistance_rate * (1 + cg.current_star)) AS total_skill_resistance_rate,
                    
                    SUM(cg.percent_all_health * (1 + cg.current_star)) AS total_percent_all_health,
                    SUM(cg.percent_all_physical_attack * (1 + cg.current_star)) AS total_percent_all_physical_attack,
                    SUM(cg.percent_all_physical_defense * (1 + cg.current_star)) AS total_percent_all_physical_defense,
                    SUM(cg.percent_all_magical_attack * (1 + cg.current_star)) AS total_percent_all_magical_attack,
                    SUM(cg.percent_all_magical_defense * (1 + cg.current_star)) AS total_percent_all_magical_defense,
                    SUM(cg.percent_all_chemical_attack * (1 + cg.current_star)) AS total_percent_all_chemical_attack,
                    SUM(cg.percent_all_chemical_defense * (1 + cg.current_star)) AS total_percent_all_chemical_defense,
                    SUM(cg.percent_all_atomic_attack * (1 + cg.current_star)) AS total_percent_all_atomic_attack,
                    SUM(cg.percent_all_atomic_defense * (1 + cg.current_star)) AS total_percent_all_atomic_defense,
                    SUM(cg.percent_all_mental_attack * (1 + cg.current_star)) AS total_percent_all_mental_attack,
                    SUM(cg.percent_all_mental_defense * (1 + cg.current_star)) AS total_percent_all_mental_defense
                FROM achievements_gallery cg, achievements c 
                WHERE cg.user_id = @user_id 
                    AND cg.status = 'available'
                    AND cg.achievement_id = c.id
                    AND c.is_active = TRUE 
                    AND c.is_deleted = FALSE;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        sumAchievements.Power = reader["total_power"] as double? ?? 0;
                        sumAchievements.Health = reader["total_health"] as double? ?? 0;
                        sumAchievements.VitalEnergy = reader["total_vital_energy"] as double? ?? 0;
                        sumAchievements.SpiritEnergy = reader["total_spirit_energy"] as double? ?? 0;
                        sumAchievements.ArcaneEnergy = reader["total_arcane_energy"] as double? ?? 0;

                        sumAchievements.PhysicalAttack = reader["total_physical_attack"] as double? ?? 0;
                        sumAchievements.PhysicalDefense = reader["total_physical_defense"] as double? ?? 0;
                        sumAchievements.MagicalAttack = reader["total_magical_attack"] as double? ?? 0;
                        sumAchievements.MagicalDefense = reader["total_magical_defense"] as double? ?? 0;
                        sumAchievements.ChemicalAttack = reader["total_chemical_attack"] as double? ?? 0;
                        sumAchievements.ChemicalDefense = reader["total_chemical_defense"] as double? ?? 0;
                        sumAchievements.AtomicAttack = reader["total_atomic_attack"] as double? ?? 0;
                        sumAchievements.AtomicDefense = reader["total_atomic_defense"] as double? ?? 0;
                        sumAchievements.MentalAttack = reader["total_mental_attack"] as double? ?? 0;
                        sumAchievements.MentalDefense = reader["total_mental_defense"] as double? ?? 0;

                        sumAchievements.Speed = reader["total_speed"] as double? ?? 0;
                        sumAchievements.CriticalDamageRate = reader["total_critical_damage_rate"] as double? ?? 0;
                        sumAchievements.CriticalRate = reader["total_critical_rate"] as double? ?? 0;
                        sumAchievements.CriticalResistanceRate = reader["total_critical_resistance_rate"] as double? ?? 0;

                        sumAchievements.IgnoreCriticalRate = reader["total_ignore_critical_rate"] as double? ?? 0;
                        sumAchievements.PenetrationRate = reader["total_penetration_rate"] as double? ?? 0;
                        sumAchievements.PenetrationResistanceRate = reader["total_penetration_resistance_rate"] as double? ?? 0;

                        sumAchievements.EvasionRate = reader["total_evasion_rate"] as double? ?? 0;
                        sumAchievements.DamageAbsorptionRate = reader["total_damage_absorption_rate"] as double? ?? 0;
                        sumAchievements.IgnoreDamageAbsorptionRate = reader["total_ignore_damage_absorption_rate"] as double? ?? 0;
                        sumAchievements.AbsorbedDamageRate = reader["total_absorbed_damage_rate"] as double? ?? 0;

                        sumAchievements.VitalityRegenerationRate = reader["total_vitality_regeneration_rate"] as double? ?? 0;
                        sumAchievements.VitalityRegenerationResistanceRate = reader["total_vitality_regeneration_resistance_rate"] as double? ?? 0;

                        sumAchievements.AccuracyRate = reader["total_accuracy_rate"] as double? ?? 0;
                        sumAchievements.LifestealRate = reader["total_lifesteal_rate"] as double? ?? 0;
                        sumAchievements.ShieldStrength = reader["total_shield_strength"] as double? ?? 0;

                        sumAchievements.Tenacity = reader["total_tenacity"] as double? ?? 0;
                        sumAchievements.ResistanceRate = reader["total_resistance_rate"] as double? ?? 0;

                        sumAchievements.ComboRate = reader["total_combo_rate"] as double? ?? 0;
                        sumAchievements.IgnoreComboRate = reader["total_ignore_combo_rate"] as double? ?? 0;
                        sumAchievements.ComboDamageRate = reader["total_combo_damage_rate"] as double? ?? 0;
                        sumAchievements.ComboResistanceRate = reader["total_combo_resistance_rate"] as double? ?? 0;

                        sumAchievements.StunRate = reader["total_stun_rate"] as double? ?? 0;
                        sumAchievements.IgnoreStunRate = reader["total_ignore_stun_rate"] as double? ?? 0;

                        sumAchievements.ReflectionRate = reader["total_reflection_rate"] as double? ?? 0;
                        sumAchievements.IgnoreReflectionRate = reader["total_ignore_reflection_rate"] as double? ?? 0;
                        sumAchievements.ReflectionDamageRate = reader["total_reflection_damage_rate"] as double? ?? 0;
                        sumAchievements.ReflectionResistanceRate = reader["total_reflection_resistance_rate"] as double? ?? 0;

                        sumAchievements.VitalEnergyRegenerationRate = reader["total_vital_energy_regeneration_rate"] as double? ?? 0;
                        sumAchievements.SpiritEnergyRegenerationRate = reader["total_spirit_energy_regeneration_rate"] as double? ?? 0;
                        sumAchievements.ArcaneEnergyRegenerationRate = reader["total_arcane_energy_regeneration_rate"] as double? ?? 0;

                        sumAchievements.DamageToDifferentFactionRate = reader["total_damage_to_different_faction_rate"] as double? ?? 0;
                        sumAchievements.ResistanceToDifferentFactionRate = reader["total_resistance_to_different_faction_rate"] as double? ?? 0;

                        sumAchievements.DamageToSameFactionRate = reader["total_damage_to_same_faction_rate"] as double? ?? 0;
                        sumAchievements.ResistanceToSameFactionRate = reader["total_resistance_to_same_faction_rate"] as double? ?? 0;

                        sumAchievements.NormalDamageRate = reader["total_normal_damage_rate"] as double? ?? 0;
                        sumAchievements.NormalResistanceRate = reader["total_normal_resistance_rate"] as double? ?? 0;

                        sumAchievements.SkillDamageRate = reader["total_skill_damage_rate"] as double? ?? 0;
                        sumAchievements.SkillResistanceRate = reader["total_skill_resistance_rate"] as double? ?? 0;

                        sumAchievements.PercentAllHealth = reader["total_percent_all_health"] as double? ?? 0;
                        sumAchievements.PercentAllPhysicalAttack = reader["total_percent_all_physical_attack"] as double? ?? 0;
                        sumAchievements.PercentAllPhysicalDefense = reader["total_percent_all_physical_defense"] as double? ?? 0;
                        sumAchievements.PercentAllMagicalAttack = reader["total_percent_all_magical_attack"] as double? ?? 0;
                        sumAchievements.PercentAllMagicalDefense = reader["total_percent_all_magical_defense"] as double? ?? 0;
                        sumAchievements.PercentAllChemicalAttack = reader["total_percent_all_chemical_attack"] as double? ?? 0;
                        sumAchievements.PercentAllChemicalDefense = reader["total_percent_all_chemical_defense"] as double? ?? 0;
                        sumAchievements.PercentAllAtomicAttack = reader["total_percent_all_atomic_attack"] as double? ?? 0;
                        sumAchievements.PercentAllAtomicDefense = reader["total_percent_all_atomic_defense"] as double? ?? 0;
                        sumAchievements.PercentAllMentalAttack = reader["total_percent_all_mental_attack"] as double? ?? 0;
                        sumAchievements.PercentAllMentalDefense = reader["total_percent_all_mental_defense"] as double? ?? 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("MySQL Error: " + ex.Message);
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        return sumAchievements;
    }
}
