using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Text;
using System.Linq;

public class RobotsGalleryRepository : IRobotsGalleryRepository
{
    public async Task<List<Robots>> GetRobotsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<Robots> robots = new List<Robots>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT c.*, 
                       CASE 
                           WHEN cg.robot_id IS NULL THEN 'block' 
                           WHEN cg.status = 'pending' THEN 'pending' 
                           WHEN cg.status = 'available' THEN 'available' 
                       END AS status 
                FROM Robots c 
                LEFT JOIN robots_gallery cg 
                       ON c.id = cg.robot_id AND cg.user_id = @userId 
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
                            Robots robot = new Robots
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

                            robots.Add(robot);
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

        return robots;
    }
    public async Task<int> GetRobotsCountAsync(string search, string rare)
    {
        int count = 0;
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"SELECT COUNT(*) FROM Robots c WHERE 1=1 AND c.is_active = TRUE AND c.is_deleted = FALSE";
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
    public async Task<DatabaseResponseResultDTO<Robots>> InsertRobotGalleryAsync(string userId, string id, Robots robot)
    {
        int percent = QualityEvaluatorHelper.CheckQuality(robot.Rarity);
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Kiểm tra xem đã có trong Gallery chưa
            string checkSQL = @"
            SELECT COUNT(*) 
            FROM robots_gallery 
            WHERE user_id = @user_id AND robot_id = @robot_id;
        ";

            await using MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection);
            checkCommand.Parameters.AddWithValue("@user_id", userId);
            checkCommand.Parameters.AddWithValue("@robot_id", id);

            int recordCount = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            // 2. Nếu ĐÃ TỒN TẠI: Bỏ qua, trả về OperationType = None (hoặc custom message)
            if (recordCount > 0)
            {
                return new DatabaseResponseResultDTO<Robots>
                {
                    Data = robot,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.THIS_RECORD_ALREADY_EXISTS_IN_GALLERY
                };
            }

            // 3. Nếu CHƯA CÓ: Thực hiện INSERT
            string insertSQL = @"
            INSERT INTO robots_gallery (
                user_id, robot_id, status, current_star, temp_star, power, health, 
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
                @user_id, @robot_id, @status, @current_star, @temp_star, @power, @health,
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
            insertCommand.Parameters.AddWithValue("@robot_id", id);
            insertCommand.Parameters.AddWithValue("@status", "pending");
            insertCommand.Parameters.AddWithValue("@current_star", 0);
            insertCommand.Parameters.AddWithValue("@temp_star", 0);

            insertCommand.Parameters.AddWithValue("@power", robot.Power);
            insertCommand.Parameters.AddWithValue("@health", robot.Health);
            insertCommand.Parameters.AddWithValue("@physical_attack", robot.PhysicalAttack);
            insertCommand.Parameters.AddWithValue("@physical_defense", robot.PhysicalDefense);
            insertCommand.Parameters.AddWithValue("@magical_attack", robot.MagicalAttack);
            insertCommand.Parameters.AddWithValue("@magical_defense", robot.MagicalDefense);
            insertCommand.Parameters.AddWithValue("@chemical_attack", robot.ChemicalAttack);
            insertCommand.Parameters.AddWithValue("@chemical_defense", robot.ChemicalDefense);
            insertCommand.Parameters.AddWithValue("@atomic_attack", robot.AtomicAttack);
            insertCommand.Parameters.AddWithValue("@atomic_defense", robot.AtomicDefense);
            insertCommand.Parameters.AddWithValue("@mental_attack", robot.MentalAttack);
            insertCommand.Parameters.AddWithValue("@mental_defense", robot.MentalDefense);
            insertCommand.Parameters.AddWithValue("@speed", robot.Speed);
            insertCommand.Parameters.AddWithValue("@critical_damage_rate", robot.CriticalDamageRate);
            insertCommand.Parameters.AddWithValue("@critical_rate", robot.CriticalRate);
            insertCommand.Parameters.AddWithValue("@critical_resistance_rate", robot.CriticalResistanceRate);
            insertCommand.Parameters.AddWithValue("@ignore_critical_rate", robot.IgnoreCriticalRate);
            insertCommand.Parameters.AddWithValue("@penetration_rate", robot.PenetrationRate);
            insertCommand.Parameters.AddWithValue("@penetration_resistance_rate", robot.PenetrationResistanceRate);
            insertCommand.Parameters.AddWithValue("@evasion_rate", robot.EvasionRate);
            insertCommand.Parameters.AddWithValue("@damage_absorption_rate", robot.DamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", robot.IgnoreDamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@absorbed_damage_rate", robot.AbsorbedDamageRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_rate", robot.VitalityRegenerationRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", robot.VitalityRegenerationResistanceRate);
            insertCommand.Parameters.AddWithValue("@accuracy_rate", robot.AccuracyRate);
            insertCommand.Parameters.AddWithValue("@lifesteal_rate", robot.LifestealRate);
            insertCommand.Parameters.AddWithValue("@shield_strength", robot.ShieldStrength);
            insertCommand.Parameters.AddWithValue("@tenacity", robot.Tenacity);
            insertCommand.Parameters.AddWithValue("@resistance_rate", robot.ResistanceRate);
            insertCommand.Parameters.AddWithValue("@combo_rate", robot.ComboRate);
            insertCommand.Parameters.AddWithValue("@ignore_combo_rate", robot.IgnoreComboRate);
            insertCommand.Parameters.AddWithValue("@combo_damage_rate", robot.ComboDamageRate);
            insertCommand.Parameters.AddWithValue("@combo_resistance_rate", robot.ComboResistanceRate);
            insertCommand.Parameters.AddWithValue("@stun_rate", robot.StunRate);
            insertCommand.Parameters.AddWithValue("@ignore_stun_rate", robot.IgnoreStunRate);
            insertCommand.Parameters.AddWithValue("@reflection_rate", robot.ReflectionRate);
            insertCommand.Parameters.AddWithValue("@ignore_reflection_rate", robot.IgnoreReflectionRate);
            insertCommand.Parameters.AddWithValue("@reflection_damage_rate", robot.ReflectionDamageRate);
            insertCommand.Parameters.AddWithValue("@reflection_resistance_rate", robot.ReflectionResistanceRate);
            insertCommand.Parameters.AddWithValue("@vital_energy", robot.VitalEnergy);
            insertCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", robot.VitalEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@spirit_energy", robot.SpiritEnergy);
            insertCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", robot.SpiritEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@arcane_energy", robot.ArcaneEnergy);
            insertCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", robot.ArcaneEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", robot.DamageToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", robot.ResistanceToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", robot.DamageToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", robot.ResistanceToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@normal_damage_rate", robot.NormalDamageRate);
            insertCommand.Parameters.AddWithValue("@normal_resistance_rate", robot.NormalResistanceRate);
            insertCommand.Parameters.AddWithValue("@skill_damage_rate", robot.SkillDamageRate);
            insertCommand.Parameters.AddWithValue("@skill_resistance_rate", robot.SkillResistanceRate);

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
            return DatabaseResponseResultDTO<Robots>.Inserted(robot);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<Robots>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<List<Robots>>> InsertBatchRobotsGalleryAsync(string userId, List<Robots> robots)
    {
        if (robots == null || robots.Count == 0)
        {
            return DatabaseResponseResultDTO<List<Robots>>.Inserted(new List<Robots>());
        }

        string connectionString = DatabaseConfig.ConnectionString;
        var insertedList = new List<Robots>();
        int batchSize = 300;
        int timeoutSeconds = 120;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Chia danh sách thành từng Chunk/Batch nhỏ để tránh bị quá giới hạn max_allowed_packet của MySQL
            for (int i = 0; i < robots.Count; i += batchSize)
            {
                var chunk = robots.Skip(i).Take(batchSize).ToList();

                // Sử dụng Transaction để đảm bảo tính toàn vẹn cho mỗi Batch
                await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

                try
                {
                    var sb = new StringBuilder();

                    // INSERT IGNORE: Tự động bỏ qua các dòng đã trùng Primary Key (user_id, robot_id)
                    sb.Append(@"
                    INSERT IGNORE INTO robots_gallery (
                        user_id, robot_id, status, current_star, temp_star, power, health, 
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
                        (@user_id{suffix}, @robot_id{suffix}, 'pending', 0, 0, @power{suffix}, @health{suffix},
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
                        command.Parameters.AddWithValue($"@robot_id{suffix}", item.Id);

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

            return DatabaseResponseResultDTO<List<Robots>>.Inserted(insertedList);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error Batch Insert: " + ex.Message);
            return DatabaseResponseResultDTO<List<Robots>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusRobotGalleryAsync(string userId, string id, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Thêm điều kiện (status IS NULL OR status != @status) để tránh update thừa khi status đã đúng sẵn
            string updateSQL = @"UPDATE robots_gallery 
                             SET status = @status 
                             WHERE user_id = @user_id 
                               AND robot_id = @robot_id
                               AND (status IS NULL OR status != @status);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@robot_id", id);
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
            Debug.LogError("Error UpdateStatusRobotGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRobotsGalleryAsync(string userId, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Cập nhật tất cả bản ghi của user_id có status khác với status mới (tránh update thừa)
            string updateSQL = @"UPDATE robots_gallery 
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
            Debug.LogError("Error UpdateBatchStatusRobotsGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<double>> UpdateTempStarRobotGalleryAsync(string userId, string robotId, double star)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            string updateSQL = @"
            UPDATE robots_gallery 
            SET temp_star = @temp_star 
            WHERE user_id = @user_id 
              AND robot_id = @robot_id 
              AND (temp_star IS NULL OR temp_star < @temp_star);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@robot_id", robotId);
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
    public async Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarRobotGalleryAsync(string userId, string robotId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Update current_star = temp_star
            string updateSQL = @"
            UPDATE robots_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND robot_id = @robot_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@robot_id", robotId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy current_star mới ra để trả về cho Client / Service tính Stats
                string selectSQL = @"
                SELECT current_star 
                FROM robots_gallery 
                WHERE user_id = @user_id AND robot_id = @robot_id;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);
                selectCommand.Parameters.AddWithValue("@robot_id", robotId);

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
    public async Task<DatabaseResponseResultDTO<List<(string RobotId, double CurrentStar)>>> UpdateBatchCurrentStarRobotsGalleryAsync(string userId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Cập nhật tất cả bản ghi có temp_star > current_star của userId
            string updateSQL = @"
            UPDATE robots_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy danh sách robot_id và current_star vừa được cập nhật (current_star == temp_star)
                string selectSQL = @"
                SELECT robot_id, current_star 
                FROM robots_gallery 
                WHERE user_id = @user_id 
                  AND current_star = temp_star;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                var updatedList = new List<(string RobotId, double CurrentStar)>();

                while (await reader.ReadAsync())
                {
                    string id = reader.GetString("robot_id");
                    double star = reader.GetDouble("current_star");
                    updatedList.Add((id, star));
                }

                return DatabaseResponseResultDTO<List<(string RobotId, double CurrentStar)>>.Updated(updatedList);
            }

            return new DatabaseResponseResultDTO<List<(string RobotId, double CurrentStar)>>
            {
                Data = new List<(string RobotId, double CurrentStar)>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<List<(string RobotId, double CurrentStar)>>.Failure(ex.Message);
        }
    }
    public async Task<Robots> GetRobotCollectionByIdAsync(string userId, string objectId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using MySqlConnection connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT cg.* 
            FROM robots_gallery cg, robots c 
            WHERE cg.user_id = @userId 
                AND cg.robot_id = @objectId 
                AND cg.status = 'available'
                AND cg.robot_id = c.id
                AND c.is_active = TRUE 
                AND c.is_deleted = FALSE;";

            await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@userId", userId);
            selectCommand.Parameters.AddWithValue("@objectId", objectId);

            await using var reader = await selectCommand.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                // Trả về object đã map
                return new Robots
                {
                    Id = reader.GetStringSafe("robot_id"),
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
    public async Task<DatabaseResponseResultDTO<bool>> UpdateRobotGalleryPowerAsync(string userId, string id, Robots robot)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"UPDATE robots_gallery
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
                AND robot_id = @robot_id;
            ";

                MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);

                // IDs
                updateCommand.Parameters.AddWithValue("@user_id", userId);
                updateCommand.Parameters.AddWithValue("@robot_id", id);

                // Base flags
                updateCommand.Parameters.AddWithValue("@status", "pending");
                updateCommand.Parameters.AddWithValue("@current_star", 0);

                // Stats
                updateCommand.Parameters.AddWithValue("@power", robot.Power);
                updateCommand.Parameters.AddWithValue("@health", robot.Health);
                updateCommand.Parameters.AddWithValue("@physical_attack", robot.PhysicalAttack);
                updateCommand.Parameters.AddWithValue("@physical_defense", robot.PhysicalDefense);
                updateCommand.Parameters.AddWithValue("@magical_attack", robot.MagicalAttack);
                updateCommand.Parameters.AddWithValue("@magical_defense", robot.MagicalDefense);
                updateCommand.Parameters.AddWithValue("@chemical_attack", robot.ChemicalAttack);
                updateCommand.Parameters.AddWithValue("@chemical_defense", robot.ChemicalDefense);
                updateCommand.Parameters.AddWithValue("@atomic_attack", robot.AtomicAttack);
                updateCommand.Parameters.AddWithValue("@atomic_defense", robot.AtomicDefense);
                updateCommand.Parameters.AddWithValue("@mental_attack", robot.MagicalAttack);
                updateCommand.Parameters.AddWithValue("@mental_defense", robot.MagicalDefense);
                updateCommand.Parameters.AddWithValue("@speed", robot.Speed);
                updateCommand.Parameters.AddWithValue("@critical_damage_rate", robot.CriticalDamageRate);
                updateCommand.Parameters.AddWithValue("@critical_rate", robot.CriticalRate);
                updateCommand.Parameters.AddWithValue("@critical_resistance_rate", robot.CriticalResistanceRate);
                updateCommand.Parameters.AddWithValue("@ignore_critical_rate", robot.IgnoreCriticalRate);
                updateCommand.Parameters.AddWithValue("@penetration_rate", robot.PenetrationRate);
                updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", robot.PenetrationResistanceRate);
                updateCommand.Parameters.AddWithValue("@evasion_rate", robot.EvasionRate);
                updateCommand.Parameters.AddWithValue("@damage_absorption_rate", robot.DamageAbsorptionRate);
                updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", robot.IgnoreDamageAbsorptionRate);
                updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", robot.AbsorbedDamageRate);
                updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", robot.VitalityRegenerationRate);
                updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", robot.VitalityRegenerationResistanceRate);
                updateCommand.Parameters.AddWithValue("@accuracy_rate", robot.AccuracyRate);
                updateCommand.Parameters.AddWithValue("@lifesteal_rate", robot.LifestealRate);
                updateCommand.Parameters.AddWithValue("@shield_strength", robot.ShieldStrength);
                updateCommand.Parameters.AddWithValue("@tenacity", robot.Tenacity);
                updateCommand.Parameters.AddWithValue("@resistance_rate", robot.ResistanceRate);
                updateCommand.Parameters.AddWithValue("@combo_rate", robot.ComboRate);
                updateCommand.Parameters.AddWithValue("@ignore_combo_rate", robot.IgnoreComboRate);
                updateCommand.Parameters.AddWithValue("@combo_damage_rate", robot.ComboDamageRate);
                updateCommand.Parameters.AddWithValue("@combo_resistance_rate", robot.ComboResistanceRate);
                updateCommand.Parameters.AddWithValue("@stun_rate", robot.StunRate);
                updateCommand.Parameters.AddWithValue("@ignore_stun_rate", robot.IgnoreStunRate);
                updateCommand.Parameters.AddWithValue("@reflection_rate", robot.ReflectionRate);
                updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", robot.IgnoreReflectionRate);
                updateCommand.Parameters.AddWithValue("@reflection_damage_rate", robot.ReflectionDamageRate);
                updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", robot.ReflectionResistanceRate);
                updateCommand.Parameters.AddWithValue("@vital_energy", robot.VitalEnergy);
                updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", robot.VitalEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@spirit_energy", robot.SpiritEnergy);
                updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", robot.SpiritEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@arcane_energy", robot.ArcaneEnergy);
                updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", robot.ArcaneEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", robot.DamageToDifferentFactionRate);
                updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", robot.ResistanceToDifferentFactionRate);
                updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", robot.DamageToSameFactionRate);
                updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", robot.ResistanceToSameFactionRate);
                updateCommand.Parameters.AddWithValue("@normal_damage_rate", robot.NormalDamageRate);
                updateCommand.Parameters.AddWithValue("@normal_resistance_rate", robot.NormalResistanceRate);
                updateCommand.Parameters.AddWithValue("@skill_damage_rate", robot.SkillDamageRate);
                updateCommand.Parameters.AddWithValue("@skill_resistance_rate", robot.SkillResistanceRate);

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
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
                return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
            }
        }
    }
    public async Task<Robots> SumPowerRobotsGalleryAsync(string userId)
    {
        Robots sumRobots = new Robots();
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
                FROM robots_gallery cg, robots c 
                WHERE cg.user_id = @user_id 
                    AND cg.status = 'available'
                    AND cg.robot_id = c.id
                    AND c.is_active = TRUE 
                    AND c.is_deleted = FALSE;";

                MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        sumRobots.Power = reader["total_power"] as double? ?? 0;
                        sumRobots.Health = reader["total_health"] as double? ?? 0;
                        sumRobots.VitalEnergy = reader["total_vital_energy"] as double? ?? 0f;
                        sumRobots.SpiritEnergy = reader["total_spirit_energy"] as double? ?? 0f;
                        sumRobots.ArcaneEnergy = reader["total_arcane_energy"] as double? ?? 0f;

                        sumRobots.PhysicalAttack = reader["total_physical_attack"] as double? ?? 0;
                        sumRobots.PhysicalDefense = reader["total_physical_defense"] as double? ?? 0;
                        sumRobots.MagicalAttack = reader["total_magical_attack"] as double? ?? 0;
                        sumRobots.MagicalDefense = reader["total_magical_defense"] as double? ?? 0;
                        sumRobots.ChemicalAttack = reader["total_chemical_attack"] as double? ?? 0;
                        sumRobots.ChemicalDefense = reader["total_chemical_defense"] as double? ?? 0;
                        sumRobots.AtomicAttack = reader["total_atomic_attack"] as double? ?? 0;
                        sumRobots.AtomicDefense = reader["total_atomic_defense"] as double? ?? 0;
                        sumRobots.MentalAttack = reader["total_mental_attack"] as double? ?? 0;
                        sumRobots.MentalDefense = reader["total_mental_defense"] as double? ?? 0;

                        sumRobots.Speed = reader["total_speed"] as double? ?? 0;
                        sumRobots.CriticalDamageRate = reader["total_critical_damage_rate"] as double? ?? 0;
                        sumRobots.CriticalRate = reader["total_critical_rate"] as double? ?? 0;
                        sumRobots.CriticalResistanceRate = reader["total_critical_resistance_rate"] as double? ?? 0;

                        sumRobots.IgnoreCriticalRate = reader["total_ignore_critical_rate"] as double? ?? 0;
                        sumRobots.PenetrationRate = reader["total_penetration_rate"] as double? ?? 0;
                        sumRobots.PenetrationResistanceRate = reader["total_penetration_resistance_rate"] as double? ?? 0;

                        sumRobots.EvasionRate = reader["total_evasion_rate"] as double? ?? 0;
                        sumRobots.DamageAbsorptionRate = reader["total_damage_absorption_rate"] as double? ?? 0;
                        sumRobots.IgnoreDamageAbsorptionRate = reader["total_ignore_damage_absorption_rate"] as double? ?? 0;
                        sumRobots.AbsorbedDamageRate = reader["total_absorbed_damage_rate"] as double? ?? 0;

                        sumRobots.VitalityRegenerationRate = reader["total_vitality_regeneration_rate"] as double? ?? 0;
                        sumRobots.VitalityRegenerationResistanceRate = reader["total_vitality_regeneration_resistance_rate"] as double? ?? 0;

                        sumRobots.AccuracyRate = reader["total_accuracy_rate"] as double? ?? 0;
                        sumRobots.LifestealRate = reader["total_lifesteal_rate"] as double? ?? 0;
                        sumRobots.ShieldStrength = reader["total_shield_strength"] as double? ?? 0;

                        sumRobots.Tenacity = reader["total_tenacity"] as double? ?? 0;
                        sumRobots.ResistanceRate = reader["total_resistance_rate"] as double? ?? 0;

                        sumRobots.ComboRate = reader["total_combo_rate"] as double? ?? 0;
                        sumRobots.IgnoreComboRate = reader["total_ignore_combo_rate"] as double? ?? 0;
                        sumRobots.ComboDamageRate = reader["total_combo_damage_rate"] as double? ?? 0;
                        sumRobots.ComboResistanceRate = reader["total_combo_resistance_rate"] as double? ?? 0;

                        sumRobots.StunRate = reader["total_stun_rate"] as double? ?? 0;
                        sumRobots.IgnoreStunRate = reader["total_ignore_stun_rate"] as double? ?? 0;

                        sumRobots.ReflectionRate = reader["total_reflection_rate"] as double? ?? 0;
                        sumRobots.IgnoreReflectionRate = reader["total_ignore_reflection_rate"] as double? ?? 0;
                        sumRobots.ReflectionDamageRate = reader["total_reflection_damage_rate"] as double? ?? 0;
                        sumRobots.ReflectionResistanceRate = reader["total_reflection_resistance_rate"] as double? ?? 0;

                        sumRobots.VitalEnergyRegenerationRate = reader["total_vital_energy_regeneration_rate"] as double? ?? 0;
                        sumRobots.SpiritEnergyRegenerationRate = reader["total_spirit_energy_regeneration_rate"] as double? ?? 0;
                        sumRobots.ArcaneEnergyRegenerationRate = reader["total_arcane_energy_regeneration_rate"] as double? ?? 0;

                        sumRobots.DamageToDifferentFactionRate = reader["total_damage_to_different_faction_rate"] as double? ?? 0;
                        sumRobots.ResistanceToDifferentFactionRate = reader["total_resistance_to_different_faction_rate"] as double? ?? 0;

                        sumRobots.DamageToSameFactionRate = reader["total_damage_to_same_faction_rate"] as double? ?? 0;
                        sumRobots.ResistanceToSameFactionRate = reader["total_resistance_to_same_faction_rate"] as double? ?? 0;

                        sumRobots.NormalDamageRate = reader["total_normal_damage_rate"] as double? ?? 0;
                        sumRobots.NormalResistanceRate = reader["total_normal_resistance_rate"] as double? ?? 0;

                        sumRobots.SkillDamageRate = reader["total_skill_damage_rate"] as double? ?? 0;
                        sumRobots.SkillResistanceRate = reader["total_skill_resistance_rate"] as double? ?? 0;

                        sumRobots.PercentAllHealth = reader["total_percent_all_health"] as double? ?? 0;
                        sumRobots.PercentAllPhysicalAttack = reader["total_percent_all_physical_attack"] as double? ?? 0;
                        sumRobots.PercentAllPhysicalDefense = reader["total_percent_all_physical_defense"] as double? ?? 0;
                        sumRobots.PercentAllMagicalAttack = reader["total_percent_all_magical_attack"] as double? ?? 0;
                        sumRobots.PercentAllMagicalDefense = reader["total_percent_all_magical_defense"] as double? ?? 0;
                        sumRobots.PercentAllChemicalAttack = reader["total_percent_all_chemical_attack"] as double? ?? 0;
                        sumRobots.PercentAllChemicalDefense = reader["total_percent_all_chemical_defense"] as double? ?? 0;
                        sumRobots.PercentAllAtomicAttack = reader["total_percent_all_atomic_attack"] as double? ?? 0;
                        sumRobots.PercentAllAtomicDefense = reader["total_percent_all_atomic_defense"] as double? ?? 0;
                        sumRobots.PercentAllMentalAttack = reader["total_percent_all_mental_attack"] as double? ?? 0;
                        sumRobots.PercentAllMentalDefense = reader["total_percent_all_mental_defense"] as double? ?? 0;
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

        return sumRobots;
    }
}
