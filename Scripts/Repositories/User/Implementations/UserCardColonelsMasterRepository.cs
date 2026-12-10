using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
public class UserCardColonelsMasterRepository : IUserCardColonelsMasterRepository
{
    public async Task<UserMasters> GetUserCardColonelMasterAsync(string userId, string id, string cardId)
    {
        UserMasters userMaster = new UserMasters();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT *
                FROM user_card_colonels_master
                WHERE user_id = @user_id AND master_id = @id AND user_card_colonel_id = @card_id;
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
                            userMaster.Id = reader.GetStringSafe("master_id");
                            userMaster.Level = reader.GetIntSafe("Master_level");
                            userMaster.Power = reader.GetDoubleSafe("power");
                            userMaster.Health = reader.GetDoubleSafe("health");
                            userMaster.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                            userMaster.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                            userMaster.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                            userMaster.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                            userMaster.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                            userMaster.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                            userMaster.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                            userMaster.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                            userMaster.MentalAttack = reader.GetDoubleSafe("mental_attack");
                            userMaster.MentalDefense = reader.GetDoubleSafe("mental_defense");
                            userMaster.Speed = reader.GetDoubleSafe("speed");
                            userMaster.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                            userMaster.CriticalRate = reader.GetDoubleSafe("critical_rate");
                            userMaster.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                            userMaster.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                            userMaster.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                            userMaster.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                            userMaster.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                            userMaster.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                            userMaster.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                            userMaster.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                            userMaster.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                            userMaster.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                            userMaster.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                            userMaster.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                            userMaster.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                            userMaster.Tenacity = reader.GetDoubleSafe("tenacity");
                            userMaster.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                            userMaster.ComboRate = reader.GetDoubleSafe("combo_rate");
                            userMaster.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                            userMaster.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                            userMaster.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                            userMaster.StunRate = reader.GetDoubleSafe("stun_rate");
                            userMaster.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                            userMaster.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                            userMaster.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                            userMaster.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                            userMaster.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                            userMaster.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                            userMaster.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                            userMaster.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                            userMaster.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                            userMaster.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                            userMaster.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                            userMaster.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                            userMaster.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                            userMaster.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                            userMaster.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                            userMaster.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                            userMaster.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                            userMaster.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                            userMaster.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");
                            userMaster.PercentAllHealth = reader.GetDoubleSafe("percent_all_health");
                            userMaster.PercentAllPhysicalAttack = reader.GetDoubleSafe("percent_all_physical_attack");
                            userMaster.PercentAllPhysicalDefense = reader.GetDoubleSafe("percent_all_physical_defense");
                            userMaster.PercentAllMagicalAttack = reader.GetDoubleSafe("percent_all_magical_attack");
                            userMaster.PercentAllMagicalDefense = reader.GetDoubleSafe("percent_all_magical_defense");
                            userMaster.PercentAllChemicalAttack = reader.GetDoubleSafe("percent_all_chemical_attack");
                            userMaster.PercentAllChemicalDefense = reader.GetDoubleSafe("percent_all_chemical_defense");
                            userMaster.PercentAllAtomicAttack = reader.GetDoubleSafe("percent_all_atomic_attack");
                            userMaster.PercentAllAtomicDefense = reader.GetDoubleSafe("percent_all_atomic_defense");
                            userMaster.PercentAllMentalAttack = reader.GetDoubleSafe("percent_all_mental_attack");
                            userMaster.PercentAllMentalDefense = reader.GetDoubleSafe("percent_all_mental_defense");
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

        return userMaster;
    }
    public async Task InsertOrUpdateUserCardColonelMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string checkSQL = @"
                SELECT COUNT(*) 
                FROM user_card_colonels_master 
                WHERE user_id = @user_id AND user_card_colonel_id = @card_id AND master_id = @master_id;
            ";

                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@user_id", userId);
                    checkCommand.Parameters.AddWithValue("@card_id", cardId);
                    checkCommand.Parameters.AddWithValue("@master_id", userMaster.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    if (count > 0)
                    {
                        // UPDATE
                        string updateSQL = @"
                        UPDATE user_card_colonels_master
                        SET Master_level = @Master_level, power = @power, health = @health, 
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
                        WHERE user_id = @user_id AND user_card_colonel_id = @card_id AND master_id = @master_id;
                        ";
                        await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                        {
                            // Thêm tất cả các parameter như cũ
                            updateCommand.Parameters.AddWithValue("@user_id", userId);
                            updateCommand.Parameters.AddWithValue("@card_id", cardId);
                            updateCommand.Parameters.AddWithValue("@master_id", userMaster.Id);
                            updateCommand.Parameters.AddWithValue("@Master_level", userMaster.Level);
                            updateCommand.Parameters.AddWithValue("@power", userMaster.Power);
                            updateCommand.Parameters.AddWithValue("@health", userMaster.Health);
                            updateCommand.Parameters.AddWithValue("@physical_attack", userMaster.PhysicalAttack);
                            updateCommand.Parameters.AddWithValue("@physical_defense", userMaster.PhysicalDefense);
                            updateCommand.Parameters.AddWithValue("@magical_attack", userMaster.MagicalAttack);
                            updateCommand.Parameters.AddWithValue("@magical_defense", userMaster.MagicalDefense);
                            updateCommand.Parameters.AddWithValue("@chemical_attack", userMaster.ChemicalAttack);
                            updateCommand.Parameters.AddWithValue("@chemical_defense", userMaster.ChemicalDefense);
                            updateCommand.Parameters.AddWithValue("@atomic_attack", userMaster.AtomicAttack);
                            updateCommand.Parameters.AddWithValue("@atomic_defense", userMaster.AtomicDefense);
                            updateCommand.Parameters.AddWithValue("@mental_attack", userMaster.MentalAttack);
                            updateCommand.Parameters.AddWithValue("@mental_defense", userMaster.MentalDefense);
                            updateCommand.Parameters.AddWithValue("@speed", userMaster.Speed);
                            updateCommand.Parameters.AddWithValue("@critical_damage_rate", userMaster.CriticalDamageRate);
                            updateCommand.Parameters.AddWithValue("@critical_rate", userMaster.CriticalRate);
                            updateCommand.Parameters.AddWithValue("@critical_resistance_rate", userMaster.CriticalResistanceRate);
                            updateCommand.Parameters.AddWithValue("@ignore_critical_rate", userMaster.IgnoreCriticalRate);
                            updateCommand.Parameters.AddWithValue("@penetration_rate", userMaster.PenetrationRate);
                            updateCommand.Parameters.AddWithValue("@penetration_resistance_rate", userMaster.PenetrationResistanceRate);
                            updateCommand.Parameters.AddWithValue("@evasion_rate", userMaster.EvasionRate);
                            updateCommand.Parameters.AddWithValue("@damage_absorption_rate", userMaster.DamageAbsorptionRate);
                            updateCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", userMaster.IgnoreDamageAbsorptionRate);
                            updateCommand.Parameters.AddWithValue("@absorbed_damage_rate", userMaster.AbsorbedDamageRate);
                            updateCommand.Parameters.AddWithValue("@vitality_regeneration_rate", userMaster.VitalityRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userMaster.VitalityRegenerationResistanceRate);
                            updateCommand.Parameters.AddWithValue("@accuracy_rate", userMaster.AccuracyRate);
                            updateCommand.Parameters.AddWithValue("@lifesteal_rate", userMaster.LifestealRate);
                            updateCommand.Parameters.AddWithValue("@shield_strength", userMaster.ShieldStrength);
                            updateCommand.Parameters.AddWithValue("@tenacity", userMaster.Tenacity);
                            updateCommand.Parameters.AddWithValue("@resistance_rate", userMaster.ResistanceRate);
                            updateCommand.Parameters.AddWithValue("@combo_rate", userMaster.ComboRate);
                            updateCommand.Parameters.AddWithValue("@ignore_combo_rate", userMaster.IgnoreComboRate);
                            updateCommand.Parameters.AddWithValue("@combo_damage_rate", userMaster.ComboDamageRate);
                            updateCommand.Parameters.AddWithValue("@combo_resistance_rate", userMaster.ComboResistanceRate);
                            updateCommand.Parameters.AddWithValue("@stun_rate", userMaster.StunRate);
                            updateCommand.Parameters.AddWithValue("@ignore_stun_rate", userMaster.IgnoreStunRate);
                            updateCommand.Parameters.AddWithValue("@reflection_rate", userMaster.ReflectionRate);
                            updateCommand.Parameters.AddWithValue("@ignore_reflection_rate", userMaster.IgnoreReflectionRate);
                            updateCommand.Parameters.AddWithValue("@reflection_damage_rate", userMaster.ReflectionDamageRate);
                            updateCommand.Parameters.AddWithValue("@reflection_resistance_rate", userMaster.ReflectionResistanceRate);
                            updateCommand.Parameters.AddWithValue("@vital_energy", userMaster.VitalEnergy);
                            updateCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", userMaster.VitalEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@spirit_energy", userMaster.SpiritEnergy);
                            updateCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userMaster.SpiritEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@arcane_energy", userMaster.ArcaneEnergy);
                            updateCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userMaster.ArcaneEnergyRegenerationRate);
                            updateCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", userMaster.DamageToDifferentFactionRate);
                            updateCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", userMaster.ResistanceToDifferentFactionRate);
                            updateCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", userMaster.DamageToSameFactionRate);
                            updateCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", userMaster.ResistanceToSameFactionRate);
                            updateCommand.Parameters.AddWithValue("@normal_damage_rate", userMaster.NormalDamageRate);
                            updateCommand.Parameters.AddWithValue("@normal_resistance_rate", userMaster.NormalResistanceRate);
                            updateCommand.Parameters.AddWithValue("@skill_damage_rate", userMaster.SkillDamageRate);
                            updateCommand.Parameters.AddWithValue("@skill_resistance_rate", userMaster.SkillResistanceRate);
                            updateCommand.Parameters.AddWithValue("@percent_all_health", userMaster.PercentAllHealth);
                            updateCommand.Parameters.AddWithValue("@percent_all_physical_attack", userMaster.PercentAllPhysicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_physical_defense", userMaster.PercentAllPhysicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_magical_attack", userMaster.PercentAllMagicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_magical_defense", userMaster.PercentAllMagicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_chemical_attack", userMaster.PercentAllChemicalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_chemical_defense", userMaster.PercentAllChemicalDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_atomic_attack", userMaster.PercentAllAtomicAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_atomic_defense", userMaster.PercentAllAtomicDefense);
                            updateCommand.Parameters.AddWithValue("@percent_all_mental_attack", userMaster.PercentAllMentalAttack);
                            updateCommand.Parameters.AddWithValue("@percent_all_mental_defense", userMaster.PercentAllMentalDefense);

                            await updateCommand.ExecuteNonQueryAsync();
                        }
                    }
                    else
                    {
                        // INSERT
                        string insertSQL = @"
                        INSERT INTO user_card_colonels_master 
                        (
                            user_id, user_card_colonel_id, master_id, Master_level, 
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
                            @user_id, @card_id, @master_id, @Master_level, 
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
                            insertCommand.Parameters.AddWithValue("@master_id", userMaster.Id);
                            insertCommand.Parameters.AddWithValue("@Master_level", userMaster.Level == 0 ? 1 : userMaster.Level);
                            insertCommand.Parameters.AddWithValue("@power", userMaster.Power);
                            insertCommand.Parameters.AddWithValue("@health", userMaster.Health);
                            insertCommand.Parameters.AddWithValue("@physical_attack", userMaster.PhysicalAttack);
                            insertCommand.Parameters.AddWithValue("@physical_defense", userMaster.PhysicalDefense);
                            insertCommand.Parameters.AddWithValue("@magical_attack", userMaster.MagicalAttack);
                            insertCommand.Parameters.AddWithValue("@magical_defense", userMaster.MagicalDefense);
                            insertCommand.Parameters.AddWithValue("@chemical_attack", userMaster.ChemicalAttack);
                            insertCommand.Parameters.AddWithValue("@chemical_defense", userMaster.ChemicalDefense);
                            insertCommand.Parameters.AddWithValue("@atomic_attack", userMaster.AtomicAttack);
                            insertCommand.Parameters.AddWithValue("@atomic_defense", userMaster.AtomicDefense);
                            insertCommand.Parameters.AddWithValue("@mental_attack", userMaster.MentalAttack);
                            insertCommand.Parameters.AddWithValue("@mental_defense", userMaster.MentalDefense);
                            insertCommand.Parameters.AddWithValue("@speed", userMaster.Speed);
                            insertCommand.Parameters.AddWithValue("@critical_damage_rate", userMaster.CriticalDamageRate);
                            insertCommand.Parameters.AddWithValue("@critical_rate", userMaster.CriticalRate);
                            insertCommand.Parameters.AddWithValue("@critical_resistance_rate", userMaster.CriticalResistanceRate);
                            insertCommand.Parameters.AddWithValue("@ignore_critical_rate", userMaster.IgnoreCriticalRate);
                            insertCommand.Parameters.AddWithValue("@penetration_rate", userMaster.PenetrationRate);
                            insertCommand.Parameters.AddWithValue("@penetration_resistance_rate", userMaster.PenetrationResistanceRate);
                            insertCommand.Parameters.AddWithValue("@evasion_rate", userMaster.EvasionRate);
                            insertCommand.Parameters.AddWithValue("@damage_absorption_rate", userMaster.DamageAbsorptionRate);
                            insertCommand.Parameters.AddWithValue("@ignore_damage_absorption_rate", userMaster.IgnoreDamageAbsorptionRate);
                            insertCommand.Parameters.AddWithValue("@absorbed_damage_rate", userMaster.AbsorbedDamageRate);
                            insertCommand.Parameters.AddWithValue("@vitality_regeneration_rate", userMaster.VitalityRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", userMaster.VitalityRegenerationResistanceRate);
                            insertCommand.Parameters.AddWithValue("@accuracy_rate", userMaster.AccuracyRate);
                            insertCommand.Parameters.AddWithValue("@lifesteal_rate", userMaster.LifestealRate);
                            insertCommand.Parameters.AddWithValue("@shield_strength", userMaster.ShieldStrength);
                            insertCommand.Parameters.AddWithValue("@tenacity", userMaster.Tenacity);
                            insertCommand.Parameters.AddWithValue("@resistance_rate", userMaster.ResistanceRate);
                            insertCommand.Parameters.AddWithValue("@combo_rate", userMaster.ComboRate);
                            insertCommand.Parameters.AddWithValue("@ignore_combo_rate", userMaster.IgnoreComboRate);
                            insertCommand.Parameters.AddWithValue("@combo_damage_rate", userMaster.ComboDamageRate);
                            insertCommand.Parameters.AddWithValue("@combo_resistance_rate", userMaster.ComboResistanceRate);
                            insertCommand.Parameters.AddWithValue("@stun_rate", userMaster.StunRate);
                            insertCommand.Parameters.AddWithValue("@ignore_stun_rate", userMaster.IgnoreStunRate);
                            insertCommand.Parameters.AddWithValue("@reflection_rate", userMaster.ReflectionRate);
                            insertCommand.Parameters.AddWithValue("@ignore_reflection_rate", userMaster.IgnoreReflectionRate);
                            insertCommand.Parameters.AddWithValue("@reflection_damage_rate", userMaster.ReflectionDamageRate);
                            insertCommand.Parameters.AddWithValue("@reflection_resistance_rate", userMaster.ReflectionResistanceRate);
                            insertCommand.Parameters.AddWithValue("@vital_energy", userMaster.VitalEnergy);
                            insertCommand.Parameters.AddWithValue("@vital_energy_regeneration_rate", userMaster.VitalEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@spirit_energy", userMaster.SpiritEnergy);
                            insertCommand.Parameters.AddWithValue("@spirit_energy_regeneration_rate", userMaster.SpiritEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@arcane_energy", userMaster.ArcaneEnergy);
                            insertCommand.Parameters.AddWithValue("@arcane_energy_regeneration_rate", userMaster.ArcaneEnergyRegenerationRate);
                            insertCommand.Parameters.AddWithValue("@damage_to_different_faction_rate", userMaster.DamageToDifferentFactionRate);
                            insertCommand.Parameters.AddWithValue("@resistance_to_different_faction_rate", userMaster.ResistanceToDifferentFactionRate);
                            insertCommand.Parameters.AddWithValue("@damage_to_same_faction_rate", userMaster.DamageToSameFactionRate);
                            insertCommand.Parameters.AddWithValue("@resistance_to_same_faction_rate", userMaster.ResistanceToSameFactionRate);
                            insertCommand.Parameters.AddWithValue("@normal_damage_rate", userMaster.NormalDamageRate);
                            insertCommand.Parameters.AddWithValue("@normal_resistance_rate", userMaster.NormalResistanceRate);
                            insertCommand.Parameters.AddWithValue("@skill_damage_rate", userMaster.SkillDamageRate);
                            insertCommand.Parameters.AddWithValue("@skill_resistance_rate", userMaster.SkillResistanceRate);
                            insertCommand.Parameters.AddWithValue("@percent_all_health", userMaster.PercentAllHealth);
                            insertCommand.Parameters.AddWithValue("@percent_all_physical_attack", userMaster.PercentAllPhysicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_physical_defense", userMaster.PercentAllPhysicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_magical_attack", userMaster.PercentAllMagicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_magical_defense", userMaster.PercentAllMagicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_chemical_attack", userMaster.PercentAllChemicalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_chemical_defense", userMaster.PercentAllChemicalDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_atomic_attack", userMaster.PercentAllAtomicAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_atomic_defense", userMaster.PercentAllAtomicDefense);
                            insertCommand.Parameters.AddWithValue("@percent_all_mental_attack", userMaster.PercentAllMentalAttack);
                            insertCommand.Parameters.AddWithValue("@percent_all_mental_defense", userMaster.PercentAllMentalDefense);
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
    public async Task<UserMasters> GetSumUserCardColonelsMasterAsync(string userId, string cardId)
    {
        UserMasters userMaster = new UserMasters();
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
                FROM user_card_colonels_master 
                WHERE user_id = @user_id AND user_card_colonel_id = @card_id";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_id", cardId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            userMaster.Power = reader.IsDBNull(reader.GetOrdinal("total_power")) ? 0 : reader.GetDoubleSafe("total_power");
                            userMaster.Health = reader.IsDBNull(reader.GetOrdinal("total_health")) ? 0 : reader.GetDoubleSafe("total_health");
                            userMaster.VitalEnergy = reader.IsDBNull(reader.GetOrdinal("total_vital_energy")) ? 0 : reader.GetDoubleSafe("total_vital_energy");
                            userMaster.SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy")) ? 0 : reader.GetDoubleSafe("total_spirit_energy");
                            userMaster.ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy")) ? 0 : reader.GetDoubleSafe("total_arcane_energy");
                            userMaster.PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("total_physical_attack")) ? 0 : reader.GetDoubleSafe("total_physical_attack");
                            userMaster.PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("total_physical_defense")) ? 0 : reader.GetDoubleSafe("total_physical_defense");
                            userMaster.MagicalAttack = reader.IsDBNull(reader.GetOrdinal("total_magical_attack")) ? 0 : reader.GetDoubleSafe("total_magical_attack");
                            userMaster.MagicalDefense = reader.IsDBNull(reader.GetOrdinal("total_magical_defense")) ? 0 : reader.GetDoubleSafe("total_magical_defense");
                            userMaster.ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("total_chemical_attack")) ? 0 : reader.GetDoubleSafe("total_chemical_attack");
                            userMaster.ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("total_chemical_defense")) ? 0 : reader.GetDoubleSafe("total_chemical_defense");
                            userMaster.AtomicAttack = reader.IsDBNull(reader.GetOrdinal("total_atomic_attack")) ? 0 : reader.GetDoubleSafe("total_atomic_attack");
                            userMaster.AtomicDefense = reader.IsDBNull(reader.GetOrdinal("total_atomic_defense")) ? 0 : reader.GetDoubleSafe("total_atomic_defense");
                            userMaster.MentalAttack = reader.IsDBNull(reader.GetOrdinal("total_mental_attack")) ? 0 : reader.GetDoubleSafe("total_mental_attack");
                            userMaster.MentalDefense = reader.IsDBNull(reader.GetOrdinal("total_mental_defense")) ? 0 : reader.GetDoubleSafe("total_mental_defense");
                            userMaster.Speed = reader.IsDBNull(reader.GetOrdinal("total_speed")) ? 0 : reader.GetDoubleSafe("total_speed");
                            userMaster.CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_critical_damage_rate")) ? 0 : reader.GetDoubleSafe("total_critical_damage_rate");
                            userMaster.CriticalRate = reader.IsDBNull(reader.GetOrdinal("total_critical_rate")) ? 0 : reader.GetDoubleSafe("total_critical_rate");
                            userMaster.CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_critical_resistance_rate");
                            userMaster.IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_critical_rate");
                            userMaster.PenetrationRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_rate");
                            userMaster.PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_penetration_resistance_rate");
                            userMaster.EvasionRate = reader.IsDBNull(reader.GetOrdinal("total_evasion_rate")) ? 0 : reader.GetDoubleSafe("total_evasion_rate");
                            userMaster.DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_damage_absorption_rate");
                            userMaster.IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_damage_absorption_rate");
                            userMaster.AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("total_absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("total_absorbed_damage_rate");
                            userMaster.VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_rate");
                            userMaster.VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_vitality_regeneration_resistance_rate");
                            userMaster.AccuracyRate = reader.IsDBNull(reader.GetOrdinal("total_accuracy_rate")) ? 0 : reader.GetDoubleSafe("total_accuracy_rate");
                            userMaster.LifestealRate = reader.IsDBNull(reader.GetOrdinal("total_lifesteal_rate")) ? 0 : reader.GetDoubleSafe("total_lifesteal_rate");
                            userMaster.ShieldStrength = reader.IsDBNull(reader.GetOrdinal("total_shield_strength")) ? 0 : reader.GetDoubleSafe("total_shield_strength");
                            userMaster.Tenacity = reader.IsDBNull(reader.GetOrdinal("total_tenacity")) ? 0 : reader.GetDoubleSafe("total_tenacity");
                            userMaster.ResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_rate");
                            userMaster.ComboRate = reader.IsDBNull(reader.GetOrdinal("total_combo_rate")) ? 0 : reader.GetDoubleSafe("total_combo_rate");
                            userMaster.IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_combo_rate");
                            userMaster.ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("total_combo_damage_rate")) ? 0 : reader.GetDoubleSafe("total_combo_damage_rate");
                            userMaster.ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_combo_resistance_rate");
                            userMaster.StunRate = reader.IsDBNull(reader.GetOrdinal("total_stun_rate")) ? 0 : reader.GetDoubleSafe("total_stun_rate");
                            userMaster.IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_stun_rate");
                            userMaster.ReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_rate");
                            userMaster.IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("total_ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("total_ignore_reflection_rate");
                            userMaster.ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_damage_rate");
                            userMaster.ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_reflection_resistance_rate");
                            userMaster.VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_vital_energy_regeneration_rate");
                            userMaster.SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_spirit_energy_regeneration_rate");
                            userMaster.ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("total_arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("total_arcane_energy_regeneration_rate");
                            userMaster.DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_different_faction_rate");
                            userMaster.ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_different_faction_rate");
                            userMaster.DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_damage_to_same_faction_rate");
                            userMaster.ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("total_resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("total_resistance_to_same_faction_rate");
                            userMaster.NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("total_normal_damage_rate")) ? 0 : reader.GetDoubleSafe("total_normal_damage_rate");
                            userMaster.NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_normal_resistance_rate");
                            userMaster.SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("total_skill_damage_rate")) ? 0 : reader.GetDoubleSafe("total_skill_damage_rate");
                            userMaster.SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("total_skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("total_skill_resistance_rate");
                            userMaster.PercentAllHealth = reader.IsDBNull(reader.GetOrdinal("percent_all_health")) ? 0 : reader.GetDoubleSafe("percent_all_health");
                            userMaster.PercentAllPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_physical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_physical_attack");
                            userMaster.PercentAllPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_physical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_physical_defense");
                            userMaster.PercentAllMagicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_magical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_magical_attack");
                            userMaster.PercentAllMagicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_magical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_magical_defense");
                            userMaster.PercentAllChemicalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_chemical_attack")) ? 0 : reader.GetDoubleSafe("percent_all_chemical_attack");
                            userMaster.PercentAllChemicalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_chemical_defense")) ? 0 : reader.GetDoubleSafe("percent_all_chemical_defense");
                            userMaster.PercentAllAtomicAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_atomic_attack")) ? 0 : reader.GetDoubleSafe("percent_all_atomic_attack");
                            userMaster.PercentAllAtomicDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_atomic_defense")) ? 0 : reader.GetDoubleSafe("percent_all_atomic_defense");
                            userMaster.PercentAllMentalAttack = reader.IsDBNull(reader.GetOrdinal("percent_all_mental_attack")) ? 0 : reader.GetDoubleSafe("percent_all_mental_attack");
                            userMaster.PercentAllMentalDefense = reader.IsDBNull(reader.GetOrdinal("percent_all_mental_defense")) ? 0 : reader.GetDoubleSafe("percent_all_mental_defense");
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

        return userMaster;
    }
}