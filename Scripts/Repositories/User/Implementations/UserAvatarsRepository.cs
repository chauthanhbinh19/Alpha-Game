using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;

public class UserAvatarsRepository : IUserAvatarsRepository
{
    public async Task<List<Avatars>> GetUserAvatarsAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<Avatars> avatars = new List<Avatars>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_avatar_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_avatars_module
                    GROUP BY user_avatar_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_avatar_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_avatars_upgrade
                    GROUP BY user_avatar_id
                )
                SELECT 
                    uc.avatar_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block,
                    uc.quantity,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_avatars uc
                INNER JOIN avatars c ON uc.avatar_id = c.id
                LEFT JOIN AggregatedModules am ON uc.avatar_id = am.user_avatar_id
                LEFT JOIN AggregatedUpgrades au ON uc.avatar_id = au.user_avatar_id
                WHERE uc.user_id = @userId AND c.is_active = TRUE AND c.is_deleted = FALSE";

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND m.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND m.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += @" LIMIT @limit OFFSET @offset;";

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
                            Avatars avatar = new Avatars
                            {
                                Id = reader.GetString("avatar_id"),
                                Name = reader.GetString("name"),
                                Image = reader.GetString("image"),
                                Rarity = reader.GetString("rare"),
                                Quality = reader.GetDouble("quality"),
                                Power = reader.GetDouble("power"),
                                Health = reader.GetDouble("health"),
                                PhysicalAttack = reader.GetDouble("physical_attack"),
                                PhysicalDefense = reader.GetDouble("physical_defense"),
                                MagicalAttack = reader.GetDouble("magical_attack"),
                                MagicalDefense = reader.GetDouble("magical_defense"),
                                ChemicalAttack = reader.GetDouble("chemical_attack"),
                                ChemicalDefense = reader.GetDouble("chemical_defense"),
                                AtomicAttack = reader.GetDouble("atomic_attack"),
                                AtomicDefense = reader.GetDouble("atomic_defense"),
                                MentalAttack = reader.GetDouble("mental_attack"),
                                MentalDefense = reader.GetDouble("mental_defense"),
                                Speed = reader.GetDouble("speed"),
                                CriticalDamageRate = reader.GetDouble("critical_damage_rate"),
                                CriticalRate = reader.GetDouble("critical_rate"),
                                CriticalResistanceRate = reader.GetDouble("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.GetDouble("ignore_critical_rate"),
                                PenetrationRate = reader.GetDouble("penetration_rate"),
                                PenetrationResistanceRate = reader.GetDouble("penetration_resistance_rate"),
                                EvasionRate = reader.GetDouble("evasion_rate"),
                                DamageAbsorptionRate = reader.GetDouble("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.GetDouble("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.GetDouble("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.GetDouble("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.GetDouble("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.GetDouble("accuracy_rate"),
                                LifestealRate = reader.GetDouble("lifesteal_rate"),
                                ShieldStrength = reader.GetDouble("shield_strength"),
                                Tenacity = reader.GetDouble("tenacity"),
                                ResistanceRate = reader.GetDouble("resistance_rate"),
                                ComboRate = reader.GetDouble("combo_rate"),
                                IgnoreComboRate = reader.GetDouble("ignore_combo_rate"),
                                ComboDamageRate = reader.GetDouble("combo_damage_rate"),
                                ComboResistanceRate = reader.GetDouble("combo_resistance_rate"),
                                StunRate = reader.GetDouble("stun_rate"),
                                IgnoreStunRate = reader.GetDouble("ignore_stun_rate"),
                                ReflectionRate = reader.GetDouble("reflection_rate"),
                                IgnoreReflectionRate = reader.GetDouble("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.GetDouble("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.GetDouble("reflection_resistance_rate"),
                                VitalEnergy = reader.GetDouble("vital_energy"),
                                VitalEnergyRegenerationRate = reader.GetDouble("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.GetDouble("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.GetDouble("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.GetDouble("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.GetDouble("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.GetDouble("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.GetDouble("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.GetDouble("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.GetDouble("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.GetDouble("normal_damage_rate"),
                                NormalResistanceRate = reader.GetDouble("normal_resistance_rate"),
                                SkillDamageRate = reader.GetDouble("skill_damage_rate"),
                                SkillResistanceRate = reader.GetDouble("skill_resistance_rate"),
                                Description = reader.GetString("description")
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            avatar.UserModules = userModule;
                            avatar.UserUpgrades = userUpgrade;

                            avatars.Add(avatar);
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

        return avatars;
    }
    public async Task<int> GetUserAvatarsCountAsync(string userId, string search, string rare)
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
                FROM avatars m
                JOIN user_avatars um ON m.id = um.avatar_id AND m.is_active = TRUE AND m.is_deleted = FALSE
                WHERE um.user_id = @userId";

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND m.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND m.name LIKE CONCAT('%', @search, '%')";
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
    public async Task<DatabaseResponseResultDTO<Avatars>> InsertOrUpdateUserAvatarAsync(string userId, Avatars avatar)
    {
        string connectionString = DatabaseConfig.ConnectionString;
        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Query thực hiện Insert hoặc Update nếu đã tồn tại Composite Primary Key (user_id, avatar_id)
            string upsertSQL = @"
            INSERT INTO user_avatars (
                user_id, avatar_id, rare, level, experience, star, quality, block, quantity,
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
                @user_id, @avatar_id, @rare, 0, 0, 0, @quality, false, @quantity,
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
            command.Parameters.AddWithValue("@avatar_id", avatar.Id);
            command.Parameters.AddWithValue("@rare", avatar.Rarity);
            command.Parameters.AddWithValue("@quality", QualityEvaluatorHelper.CheckQuality(avatar.Rarity));
            command.Parameters.AddWithValue("@quantity", avatar.Quantity);
            command.Parameters.AddWithValue("@power", avatar.Power);
            command.Parameters.AddWithValue("@health", avatar.Health);
            command.Parameters.AddWithValue("@physical_attack", avatar.PhysicalAttack);
            command.Parameters.AddWithValue("@physical_defense", avatar.PhysicalDefense);
            command.Parameters.AddWithValue("@magical_attack", avatar.MagicalAttack);
            command.Parameters.AddWithValue("@magical_defense", avatar.MagicalDefense);
            command.Parameters.AddWithValue("@chemical_attack", avatar.ChemicalAttack);
            command.Parameters.AddWithValue("@chemical_defense", avatar.ChemicalDefense);
            command.Parameters.AddWithValue("@atomic_attack", avatar.AtomicAttack);
            command.Parameters.AddWithValue("@atomic_defense", avatar.AtomicDefense);
            command.Parameters.AddWithValue("@mental_attack", avatar.MentalAttack);
            command.Parameters.AddWithValue("@mental_defense", avatar.MentalDefense);
            command.Parameters.AddWithValue("@speed", avatar.Speed);
            command.Parameters.AddWithValue("@critical_damage_rate", avatar.CriticalDamageRate);
            command.Parameters.AddWithValue("@critical_rate", avatar.CriticalRate);
            command.Parameters.AddWithValue("@critical_resistance_rate", avatar.CriticalResistanceRate);
            command.Parameters.AddWithValue("@ignore_critical_rate", avatar.IgnoreCriticalRate);
            command.Parameters.AddWithValue("@penetration_rate", avatar.PenetrationRate);
            command.Parameters.AddWithValue("@penetration_resistance_rate", avatar.PenetrationResistanceRate);
            command.Parameters.AddWithValue("@evasion_rate", avatar.EvasionRate);
            command.Parameters.AddWithValue("@damage_absorption_rate", avatar.DamageAbsorptionRate);
            command.Parameters.AddWithValue("@ignore_damage_absorption_rate", avatar.IgnoreDamageAbsorptionRate);
            command.Parameters.AddWithValue("@absorbed_damage_rate", avatar.AbsorbedDamageRate);
            command.Parameters.AddWithValue("@vitality_regeneration_rate", avatar.VitalityRegenerationRate);
            command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", avatar.VitalityRegenerationResistanceRate);
            command.Parameters.AddWithValue("@accuracy_rate", avatar.AccuracyRate);
            command.Parameters.AddWithValue("@lifesteal_rate", avatar.LifestealRate);
            command.Parameters.AddWithValue("@shield_strength", avatar.ShieldStrength);
            command.Parameters.AddWithValue("@tenacity", avatar.Tenacity);
            command.Parameters.AddWithValue("@resistance_rate", avatar.ResistanceRate);
            command.Parameters.AddWithValue("@combo_rate", avatar.ComboRate);
            command.Parameters.AddWithValue("@ignore_combo_rate", avatar.IgnoreComboRate);
            command.Parameters.AddWithValue("@combo_damage_rate", avatar.ComboDamageRate);
            command.Parameters.AddWithValue("@combo_resistance_rate", avatar.ComboResistanceRate);
            command.Parameters.AddWithValue("@stun_rate", avatar.StunRate);
            command.Parameters.AddWithValue("@ignore_stun_rate", avatar.IgnoreStunRate);
            command.Parameters.AddWithValue("@reflection_rate", avatar.ReflectionRate);
            command.Parameters.AddWithValue("@ignore_reflection_rate", avatar.IgnoreReflectionRate);
            command.Parameters.AddWithValue("@reflection_damage_rate", avatar.ReflectionDamageRate);
            command.Parameters.AddWithValue("@reflection_resistance_rate", avatar.ReflectionResistanceRate);
            command.Parameters.AddWithValue("@vital_energy", avatar.VitalEnergy);
            command.Parameters.AddWithValue("@vital_energy_regeneration_rate", avatar.VitalEnergyRegenerationRate);
            command.Parameters.AddWithValue("@spirit_energy", avatar.SpiritEnergy);
            command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", avatar.SpiritEnergyRegenerationRate);
            command.Parameters.AddWithValue("@arcane_energy", avatar.ArcaneEnergy);
            command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", avatar.ArcaneEnergyRegenerationRate);
            command.Parameters.AddWithValue("@damage_to_different_faction_rate", avatar.DamageToDifferentFactionRate);
            command.Parameters.AddWithValue("@resistance_to_different_faction_rate", avatar.ResistanceToDifferentFactionRate);
            command.Parameters.AddWithValue("@damage_to_same_faction_rate", avatar.DamageToSameFactionRate);
            command.Parameters.AddWithValue("@resistance_to_same_faction_rate", avatar.ResistanceToSameFactionRate);
            command.Parameters.AddWithValue("@normal_damage_rate", avatar.NormalDamageRate);
            command.Parameters.AddWithValue("@normal_resistance_rate", avatar.NormalResistanceRate);
            command.Parameters.AddWithValue("@skill_damage_rate", avatar.SkillDamageRate);
            command.Parameters.AddWithValue("@skill_resistance_rate", avatar.SkillResistanceRate);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            // MySQL quy ước: Insert mới = 1, Update = 2, Không thay đổi = 0
            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<Avatars>.Inserted(avatar);
            }
            else if (rowsAffected == 2 || rowsAffected == 0)
            {
                return DatabaseResponseResultDTO<Avatars>.Updated(avatar);
            }

            return DatabaseResponseResultDTO<Avatars>.Failure();
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Database Error: " + ex.Message);
            return DatabaseResponseResultDTO<Avatars>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Avatars>>> InsertOrUpdateUserAvatarsBatchAsync(string userId, List<Avatars> avatars)
    {
        if (avatars == null || avatars.Count == 0)
        {
            return new DatabaseResponseResultDTO<BatchOperationResultDTO<Avatars>>
            {
                Data = new BatchOperationResultDTO<Avatars>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Query lấy TOÀN BỘ avatar_id hiện có của User (Cực nhanh nhờ Index user_id)
            var existingIds = new HashSet<string>();
            string checkSql = "SELECT avatar_id FROM user_avatars WHERE user_id = @user_id;";

            await using (var checkCmd = new MySqlCommand(checkSql, connection))
            {
                checkCmd.Parameters.AddWithValue("@user_id", userId);
                await using var reader = await checkCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    existingIds.Add(reader.GetString(0));
                }
            }

            // 2. Phân loại Avatars giữ NGUYÊN VẸN OBJECT thuộc tính trong RAM C#
            var batchResult = new BatchOperationResultDTO<Avatars>();
            foreach (var card in avatars)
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

            for (int i = 0; i < avatars.Count; i += batchSize)
            {
                var batch = avatars.Skip(i).Take(batchSize).ToList();

                var stringBuilder = new System.Text.StringBuilder();
                var parameters = new List<MySqlParameter>();

                stringBuilder.Append(@"
            INSERT INTO user_avatars (
                user_id, avatar_id, rare, level, experience, star, quality, block, quantity,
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
                (@user_id, @avatar_id_{j}, @rare_{j}, 0, 0, 0, @quality_{j}, 0, @quantity_{j},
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
                    new MySqlParameter($"@avatar_id_{j}", c.Id),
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
                quantity = COALESCE(user_avatars.quantity, 0) + VALUES(quantity);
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

            return new DatabaseResponseResultDTO<BatchOperationResultDTO<Avatars>>
            {
                Data = batchResult,
                OperationType = operationType
            };
        }
        catch (Exception ex)
        {
            Debug.LogError("Batch Error: " + ex.Message);
            return DatabaseResponseResultDTO<BatchOperationResultDTO<Avatars>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarLevelAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (avatar == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(avatar.Id) || avatar.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ avatar không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserAvatarsAsync)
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
            string upsertAvatarSQL = @"
            UPDATE user_avatars ua
            JOIN avatars a ON ua.avatar_id = a.id
            SET ua.level = @level, 
                ua.experience = @experience
            WHERE ua.user_id = @user_id 
            AND ua.avatar_id = @avatar_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertAvatarSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@avatar_id", avatar.Id);
                command.Parameters.AddWithValue("@level", avatar.Level);
                command.Parameters.AddWithValue("@experience", avatar.Experience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Avatar không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarStarAsync(string userId, Avatars avatar)
    {
        if (avatar == null)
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
            UPDATE user_avatars uc INNER JOIN avatars c ON c.id = uc.avatar_id
            SET 
                uc.star = @star, 
                uc.quantity = @quantity
            WHERE uc.user_id = @user_id 
              AND uc.avatar_id = @avatar_id
              AND (uc.star != @star OR uc.quantity != @quantity)

 AND c.is_active = TRUE AND c.is_deleted = FALSE;
        ";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);

            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@avatar_id", avatar.Id);
            updateCommand.Parameters.AddWithValue("@star", avatar.Star);
            updateCommand.Parameters.AddWithValue("@quantity", avatar.Quantity);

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
            Debug.LogError("Error UpdateUserAvatarStar: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarQuantityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (avatar == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(avatar.Id) || avatar.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ avatar không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserAvatarsAsync)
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
            string upsertAvatarSQL = @"
            UPDATE user_avatars ua
            JOIN avatars a ON ua.avatar_id = a.id
            SET ua.quantity = @quantity
            WHERE ua.user_id = @user_id 
            AND ua.avatar_id = @avatar_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertAvatarSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@avatar_id", avatar.Id);
                command.Parameters.AddWithValue("@quantity", avatar.Quantity);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Avatar không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarAffinityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (avatar == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(avatar.Id) || avatar.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ avatar không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserAvatarsAsync)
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
            string upsertAvatarSQL = @"
            UPDATE user_avatars ua
            JOIN avatars a ON ua.avatar_id = a.id
            SET ua.affinity_level = @affinity_level, 
                ua.affinity_experience = @affinity_experience
            WHERE ua.user_id = @user_id 
            AND ua.avatar_id = @avatar_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertAvatarSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@avatar_id", avatar.Id);
                command.Parameters.AddWithValue("@affinity_level", avatar.AffinityLevel);
                command.Parameters.AddWithValue("@affinity_experience", avatar.AffinityExperience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Avatar không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserAvatarLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<Avatars> GetUserAvatarByUsedAsync(string userId)
    {
        Avatars avatar = new Avatars();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                    SELECT c.*, uc.avatar_id,
                        uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block
                    FROM user_avatars uc
                    JOIN avatars c ON uc.avatar_id = c.id
                    WHERE uc.is_used = TRUE 
                        AND uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE
                ";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            avatar = new Avatars
                            {
                                Id = reader.GetString("avatar_id"),
                                Image = reader.GetString("image"),
                                Rarity = reader.GetString("rare"),
                                Quality = reader.GetDouble("quality"),
                                Power = reader.GetDouble("power"),
                                Health = reader.GetDouble("health"),
                                PhysicalAttack = reader.GetDouble("physical_attack"),
                                PhysicalDefense = reader.GetDouble("physical_defense"),
                                MagicalAttack = reader.GetDouble("magical_attack"),
                                MagicalDefense = reader.GetDouble("magical_defense"),
                                ChemicalAttack = reader.GetDouble("chemical_attack"),
                                ChemicalDefense = reader.GetDouble("chemical_defense"),
                                AtomicAttack = reader.GetDouble("atomic_attack"),
                                AtomicDefense = reader.GetDouble("atomic_defense"),
                                MentalAttack = reader.GetDouble("mental_attack"),
                                MentalDefense = reader.GetDouble("mental_defense"),
                                Speed = reader.GetDouble("speed"),
                                CriticalDamageRate = reader.GetDouble("critical_damage_rate"),
                                CriticalRate = reader.GetDouble("critical_rate"),
                                CriticalResistanceRate = reader.GetDouble("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.GetDouble("ignore_critical_rate"),
                                PenetrationRate = reader.GetDouble("penetration_rate"),
                                PenetrationResistanceRate = reader.GetDouble("penetration_resistance_rate"),
                                EvasionRate = reader.GetDouble("evasion_rate"),
                                DamageAbsorptionRate = reader.GetDouble("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.GetDouble("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.GetDouble("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.GetDouble("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.GetDouble("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.GetDouble("accuracy_rate"),
                                LifestealRate = reader.GetDouble("lifesteal_rate"),
                                ShieldStrength = reader.GetDouble("shield_strength"),
                                Tenacity = reader.GetDouble("tenacity"),
                                ResistanceRate = reader.GetDouble("resistance_rate"),
                                ComboRate = reader.GetDouble("combo_rate"),
                                IgnoreComboRate = reader.GetDouble("ignore_combo_rate"),
                                ComboDamageRate = reader.GetDouble("combo_damage_rate"),
                                ComboResistanceRate = reader.GetDouble("combo_resistance_rate"),
                                StunRate = reader.GetDouble("stun_rate"),
                                IgnoreStunRate = reader.GetDouble("ignore_stun_rate"),
                                ReflectionRate = reader.GetDouble("reflection_rate"),
                                IgnoreReflectionRate = reader.GetDouble("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.GetDouble("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.GetDouble("reflection_resistance_rate"),
                                VitalEnergy = reader.GetDouble("vital_energy"),
                                VitalEnergyRegenerationRate = reader.GetDouble("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.GetDouble("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.GetDouble("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.GetDouble("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.GetDouble("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.GetDouble("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.GetDouble("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.GetDouble("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.GetDouble("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.GetDouble("normal_damage_rate"),
                                NormalResistanceRate = reader.GetDouble("normal_resistance_rate"),
                                SkillDamageRate = reader.GetDouble("skill_damage_rate"),
                                SkillResistanceRate = reader.GetDouble("skill_resistance_rate")
                            };
                            // UserModules userModule = new UserModules
                            // {
                            //     CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            // };

                            // UserUpgrades userUpgrade = new UserUpgrades
                            // {
                            //     CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            // };

                            // avatar.UserModules = userModule;
                            // avatar.UserUpgrades = userUpgrade;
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

        return avatar;
    }
    public async Task<Avatars> GetUserAvatarByIdAsync(string userId, string Id)
    {
        Avatars avatar = null;
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_avatar_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_avatars_module
                    GROUP BY user_avatar_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_avatar_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_avatars_upgrade
                    GROUP BY user_avatar_id
                )
                SELECT uc.avatar_id,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_avatars uc
                INNER JOIN avatars c ON uc.avatar_id = c.id
                LEFT JOIN AggregatedModules am ON uc.avatar_id = am.user_avatar_id
                LEFT JOIN AggregatedUpgrades au ON uc.avatar_id = au.user_avatar_id
                WHERE uc.avatar_id = @id 
                    AND uc.user_id = @user_id";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@id", Id);
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            avatar = new Avatars
                            {
                                Id = reader.GetStringSafe("avatar_id"),
                                Level = reader.GetIntSafe("level"),
                                Rarity = reader.GetStringSafe("rare"),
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
                                SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate")
                            };
                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            avatar.UserModules = userModule;
                            avatar.UserUpgrades = userUpgrade;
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

        return avatar;
    }
    public async Task UpdateIsUsedUserAvatarAsync(string avatarId, string userId, bool is_used)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"
                UPDATE user_avatars uc INNER JOIN avatars c ON c.id = uc.avatar_id 
                SET is_used = @is_used 
                WHERE uc.user_id = @user_id 
                    AND uc.avatar_id = @avatar_id

 AND c.is_active = TRUE AND c.is_deleted = FALSE;
            ";

                await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                {
                    updateCommand.Parameters.AddWithValue("@user_id", userId);
                    updateCommand.Parameters.AddWithValue("@avatar_id", avatarId);
                    updateCommand.Parameters.AddWithValue("@is_used", is_used);

                    await updateCommand.ExecuteNonQueryAsync();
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
    }
    public async Task<Avatars> SumPowerUserAvatarsAsync(string userId)
    {
        Avatars sumAvatars = new Avatars();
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
                    FROM user_avatars uc
                    INNER JOIN avatars c ON uc.avatar_id = c.id
                    LEFT JOIN user_avatars_module ubm ON uc.avatar_id = ubm.user_avatar_id
                    LEFT JOIN user_avatars_upgrade ubu ON uc.avatar_id = ubu.user_avatar_id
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
                            sumAvatars.Health = reader.GetDoubleSafe("health");
                            sumAvatars.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                            sumAvatars.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                            sumAvatars.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                            sumAvatars.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                            sumAvatars.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                            sumAvatars.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                            sumAvatars.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                            sumAvatars.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                            sumAvatars.MentalAttack = reader.GetDoubleSafe("mental_attack");
                            sumAvatars.MentalDefense = reader.GetDoubleSafe("mental_defense");
                            sumAvatars.Speed = reader.GetDoubleSafe("speed");
                            sumAvatars.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                            sumAvatars.CriticalRate = reader.GetDoubleSafe("critical_rate");
                            sumAvatars.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                            sumAvatars.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                            sumAvatars.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                            sumAvatars.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                            sumAvatars.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                            sumAvatars.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                            sumAvatars.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                            sumAvatars.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                            sumAvatars.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                            sumAvatars.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                            sumAvatars.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                            sumAvatars.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                            sumAvatars.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                            sumAvatars.Tenacity = reader.GetDoubleSafe("tenacity");
                            sumAvatars.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                            sumAvatars.ComboRate = reader.GetDoubleSafe("combo_rate");
                            sumAvatars.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                            sumAvatars.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                            sumAvatars.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                            sumAvatars.StunRate = reader.GetDoubleSafe("stun_rate");
                            sumAvatars.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                            sumAvatars.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                            sumAvatars.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                            sumAvatars.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                            sumAvatars.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                            sumAvatars.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                            sumAvatars.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                            sumAvatars.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                            sumAvatars.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                            sumAvatars.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                            sumAvatars.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                            sumAvatars.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                            sumAvatars.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                            sumAvatars.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                            sumAvatars.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                            sumAvatars.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                            sumAvatars.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                            sumAvatars.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                            sumAvatars.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");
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

        return sumAvatars;
    }
}
