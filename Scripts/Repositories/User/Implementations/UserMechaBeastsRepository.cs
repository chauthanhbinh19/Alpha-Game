using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;

public class UserMechaBeastsRepository : IUserMechaBeastsRepository
{
    public async Task<List<MechaBeasts>> GetUserMechaBeastsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<MechaBeasts> mechaBeasts = new List<MechaBeasts>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_mecha_beast_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_mecha_beasts_module
                    GROUP BY user_mecha_beast_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_mecha_beast_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_mecha_beasts_upgrade
                    GROUP BY user_mecha_beast_id
                )
                SELECT 
                    uc.mecha_beast_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block,
                    uc.quantity,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_mecha_beasts uc
                INNER JOIN mecha_beasts c ON uc.mecha_beast_id = c.id
                LEFT JOIN AggregatedModules am ON uc.mecha_beast_id = am.user_mecha_beast_id
                LEFT JOIN AggregatedUpgrades au ON uc.mecha_beast_id = au.user_mecha_beast_id
                WHERE uc.user_id = @userId AND c.is_active = TRUE AND c.is_deleted = FALSE";

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND c.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND c.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += @"
                LIMIT @limit OFFSET @offset;
            ";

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

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            MechaBeasts mechaBeast = new MechaBeasts
                            {
                                Id = reader.GetStringSafe("mecha_beast_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Quality = reader.GetDoubleSafe("quality"),
                                Star = reader.GetIntSafe("star"),
                                Level = reader.GetIntSafe("level"),
                                Experience = reader.GetDoubleSafe("experience"),
                                Quantity = reader.GetIntSafe("quantity"),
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
                                Description = reader.GetStringSafe("description")
                            };
                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            mechaBeast.UserModules = userModule;
                            mechaBeast.UserUpgrades = userUpgrade;

                            mechaBeasts.Add(mechaBeast);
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

        return mechaBeasts;
    }
    public async Task<int> GetUserMechaBeastsCountAsync(string userId, string search, string rare)
    {
        int count = 0;
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT COUNT(*) 
                FROM mecha_beasts t
                INNER JOIN user_mecha_beasts ut ON t.id = ut.mecha_beast_id AND t.is_active = TRUE AND t.is_deleted = FALSE
                WHERE ut.user_id = @userId";

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND t.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND t.name LIKE CONCAT('%', @search, '%')";
                }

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
    public async Task<DatabaseResponseResultDTO<MechaBeasts>> InsertOrUpdateUserMechaBeastAsync(string userId, MechaBeasts mechaBeast)
    {
        string connectionString = DatabaseConfig.ConnectionString;
        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Query thực hiện Insert hoặc Update nếu đã tồn tại Composite Primary Key (user_id, mecha_beast_id)
            string upsertSQL = @"
            INSERT INTO user_mecha_beasts (
                user_id, mecha_beast_id, rare, level, experience, star, quality, block, quantity,
                power, health, physical_attack, physical_defense, magical_attack, magical_defense,
                chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
                speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
                penetration_rate, penetration_resistance_rate,
                evasion_rate, damage_absorption_rate, ignore_damage_absorption_rate, absorbed_damage_rate,
                vitality_regeneration_rate, vitality_regeneration_resistance_rate,
                accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate,
                combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
                stun_rate, ignore_stun_rate,
                reflection_rate, ignore_reflection_rate, reflection_damage_rate, reflection_resistance_rate,
                vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
                damage_to_different_faction_rate, resistance_to_different_faction_rate,
                damage_to_same_faction_rate, resistance_to_same_faction_rate,
                normal_damage_rate, normal_resistance_rate,
                skill_damage_rate, skill_resistance_rate
            ) VALUES (
                @user_id, @mecha_beast_id, @rare, 0, 0, 0, @quality, false, @quantity,
                @power, @health, @physical_attack, @physical_defense, @magical_attack, @magical_defense,
                @chemical_attack, @chemical_defense, @atomic_attack, @atomic_defense, @mental_attack, @mental_defense,
                @speed, @critical_damage_rate, @critical_rate, @critical_resistance_rate, @ignore_critical_rate,
                @penetration_rate, @penetration_resistance_rate,
                @evasion_rate, @damage_absorption_rate, @ignore_damage_absorption_rate, @absorbed_damage_rate,
                @vitality_regeneration_rate, @vitality_regeneration_resistance_rate,
                @accuracy_rate, @lifesteal_rate, @shield_strength, @tenacity, @resistance_rate,
                @combo_rate, @ignore_combo_rate, @combo_damage_rate, @combo_resistance_rate,
                @stun_rate, @ignore_stun_rate,
                @reflection_rate, @ignore_reflection_rate, @reflection_damage_rate, @reflection_resistance_rate,
                @vital_energy, @vital_energy_regeneration_rate, @spirit_energy, @spirit_energy_regeneration_rate, @arcane_energy, @arcane_energy_regeneration_rate,
                @damage_to_different_faction_rate, @resistance_to_different_faction_rate,
                @damage_to_same_faction_rate, @resistance_to_same_faction_rate,
                @normal_damage_rate, @normal_resistance_rate,
                @skill_damage_rate, @skill_resistance_rate
            )
            ON DUPLICATE KEY UPDATE 
                quantity = VALUES(quantity);";

            await using MySqlCommand command = new MySqlCommand(upsertSQL, connection);

            // Add Parameters
            command.Parameters.AddWithValue("@user_id", userId);
            command.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
            command.Parameters.AddWithValue("@rare", mechaBeast.Rarity);
            command.Parameters.AddWithValue("@quality", QualityEvaluatorHelper.CheckQuality(mechaBeast.Rarity));
            command.Parameters.AddWithValue("@quantity", mechaBeast.Quantity);
            command.Parameters.AddWithValue("@power", mechaBeast.Power);
            command.Parameters.AddWithValue("@health", mechaBeast.Health);
            command.Parameters.AddWithValue("@physical_attack", mechaBeast.PhysicalAttack);
            command.Parameters.AddWithValue("@physical_defense", mechaBeast.PhysicalDefense);
            command.Parameters.AddWithValue("@magical_attack", mechaBeast.MagicalAttack);
            command.Parameters.AddWithValue("@magical_defense", mechaBeast.MagicalDefense);
            command.Parameters.AddWithValue("@chemical_attack", mechaBeast.ChemicalAttack);
            command.Parameters.AddWithValue("@chemical_defense", mechaBeast.ChemicalDefense);
            command.Parameters.AddWithValue("@atomic_attack", mechaBeast.AtomicAttack);
            command.Parameters.AddWithValue("@atomic_defense", mechaBeast.AtomicDefense);
            command.Parameters.AddWithValue("@mental_attack", mechaBeast.MentalAttack);
            command.Parameters.AddWithValue("@mental_defense", mechaBeast.MentalDefense);
            command.Parameters.AddWithValue("@speed", mechaBeast.Speed);
            command.Parameters.AddWithValue("@critical_damage_rate", mechaBeast.CriticalDamageRate);
            command.Parameters.AddWithValue("@critical_rate", mechaBeast.CriticalRate);
            command.Parameters.AddWithValue("@critical_resistance_rate", mechaBeast.CriticalResistanceRate);
            command.Parameters.AddWithValue("@ignore_critical_rate", mechaBeast.IgnoreCriticalRate);
            command.Parameters.AddWithValue("@penetration_rate", mechaBeast.PenetrationRate);
            command.Parameters.AddWithValue("@penetration_resistance_rate", mechaBeast.PenetrationResistanceRate);
            command.Parameters.AddWithValue("@evasion_rate", mechaBeast.EvasionRate);
            command.Parameters.AddWithValue("@damage_absorption_rate", mechaBeast.DamageAbsorptionRate);
            command.Parameters.AddWithValue("@ignore_damage_absorption_rate", mechaBeast.IgnoreDamageAbsorptionRate);
            command.Parameters.AddWithValue("@absorbed_damage_rate", mechaBeast.AbsorbedDamageRate);
            command.Parameters.AddWithValue("@vitality_regeneration_rate", mechaBeast.VitalityRegenerationRate);
            command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", mechaBeast.VitalityRegenerationResistanceRate);
            command.Parameters.AddWithValue("@accuracy_rate", mechaBeast.AccuracyRate);
            command.Parameters.AddWithValue("@lifesteal_rate", mechaBeast.LifestealRate);
            command.Parameters.AddWithValue("@shield_strength", mechaBeast.ShieldStrength);
            command.Parameters.AddWithValue("@tenacity", mechaBeast.Tenacity);
            command.Parameters.AddWithValue("@resistance_rate", mechaBeast.ResistanceRate);
            command.Parameters.AddWithValue("@combo_rate", mechaBeast.ComboRate);
            command.Parameters.AddWithValue("@ignore_combo_rate", mechaBeast.IgnoreComboRate);
            command.Parameters.AddWithValue("@combo_damage_rate", mechaBeast.ComboDamageRate);
            command.Parameters.AddWithValue("@combo_resistance_rate", mechaBeast.ComboResistanceRate);
            command.Parameters.AddWithValue("@stun_rate", mechaBeast.StunRate);
            command.Parameters.AddWithValue("@ignore_stun_rate", mechaBeast.IgnoreStunRate);
            command.Parameters.AddWithValue("@reflection_rate", mechaBeast.ReflectionRate);
            command.Parameters.AddWithValue("@ignore_reflection_rate", mechaBeast.IgnoreReflectionRate);
            command.Parameters.AddWithValue("@reflection_damage_rate", mechaBeast.ReflectionDamageRate);
            command.Parameters.AddWithValue("@reflection_resistance_rate", mechaBeast.ReflectionResistanceRate);
            command.Parameters.AddWithValue("@vital_energy", mechaBeast.VitalEnergy);
            command.Parameters.AddWithValue("@vital_energy_regeneration_rate", mechaBeast.VitalEnergyRegenerationRate);
            command.Parameters.AddWithValue("@spirit_energy", mechaBeast.SpiritEnergy);
            command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", mechaBeast.SpiritEnergyRegenerationRate);
            command.Parameters.AddWithValue("@arcane_energy", mechaBeast.ArcaneEnergy);
            command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", mechaBeast.ArcaneEnergyRegenerationRate);
            command.Parameters.AddWithValue("@damage_to_different_faction_rate", mechaBeast.DamageToDifferentFactionRate);
            command.Parameters.AddWithValue("@resistance_to_different_faction_rate", mechaBeast.ResistanceToDifferentFactionRate);
            command.Parameters.AddWithValue("@damage_to_same_faction_rate", mechaBeast.DamageToSameFactionRate);
            command.Parameters.AddWithValue("@resistance_to_same_faction_rate", mechaBeast.ResistanceToSameFactionRate);
            command.Parameters.AddWithValue("@normal_damage_rate", mechaBeast.NormalDamageRate);
            command.Parameters.AddWithValue("@normal_resistance_rate", mechaBeast.NormalResistanceRate);
            command.Parameters.AddWithValue("@skill_damage_rate", mechaBeast.SkillDamageRate);
            command.Parameters.AddWithValue("@skill_resistance_rate", mechaBeast.SkillResistanceRate);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            // MySQL quy ước: Insert mới = 1, Update = 2, Không thay đổi = 0
            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<MechaBeasts>.Inserted(mechaBeast);
            }
            else if (rowsAffected == 2 || rowsAffected == 0)
            {
                return DatabaseResponseResultDTO<MechaBeasts>.Updated(mechaBeast);
            }

            return DatabaseResponseResultDTO<MechaBeasts>.Failure();
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Database Error: " + ex.Message);
            return DatabaseResponseResultDTO<MechaBeasts>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<BatchOperationResultDTO<MechaBeasts>>> InsertOrUpdateUserMechaBeastsBatchAsync(string userId, List<MechaBeasts> mechaBeasts)
    {
        if (mechaBeasts == null || mechaBeasts.Count == 0)
        {
            return new DatabaseResponseResultDTO<BatchOperationResultDTO<MechaBeasts>>
            {
                Data = new BatchOperationResultDTO<MechaBeasts>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Query lấy TOÀN BỘ mecha_beast_id hiện có của User (Cực nhanh nhờ Index user_id)
            var existingIds = new HashSet<string>();
            string checkSql = "SELECT mecha_beast_id FROM user_mecha_beasts WHERE user_id = @user_id;";

            await using (var checkCmd = new MySqlCommand(checkSql, connection))
            {
                checkCmd.Parameters.AddWithValue("@user_id", userId);
                await using var reader = await checkCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    existingIds.Add(reader.GetString(0));
                }
            }

            // 2. Phân loại MechaBeasts giữ NGUYÊN VẸN OBJECT thuộc tính trong RAM C#
            var batchResult = new BatchOperationResultDTO<MechaBeasts>();
            foreach (var card in mechaBeasts)
            {
                if (existingIds.Contains(card.Id))
                {
                    batchResult.UpdatedItems.Add(card); // Trả về full object card
                }
                else
                {
                    batchResult.InsertedItems.Add(card); // Trả về full object card để dùng truyền sang Gallery
                }
            }

            // 3. Thực hiện Bulk Insert/Update
            await using var transaction = await connection.BeginTransactionAsync();

            int batchSize = 300; // Giảm batchSize vì câu lệnh có nhiều cột

            for (int i = 0; i < mechaBeasts.Count; i += batchSize)
            {
                var batch = mechaBeasts.Skip(i).Take(batchSize).ToList();

                var stringBuilder = new System.Text.StringBuilder();
                var parameters = new List<MySqlParameter>();

                stringBuilder.Append(@"
            INSERT INTO user_mecha_beasts (
                user_id, mecha_beast_id, rare, level, experience, star, quality, block, quantity,
                power, health, physical_attack, physical_defense, magical_attack, magical_defense,
                chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
                speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
                penetration_rate, penetration_resistance_rate,
                evasion_rate, damage_absorption_rate, ignore_damage_absorption_rate, absorbed_damage_rate,
                vitality_regeneration_rate, vitality_regeneration_resistance_rate,
                accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate,
                combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
                stun_rate, ignore_stun_rate,
                reflection_rate, ignore_reflection_rate, reflection_damage_rate, reflection_resistance_rate,
                vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate,
                damage_to_different_faction_rate, resistance_to_different_faction_rate,
                damage_to_same_faction_rate, resistance_to_same_faction_rate,
                normal_damage_rate, normal_resistance_rate,
                skill_damage_rate, skill_resistance_rate
            ) VALUES ");

                for (int j = 0; j < batch.Count; j++)
                {
                    var c = batch[j];

                    stringBuilder.Append($@"
                (@user_id, @mecha_beast_id_{j}, @rare_{j}, 0, 0, 0, @quality_{j}, 0, @quantity_{j},
                @power_{j}, @health_{j}, @physical_attack_{j}, @physical_defense_{j}, @magical_attack_{j}, @magical_defense_{j},
                @chemical_attack_{j}, @chemical_defense_{j}, @atomic_attack_{j}, @atomic_defense_{j}, @mental_attack_{j}, @mental_defense_{j},
                @speed_{j}, @critical_damage_rate_{j}, @critical_rate_{j}, @critical_resistance_rate_{j}, @ignore_critical_rate_{j},
                @penetration_rate_{j}, @penetration_resistance_rate_{j},
                @evasion_rate_{j}, @damage_absorption_rate_{j}, @ignore_damage_absorption_rate_{j}, @absorbed_damage_rate_{j},
                @vitality_regeneration_rate_{j}, @vitality_regeneration_resistance_rate_{j},
                @accuracy_rate_{j}, @lifesteal_rate_{j}, @shield_strength_{j}, @tenacity_{j}, @resistance_rate_{j},
                @combo_rate_{j}, @ignore_combo_rate_{j}, @combo_damage_rate_{j}, @combo_resistance_rate_{j},
                @stun_rate_{j}, @ignore_stun_rate_{j},
                @reflection_rate_{j}, @ignore_reflection_rate_{j}, @reflection_damage_rate_{j}, @reflection_resistance_rate_{j},
                @vital_energy_{j}, @vital_energy_regeneration_rate_{j}, @spirit_energy_{j}, @spirit_energy_regeneration_rate_{j}, @arcane_energy_{j}, @arcane_energy_regeneration_rate_{j},
                @damage_to_different_faction_rate_{j}, @resistance_to_different_faction_rate_{j},
                @damage_to_same_faction_rate_{j}, @resistance_to_same_faction_rate_{j},
                @normal_damage_rate_{j}, @normal_resistance_rate_{j},
                @skill_damage_rate_{j}, @skill_resistance_rate_{j}
                ),");

                    parameters.AddRange(new[]
                    {
                    new MySqlParameter($"@mecha_beast_id_{j}", c.Id),
                    new MySqlParameter($"@rare_{j}", c.Rarity),
                    new MySqlParameter($"@quality_{j}", QualityEvaluatorHelper.CheckQuality(c.Rarity)),
                    new MySqlParameter($"@quantity_{j}", c.Quantity),
                    new MySqlParameter($"@power_{j}", c.Power),
                    new MySqlParameter($"@health_{j}", c.Health),
                    new MySqlParameter($"@physical_attack_{j}", c.PhysicalAttack),
                    new MySqlParameter($"@physical_defense_{j}", c.PhysicalDefense),
                    new MySqlParameter($"@magical_attack_{j}", c.MagicalAttack),
                    new MySqlParameter($"@magical_defense_{j}", c.MagicalDefense),
                    new MySqlParameter($"@chemical_attack_{j}", c.ChemicalAttack),
                    new MySqlParameter($"@chemical_defense_{j}", c.ChemicalDefense),
                    new MySqlParameter($"@atomic_attack_{j}", c.AtomicAttack),
                    new MySqlParameter($"@atomic_defense_{j}", c.AtomicDefense),
                    new MySqlParameter($"@mental_attack_{j}", c.MentalAttack),
                    new MySqlParameter($"@mental_defense_{j}", c.MentalDefense),
                    new MySqlParameter($"@speed_{j}", c.Speed),
                    new MySqlParameter($"@critical_damage_rate_{j}", c.CriticalDamageRate),
                    new MySqlParameter($"@critical_rate_{j}", c.CriticalRate),
                    new MySqlParameter($"@critical_resistance_rate_{j}", c.CriticalResistanceRate),
                    new MySqlParameter($"@ignore_critical_rate_{j}", c.IgnoreCriticalRate),
                    new MySqlParameter($"@penetration_rate_{j}", c.PenetrationRate),
                    new MySqlParameter($"@penetration_resistance_rate_{j}", c.PenetrationResistanceRate),
                    new MySqlParameter($"@evasion_rate_{j}", c.EvasionRate),
                    new MySqlParameter($"@damage_absorption_rate_{j}", c.DamageAbsorptionRate),
                    new MySqlParameter($"@ignore_damage_absorption_rate_{j}", c.IgnoreDamageAbsorptionRate),
                    new MySqlParameter($"@absorbed_damage_rate_{j}", c.AbsorbedDamageRate),
                    new MySqlParameter($"@vitality_regeneration_rate_{j}", c.VitalityRegenerationRate),
                    new MySqlParameter($"@vitality_regeneration_resistance_rate_{j}", c.VitalityRegenerationResistanceRate),
                    new MySqlParameter($"@accuracy_rate_{j}", c.AccuracyRate),
                    new MySqlParameter($"@lifesteal_rate_{j}", c.LifestealRate),
                    new MySqlParameter($"@shield_strength_{j}", c.ShieldStrength),
                    new MySqlParameter($"@tenacity_{j}", c.Tenacity),
                    new MySqlParameter($"@resistance_rate_{j}", c.ResistanceRate),
                    new MySqlParameter($"@combo_rate_{j}", c.ComboRate),
                    new MySqlParameter($"@ignore_combo_rate_{j}", c.IgnoreComboRate),
                    new MySqlParameter($"@combo_damage_rate_{j}", c.ComboDamageRate),
                    new MySqlParameter($"@combo_resistance_rate_{j}", c.ComboResistanceRate),
                    new MySqlParameter($"@stun_rate_{j}", c.StunRate),
                    new MySqlParameter($"@ignore_stun_rate_{j}", c.IgnoreStunRate),
                    new MySqlParameter($"@reflection_rate_{j}", c.ReflectionRate),
                    new MySqlParameter($"@ignore_reflection_rate_{j}", c.IgnoreReflectionRate),
                    new MySqlParameter($"@reflection_damage_rate_{j}", c.ReflectionDamageRate),
                    new MySqlParameter($"@reflection_resistance_rate_{j}", c.ReflectionResistanceRate),
                    new MySqlParameter($"@vital_energy_{j}", c.VitalEnergy),
                    new MySqlParameter($"@vital_energy_regeneration_rate_{j}", c.VitalEnergyRegenerationRate),
                    new MySqlParameter($"@spirit_energy_{j}", c.SpiritEnergy),
                    new MySqlParameter($"@spirit_energy_regeneration_rate_{j}", c.SpiritEnergyRegenerationRate),
                    new MySqlParameter($"@arcane_energy_{j}", c.ArcaneEnergy),
                    new MySqlParameter($"@arcane_energy_regeneration_rate_{j}", c.ArcaneEnergyRegenerationRate),
                    new MySqlParameter($"@damage_to_different_faction_rate_{j}", c.DamageToDifferentFactionRate),
                    new MySqlParameter($"@resistance_to_different_faction_rate_{j}", c.ResistanceToDifferentFactionRate),
                    new MySqlParameter($"@damage_to_same_faction_rate_{j}", c.DamageToSameFactionRate),
                    new MySqlParameter($"@resistance_to_same_faction_rate_{j}", c.ResistanceToSameFactionRate),
                    new MySqlParameter($"@normal_damage_rate_{j}", c.NormalDamageRate),
                    new MySqlParameter($"@normal_resistance_rate_{j}", c.NormalResistanceRate),
                    new MySqlParameter($"@skill_damage_rate_{j}", c.SkillDamageRate),
                    new MySqlParameter($"@skill_resistance_rate_{j}", c.SkillResistanceRate),
                });
                }

                stringBuilder.Length--; // remove dấu phẩy thừa

                stringBuilder.Append(@"
            ON DUPLICATE KEY UPDATE
                quantity = COALESCE(user_mecha_beasts.quantity, 0) + VALUES(quantity);
            ");

                await using var command = new MySqlCommand(stringBuilder.ToString(), connection, (MySqlTransaction)transaction);

                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddRange(parameters.ToArray());

                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            // 4. Trả về kết quả
            var operationType = DatabaseOperationType.None;

            if (batchResult.InsertedItems.Count > 0 && batchResult.UpdatedItems.Count > 0)
            {
                operationType = DatabaseOperationType.Mixed;
            }
            else if (batchResult.InsertedItems.Count > 0)
            {
                operationType = DatabaseOperationType.Inserted;
            }
            else if (batchResult.UpdatedItems.Count > 0)
            {
                operationType = DatabaseOperationType.Updated;
            }

            return new DatabaseResponseResultDTO<BatchOperationResultDTO<MechaBeasts>>
            {
                Data = batchResult,
                OperationType = operationType
            };
        }
        catch (Exception ex)
        {
            Debug.LogError("Batch Error: " + ex.Message);
            return DatabaseResponseResultDTO<BatchOperationResultDTO<MechaBeasts>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastLevelAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (mechaBeast == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(mechaBeast.Id) || mechaBeast.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ mechaBeast không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserMechaBeastsAsync)
            // -------------------------------------------------------------------------------------
            if (totalDeductions != null && totalDeductions.Count > 0)
            {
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
                            return DatabaseResponseResultDTO<bool>.Failure(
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

                        for (int i = 0; i < objectIds.Count; i++)
                        {
                            updateCommand.Parameters.AddWithValue($"@id{i}", objectIds[i]);
                        }

                        int affectedRows = await updateCommand.ExecuteNonQueryAsync();
                        if (affectedRows == 0)
                        {
                            await transaction.RollbackAsync();
                            return DatabaseResponseResultDTO<bool>.Failure($"Thất bại khi cập nhật số lượng nguyên liệu cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT / UPDATE BẢNG USER_ACHIEVEMENTS (Dùng cú pháp chuẩn INSERT ... ON DUPLICATE KEY UPDATE)
            // -------------------------------------------------------------------------------------
            string upsertMechaBeastSQL = @"
            UPDATE user_mecha_beasts ua
            JOIN mecha_beasts a ON ua.mecha_beast_id = a.id
            SET ua.level = @level, 
                ua.experience = @experience
            WHERE ua.user_id = @user_id 
            AND ua.mecha_beast_id = @mecha_beast_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertMechaBeastSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
                command.Parameters.AddWithValue("@level", mechaBeast.Level);
                command.Parameters.AddWithValue("@experience", mechaBeast.Experience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: MechaBeast không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastStarAsync(string userId, MechaBeasts mechaBeast)
    {
        if (mechaBeast == null)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Kiểm tra (star != @star OR quantity != @quantity) để không tốn I/O nếu dữ liệu không đổi
            string updateSQL = @"
            UPDATE user_mecha_beasts uc INNER JOIN mecha_beasts c ON c.id = uc.mecha_beast_id
            SET 
                uc.star = @star, 
                uc.quantity = @quantity
            WHERE uc.user_id = @user_id 
              AND uc.mecha_beast_id = @mecha_beast_id
              AND (uc.star != @star OR uc.quantity != @quantity)
              AND c.is_active = TRUE AND c.is_deleted = FALSE;
        ";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);

            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
            updateCommand.Parameters.AddWithValue("@star", mechaBeast.Star);
            updateCommand.Parameters.AddWithValue("@quantity", mechaBeast.Quantity);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                return DatabaseResponseResultDTO<bool>.Updated(true);
            }
            else
            {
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
            Debug.LogError("Error UpdateUserMechaBeastStar: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastQuantityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (mechaBeast == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(mechaBeast.Id) || mechaBeast.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ mechaBeast không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserMechaBeastsAsync)
            // -------------------------------------------------------------------------------------
            if (totalDeductions != null && totalDeductions.Count > 0)
            {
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
                            return DatabaseResponseResultDTO<bool>.Failure(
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

                        for (int i = 0; i < objectIds.Count; i++)
                        {
                            updateCommand.Parameters.AddWithValue($"@id{i}", objectIds[i]);
                        }

                        int affectedRows = await updateCommand.ExecuteNonQueryAsync();
                        if (affectedRows == 0)
                        {
                            await transaction.RollbackAsync();
                            return DatabaseResponseResultDTO<bool>.Failure($"Thất bại khi cập nhật số lượng nguyên liệu cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT / UPDATE BẢNG USER_ACHIEVEMENTS (Dùng cú pháp chuẩn INSERT ... ON DUPLICATE KEY UPDATE)
            // -------------------------------------------------------------------------------------
            string upsertMechaBeastSQL = @"
            UPDATE user_mecha_beasts ua
            JOIN mecha_beasts a ON ua.mecha_beast_id = a.id
            SET ua.quantity = @quantity
            WHERE ua.user_id = @user_id 
            AND ua.mecha_beast_id = @mecha_beast_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertMechaBeastSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
                command.Parameters.AddWithValue("@quantity", mechaBeast.Quantity);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: MechaBeast không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastAffinityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (mechaBeast == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(mechaBeast.Id) || mechaBeast.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ mechaBeast không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserMechaBeastsAsync)
            // -------------------------------------------------------------------------------------
            if (totalDeductions != null && totalDeductions.Count > 0)
            {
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
                            return DatabaseResponseResultDTO<bool>.Failure(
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

                        for (int i = 0; i < objectIds.Count; i++)
                        {
                            updateCommand.Parameters.AddWithValue($"@id{i}", objectIds[i]);
                        }

                        int affectedRows = await updateCommand.ExecuteNonQueryAsync();
                        if (affectedRows == 0)
                        {
                            await transaction.RollbackAsync();
                            return DatabaseResponseResultDTO<bool>.Failure($"Thất bại khi cập nhật số lượng nguyên liệu cho loại {objectType}.");
                        }
                    }
                }
            }

            // -------------------------------------------------------------------------------------
            // BƯỚC 2: UPSERT / UPDATE BẢNG USER_ACHIEVEMENTS (Dùng cú pháp chuẩn INSERT ... ON DUPLICATE KEY UPDATE)
            // -------------------------------------------------------------------------------------
            string upsertMechaBeastSQL = @"
            UPDATE user_mecha_beasts ua
            JOIN mecha_beasts a ON ua.mecha_beast_id = a.id
            SET ua.affinity_level = @affinity_level, 
                ua.affinity_experience = @affinity_experience
            WHERE ua.user_id = @user_id 
            AND ua.mecha_beast_id = @mecha_beast_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertMechaBeastSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
                command.Parameters.AddWithValue("@affinity_level", mechaBeast.AffinityLevel);
                command.Parameters.AddWithValue("@affinity_experience", mechaBeast.AffinityExperience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: MechaBeast không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserMechaBeastLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<bool> UpdateUserMechaBeastBreakthroughAsync(string userId, MechaBeasts mechaBeast, int star, double quantity)
    {
        string connectionString = DatabaseConfig.ConnectionString;
        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();
                string updateSQL = @"
                UPDATE user_mecha_beasts uc INNER JOIN mecha_beasts c ON c.id = uc.mecha_beast_id
                SET 
                    star = @star, quantity = @quantity, power=@power, health = @health, 
                    physical_attack = @physical_attack, physical_defense = @physical_defense, 
                    magical_attack = @magical_attack, magical_defense = @magical_defense, 
                    chemical_attack = @chemical_attack, chemical_defense = @chemical_defense, 
                    atomic_attack = @atomic_attack, atomic_defense = @atomic_defense, 
                    mental_attack = @mental_attack, mental_defense = @mental_defense, 
                    speed = @speed, critical_damage_rate = @critical_damage_rate, 
                    critical_rate = @critical_rate, critical_resistance_rate = @critical_resistance_rate, ignore_critical_rate = @ignore_critical_rate,
                    penetration_rate = @penetration_rate, penetration_resistance_rate = @penetration_resistance_rate,
                    evasion_rate = @evasion_rate, damage_absorption_rate = @damage_absorption_rate, 
                    ignore_damage_absorption_rate = @ignore_damage_absorption_rate, absorbed_damage_rate = @absorbed_damage_rate,
                    vitality_regeneration_rate = @vitality_regeneration_rate, vitality_regeneration_resistance_rate = @vitality_regeneration_resistance_rate, 
                    accuracy_rate = @accuracy_rate, lifesteal_rate = @lifesteal_rate, shield_strength = @shield_strength, 
                    tenacity = @tenacity, resistance_rate = @resistance_rate, 
                    combo_rate = @comboRate, ignore_combo_rate = @ignore_combo_rate, combo_damage_rate = @combo_damage_rate, combo_resistance_rate = @combo_resistance_rate,
                    stun_rate = @stun_rate, ignore_stun_rate = @ignore_stun_rate,
                    reflection_rate = @reflection_rate, ignore_reflection_rate = @ignore_reflection_rate, 
                    reflection_damage_rate = @reflection_damage_rate, reflection_resistance_rate = @reflection_resistance_rate,
                    vital_energy = @vital_energy, vital_energy_regeneration_rate = @vital_energy_regeneration_rate, spirit_energy = @spirit_energy, spirit_energy_regeneration_rate = @spirit_energy_regeneration_rate, arcane_energy = @arcane_energy, arcane_energy_regeneration_rate = @arcane_energy_regeneration_rate, 
                    damage_to_different_faction_rate = @damage_to_different_faction_rate, 
                    resistance_to_different_faction_rate = @resistance_to_different_faction_rate, 
                    damage_to_same_faction_rate = @damage_to_same_faction_rate, 
                    resistance_to_same_faction_rate = @resistance_to_same_faction_rate,
                    normal_damage_rate = @normal_damage_rate, normal_resistance_rate = @normal_resistance_rate,
                    skill_damage_rate = @skill_damage_rate, skill_resistance_rate = @skill_resistance_rate
                WHERE uc.user_id = @user_id AND uc.mecha_beast_id = @mecha_beast_id AND c.is_active = TRUE AND c.is_deleted = FALSE;";
                await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                {
                    updateCommand.Parameters.AddWithValue("@user_id", userId);
                    updateCommand.Parameters.AddWithValue("@mecha_beast_id", mechaBeast.Id);
                    updateCommand.Parameters.AddWithValue("@star", star);
                    updateCommand.Parameters.AddWithValue("@quantity", quantity);
                    updateCommand.Parameters.AddWithValue("@power", mechaBeast.Power);
                    updateCommand.Parameters.AddWithValue("@health", mechaBeast.Health);
                    updateCommand.Parameters.AddWithValue("@physical_attack", mechaBeast.PhysicalAttack);
                    updateCommand.Parameters.AddWithValue("@physical_defense", mechaBeast.PhysicalDefense);
                    updateCommand.Parameters.AddWithValue("@magical_attack", mechaBeast.MagicalAttack);
                    updateCommand.Parameters.AddWithValue("@magical_defense", mechaBeast.MagicalDefense);
                    updateCommand.Parameters.AddWithValue("@chemical_attack", mechaBeast.ChemicalAttack);
                    updateCommand.Parameters.AddWithValue("@chemical_defense", mechaBeast.ChemicalDefense);
                    updateCommand.Parameters.AddWithValue("@atomic_attack", mechaBeast.AtomicAttack);
                    updateCommand.Parameters.AddWithValue("@atomic_defense", mechaBeast.AtomicDefense);
                    updateCommand.Parameters.AddWithValue("@mental_attack", mechaBeast.MentalAttack);
                    updateCommand.Parameters.AddWithValue("@mental_defense", mechaBeast.MentalDefense);
                    updateCommand.Parameters.AddWithValue("@speed", mechaBeast.Speed);
                    updateCommand.Parameters.AddWithValue("@critical_damage_rate", mechaBeast.CriticalDamageRate);
                    updateCommand.Parameters.AddWithValue("@critical_rate", mechaBeast.CriticalRate);
                    updateCommand.Parameters.AddWithValue("@critical_resistance_rate", mechaBeast.CriticalResistanceRate);
                    updateCommand.Parameters.AddWithValue("@ignore_critical_rate", mechaBeast.IgnoreCriticalRate);
                    updateCommand.Parameters.AddWithValue("@penetration_rate", mechaBeast.PenetrationRate);
                    updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", mechaBeast.PenetrationResistanceRate);
                    updateCommand.Parameters.AddWithValue("@evasion_rate", mechaBeast.EvasionRate);
                    updateCommand.Parameters.AddWithValue("@damage_absorption_rate", mechaBeast.DamageAbsorptionRate);
                    updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", mechaBeast.IgnoreDamageAbsorptionRate);
                    updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", mechaBeast.AbsorbedDamageRate);
                    updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", mechaBeast.VitalityRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", mechaBeast.VitalityRegenerationResistanceRate);
                    updateCommand.Parameters.AddWithValue("@accuracy_rate", mechaBeast.AccuracyRate);
                    updateCommand.Parameters.AddWithValue("@lifesteal_rate", mechaBeast.LifestealRate);
                    updateCommand.Parameters.AddWithValue("@shield_strength", mechaBeast.ShieldStrength);
                    updateCommand.Parameters.AddWithValue("@tenacity", mechaBeast.Tenacity);
                    updateCommand.Parameters.AddWithValue("@resistance_rate", mechaBeast.ResistanceRate);
                    updateCommand.Parameters.AddWithValue("@combo_rate", mechaBeast.ComboRate);
                    updateCommand.Parameters.AddWithValue("@ignore_combo_rate", mechaBeast.IgnoreComboRate);
                    updateCommand.Parameters.AddWithValue("@combo_damage_rate", mechaBeast.ComboDamageRate);
                    updateCommand.Parameters.AddWithValue("@combo_resistance_rate", mechaBeast.ComboResistanceRate);
                    updateCommand.Parameters.AddWithValue("@stun_rate", mechaBeast.StunRate);
                    updateCommand.Parameters.AddWithValue("@ignore_stun_rate", mechaBeast.IgnoreStunRate);
                    updateCommand.Parameters.AddWithValue("@reflection_rate", mechaBeast.ReflectionRate);
                    updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", mechaBeast.IgnoreReflectionRate);
                    updateCommand.Parameters.AddWithValue("@reflection_damage_rate", mechaBeast.ReflectionDamageRate);
                    updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", mechaBeast.ReflectionResistanceRate);
                    updateCommand.Parameters.AddWithValue("@vital_energy", mechaBeast.VitalEnergy);
                    updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", mechaBeast.VitalEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@spirit_energy", mechaBeast.SpiritEnergy);
                    updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", mechaBeast.SpiritEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@arcane_energy", mechaBeast.ArcaneEnergy);
                    updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", mechaBeast.ArcaneEnergyRegenerationRate);
                    updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", mechaBeast.DamageToDifferentFactionRate);
                    updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", mechaBeast.ResistanceToDifferentFactionRate);
                    updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", mechaBeast.DamageToSameFactionRate);
                    updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", mechaBeast.ResistanceToSameFactionRate);
                    updateCommand.Parameters.AddWithValue("@normal_damage_rate", mechaBeast.NormalDamageRate);
                    updateCommand.Parameters.AddWithValue("@normal_resistance_rate", mechaBeast.NormalResistanceRate);
                    updateCommand.Parameters.AddWithValue("@skill_damage_rate", mechaBeast.SkillDamageRate);
                    updateCommand.Parameters.AddWithValue("@skill_resistance_rate", mechaBeast.SkillResistanceRate);

                    await updateCommand.ExecuteNonQueryAsync();
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
                return false;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }
        return true;
    }
    public async Task<MechaBeasts> GetUserMechaBeastByIdAsync(string userId, string Id)
    {
        MechaBeasts mechaBeast = new MechaBeasts();
        string connectionString = DatabaseConfig.ConnectionString;
        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();
                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_mecha_beast_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_mecha_beasts_module
                    GROUP BY user_mecha_beast_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_mecha_beast_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_mecha_beasts_upgrade
                    GROUP BY user_mecha_beast_id
                )
                SELECT uc.mecha_beast_id,
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_mecha_beasts uc
                INNER JOIN mecha_beasts c ON uc.mecha_beast_id = c.id
                LEFT JOIN AggregatedModules am ON uc.mecha_beast_id = am.user_mecha_beast_id
                LEFT JOIN AggregatedUpgrades au ON uc.mecha_beast_id = au.user_mecha_beast_id
                WHERE uc.mecha_beast_id = @id AND uc.user_id = @user_id";
                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@id", Id);
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            mechaBeast = new MechaBeasts
                            {
                                Id = reader.GetStringSafe("mecha_beast_id"),
                                Level = reader.GetIntSafe("level"),
                                Quality = reader.GetDoubleSafe("quality"),
                                Experience = reader.GetDoubleSafe("experience"),
                                Star = reader.GetIntSafe("star"),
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
                            };
                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            mechaBeast.UserModules = userModule;
                            mechaBeast.UserUpgrades = userUpgrade;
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
        return mechaBeast;
    }
    public async Task<MechaBeasts> SumPowerUserMechaBeastsAsync(string userId)
    {
        MechaBeasts sumMechaBeasts = new MechaBeasts();
        string connectionString = DatabaseConfig.ConnectionString;
        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();
                string selectSQL = @" 
                WITH CalculatedObjects AS (
                    SELECT 
                        c.*,
                        (
                            1.0
                            + COALESCE(uc.quality, 0) / 10.0
                            + COALESCE(uc.star, 0)
                            + COALESCE(uc.level, 0) / 100.0
                            + COALESCE(ubm.current_multiplier, 0) / 100.0
                            + COALESCE(ubu.current_multiplier, 0) / 100.0
                        ) AS total_multiplier
                    FROM user_mecha_beasts uc
                    INNER JOIN mecha_beasts c ON uc.mecha_beast_id = c.id
                    LEFT JOIN user_mecha_beasts_module ubm ON uc.mecha_beast_id = ubm.user_mecha_beast_id
                    LEFT JOIN user_mecha_beasts_upgrade ubu ON uc.mecha_beast_id = ubu.user_mecha_beast_id
                    WHERE uc.user_id = @user_id 
                        AND c.is_active = TRUE AND c.is_deleted = FALSE
                )
                SELECT 
                    SUM(health * total_multiplier) AS health,
                    SUM(physical_attack * total_multiplier) AS physical_attack,
                    SUM(physical_defense * total_multiplier) AS physical_defense,
                    SUM(magical_attack * total_multiplier) AS magical_attack,
                    SUM(magical_defense * total_multiplier) AS magical_defense,
                    SUM(chemical_attack * total_multiplier) AS chemical_attack,
                    SUM(chemical_defense * total_multiplier) AS chemical_defense,
                    SUM(atomic_attack * total_multiplier) AS atomic_attack,
                    SUM(atomic_defense * total_multiplier) AS atomic_defense,
                    SUM(mental_attack * total_multiplier) AS mental_attack,
                    SUM(mental_defense * total_multiplier) AS mental_defense,
                    SUM(speed * total_multiplier) AS speed,
                    SUM(critical_damage_rate * total_multiplier) AS critical_damage_rate,
                    SUM(critical_rate * total_multiplier) AS critical_rate,
                    SUM(critical_resistance_rate * total_multiplier) AS critical_resistance_rate,
                    SUM(ignore_critical_rate * total_multiplier) AS ignore_critical_rate,
                    SUM(penetration_rate * total_multiplier) AS penetration_rate,
                    SUM(penetration_resistance_rate * total_multiplier) AS penetration_resistance_rate,
                    SUM(evasion_rate * total_multiplier) AS evasion_rate,
                    SUM(damage_absorption_rate * total_multiplier) AS damage_absorption_rate,
                    SUM(ignore_damage_absorption_rate * total_multiplier) AS ignore_damage_absorption_rate,
                    SUM(absorbed_damage_rate * total_multiplier) AS absorbed_damage_rate,
                    SUM(vitality_regeneration_rate * total_multiplier) AS vitality_regeneration_rate,
                    SUM(vitality_regeneration_resistance_rate * total_multiplier) AS vitality_regeneration_resistance_rate,
                    SUM(accuracy_rate * total_multiplier) AS accuracy_rate,
                    SUM(lifesteal_rate * total_multiplier) AS lifesteal_rate,
                    SUM(shield_strength * total_multiplier) AS shield_strength,
                    SUM(tenacity * total_multiplier) AS tenacity,
                    SUM(resistance_rate * total_multiplier) AS resistance_rate,
                    SUM(combo_rate * total_multiplier) AS combo_rate,
                    SUM(ignore_combo_rate * total_multiplier) AS ignore_combo_rate,
                    SUM(combo_damage_rate * total_multiplier) AS combo_damage_rate,
                    SUM(combo_resistance_rate * total_multiplier) AS combo_resistance_rate,
                    SUM(stun_rate * total_multiplier) AS stun_rate,
                    SUM(ignore_stun_rate * total_multiplier) AS ignore_stun_rate,
                    SUM(reflection_rate * total_multiplier) AS reflection_rate,
                    SUM(ignore_reflection_rate * total_multiplier) AS ignore_reflection_rate,
                    SUM(reflection_damage_rate * total_multiplier) AS reflection_damage_rate,
                    SUM(reflection_resistance_rate * total_multiplier) AS reflection_resistance_rate,
                    SUM(vital_energy * total_multiplier) AS vital_energy,
                    SUM(vital_energy_regeneration_rate * total_multiplier) AS vital_energy_regeneration_rate,
                    SUM(spirit_energy * total_multiplier) AS spirit_energy,
                    SUM(spirit_energy_regeneration_rate * total_multiplier) AS spirit_energy_regeneration_rate,
                    SUM(arcane_energy * total_multiplier) AS arcane_energy,
                    SUM(arcane_energy_regeneration_rate * total_multiplier) AS arcane_energy_regeneration_rate,
                    SUM(damage_to_different_faction_rate * total_multiplier) AS damage_to_different_faction_rate,
                    SUM(resistance_to_different_faction_rate * total_multiplier) AS resistance_to_different_faction_rate,
                    SUM(damage_to_same_faction_rate * total_multiplier) AS damage_to_same_faction_rate,
                    SUM(resistance_to_same_faction_rate * total_multiplier) AS resistance_to_same_faction_rate,
                    SUM(normal_damage_rate * total_multiplier) AS normal_damage_rate,
                    SUM(normal_resistance_rate * total_multiplier) AS normal_resistance_rate,
                    SUM(skill_damage_rate * total_multiplier) AS skill_damage_rate,
                    SUM(skill_resistance_rate * total_multiplier) AS skill_resistance_rate
                FROM CalculatedObjects;
            ";
                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            sumMechaBeasts.Health = reader.GetDoubleSafe("health");
                            sumMechaBeasts.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                            sumMechaBeasts.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                            sumMechaBeasts.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                            sumMechaBeasts.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                            sumMechaBeasts.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                            sumMechaBeasts.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                            sumMechaBeasts.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                            sumMechaBeasts.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                            sumMechaBeasts.MentalAttack = reader.GetDoubleSafe("mental_attack");
                            sumMechaBeasts.MentalDefense = reader.GetDoubleSafe("mental_defense");
                            sumMechaBeasts.Speed = reader.GetDoubleSafe("speed");
                            sumMechaBeasts.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                            sumMechaBeasts.CriticalRate = reader.GetDoubleSafe("critical_rate");
                            sumMechaBeasts.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                            sumMechaBeasts.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                            sumMechaBeasts.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                            sumMechaBeasts.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                            sumMechaBeasts.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                            sumMechaBeasts.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                            sumMechaBeasts.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                            sumMechaBeasts.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                            sumMechaBeasts.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                            sumMechaBeasts.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                            sumMechaBeasts.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                            sumMechaBeasts.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                            sumMechaBeasts.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                            sumMechaBeasts.Tenacity = reader.GetDoubleSafe("tenacity");
                            sumMechaBeasts.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                            sumMechaBeasts.ComboRate = reader.GetDoubleSafe("combo_rate");
                            sumMechaBeasts.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                            sumMechaBeasts.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                            sumMechaBeasts.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                            sumMechaBeasts.StunRate = reader.GetDoubleSafe("stun_rate");
                            sumMechaBeasts.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                            sumMechaBeasts.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                            sumMechaBeasts.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                            sumMechaBeasts.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                            sumMechaBeasts.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                            sumMechaBeasts.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                            sumMechaBeasts.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                            sumMechaBeasts.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                            sumMechaBeasts.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                            sumMechaBeasts.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                            sumMechaBeasts.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                            sumMechaBeasts.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                            sumMechaBeasts.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                            sumMechaBeasts.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                            sumMechaBeasts.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                            sumMechaBeasts.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                            sumMechaBeasts.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                            sumMechaBeasts.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                            sumMechaBeasts.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");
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
        return sumMechaBeasts;
    }
}
