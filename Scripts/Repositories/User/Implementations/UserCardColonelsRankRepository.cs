using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
public class UserCardColonelsRankRepository : IUserCardColonelsRankRepository
{
    public async Task<UserRanks> GetUserCardColonelRankAsync(string userId, string id, string cardId)
    {
        UserRanks userRank = new UserRanks();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT *
                FROM user_card_colonels_Rank
                WHERE user_id = @user_id AND rank_id = @id AND user_card_colonel_id = @card_id;
            ";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@id", id);
                    selectCommand.Parameters.AddWithValue("@card_id", cardId);

                    await using (var reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userRank.Id = reader.GetStringSafe("rank_id");
                            userRank.Level = reader.GetIntSafe("rank_level");
                            userRank.Power = reader.GetDoubleSafe("power");
                            userRank.Health = reader.GetDoubleSafe("health");
                            userRank.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                            userRank.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                            userRank.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                            userRank.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                            userRank.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                            userRank.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                            userRank.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                            userRank.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                            userRank.MentalAttack = reader.GetDoubleSafe("mental_attack");
                            userRank.MentalDefense = reader.GetDoubleSafe("mental_defense");
                            userRank.Speed = reader.GetDoubleSafe("speed");
                            userRank.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                            userRank.CriticalRate = reader.GetDoubleSafe("critical_rate");
                            userRank.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                            userRank.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                            userRank.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                            userRank.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                            userRank.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                            userRank.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                            userRank.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                            userRank.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                            userRank.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                            userRank.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                            userRank.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                            userRank.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                            userRank.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                            userRank.Tenacity = reader.GetDoubleSafe("tenacity");
                            userRank.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                            userRank.ComboRate = reader.GetDoubleSafe("combo_rate");
                            userRank.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                            userRank.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                            userRank.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                            userRank.StunRate = reader.GetDoubleSafe("stun_rate");
                            userRank.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                            userRank.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                            userRank.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                            userRank.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                            userRank.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                            userRank.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                            userRank.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                            userRank.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                            userRank.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                            userRank.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                            userRank.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                            userRank.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                            userRank.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                            userRank.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                            userRank.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                            userRank.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                            userRank.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                            userRank.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                            userRank.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");
                            userRank.PercentAllHealth = reader.GetDoubleSafe("percent_all_health");
                            userRank.PercentAllPhysicalAttack = reader.GetDoubleSafe("percent_all_physical_attack");
                            userRank.PercentAllPhysicalDefense = reader.GetDoubleSafe("percent_all_physical_defense");
                            userRank.PercentAllMagicalAttack = reader.GetDoubleSafe("percent_all_magical_attack");
                            userRank.PercentAllMagicalDefense = reader.GetDoubleSafe("percent_all_magical_defense");
                            userRank.PercentAllChemicalAttack = reader.GetDoubleSafe("percent_all_chemical_attack");
                            userRank.PercentAllChemicalDefense = reader.GetDoubleSafe("percent_all_chemical_defense");
                            userRank.PercentAllAtomicAttack = reader.GetDoubleSafe("percent_all_atomic_attack");
                            userRank.PercentAllAtomicDefense = reader.GetDoubleSafe("percent_all_atomic_defense");
                            userRank.PercentAllMentalAttack = reader.GetDoubleSafe("percent_all_mental_attack");
                            userRank.PercentAllMentalDefense = reader.GetDoubleSafe("percent_all_mental_defense");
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

        return userRank;
    }
    public async Task InsertOrUpdateUserCardColonelRankAsync(string userId, UserRanks userRank, string cardId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string checkSQL = @"
                SELECT COUNT(*) 
                FROM user_card_colonels_Rank 
                WHERE user_id = @user_id AND user_card_colonel_id = @card_id AND rank_id = @rank_id;
            ";

                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@user_id", userId);
                    checkCommand.Parameters.AddWithValue("@card_id", cardId);
                    checkCommand.Parameters.AddWithValue("@rank_id", userRank.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    if (count > 0)
                    {
                        // UPDATE
                        string updateSQL = @"
                        UPDATE user_card_colonels_Rank
                        SET rank_level = @rank_level, power = @power, health = @health, 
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
                            combo_rate = @combo_rate, ignore_combo_rate = @ignore_combo_rate, combo_damage_rate = @combo_damage_rate, combo_resistance_rate = @combo_resistance_rate,
                            stun_rate = @stun_rate, ignore_stun_rate = @ignore_stun_rate,
                            reflection_rate = @reflection_rate, ignore_reflection_rate = @ignore_reflection_rate, 
                            reflection_damage_rate = @reflection_damage_rate, reflection_resistance_rate = @reflection_resistance_rate,
                            vital_energy = @vital_energy, vital_energy_regeneration_rate = @vital_energy_regeneration_rate, spirit_energy = @spirit_energy, spirit_energy_regeneration_rate = @spirit_energy_regeneration_rate, arcane_energy = @arcane_energy, arcane_energy_regeneration_rate = @arcane_energy_regeneration_rate, 
                            damage_to_different_faction_rate = @damage_to_different_faction_rate, 
                            resistance_to_different_faction_rate = @resistance_to_different_faction_rate, 
                            damage_to_same_faction_rate = @damage_to_same_faction_rate, 
                            resistance_to_same_faction_rate = @resistance_to_same_faction_rate,
                            normal_damage_rate = @normal_damage_rate, normal_resistance_rate = @normal_resistance_rate,
                            skill_damage_rate = @skill_damage_rate, skill_resistance_rate = @skill_resistance_rate,  
                            percent_all_health = @percent_all_health, percent_all_physical_attack = @percent_all_physical_attack,  
                            percent_all_physical_defense = @percent_all_physical_defense, percent_all_magical_attack = @percent_all_magical_attack,  
                            percent_all_magical_defense = @percent_all_magical_defense, percent_all_chemical_attack = @percent_all_chemical_attack,  
                            percent_all_chemical_defense = @percent_all_chemical_defense, percent_all_atomic_attack = @percent_all_atomic_attack,  
                            percent_all_atomic_defense = @percent_all_atomic_defense, percent_all_mental_attack = @percent_all_mental_attack,  
                            percent_all_mental_defense = @percent_all_mental_defense
                        WHERE user_id = @user_id AND user_card_colonel_id = @card_id AND rank_id = @rank_id;
                        ";
                        await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                        {
                            // Thêm tất cả các parameter như cũ
                            updateCommand.Parameters.AddWithValue("@user_id", userId);
                            updateCommand.Parameters.AddWithValue("@card_id", cardId);
                            updateCommand.Parameters.AddWithValue("@rank_id", userRank.Id);
                            updateCommand.Parameters.AddWithValue("@rank_level", userRank.Level);
                            updateCommand.Parameters.AddWithValue("@power", userRank.Power);
                            updateCommand.Parameters.AddWithValue("@health", userRank.Health);
                            updateCommand.Parameters.AddWithValue("@physical_attack", userRank.PhysicalAttack);
                            updateCommand.Parameters.AddWithValue("@physical_defense", userRank.PhysicalDefense);
                            updateCommand.Parameters.AddWithValue("@magical_attack", userRank.MagicalAttack);
                            updateCommand.Parameters.AddWithValue("@magical_defense", userRank.MagicalDefense);
                            updateCommand.Parameters.AddWithValue("@chemical_attack", userRank.ChemicalAttack);
                            updateCommand.Parameters.AddWithValue("@chemical_defense", userRank.ChemicalDefense);
                            updateCommand.Parameters.AddWithValue("@atomic_attack", userRank.AtomicAttack);
                            updateCommand.Parameters.AddWithValue("@atomic_defense", userRank.AtomicDefense);
                            updateCommand.Parameters.AddWithValue("@mental_attack", userRank.MentalAttack);
                            updateCommand.Parameters.AddWithValue("@mental_defense", userRank.MentalDefense);
                            updateCommand.Parameters.AddWithValue("@speed", userRank.Speed);
                            updateCommand.Parameters.AddWithValue("@critical_damage_rate", userRank.CriticalDamageRate);
                            updateCommand.Parameters.AddWithValue("@critical_rate", userRank.CriticalRate);
                            updateCommand.Parameters.AddWithValue("@critical_resistance_rate", userRank.CriticalResistanceRate);
                            updateCommand.Parameters.AddWithValue("@ignore_critical_rate", userRank.IgnoreCriticalRate);
                            updateCommand.Parameters.AddWithValue("@penetration_rate", userRank.PenetrationRate);
                            updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", userRank.PenetrationResistanceRate);
                            updateCommand.Parameters.AddWithValue("@evasion_rate", userRank.EvasionRate);
                            updateCommand.Parameters.AddWithValue("@damage_absorption_rate", userRank.DamageAbsorptionRate);
                            updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", userRank.IgnoreDamageAbsorptionRate);
                            updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", userRank.AbsorbedDamageRate);
                            updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", userRank.VitalityRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userRank.VitalityRegenerationResistanceRate);
                            updateCommand.Parameters.AddWithValue("@accuracy_rate", userRank.AccuracyRate);
                            updateCommand.Parameters.AddWithValue("@lifesteal_rate", userRank.LifestealRate);
                            updateCommand.Parameters.AddWithValue("@shield_strength", userRank.ShieldStrength);
                            updateCommand.Parameters.AddWithValue("@tenacity", userRank.Tenacity);
                            updateCommand.Parameters.AddWithValue("@resistance_rate", userRank.ResistanceRate);
                            updateCommand.Parameters.AddWithValue("@combo_rate", userRank.ComboRate);
                            updateCommand.Parameters.AddWithValue("@ignore_combo_rate", userRank.IgnoreComboRate);
                            updateCommand.Parameters.AddWithValue("@combo_damage_rate", userRank.ComboDamageRate);
                            updateCommand.Parameters.AddWithValue("@combo_resistance_rate", userRank.ComboResistanceRate);
                            updateCommand.Parameters.AddWithValue("@stun_rate", userRank.StunRate);
                            updateCommand.Parameters.AddWithValue("@ignore_stun_rate", userRank.IgnoreStunRate);
                            updateCommand.Parameters.AddWithValue("@reflection_rate", userRank.ReflectionRate);
                            updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", userRank.IgnoreReflectionRate);
                            updateCommand.Parameters.AddWithValue("@reflection_damage_rate", userRank.ReflectionDamageRate);
                            updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", userRank.ReflectionResistanceRate);
                            updateCommand.Parameters.AddWithValue("@vital_energy", userRank.VitalEnergy);
                            updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", userRank.VitalEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@spirit_energy", userRank.SpiritEnergy);
                            updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userRank.SpiritEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@arcane_energy", userRank.ArcaneEnergy);
                            updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userRank.ArcaneEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", userRank.DamageToDifferentFactionRate);
                            updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", userRank.ResistanceToDifferentFactionRate);
                            updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", userRank.DamageToSameFactionRate);
                            updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", userRank.ResistanceToSameFactionRate);
                            updateCommand.Parameters.AddWithValue("@normal_damage_rate", userRank.NormalDamageRate);
                            updateCommand.Parameters.AddWithValue("@normal_resistance_rate", userRank.NormalResistanceRate);
                            updateCommand.Parameters.AddWithValue("@skill_damage_rate", userRank.SkillDamageRate);
                            updateCommand.Parameters.AddWithValue("@skill_resistance_rate", userRank.SkillResistanceRate);
                            updateCommand.Parameters.AddWithValue("@percent_all_health", userRank.PercentAllHealth);
                            updateCommand.Parameters.AddWithValue("@percent_all_physical_attack", userRank.PercentAllPhysicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_physical_defense", userRank.PercentAllPhysicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_magical_attack", userRank.PercentAllMagicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_magical_defense", userRank.PercentAllMagicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_chemical_attack", userRank.PercentAllChemicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_chemical_defense", userRank.PercentAllChemicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_atomic_attack", userRank.PercentAllAtomicAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_atomic_defense", userRank.PercentAllAtomicDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_mental_attack", userRank.PercentAllMentalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_mental_defense", userRank.PercentAllMentalDefense);

                            await updateCommand.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        // INSERT
                        string insertSQL = @"
                        INSERT INTO user_card_colonels_Rank 
                        (
                            user_id, user_card_colonel_id, rank_id, rank_level, 
                            power, health, vital_energy, spirit_energy, arcane_energy, speed, 
                            physical_attack, physical_defense, magical_attack, magical_defense, 
                            chemical_attack, chemical_defense, atomic_attack, atomic_defense, 
                            mental_attack, mental_defense, 
                            critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
                            penetration_rate, penetration_resistance_rate,
                            evasion_rate, 
                            damage_absorption_rate, ignore_damage_absorption_rate, absorbed_damage_rate,
                            vitality_regeneration_rate, vitality_regeneration_resistance_rate,
                            accuracy_rate, lifesteal_rate, 
                            shield_strength, tenacity, resistance_rate, 
                            combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
                            stun_rate, ignore_stun_rate,
                            reflection_rate, ignore_reflection_rate, reflection_damage_rate, reflection_resistance_rate,
                            vital_energy_regeneration_rate, spirit_energy_regeneration_rate, arcane_energy_regeneration_rate, 
                            damage_to_different_faction_rate, resistance_to_different_faction_rate, 
                            damage_to_same_faction_rate, resistance_to_same_faction_rate, 
                            normal_damage_rate, normal_resistance_rate, 
                            skill_damage_rate, skill_resistance_rate,
                            percent_all_health, percent_all_physical_attack, percent_all_physical_defense, 
                            percent_all_magical_attack, percent_all_magical_defense, percent_all_chemical_attack, 
                            percent_all_chemical_defense, percent_all_atomic_attack, percent_all_atomic_defense, 
                            percent_all_mental_attack, percent_all_mental_defense
                        )
                        VALUES 
                        (
                            @user_id, @card_id, @rank_id, @rank_level, 
                            @power, @health, @vital_energy, @spirit_energy, @arcane_energy, @speed, 
                            @physical_attack, @physical_defense, @magical_attack, @magical_defense, 
                            @chemical_attack, @chemical_defense, @atomic_attack, @atomic_defense, 
                            @mental_attack, @mental_defense, 
                            @critical_damage_rate, @critical_rate, @critical_resistance_rate, @ignore_critical_rate,
                            @penetration_rate, @penetration_resistance_rate,
                            @evasion_rate, 
                            @damage_absorption_rate, @ignore_damage_absorption_rate, @absorbed_damage_rate,
                            @vitality_regeneration_rate, @vitality_regeneration_resistance_rate,
                            @accuracy_rate, @lifesteal_rate, 
                            @shield_strength, @tenacity, @resistance_rate, 
                            @combo_rate, @ignore_combo_rate, @combo_damage_rate, @combo_resistance_rate,
                            @stun_rate, @ignore_stun_rate,
                            @reflection_rate, @ignore_reflection_rate, @reflection_damage_rate, @reflection_resistance_rate,
                            @vital_energy_regeneration_rate, @spirit_energy_regeneration_rate, @arcane_energy_regeneration_rate, 
                            @damage_to_different_faction_rate, @resistance_to_different_faction_rate, 
                            @damage_to_same_faction_rate, @resistance_to_same_faction_rate, 
                            @normal_damage_rate, @normal_resistance_rate, 
                            @skill_damage_rate, @skill_resistance_rate,
                            @percent_all_health, @percent_all_physical_attack, @percent_all_physical_defense, 
                            @percent_all_magical_attack, @percent_all_magical_defense, @percent_all_chemical_attack, 
                            @percent_all_chemical_defense, @percent_all_atomic_attack, @percent_all_atomic_defense, 
                            @percent_all_mental_attack, @percent_all_mental_defense
                        );
                        ";
                        await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                        {
                            // Thêm các parameter giống như trên (giữ nguyên)
                            insertCommand.Parameters.AddWithValue("@user_id", userId);
                            insertCommand.Parameters.AddWithValue("@card_id", cardId);
                            insertCommand.Parameters.AddWithValue("@rank_id", userRank.Id);
                            insertCommand.Parameters.AddWithValue("@rank_level", userRank.Level == 0 ? 1 : userRank.Level);
                            insertCommand.Parameters.AddWithValue("@power", userRank.Power);
                            insertCommand.Parameters.AddWithValue("@health", userRank.Health);
                            insertCommand.Parameters.AddWithValue("@physical_attack", userRank.PhysicalAttack);
                            insertCommand.Parameters.AddWithValue("@physical_defense", userRank.PhysicalDefense);
                            insertCommand.Parameters.AddWithValue("@magical_attack", userRank.MagicalAttack);
                            insertCommand.Parameters.AddWithValue("@magical_defense", userRank.MagicalDefense);
                            insertCommand.Parameters.AddWithValue("@chemical_attack", userRank.ChemicalAttack);
                            insertCommand.Parameters.AddWithValue("@chemical_defense", userRank.ChemicalDefense);
                            insertCommand.Parameters.AddWithValue("@atomic_attack", userRank.AtomicAttack);
                            insertCommand.Parameters.AddWithValue("@atomic_defense", userRank.AtomicDefense);
                            insertCommand.Parameters.AddWithValue("@mental_attack", userRank.MentalAttack);
                            insertCommand.Parameters.AddWithValue("@mental_defense", userRank.MentalDefense);
                            insertCommand.Parameters.AddWithValue("@speed", userRank.Speed);
                            insertCommand.Parameters.AddWithValue("@critical_damage_rate", userRank.CriticalDamageRate);
                            insertCommand.Parameters.AddWithValue("@critical_rate", userRank.CriticalRate);
                            insertCommand.Parameters.AddWithValue("@critical_resistance_rate", userRank.CriticalResistanceRate);
                            insertCommand.Parameters.AddWithValue("@ignore_critical_rate", userRank.IgnoreCriticalRate);
                            insertCommand.Parameters.AddWithValue("@penetration_rate", userRank.PenetrationRate);
                            insertCommand.Parameters.AddWithValue("@penetration_resistance_rate", userRank.PenetrationResistanceRate);
                            insertCommand.Parameters.AddWithValue("@evasion_rate", userRank.EvasionRate);
                            insertCommand.Parameters.AddWithValue("@damage_absorption_rate", userRank.DamageAbsorptionRate);
                            insertCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", userRank.IgnoreDamageAbsorptionRate);
                            insertCommand.Parameters.AddWithValue("@absorbed_damage_rate", userRank.AbsorbedDamageRate);
                            insertCommand.Parameters.AddWithValue("@vitality_regeneration_rate", userRank.VitalityRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userRank.VitalityRegenerationResistanceRate);
                            insertCommand.Parameters.AddWithValue("@accuracy_rate", userRank.AccuracyRate);
                            insertCommand.Parameters.AddWithValue("@lifesteal_rate", userRank.LifestealRate);
                            insertCommand.Parameters.AddWithValue("@shield_strength", userRank.ShieldStrength);
                            insertCommand.Parameters.AddWithValue("@tenacity", userRank.Tenacity);
                            insertCommand.Parameters.AddWithValue("@resistance_rate", userRank.ResistanceRate);
                            insertCommand.Parameters.AddWithValue("@combo_rate", userRank.ComboRate);
                            insertCommand.Parameters.AddWithValue("@ignore_combo_rate", userRank.IgnoreComboRate);
                            insertCommand.Parameters.AddWithValue("@combo_damage_rate", userRank.ComboDamageRate);
                            insertCommand.Parameters.AddWithValue("@combo_resistance_rate", userRank.ComboResistanceRate);
                            insertCommand.Parameters.AddWithValue("@stun_rate", userRank.StunRate);
                            insertCommand.Parameters.AddWithValue("@ignore_stun_rate", userRank.IgnoreStunRate);
                            insertCommand.Parameters.AddWithValue("@reflection_rate", userRank.ReflectionRate);
                            insertCommand.Parameters.AddWithValue("@ignore_reflection_rate", userRank.IgnoreReflectionRate);
                            insertCommand.Parameters.AddWithValue("@reflection_damage_rate", userRank.ReflectionDamageRate);
                            insertCommand.Parameters.AddWithValue("@reflection_resistance_rate", userRank.ReflectionResistanceRate);
                            insertCommand.Parameters.AddWithValue("@vital_energy", userRank.VitalEnergy);
                            insertCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", userRank.VitalEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@spirit_energy", userRank.SpiritEnergy);
                            insertCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userRank.SpiritEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@arcane_energy", userRank.ArcaneEnergy);
                            insertCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userRank.ArcaneEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", userRank.DamageToDifferentFactionRate);
                            insertCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", userRank.ResistanceToDifferentFactionRate);
                            insertCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", userRank.DamageToSameFactionRate);
                            insertCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", userRank.ResistanceToSameFactionRate);
                            insertCommand.Parameters.AddWithValue("@normal_damage_rate", userRank.NormalDamageRate);
                            insertCommand.Parameters.AddWithValue("@normal_resistance_rate", userRank.NormalResistanceRate);
                            insertCommand.Parameters.AddWithValue("@skill_damage_rate", userRank.SkillDamageRate);
                            insertCommand.Parameters.AddWithValue("@skill_resistance_rate", userRank.SkillResistanceRate);
                            insertCommand.Parameters.AddWithValue("@percent_all_health", userRank.PercentAllHealth);
                            insertCommand.Parameters.AddWithValue("@percent_all_physical_attack", userRank.PercentAllPhysicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_physical_defense", userRank.PercentAllPhysicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_magical_attack", userRank.PercentAllMagicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_magical_defense", userRank.PercentAllMagicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_chemical_attack", userRank.PercentAllChemicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_chemical_defense", userRank.PercentAllChemicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_atomic_attack", userRank.PercentAllAtomicAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_atomic_defense", userRank.PercentAllAtomicDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_mental_attack", userRank.PercentAllMentalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_mental_defense", userRank.PercentAllMentalDefense);
                            // ... các tham số khác giống như update
                            await insertCommand.ExecuteNonQueryAsync();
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
    }
    public async Task<UserRanks> GetSumUserCardColonelsRankAsync(string userId, string cardId)
    {
        UserRanks userRank = new UserRanks();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT 
                    SUM(power) AS total_power,
                    SUM(health) AS total_health,
                    SUM(vital_energy) AS total_vital_energy,
                    SUM(spirit_energy) AS total_spirit_energy,
                    SUM(arcane_energy) AS total_arcane_energy,
                    SUM(physical_attack) AS total_physical_attack,
                    SUM(physical_defense) AS total_physical_defense,
                    SUM(magical_attack) AS total_magical_attack,
                    SUM(magical_defense) AS total_magical_defense,
                    SUM(chemical_attack) AS total_chemical_attack,
                    SUM(chemical_defense) AS total_chemical_defense,
                    SUM(atomic_attack) AS total_atomic_attack,
                    SUM(atomic_defense) AS total_atomic_defense,
                    SUM(mental_attack) AS total_mental_attack,
                    SUM(mental_defense) AS total_mental_defense,
                    SUM(speed) AS total_speed,
                    SUM(critical_damage_rate) AS total_critical_damage_rate,
                    SUM(critical_rate) AS total_critical_rate,
                    SUM(critical_resistance_rate) AS total_critical_resistance_rate,
                    SUM(ignore_critical_rate) AS total_ignore_critical_rate,
                    SUM(penetration_rate) AS total_penetration_rate,
                    SUM(penetration_resistance_rate) AS total_penetration_resistance_rate,
                    SUM(evasion_rate) AS total_evasion_rate,
                    SUM(damage_absorption_rate) AS total_damage_absorption_rate,
                    SUM(ignore_damage_absorption_rate) AS total_ignore_damage_absorption_rate,
                    SUM(absorbed_damage_rate) AS total_absorbed_damage_rate,
                    SUM(vitality_regeneration_rate) AS total_vitality_regeneration_rate,
                    SUM(vitality_regeneration_resistance_rate) AS total_vitality_regeneration_resistance_rate,
                    SUM(accuracy_rate) AS total_accuracy_rate,
                    SUM(lifesteal_rate) AS total_lifesteal_rate,
                    SUM(shield_strength) AS total_shield_strength,
                    SUM(tenacity) AS total_tenacity,
                    SUM(resistance_rate) AS total_resistance_rate,
                    SUM(combo_rate) AS total_combo_rate,
                    SUM(ignore_combo_rate) AS total_ignore_combo_rate,
                    SUM(combo_damage_rate) AS total_combo_damage_rate,
                    SUM(combo_resistance_rate) AS total_combo_resistance_rate,
                    SUM(stun_rate) AS total_stun_rate,
                    SUM(ignore_stun_rate) AS total_ignore_stun_rate,
                    SUM(reflection_rate) AS total_reflection_rate,
                    SUM(ignore_reflection_rate) AS total_ignore_reflection_rate,
                    SUM(reflection_damage_rate) AS total_reflection_damage_rate,
                    SUM(reflection_resistance_rate) AS total_reflection_resistance_rate,
                    SUM(vital_energy_regeneration_rate) AS total_vital_energy_regeneration_rate,
                    SUM(spirit_energy_regeneration_rate) AS total_spirit_energy_regeneration_rate,
                    SUM(arcane_energy_regeneration_rate) AS total_arcane_energy_regeneration_rate,
                    SUM(damage_to_different_faction_rate) AS total_damage_to_different_faction_rate,
                    SUM(resistance_to_different_faction_rate) AS total_resistance_to_different_faction_rate,
                    SUM(damage_to_same_faction_rate) AS total_damage_to_same_faction_rate,
                    SUM(resistance_to_same_faction_rate) AS total_resistance_to_same_faction_rate,
                    SUM(normal_damage_rate) AS total_normal_damage_rate,
                    SUM(normal_resistance_rate) AS total_normal_resistance_rate,
                    SUM(skill_damage_rate) AS total_skill_damage_rate,
                    SUM(skill_resistance_rate) AS total_skill_resistance_rate,
                    SUM(percent_all_health) AS percent_all_health,
                    SUM(percent_all_physical_attack) AS percent_all_physical_attack,
                    SUM(percent_all_physical_defense) AS percent_all_physical_defense,
                    SUM(percent_all_magical_attack) AS percent_all_magical_attack,
                    SUM(percent_all_magical_defense) AS percent_all_magical_defense,
                    SUM(percent_all_chemical_attack) AS percent_all_chemical_attack,
                    SUM(percent_all_chemical_defense) AS percent_all_chemical_defense,
                    SUM(percent_all_atomic_attack) AS percent_all_atomic_attack,
                    SUM(percent_all_atomic_defense) AS percent_all_atomic_defense,
                    SUM(percent_all_mental_attack) AS percent_all_mental_attack,
                    SUM(percent_all_mental_defense) AS percent_all_mental_defense
                FROM user_card_colonels_Rank 
                WHERE user_id = @user_id AND user_card_colonel_id = @card_id";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_id", cardId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userRank.Power = reader.IsDBNull(reader.GetOrdinal("total_power")) ? 0 : reader.GetDoubleSafe("total_power");
                            userRank.Health = reader.IsDBNull(reader.GetOrdinal("total_health")) ? 0 : reader.GetDoubleSafe("total_health");
                            userRank.VitalEnergy = reader.IsDBNull(reader.GetOrdinal("total_vital_energy")) ? 0 : reader.GetDoubleSafe("total_vital_energy");
                            userRank.SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy")) ? 0 : reader.GetDoubleSafe("total_spirit_energy");
                            userRank.ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy")) ? 0 : reader.GetDoubleSafe("total_arcane_energy");
                            userRank.PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("total_physical_attack")) ? 0 : reader.GetDoubleSafe("total_physical_attack");
                            userRank.PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("total_physical_defense")) ? 0 : reader.GetDoubleSafe("total_physical_defense");
                            userRank.MagicalAttack = reader.IsDBNull(reader.GetOrdinal("total_magical_attack")) ? 0 : reader.GetDoubleSafe("total_magical_attack");
                            userRank.MagicalDefense = reader.IsDBNull(reader.GetOrdinal("total_magical_defense")) ? 0 : reader.GetDoubleSafe("total_magical_defense");
                            userRank.ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("total_chemical_attack")) ? 0 : reader.GetDoubleSafe("total_chemical_attack");
                            userRank.ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("total_chemical_defense")) ? 0 : reader.GetDoubleSafe("total_chemical_defense");
                            userRank.AtomicAttack = reader.IsDBNull(reader.GetOrdinal("total_atomic_attack")) ? 0 : reader.GetDoubleSafe("total_atomic_attack");
                            userRank.AtomicDefense = reader.IsDBNull(reader.GetOrdinal("total_atomic_defense")) ? 0 : reader.GetDoubleSafe("total_atomic_defense");
                            userRank.MentalAttack = reader.IsDBNull(reader.GetOrdinal("total_mental_attack")) ? 0 : reader.GetDoubleSafe("total_mental_attack");
                            userRank.MentalDefense = reader.IsDBNull(reader.GetOrdinal("total_mental_defense")) ? 0 : reader.GetDoubleSafe("total_mental_defense");
                            userRank.Speed = reader.IsDBNull(reader.GetOrdinal("total_speed")) ? 0 : reader.GetDoubleSafe("total_speed");
                            userRank.CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_critical_damage_rate")) ? 0 : reader.GetDoubleSafe("total_critical_damage_rate");
                            userRank.CriticalRate = reader.IsDBNull(reader.GetOrdinal("total_critical_rate")) ? 0 : reader.GetDoubleSafe("total_critical_rate");
                            userRank.CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_critical_resistance_rate");
                            userRank.IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_critical_rate");
                            userRank.PenetrationRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_rate");
                            userRank.PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_resistance_rate");
                            userRank.EvasionRate = reader.IsDBNull(reader.GetOrdinal("total_evasion_rate")) ? 0 : reader.GetDoubleSafe("total_evasion_rate");
                            userRank.DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_damage_absorption_rate");
                            userRank.IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_damage_absorption_rate");
                            userRank.AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("total_absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("total_absorbed_damage_rate");
                            userRank.VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_rate");
                            userRank.VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_resistance_rate");
                            userRank.AccuracyRate = reader.IsDBNull(reader.GetOrdinal("total_accuracy_rate")) ? 0 : reader.GetDoubleSafe("total_accuracy_rate");
                            userRank.LifestealRate = reader.IsDBNull(reader.GetOrdinal("total_lifesteal_rate")) ? 0 : reader.GetDoubleSafe("total_lifesteal_rate");
                            userRank.ShieldStrength = reader.IsDBNull(reader.GetOrdinal("total_shield_strength")) ? 0 : reader.GetDoubleSafe("total_shield_strength");
                            userRank.Tenacity = reader.IsDBNull(reader.GetOrdinal("total_tenacity")) ? 0 : reader.GetDoubleSafe("total_tenacity");
                            userRank.ResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_rate");
                            userRank.ComboRate = reader.IsDBNull(reader.GetOrdinal("total_combo_rate")) ? 0 : reader.GetDoubleSafe("total_combo_rate");
                            userRank.IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_combo_rate");
                            userRank.ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("total_combo_damage_rate")) ? 0 : reader.GetDoubleSafe("total_combo_damage_rate");
                            userRank.ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_combo_resistance_rate");
                            userRank.StunRate = reader.IsDBNull(reader.GetOrdinal("total_stun_rate")) ? 0 : reader.GetDoubleSafe("total_stun_rate");
                            userRank.IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_stun_rate");
                            userRank.ReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_rate");
                            userRank.IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_reflection_rate");
                            userRank.ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_damage_rate");
                            userRank.ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_resistance_rate");
                            userRank.VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vital_energy_regeneration_rate");
                            userRank.SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_spirit_energy_regeneration_rate");
                            userRank.ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_arcane_energy_regeneration_rate");
                            userRank.DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_different_faction_rate");
                            userRank.ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_different_faction_rate");
                            userRank.DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_same_faction_rate");
                            userRank.ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_same_faction_rate");
                            userRank.NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_normal_damage_rate")) ? 0 : reader.GetDoubleSafe("total_normal_damage_rate");
                            userRank.NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_normal_resistance_rate");
                            userRank.SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("total_skill_damage_rate")) ? 0 : reader.GetDoubleSafe("total_skill_damage_rate");
                            userRank.SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_skill_resistance_rate");
                            userRank.PercentAllHealth = reader.IsDBNull(reader.GetOrdinal("percent_all_health")) ? 0 : reader.GetDoubleSafe("percent_all_health");
                            userRank.PercentAllPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_physical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_physical_attack");
                            userRank.PercentAllPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_physical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_physical_defense");
                            userRank.PercentAllMagicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_magical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_magical_attack");
                            userRank.PercentAllMagicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_magical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_magical_defense");
                            userRank.PercentAllChemicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_chemical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_chemical_attack");
                            userRank.PercentAllChemicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_chemical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_chemical_defense");
                            userRank.PercentAllAtomicAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_atomic_attack")) ? 0 : reader.GetDoubleSafe("percent_all_atomic_attack");
                            userRank.PercentAllAtomicDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_atomic_defense")) ? 0 : reader.GetDoubleSafe("percent_all_atomic_defense");
                            userRank.PercentAllMentalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_mental_attack")) ? 0 : reader.GetDoubleSafe("percent_all_mental_attack");
                            userRank.PercentAllMentalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_mental_defense")) ? 0 : reader.GetDoubleSafe("percent_all_mental_defense");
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

        return userRank;
    }
}