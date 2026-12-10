using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
using System.Text;

public class ArtworksGalleryRepository : IArtworksGalleryRepository
{
    public async Task<List<Artworks>> GetArtworksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Artworks> artworks = new List<Artworks>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT m.*, mg.current_star, mg.temp_star,
                    CASE 
                        WHEN mg.artwork_id IS NULL THEN 'block'
                        WHEN mg.status = 'pending' THEN 'pending'
                        WHEN mg.status = 'available' THEN 'available'
                    END AS status 
                FROM Artworks m 
                LEFT JOIN artworks_gallery mg 
                    ON m.id = mg.artwork_id AND mg.user_id = @userId 
                WHERE 1=1 AND m.is_active = TRUE AND m.is_deleted = FALSE";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND m.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND m.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND m.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    selectCommand.Parameters.AddWithValue("@limit", pageSize);
                    selectCommand.Parameters.AddWithValue("@offset", offset);

                    using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Artworks Artwork = new Artworks
                            {
                                Id = reader.GetStringSafe("id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Quality = reader.GetDoubleSafe("quality"),
                                Type = reader.GetStringSafe("type"),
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

                                Description = reader.GetStringSafe("description"),
                                Status = reader.GetStringSafe("status"),
                            };

                            artworks.Add(Artwork);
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
        return artworks;
    }
    public async Task<int> GetArtworksCountAsync(string search, string type, string rare)
    {
        int count = 0;
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"SELECT COUNT(*) FROM Artworks m 
                WHERE 1=1 AND m.is_active = TRUE AND m.is_deleted = FALSE";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND name LIKE CONCAT('%', @search, '%')";
                }

                MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectCommand.Parameters.AddWithValue("@type", type);
                }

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
    public async Task<DatabaseResponseResultDTO<Artworks>> InsertArtworkGalleryAsync(string userId, string id, Artworks artwork)
    {
        int percent = QualityEvaluatorHelper.CheckQuality(artwork.Rarity);
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Kiểm tra xem đã có trong Gallery chưa
            string checkSQL = @"
            SELECT COUNT(*) 
            FROM artworks_gallery 
            WHERE user_id = @user_id AND artwork_id = @artwork_id;
        ";

            await using MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection);
            checkCommand.Parameters.AddWithValue("@user_id", userId);
            checkCommand.Parameters.AddWithValue("@artwork_id", id);

            int recordCount = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

            // 2. Nếu ĐÃ TỒN TẠI: Bỏ qua, trả về OperationType = None (hoặc custom message)
            if (recordCount > 0)
            {
                return new DatabaseResponseResultDTO<Artworks>
                {
                    Data = artwork,
                    OperationType = DatabaseOperationType.None,
                    Message = MessageConstants.THIS_RECORD_ALREADY_EXISTS_IN_GALLERY
                };
            }

            // 3. Nếu CHƯA CÓ: Thực hiện INSERT
            string insertSQL = @"
            INSERT INTO artworks_gallery (
                user_id, artwork_id, status, current_star, temp_star, power, health, 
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
                @user_id, @artwork_id, @status, @current_star, @temp_star, @power, @health,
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
            insertCommand.Parameters.AddWithValue("@artwork_id", id);
            insertCommand.Parameters.AddWithValue("@status", "pending");
            insertCommand.Parameters.AddWithValue("@current_star", 0);
            insertCommand.Parameters.AddWithValue("@temp_star", 0);

            insertCommand.Parameters.AddWithValue("@power", artwork.Power);
            insertCommand.Parameters.AddWithValue("@health", artwork.Health);
            insertCommand.Parameters.AddWithValue("@physical_attack", artwork.PhysicalAttack);
            insertCommand.Parameters.AddWithValue("@physical_defense", artwork.PhysicalDefense);
            insertCommand.Parameters.AddWithValue("@magical_attack", artwork.MagicalAttack);
            insertCommand.Parameters.AddWithValue("@magical_defense", artwork.MagicalDefense);
            insertCommand.Parameters.AddWithValue("@chemical_attack", artwork.ChemicalAttack);
            insertCommand.Parameters.AddWithValue("@chemical_defense", artwork.ChemicalDefense);
            insertCommand.Parameters.AddWithValue("@atomic_attack", artwork.AtomicAttack);
            insertCommand.Parameters.AddWithValue("@atomic_defense", artwork.AtomicDefense);
            insertCommand.Parameters.AddWithValue("@mental_attack", artwork.MentalAttack);
            insertCommand.Parameters.AddWithValue("@mental_defense", artwork.MentalDefense);
            insertCommand.Parameters.AddWithValue("@speed", artwork.Speed);
            insertCommand.Parameters.AddWithValue("@critical_damage_rate", artwork.CriticalDamageRate);
            insertCommand.Parameters.AddWithValue("@critical_rate", artwork.CriticalRate);
            insertCommand.Parameters.AddWithValue("@critical_resistance_rate", artwork.CriticalResistanceRate);
            insertCommand.Parameters.AddWithValue("@ignore_critical_rate", artwork.IgnoreCriticalRate);
            insertCommand.Parameters.AddWithValue("@penetration_rate", artwork.PenetrationRate);
            insertCommand.Parameters.AddWithValue("@penetration_resistance_rate", artwork.PenetrationResistanceRate);
            insertCommand.Parameters.AddWithValue("@evasion_rate", artwork.EvasionRate);
            insertCommand.Parameters.AddWithValue("@damage_absorption_rate", artwork.DamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", artwork.IgnoreDamageAbsorptionRate);
            insertCommand.Parameters.AddWithValue("@absorbed_damage_rate", artwork.AbsorbedDamageRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_rate", artwork.VitalityRegenerationRate);
            insertCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", artwork.VitalityRegenerationResistanceRate);
            insertCommand.Parameters.AddWithValue("@accuracy_rate", artwork.AccuracyRate);
            insertCommand.Parameters.AddWithValue("@lifesteal_rate", artwork.LifestealRate);
            insertCommand.Parameters.AddWithValue("@shield_strength", artwork.ShieldStrength);
            insertCommand.Parameters.AddWithValue("@tenacity", artwork.Tenacity);
            insertCommand.Parameters.AddWithValue("@resistance_rate", artwork.ResistanceRate);
            insertCommand.Parameters.AddWithValue("@combo_rate", artwork.ComboRate);
            insertCommand.Parameters.AddWithValue("@ignore_combo_rate", artwork.IgnoreComboRate);
            insertCommand.Parameters.AddWithValue("@combo_damage_rate", artwork.ComboDamageRate);
            insertCommand.Parameters.AddWithValue("@combo_resistance_rate", artwork.ComboResistanceRate);
            insertCommand.Parameters.AddWithValue("@stun_rate", artwork.StunRate);
            insertCommand.Parameters.AddWithValue("@ignore_stun_rate", artwork.IgnoreStunRate);
            insertCommand.Parameters.AddWithValue("@reflection_rate", artwork.ReflectionRate);
            insertCommand.Parameters.AddWithValue("@ignore_reflection_rate", artwork.IgnoreReflectionRate);
            insertCommand.Parameters.AddWithValue("@reflection_damage_rate", artwork.ReflectionDamageRate);
            insertCommand.Parameters.AddWithValue("@reflection_resistance_rate", artwork.ReflectionResistanceRate);
            insertCommand.Parameters.AddWithValue("@vital_energy", artwork.VitalEnergy);
            insertCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", artwork.VitalEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@spirit_energy", artwork.SpiritEnergy);
            insertCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", artwork.SpiritEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@arcane_energy", artwork.ArcaneEnergy);
            insertCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", artwork.ArcaneEnergyRegenerationRate);
            insertCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", artwork.DamageToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", artwork.ResistanceToDifferentFactionRate);
            insertCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", artwork.DamageToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", artwork.ResistanceToSameFactionRate);
            insertCommand.Parameters.AddWithValue("@normal_damage_rate", artwork.NormalDamageRate);
            insertCommand.Parameters.AddWithValue("@normal_resistance_rate", artwork.NormalResistanceRate);
            insertCommand.Parameters.AddWithValue("@skill_damage_rate", artwork.SkillDamageRate);
            insertCommand.Parameters.AddWithValue("@skill_resistance_rate", artwork.SkillResistanceRate);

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
            return DatabaseResponseResultDTO<Artworks>.Inserted(artwork);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<Artworks>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<List<Artworks>>> InsertBatchArtworksGalleryAsync(string userId, List<Artworks> artworks)
    {
        if (artworks == null || artworks.Count == 0)
        {
            return DatabaseResponseResultDTO<List<Artworks>>.Inserted(new List<Artworks>());
        }

        string connectionString = DatabaseConfig.ConnectionString;
        var insertedList = new List<Artworks>();
        int batchSize = 300;
        int timeoutSeconds = 120;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Chia danh sách thành từng Chunk/Batch nhỏ để tránh bị quá giới hạn max_allowed_packet của MySQL
            for (int i = 0; i < artworks.Count; i += batchSize)
            {
                var chunk = artworks.Skip(i).Take(batchSize).ToList();

                // Sử dụng Transaction để đảm bảo tính toàn vẹn cho mỗi Batch
                await using MySqlTransaction transaction = await connection.BeginTransactionAsync();

                try
                {
                    var sb = new StringBuilder();

                    // INSERT IGNORE: Tự động bỏ qua các dòng đã trùng Primary Key (user_id, artwork_id)
                    sb.Append(@"
                    INSERT IGNORE INTO artworks_gallery (
                        user_id, artwork_id, status, current_star, temp_star, power, health, 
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
                        (@user_id{suffix}, @artwork_id{suffix}, 'pending', 0, 0, @power{suffix}, @health{suffix},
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
                        command.Parameters.AddWithValue($"@artwork_id{suffix}", item.Id);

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

            return DatabaseResponseResultDTO<List<Artworks>>.Inserted(insertedList);
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error Batch Insert: " + ex.Message);
            return DatabaseResponseResultDTO<List<Artworks>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtworkGalleryAsync(string userId, string id, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Thêm điều kiện (status IS NULL OR status != @status) để tránh update thừa khi status đã đúng sẵn
            string updateSQL = @"UPDATE artworks_gallery 
                             SET status = @status 
                             WHERE user_id = @user_id 
                               AND artwork_id = @artwork_id
                               AND (status IS NULL OR status != @status);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@artwork_id", id);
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
            Debug.LogError("Error UpdateStatusArtworkGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtworksGalleryAsync(string userId, string status = "available")
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Cập nhật tất cả bản ghi của user_id có status khác với status mới (tránh update thừa)
            string updateSQL = @"UPDATE artworks_gallery 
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
            Debug.LogError("Error UpdateBatchStatusArtworksGallery: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<double>> UpdateTempStarArtworkGalleryAsync(string userId, string artworkId, double star)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            string updateSQL = @"
            UPDATE artworks_gallery 
            SET temp_star = @temp_star 
            WHERE user_id = @user_id 
              AND artwork_id = @artwork_id 
              AND (temp_star IS NULL OR temp_star < @temp_star);";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@artwork_id", artworkId);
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
    public async Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarArtworkGalleryAsync(string userId, string artworkId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Update current_star = temp_star
            string updateSQL = @"
            UPDATE artworks_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND artwork_id = @artwork_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@artwork_id", artworkId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy current_star mới ra để trả về cho Client / Service tính Stats
                string selectSQL = @"
                SELECT current_star 
                FROM artworks_gallery 
                WHERE user_id = @user_id AND artwork_id = @artwork_id;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);
                selectCommand.Parameters.AddWithValue("@artwork_id", artworkId);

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
    public async Task<DatabaseResponseResultDTO<List<(string ArtworkId, double CurrentStar)>>> UpdateBatchCurrentStarArtworksGalleryAsync(string userId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Bước 1: Cập nhật tất cả bản ghi có temp_star > current_star của userId
            string updateSQL = @"
            UPDATE artworks_gallery 
            SET current_star = temp_star
            WHERE user_id = @user_id 
              AND temp_star > current_star;";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
            updateCommand.Parameters.AddWithValue("@user_id", userId);

            int rowsAffected = await updateCommand.ExecuteNonQueryAsync();

            if (rowsAffected > 0)
            {
                // Bước 2: Lấy danh sách artwork_id và current_star vừa được cập nhật (current_star == temp_star)
                string selectSQL = @"
                SELECT artwork_id, current_star 
                FROM artworks_gallery 
                WHERE user_id = @user_id 
                  AND current_star = temp_star;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                var updatedList = new List<(string ArtworkId, double CurrentStar)>();

                while (await reader.ReadAsync())
                {
                    string id = reader.GetString("artwork_id");
                    double star = reader.GetDouble("current_star");
                    updatedList.Add((id, star));
                }

                return DatabaseResponseResultDTO<List<(string ArtworkId, double CurrentStar)>>.Updated(updatedList);
            }

            return new DatabaseResponseResultDTO<List<(string ArtworkId, double CurrentStar)>>
            {
                Data = new List<(string ArtworkId, double CurrentStar)>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
            return DatabaseResponseResultDTO<List<(string ArtworkId, double CurrentStar)>>.Failure(ex.Message);
        }
    }
    public async Task<Artworks> GetArtworkCollectionByIdAsync(string userId, string objectId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using MySqlConnection connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT cg.* 
            FROM artworks_gallery cg, artworks c 
            WHERE cg.user_id = @userId 
                AND cg.artwork_id = @objectId 
                AND cg.status = 'available'
                AND cg.artwork_id = c.id
                AND c.is_active = TRUE 
                AND c.is_deleted = FALSE;";

            await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@userId", userId);
            selectCommand.Parameters.AddWithValue("@objectId", objectId);

            await using var reader = await selectCommand.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                // Trả về object đã map
                return new Artworks
                {
                    Id = reader.GetStringSafe("artwork_id"),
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
    public async Task<DatabaseResponseResultDTO<bool>> UpdateArtworkGalleryPowerAsync(string userId, string id, Artworks artwork)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"UPDATE artworks_gallery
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
                    percent_all_health = percent_all_health +  @percent_all_health,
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
                AND artwork_id = @artwork_id;
            ";

                MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
                updateCommand.Parameters.AddWithValue("@user_id", userId);
                updateCommand.Parameters.AddWithValue("@artwork_id", id);
                updateCommand.Parameters.AddWithValue("@status", "pending");
                updateCommand.Parameters.AddWithValue("@current_star", 0);
                updateCommand.Parameters.AddWithValue("@power", artwork.Power);
                updateCommand.Parameters.AddWithValue("@health", artwork.Health);
                updateCommand.Parameters.AddWithValue("@physical_attack", artwork.PhysicalAttack);
                updateCommand.Parameters.AddWithValue("@physical_defense", artwork.PhysicalDefense);
                updateCommand.Parameters.AddWithValue("@magical_attack", artwork.MagicalAttack);
                updateCommand.Parameters.AddWithValue("@magical_defense", artwork.MagicalDefense);
                updateCommand.Parameters.AddWithValue("@chemical_attack", artwork.ChemicalAttack);
                updateCommand.Parameters.AddWithValue("@chemical_defense", artwork.ChemicalDefense);
                updateCommand.Parameters.AddWithValue("@atomic_attack", artwork.AtomicAttack);
                updateCommand.Parameters.AddWithValue("@atomic_defense", artwork.AtomicDefense);
                updateCommand.Parameters.AddWithValue("@mental_attack", artwork.MentalAttack);
                updateCommand.Parameters.AddWithValue("@mental_defense", artwork.MentalDefense);
                updateCommand.Parameters.AddWithValue("@speed", artwork.Speed);
                updateCommand.Parameters.AddWithValue("@critical_damage_rate", artwork.CriticalDamageRate);
                updateCommand.Parameters.AddWithValue("@critical_rate", artwork.CriticalRate);
                updateCommand.Parameters.AddWithValue("@critical_resistance_rate", artwork.CriticalResistanceRate);
                updateCommand.Parameters.AddWithValue("@ignore_critical_rate", artwork.IgnoreCriticalRate);
                updateCommand.Parameters.AddWithValue("@penetration_rate", artwork.PenetrationRate);
                updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", artwork.PenetrationResistanceRate);
                updateCommand.Parameters.AddWithValue("@evasion_rate", artwork.EvasionRate);
                updateCommand.Parameters.AddWithValue("@damage_absorption_rate", artwork.DamageAbsorptionRate);
                updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", artwork.IgnoreDamageAbsorptionRate);
                updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", artwork.AbsorbedDamageRate);
                updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", artwork.VitalityRegenerationRate);
                updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", artwork.VitalityRegenerationResistanceRate);
                updateCommand.Parameters.AddWithValue("@accuracy_rate", artwork.AccuracyRate);
                updateCommand.Parameters.AddWithValue("@lifesteal_rate", artwork.LifestealRate);
                updateCommand.Parameters.AddWithValue("@shield_strength", artwork.ShieldStrength);
                updateCommand.Parameters.AddWithValue("@tenacity", artwork.Tenacity);
                updateCommand.Parameters.AddWithValue("@resistance_rate", artwork.ResistanceRate);
                updateCommand.Parameters.AddWithValue("@combo_rate", artwork.ComboRate);
                updateCommand.Parameters.AddWithValue("@ignore_combo_rate", artwork.IgnoreComboRate);
                updateCommand.Parameters.AddWithValue("@combo_damage_rate", artwork.ComboDamageRate);
                updateCommand.Parameters.AddWithValue("@combo_resistance_rate", artwork.ComboResistanceRate);
                updateCommand.Parameters.AddWithValue("@stun_rate", artwork.StunRate);
                updateCommand.Parameters.AddWithValue("@ignore_stun_rate", artwork.IgnoreStunRate);
                updateCommand.Parameters.AddWithValue("@reflection_rate", artwork.ReflectionRate);
                updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", artwork.IgnoreReflectionRate);
                updateCommand.Parameters.AddWithValue("@reflection_damage_rate", artwork.ReflectionDamageRate);
                updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", artwork.ReflectionResistanceRate);
                updateCommand.Parameters.AddWithValue("@vital_energy", artwork.VitalEnergy);
                updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", artwork.VitalEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@spirit_energy", artwork.SpiritEnergy);
                updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", artwork.SpiritEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@arcane_energy", artwork.ArcaneEnergy);
                updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", artwork.ArcaneEnergyRegenerationRate);
                updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", artwork.DamageToDifferentFactionRate);
                updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", artwork.ResistanceToDifferentFactionRate);
                updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", artwork.DamageToSameFactionRate);
                updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", artwork.ResistanceToSameFactionRate);
                updateCommand.Parameters.AddWithValue("@normal_damage_rate", artwork.NormalDamageRate);
                updateCommand.Parameters.AddWithValue("@normal_resistance_rate", artwork.NormalResistanceRate);
                updateCommand.Parameters.AddWithValue("@skill_damage_rate", artwork.SkillDamageRate);
                updateCommand.Parameters.AddWithValue("@skill_resistance_rate", artwork.SkillResistanceRate);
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
    public async Task<Artworks> SumPowerArtworksGalleryAsync(string userId)
    {
        Artworks sumArtworks = new Artworks();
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
                FROM artworks_gallery cg, artworks c 
                WHERE cg.user_id = @user_id 
                    AND cg.status = 'available'
                    AND cg.artwork_id = c.id
                    AND c.is_active = TRUE 
                    AND c.is_deleted = FALSE;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = (MySqlDataReader)await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            sumArtworks.Power = reader.IsDBNull(reader.GetOrdinal("total_power")) ? 0 : reader.GetDoubleSafe("total_power");
                            sumArtworks.Health = reader.IsDBNull(reader.GetOrdinal("total_health")) ? 0 : reader.GetDoubleSafe("total_health");
                            sumArtworks.PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("total_physical_attack")) ? 0 : reader.GetDoubleSafe("total_physical_attack");
                            sumArtworks.PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("total_physical_defense")) ? 0 : reader.GetDoubleSafe("total_physical_defense");
                            sumArtworks.MagicalAttack = reader.IsDBNull(reader.GetOrdinal("total_magical_attack")) ? 0 : reader.GetDoubleSafe("total_magical_attack");
                            sumArtworks.MagicalDefense = reader.IsDBNull(reader.GetOrdinal("total_magical_defense")) ? 0 : reader.GetDoubleSafe("total_magical_defense");
                            sumArtworks.ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("total_chemical_attack")) ? 0 : reader.GetDoubleSafe("total_chemical_attack");
                            sumArtworks.ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("total_chemical_defense")) ? 0 : reader.GetDoubleSafe("total_chemical_defense");
                            sumArtworks.AtomicAttack = reader.IsDBNull(reader.GetOrdinal("total_atomic_attack")) ? 0 : reader.GetDoubleSafe("total_atomic_attack");
                            sumArtworks.AtomicDefense = reader.IsDBNull(reader.GetOrdinal("total_atomic_defense")) ? 0 : reader.GetDoubleSafe("total_atomic_defense");
                            sumArtworks.MentalAttack = reader.IsDBNull(reader.GetOrdinal("total_mental_attack")) ? 0 : reader.GetDoubleSafe("total_mental_attack");
                            sumArtworks.MentalDefense = reader.IsDBNull(reader.GetOrdinal("total_mental_defense")) ? 0 : reader.GetDoubleSafe("total_mental_defense");
                            sumArtworks.Speed = reader.IsDBNull(reader.GetOrdinal("total_speed")) ? 0 : reader.GetDoubleSafe("total_speed");
                            sumArtworks.CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_critical_damage_rate")) ? 0 : reader.GetDoubleSafe("total_critical_damage_rate");
                            sumArtworks.CriticalRate = reader.IsDBNull(reader.GetOrdinal("total_critical_rate")) ? 0 : reader.GetDoubleSafe("total_critical_rate");
                            sumArtworks.CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_critical_resistance_rate");
                            sumArtworks.IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_critical_rate");
                            sumArtworks.PenetrationRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_rate");
                            sumArtworks.PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_resistance_rate");
                            sumArtworks.EvasionRate = reader.IsDBNull(reader.GetOrdinal("total_evasion_rate")) ? 0 : reader.GetDoubleSafe("total_evasion_rate");
                            sumArtworks.DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_damage_absorption_rate");
                            sumArtworks.IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_damage_absorption_rate");
                            sumArtworks.AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("total_absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("total_absorbed_damage_rate");
                            sumArtworks.VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_rate");
                            sumArtworks.VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_resistance_rate");
                            sumArtworks.AccuracyRate = reader.IsDBNull(reader.GetOrdinal("total_accuracy_rate")) ? 0 : reader.GetDoubleSafe("total_accuracy_rate");
                            sumArtworks.LifestealRate = reader.IsDBNull(reader.GetOrdinal("total_lifesteal_rate")) ? 0 : reader.GetDoubleSafe("total_lifesteal_rate");
                            sumArtworks.ShieldStrength = reader.IsDBNull(reader.GetOrdinal("total_shield_strength")) ? 0 : reader.GetDoubleSafe("total_shield_strength");
                            sumArtworks.Tenacity = reader.IsDBNull(reader.GetOrdinal("total_tenacity")) ? 0 : reader.GetDoubleSafe("total_tenacity");
                            sumArtworks.ResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_rate");
                            sumArtworks.ComboRate = reader.IsDBNull(reader.GetOrdinal("total_combo_rate")) ? 0 : reader.GetDoubleSafe("total_combo_rate");
                            sumArtworks.IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_combo_rate");
                            sumArtworks.ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("total_combo_damage_rate")) ? 0 : reader.GetDoubleSafe("total_combo_damage_rate");
                            sumArtworks.ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_combo_resistance_rate");
                            sumArtworks.StunRate = reader.IsDBNull(reader.GetOrdinal("total_stun_rate")) ? 0 : reader.GetDoubleSafe("total_stun_rate");
                            sumArtworks.IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_stun_rate");
                            sumArtworks.ReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_rate");
                            sumArtworks.IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_reflection_rate");
                            sumArtworks.ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_damage_rate");
                            sumArtworks.ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_resistance_rate");
                            sumArtworks.VitalEnergy = reader.IsDBNull(reader.GetOrdinal("total_vital_energy")) ? 0 : reader.GetDoubleSafe("total_vital_energy");
                            sumArtworks.VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vital_energy_regeneration_rate");
                            sumArtworks.SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy")) ? 0 : reader.GetDoubleSafe("total_spirit_energy");
                            sumArtworks.SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_spirit_energy_regeneration_rate");
                            sumArtworks.ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy")) ? 0 : reader.GetDoubleSafe("total_arcane_energy");
                            sumArtworks.ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_arcane_energy_regeneration_rate");
                            sumArtworks.DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_different_faction_rate");
                            sumArtworks.ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_different_faction_rate");
                            sumArtworks.DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_same_faction_rate");
                            sumArtworks.ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_same_faction_rate");
                            sumArtworks.NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_normal_damage_rate")) ? 0 : reader.GetDoubleSafe("total_normal_damage_rate");
                            sumArtworks.NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_normal_resistance_rate");
                            sumArtworks.SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("total_skill_damage_rate")) ? 0 : reader.GetDoubleSafe("total_skill_damage_rate");
                            sumArtworks.SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_skill_resistance_rate");
                            sumArtworks.PercentAllHealth = reader.IsDBNull(reader.GetOrdinal("total_percent_all_health")) ? 0 : reader.GetDoubleSafe("total_percent_all_health");
                            sumArtworks.PercentAllPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("total_percent_all_physical_attack")) ? 0 : reader.GetDoubleSafe("total_percent_all_physical_attack");
                            sumArtworks.PercentAllPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("total_percent_all_physical_defense")) ? 0 : reader.GetDoubleSafe("total_percent_all_physical_defense");
                            sumArtworks.PercentAllMagicalAttack = reader.IsDBNull(reader.GetOrdinal("total_percent_all_magical_attack")) ? 0 : reader.GetDoubleSafe("total_percent_all_magical_attack");
                            sumArtworks.PercentAllMagicalDefense = reader.IsDBNull(reader.GetOrdinal("total_percent_all_magical_defense")) ? 0 : reader.GetDoubleSafe("total_percent_all_magical_defense");
                            sumArtworks.PercentAllChemicalAttack = reader.IsDBNull(reader.GetOrdinal("total_percent_all_chemical_attack")) ? 0 : reader.GetDoubleSafe("total_percent_all_chemical_attack");
                            sumArtworks.PercentAllChemicalDefense = reader.IsDBNull(reader.GetOrdinal("total_percent_all_chemical_defense")) ? 0 : reader.GetDoubleSafe("total_percent_all_chemical_defense");
                            sumArtworks.PercentAllAtomicAttack = reader.IsDBNull(reader.GetOrdinal("total_percent_all_atomic_attack")) ? 0 : reader.GetDoubleSafe("total_percent_all_atomic_attack");
                            sumArtworks.PercentAllAtomicDefense = reader.IsDBNull(reader.GetOrdinal("total_percent_all_atomic_defense")) ? 0 : reader.GetDoubleSafe("total_percent_all_atomic_defense");
                            sumArtworks.PercentAllMentalAttack = reader.IsDBNull(reader.GetOrdinal("total_percent_all_mental_attack")) ? 0 : reader.GetDoubleSafe("total_percent_all_mental_attack");
                            sumArtworks.PercentAllMentalDefense = reader.IsDBNull(reader.GetOrdinal("total_percent_all_mental_defense")) ? 0 : reader.GetDoubleSafe("total_percent_all_mental_defense");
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

        return sumArtworks;
    }
}
