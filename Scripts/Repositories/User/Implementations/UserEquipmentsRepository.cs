using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;

public class UserEquipmentsRepository : IUserEquipmentsRepository
{
    public async Task<List<Equipments>> GetUserEquipmentsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    ue.quantity,
                    e.*,
                    
                    -- Bổ sung Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @userId";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += @"LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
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
                    selectCommand.Parameters.AddWithValue("@limit", pageSize);
                    selectCommand.Parameters.AddWithValue("@offset", offset);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Quality = reader.GetDoubleSafe("quality"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),

                                BaseStats = new BaseStats
                                {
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
                                }
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetUserAllEquipmentsAsync(string userId)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    
                    -- Bổ sung Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @userId";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Quality = reader.GetDoubleSafe("quality"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),

                                BaseStats = new BaseStats
                                {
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
                                }
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<int> GetUserEquipmentsCountAsync(string userId, string search, string type, string rare)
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
                FROM Equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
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
    public async Task<Equipments> GetUserEquipmentsByIdAsync(string userId, string Id)
    {
        Equipments equipment = new Equipments();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT uc.equipment_id,
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_equipments uc
                INNER JOIN Equipments e ON uc.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON uc.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON uc.equipment_id = au.user_equipment_id
                WHERE uc.equipment_id = @id AND uc.user_id = @user_id";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@id", Id);
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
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

                                BaseStats = new BaseStats
                                {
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
                                }
                            };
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

        return equipment;
    }
    public async Task<DatabaseResponseResultDTO<Equipments>> InsertOrUpdateUserEquipmentAsync(string userId, Equipments equipment)
    {
        string sql = @"
        INSERT INTO user_equipments (
            user_id, equipment_id, rare, level, experience, star, quality, block, quantity,
            power, health, physical_attack, physical_defense, magical_attack, magical_defense,
            chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
            speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
            penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate, 
            ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate, 
            vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength, tenacity,
            resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
            stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate, reflection_damage_rate,
            reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
            resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
            normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
            special_health, special_physical_attack, special_physical_defense, special_magical_attack,
            special_magical_defense, special_chemical_attack, special_chemical_defense, special_atomic_attack,
            special_atomic_defense, special_mental_attack, special_mental_defense, special_speed
        ) VALUES (
            @user_id, @equipment_id, @rare, @level, @experience, @star, @quality, @block, @quantity,
            @power, @health, @physical_attack, @physical_defense, @magical_attack, @magical_defense,
            @chemical_attack, @chemical_defense, @atomic_attack, @atomic_defense, @mental_attack, @mental_defense,
            @speed, @critical_damage_rate, @critical_rate, @critical_resistance_rate, @ignore_critical_rate,
            @penetration_rate, @penetration_resistance_rate, @evasion_rate, @damage_absorption_rate, 
            @ignore_damage_absorption_rate, @absorbed_damage_rate, @vitality_regeneration_rate, 
            @vitality_regeneration_resistance_rate, @accuracy_rate, @lifesteal_rate, @shield_strength, @tenacity,
            @resistance_rate, @combo_rate, @ignore_combo_rate, @combo_damage_rate, @combo_resistance_rate,
            @stun_rate, @ignore_stun_rate, @reflection_rate, @ignore_reflection_rate, @reflection_damage_rate,
            @reflection_resistance_rate, @vital_energy, @vital_energy_regeneration_rate, @spirit_energy, @spirit_energy_regeneration_rate, @arcane_energy, @arcane_energy_regeneration_rate, @damage_to_different_faction_rate,
            @resistance_to_different_faction_rate, @damage_to_same_faction_rate, @resistance_to_same_faction_rate,
            @normal_damage_rate, @normal_resistance_rate, @skill_damage_rate, @skill_resistance_rate,
            @special_health, @special_physical_attack, @special_physical_defense, @special_magical_attack,
            @special_magical_defense, @special_chemical_attack, @special_chemical_defense, @special_atomic_attack,
            @special_atomic_defense, @special_mental_attack, @special_mental_defense, @special_speed
        )
        ON DUPLICATE KEY UPDATE 
            quantity = quantity + VALUES(quantity);";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var command = new MySqlCommand(sql, connection);

            // Map các parameters
            command.Parameters.AddWithValue("@user_id", userId);
            command.Parameters.AddWithValue("@equipment_id", equipment.Id);
            command.Parameters.AddWithValue("@rare", equipment.Rarity);
            command.Parameters.AddWithValue("@level", 0);
            command.Parameters.AddWithValue("@experience", 0);
            command.Parameters.AddWithValue("@star", 0);
            command.Parameters.AddWithValue("@quality", QualityEvaluatorHelper.CheckQuality(equipment.Rarity));
            command.Parameters.AddWithValue("@block", false);
            command.Parameters.AddWithValue("@quantity", equipment.Quantity);
            command.Parameters.AddWithValue("@power", equipment.Power);
            command.Parameters.AddWithValue("@health", equipment.Health);
            command.Parameters.AddWithValue("@physical_attack", equipment.PhysicalAttack);
            command.Parameters.AddWithValue("@physical_defense", equipment.PhysicalDefense);
            command.Parameters.AddWithValue("@magical_attack", equipment.MagicalAttack);
            command.Parameters.AddWithValue("@magical_defense", equipment.MagicalDefense);
            command.Parameters.AddWithValue("@chemical_attack", equipment.ChemicalAttack);
            command.Parameters.AddWithValue("@chemical_defense", equipment.ChemicalDefense);
            command.Parameters.AddWithValue("@atomic_attack", equipment.AtomicAttack);
            command.Parameters.AddWithValue("@atomic_defense", equipment.AtomicDefense);
            command.Parameters.AddWithValue("@mental_attack", equipment.MentalAttack);
            command.Parameters.AddWithValue("@mental_defense", equipment.MentalDefense);
            command.Parameters.AddWithValue("@speed", equipment.Speed);
            command.Parameters.AddWithValue("@critical_damage_rate", equipment.CriticalDamageRate);
            command.Parameters.AddWithValue("@critical_rate", equipment.CriticalRate);
            command.Parameters.AddWithValue("@critical_resistance_rate", equipment.CriticalResistanceRate);
            command.Parameters.AddWithValue("@ignore_critical_rate", equipment.IgnoreCriticalRate);
            command.Parameters.AddWithValue("@penetration_rate", equipment.PenetrationRate);
            command.Parameters.AddWithValue("@penetration_resistance_rate", equipment.PenetrationResistanceRate);
            command.Parameters.AddWithValue("@evasion_rate", equipment.EvasionRate);
            command.Parameters.AddWithValue("@damage_absorption_rate", equipment.DamageAbsorptionRate);
            command.Parameters.AddWithValue("@ignore_damage_absorption_rate", equipment.IgnoreDamageAbsorptionRate);
            command.Parameters.AddWithValue("@absorbed_damage_rate", equipment.AbsorbedDamageRate);
            command.Parameters.AddWithValue("@vitality_regeneration_rate", equipment.VitalityRegenerationRate);
            command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", equipment.VitalityRegenerationResistanceRate);
            command.Parameters.AddWithValue("@accuracy_rate", equipment.AccuracyRate);
            command.Parameters.AddWithValue("@lifesteal_rate", equipment.LifestealRate);
            command.Parameters.AddWithValue("@shield_strength", equipment.ShieldStrength);
            command.Parameters.AddWithValue("@tenacity", equipment.Tenacity);
            command.Parameters.AddWithValue("@resistance_rate", equipment.ResistanceRate);
            command.Parameters.AddWithValue("@combo_rate", equipment.ComboRate);
            command.Parameters.AddWithValue("@ignore_combo_rate", equipment.IgnoreComboRate);
            command.Parameters.AddWithValue("@combo_damage_rate", equipment.ComboDamageRate);
            command.Parameters.AddWithValue("@combo_resistance_rate", equipment.ComboResistanceRate);
            command.Parameters.AddWithValue("@stun_rate", equipment.StunRate);
            command.Parameters.AddWithValue("@ignore_stun_rate", equipment.IgnoreStunRate);
            command.Parameters.AddWithValue("@reflection_rate", equipment.ReflectionRate);
            command.Parameters.AddWithValue("@ignore_reflection_rate", equipment.IgnoreReflectionRate);
            command.Parameters.AddWithValue("@reflection_damage_rate", equipment.ReflectionDamageRate);
            command.Parameters.AddWithValue("@reflection_resistance_rate", equipment.ReflectionResistanceRate);
            command.Parameters.AddWithValue("@vital_energy", equipment.VitalEnergy);
            command.Parameters.AddWithValue("@vital_energy_regeneration_rate", equipment.VitalEnergyRegenerationRate);
            command.Parameters.AddWithValue("@spirit_energy", equipment.SpiritEnergy);
            command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", equipment.SpiritEnergyRegenerationRate);
            command.Parameters.AddWithValue("@arcane_energy", equipment.ArcaneEnergy);
            command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", equipment.ArcaneEnergyRegenerationRate);
            command.Parameters.AddWithValue("@damage_to_different_faction_rate", equipment.DamageToDifferentFactionRate);
            command.Parameters.AddWithValue("@resistance_to_different_faction_rate", equipment.ResistanceToDifferentFactionRate);
            command.Parameters.AddWithValue("@damage_to_same_faction_rate", equipment.DamageToSameFactionRate);
            command.Parameters.AddWithValue("@resistance_to_same_faction_rate", equipment.ResistanceToSameFactionRate);
            command.Parameters.AddWithValue("@normal_damage_rate", equipment.NormalDamageRate);
            command.Parameters.AddWithValue("@normal_resistance_rate", equipment.NormalResistanceRate);
            command.Parameters.AddWithValue("@skill_damage_rate", equipment.SkillDamageRate);
            command.Parameters.AddWithValue("@skill_resistance_rate", equipment.SkillResistanceRate);
            command.Parameters.AddWithValue("@special_health", equipment.SpecialHealth);
            command.Parameters.AddWithValue("@special_physical_attack", equipment.SpecialPhysicalAttack);
            command.Parameters.AddWithValue("@special_physical_defense", equipment.SpecialPhysicalDefense);
            command.Parameters.AddWithValue("@special_magical_attack", equipment.SpecialMagicalAttack);
            command.Parameters.AddWithValue("@special_magical_defense", equipment.SpecialMagicalDefense);
            command.Parameters.AddWithValue("@special_chemical_attack", equipment.SpecialChemicalAttack);
            command.Parameters.AddWithValue("@special_chemical_defense", equipment.SpecialChemicalDefense);
            command.Parameters.AddWithValue("@special_atomic_attack", equipment.SpecialAtomicAttack);
            command.Parameters.AddWithValue("@special_atomic_defense", equipment.SpecialAtomicDefense);
            command.Parameters.AddWithValue("@special_mental_attack", equipment.SpecialMentalAttack);
            command.Parameters.AddWithValue("@special_mental_defense", equipment.SpecialMentalDefense);
            command.Parameters.AddWithValue("@special_speed", equipment.SpecialSpeed);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            // Xác định loại thao tác dựa vào rowsAffected
            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<Equipments>.Inserted(equipment);
            }
            else if (rowsAffected == 2 || rowsAffected == 0)
            {
                return DatabaseResponseResultDTO<Equipments>.Updated(equipment);
            }

            return DatabaseResponseResultDTO<Equipments>.Failure();
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"[DB Error] {ex.Message}");
            return DatabaseResponseResultDTO<Equipments>.Failure($"Lỗi Database: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Equipments>>> InsertOrUpdateUserEquipmentsBatchAsync(string userId, List<(Equipments data, double quantity)> list)
    {
        if (list == null || list.Count == 0)
        {
            return new DatabaseResponseResultDTO<BatchOperationResultDTO<Equipments>>
            {
                Data = new BatchOperationResultDTO<Equipments>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. Query lấy TOÀN BỘ equipment_id hiện có của User
            var existingIds = new HashSet<string>();
            string checkSql = "SELECT equipment_id FROM user_equipments WHERE user_id = @user_id;";

            await using (var checkCmd = new MySqlCommand(checkSql, connection))
            {
                checkCmd.Parameters.AddWithValue("@user_id", userId);
                await using var reader = await checkCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    existingIds.Add(reader.GetString(0));
                }
            }

            // 2. Phân loại Equipments vào DTO trong RAM
            var batchResult = new BatchOperationResultDTO<Equipments>();
            foreach (var item in list)
            {
                if (existingIds.Contains(item.data.Id))
                {
                    batchResult.UpdatedItems.Add(item.data);
                }
                else
                {
                    batchResult.InsertedItems.Add(item.data);
                }
            }

            // 3. Thực hiện Bulk Insert/Update
            await using var transaction = await connection.BeginTransactionAsync();

            // Kích thước batch 100 để an toàn về giới hạn Parameter của MySQL (mỗi item có >70 cols)
            int batchSize = 300;

            for (int i = 0; i < list.Count; i += batchSize)
            {
                var batch = list.Skip(i).Take(batchSize).ToList();

                var stringBuilder = new System.Text.StringBuilder();
                var parameters = new List<MySqlParameter>();

                stringBuilder.Append(@"
            INSERT INTO user_equipments (
                user_id, equipment_id, rare, level, experience, star, quality, block, quantity,
                power, health, physical_attack, physical_defense, magical_attack, magical_defense,
                chemical_attack, chemical_defense, atomic_attack, atomic_defense, mental_attack, mental_defense,
                speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
                penetration_rate, penetration_resistance_rate, evasion_rate, damage_absorption_rate,
                ignore_damage_absorption_rate, absorbed_damage_rate, vitality_regeneration_rate,
                vitality_regeneration_resistance_rate, accuracy_rate, lifesteal_rate, shield_strength, tenacity,
                resistance_rate, combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
                stun_rate, ignore_stun_rate, reflection_rate, ignore_reflection_rate, reflection_damage_rate,
                reflection_resistance_rate, vital_energy, vital_energy_regeneration_rate, spirit_energy, spirit_energy_regeneration_rate, arcane_energy, arcane_energy_regeneration_rate, damage_to_different_faction_rate,
                resistance_to_different_faction_rate, damage_to_same_faction_rate, resistance_to_same_faction_rate,
                normal_damage_rate, normal_resistance_rate, skill_damage_rate, skill_resistance_rate,
                special_health, special_physical_attack, special_physical_defense, special_magical_attack,
                special_magical_defense, special_chemical_attack, special_chemical_defense, special_atomic_attack,
                special_atomic_defense, special_mental_attack, special_mental_defense, special_speed
            ) VALUES ");

                for (int j = 0; j < batch.Count; j++)
                {
                    var item = batch[j];
                    var e = item.data;

                    stringBuilder.Append($@"
                (@user_id, @equipment_id_{j}, @rare_{j}, 0, 0, 0, @quality_{j}, 0, @quantity_{j},
                @power_{j}, @health_{j}, @physical_attack_{j}, @physical_defense_{j}, @magical_attack_{j}, @magical_defense_{j},
                @chemical_attack_{j}, @chemical_defense_{j}, @atomic_attack_{j}, @atomic_defense_{j}, @mental_attack_{j}, @mental_defense_{j},
                @speed_{j}, @critical_damage_rate_{j}, @critical_rate_{j}, @critical_resistance_rate_{j}, @ignore_critical_rate_{j},
                @penetration_rate_{j}, @penetration_resistance_rate_{j}, @evasion_rate_{j}, @damage_absorption_rate_{j},
                @ignore_damage_absorption_rate_{j}, @absorbed_damage_rate_{j}, @vitality_regeneration_rate_{j},
                @vitality_regeneration_resistance_rate_{j}, @accuracy_rate_{j}, @lifesteal_rate_{j}, @shield_strength_{j}, @tenacity_{j},
                @resistance_rate_{j}, @combo_rate_{j}, @ignore_combo_rate_{j}, @combo_damage_rate_{j}, @combo_resistance_rate_{j},
                @stun_rate_{j}, @ignore_stun_rate_{j}, @reflection_rate_{j}, @ignore_reflection_rate_{j}, @reflection_damage_rate_{j},
                @reflection_resistance_rate_{j}, @vital_energy_{j}, @vital_energy_regeneration_rate_{j}, @spirit_energy_{j}, @spirit_energy_regeneration_rate_{j}, @arcane_energy_{j}, @arcane_energy_regeneration_rate_{j}, @damage_to_different_faction_rate_{j},
                @resistance_to_different_faction_rate_{j}, @damage_to_same_faction_rate_{j}, @resistance_to_same_faction_rate_{j},
                @normal_damage_rate_{j}, @normal_resistance_rate_{j}, @skill_damage_rate_{j}, @skill_resistance_rate_{j},
                @special_health_{j}, @special_physical_attack_{j}, @special_physical_defense_{j}, @special_magical_attack_{j},
                @special_magical_defense_{j}, @special_chemical_attack_{j}, @special_chemical_defense_{j}, @special_atomic_attack_{j},
                @special_atomic_defense_{j}, @special_mental_attack_{j}, @special_mental_defense_{j}, @special_speed_{j}
                ),");

                    parameters.AddRange(new[]
                    {
                    new MySqlParameter($"@equipment_id_{j}", e.Id),
                    new MySqlParameter($"@rare_{j}", e.Rarity),
                    new MySqlParameter($"@quality_{j}", QualityEvaluatorHelper.CheckQuality(e.Rarity)),
                    new MySqlParameter($"@quantity_{j}", item.quantity),
                    new MySqlParameter($"@power_{j}", e.Power),
                    new MySqlParameter($"@health_{j}", e.Health),
                    new MySqlParameter($"@physical_attack_{j}", e.PhysicalAttack),
                    new MySqlParameter($"@physical_defense_{j}", e.PhysicalDefense),
                    new MySqlParameter($"@magical_attack_{j}", e.MagicalAttack),
                    new MySqlParameter($"@magical_defense_{j}", e.MagicalDefense),
                    new MySqlParameter($"@chemical_attack_{j}", e.ChemicalAttack),
                    new MySqlParameter($"@chemical_defense_{j}", e.ChemicalDefense),
                    new MySqlParameter($"@atomic_attack_{j}", e.AtomicAttack),
                    new MySqlParameter($"@atomic_defense_{j}", e.AtomicDefense),
                    new MySqlParameter($"@mental_attack_{j}", e.MentalAttack),
                    new MySqlParameter($"@mental_defense_{j}", e.MentalDefense),
                    new MySqlParameter($"@speed_{j}", e.Speed),
                    new MySqlParameter($"@critical_damage_rate_{j}", e.CriticalDamageRate),
                    new MySqlParameter($"@critical_rate_{j}", e.CriticalRate),
                    new MySqlParameter($"@critical_resistance_rate_{j}", e.CriticalResistanceRate),
                    new MySqlParameter($"@ignore_critical_rate_{j}", e.IgnoreCriticalRate),
                    new MySqlParameter($"@penetration_rate_{j}", e.PenetrationRate),
                    new MySqlParameter($"@penetration_resistance_rate_{j}", e.PenetrationResistanceRate),
                    new MySqlParameter($"@evasion_rate_{j}", e.EvasionRate),
                    new MySqlParameter($"@damage_absorption_rate_{j}", e.DamageAbsorptionRate),
                    new MySqlParameter($"@ignore_damage_absorption_rate_{j}", e.IgnoreDamageAbsorptionRate),
                    new MySqlParameter($"@absorbed_damage_rate_{j}", e.AbsorbedDamageRate),
                    new MySqlParameter($"@vitality_regeneration_rate_{j}", e.VitalityRegenerationRate),
                    new MySqlParameter($"@vitality_regeneration_resistance_rate_{j}", e.VitalityRegenerationResistanceRate),
                    new MySqlParameter($"@accuracy_rate_{j}", e.AccuracyRate),
                    new MySqlParameter($"@lifesteal_rate_{j}", e.LifestealRate),
                    new MySqlParameter($"@shield_strength_{j}", e.ShieldStrength),
                    new MySqlParameter($"@tenacity_{j}", e.Tenacity),
                    new MySqlParameter($"@resistance_rate_{j}", e.ResistanceRate),
                    new MySqlParameter($"@combo_rate_{j}", e.ComboRate),
                    new MySqlParameter($"@ignore_combo_rate_{j}", e.IgnoreComboRate),
                    new MySqlParameter($"@combo_damage_rate_{j}", e.ComboDamageRate),
                    new MySqlParameter($"@combo_resistance_rate_{j}", e.ComboResistanceRate),
                    new MySqlParameter($"@stun_rate_{j}", e.StunRate),
                    new MySqlParameter($"@ignore_stun_rate_{j}", e.IgnoreStunRate),
                    new MySqlParameter($"@reflection_rate_{j}", e.ReflectionRate),
                    new MySqlParameter($"@ignore_reflection_rate_{j}", e.IgnoreReflectionRate),
                    new MySqlParameter($"@reflection_damage_rate_{j}", e.ReflectionDamageRate),
                    new MySqlParameter($"@reflection_resistance_rate_{j}", e.ReflectionResistanceRate),
                    new MySqlParameter($"@vital_energy_{j}", e.VitalEnergy),
                    new MySqlParameter($"@vital_energy_regeneration_rate_{j}", e.VitalEnergyRegenerationRate),
                    new MySqlParameter($"@spirit_energy_{j}", e.SpiritEnergy),
                    new MySqlParameter($"@spirit_energy_regeneration_rate_{j}", e.SpiritEnergyRegenerationRate),
                    new MySqlParameter($"@arcane_energy_{j}", e.ArcaneEnergy),
                    new MySqlParameter($"@arcane_energy_regeneration_rate_{j}", e.ArcaneEnergyRegenerationRate),
                    new MySqlParameter($"@damage_to_different_faction_rate_{j}", e.DamageToDifferentFactionRate),
                    new MySqlParameter($"@resistance_to_different_faction_rate_{j}", e.ResistanceToDifferentFactionRate),
                    new MySqlParameter($"@damage_to_same_faction_rate_{j}", e.DamageToSameFactionRate),
                    new MySqlParameter($"@resistance_to_same_faction_rate_{j}", e.ResistanceToSameFactionRate),
                    new MySqlParameter($"@normal_damage_rate_{j}", e.NormalDamageRate),
                    new MySqlParameter($"@normal_resistance_rate_{j}", e.NormalResistanceRate),
                    new MySqlParameter($"@skill_damage_rate_{j}", e.SkillDamageRate),
                    new MySqlParameter($"@skill_resistance_rate_{j}", e.SkillResistanceRate),
                    new MySqlParameter($"@special_health_{j}", e.SpecialHealth),
                    new MySqlParameter($"@special_physical_attack_{j}", e.SpecialPhysicalAttack),
                    new MySqlParameter($"@special_physical_defense_{j}", e.SpecialPhysicalDefense),
                    new MySqlParameter($"@special_magical_attack_{j}", e.SpecialMagicalAttack),
                    new MySqlParameter($"@special_magical_defense_{j}", e.SpecialMagicalDefense),
                    new MySqlParameter($"@special_chemical_attack_{j}", e.SpecialChemicalAttack),
                    new MySqlParameter($"@special_chemical_defense_{j}", e.SpecialChemicalDefense),
                    new MySqlParameter($"@special_atomic_attack_{j}", e.SpecialAtomicAttack),
                    new MySqlParameter($"@special_atomic_defense_{j}", e.SpecialAtomicDefense),
                    new MySqlParameter($"@special_mental_attack_{j}", e.SpecialMentalAttack),
                    new MySqlParameter($"@special_mental_defense_{j}", e.SpecialMentalDefense),
                    new MySqlParameter($"@special_speed_{j}", e.SpecialSpeed),
                });
                }

                stringBuilder.Length--; // Bỏ dấu phẩy thừa cuối SQL VALUES

                stringBuilder.Append(@"
            ON DUPLICATE KEY UPDATE
                quantity = COALESCE(user_equipments.quantity, 0) + VALUES(quantity);
            ");

                await using var command = new MySqlCommand(stringBuilder.ToString(), connection, (MySqlTransaction)transaction);

                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddRange(parameters.ToArray());

                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            // 4. Đánh giá OperationType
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

            return new DatabaseResponseResultDTO<BatchOperationResultDTO<Equipments>>
            {
                Data = batchResult,
                OperationType = operationType
            };
        }
        catch (Exception ex)
        {
            Debug.LogError("Batch Error: " + ex.Message);
            return DatabaseResponseResultDTO<BatchOperationResultDTO<Equipments>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentLevelAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (equipment == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(equipment.Id) || equipment.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ equipment không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserEquipmentsAsync)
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
            string upsertEquipmentSQL = @"
            UPDATE user_equipments ua
            JOIN equipments a ON ua.equipment_id = a.id
            SET ua.level = @level, 
                ua.experience = @experience
            WHERE ua.user_id = @user_id 
            AND ua.equipment_id = @equipment_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertEquipmentSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@equipment_id", equipment.Id);
                command.Parameters.AddWithValue("@level", equipment.Level);
                command.Parameters.AddWithValue("@experience", equipment.Experience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Equipment không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentStarAsync(string userId, Equipments equipment)
    {
        if (equipment == null)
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
            UPDATE user_equipments uc INNER JOIN Equipments c ON c.id = uc.equipment_id
            SET 
                star = @star, 
                quantity = @quantity
            WHERE uc.user_id = @user_id 
              AND uc.equipment_id = @equipment_id
              AND (star != @star OR quantity != @quantity)

 AND c.is_active = TRUE AND c.is_deleted = FALSE;
        ";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);

            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
            updateCommand.Parameters.AddWithValue("@star", equipment.Star);
            updateCommand.Parameters.AddWithValue("@quantity", equipment.Quantity);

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
            Debug.LogError("Error UpdateUserEquipmentStar: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentQuantityAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (equipment == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(equipment.Id) || equipment.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ equipment không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserEquipmentsAsync)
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
            string upsertEquipmentSQL = @"
            UPDATE user_equipments ua
            JOIN equipments a ON ua.equipment_id = a.id
            SET ua.quantity = @quantity
            WHERE ua.user_id = @user_id 
            AND ua.equipment_id = @equipment_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertEquipmentSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@equipment_id", equipment.Id);
                command.Parameters.AddWithValue("@quantity", equipment.Quantity);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Equipment không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentAffinityAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (equipment == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(equipment.Id) || equipment.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ equipment không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserEquipmentsAsync)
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
            string upsertEquipmentSQL = @"
            UPDATE user_equipments ua
            JOIN equipments a ON ua.equipment_id = a.id
            SET ua.affinity_level = @affinity_level, 
                ua.affinity_experience = @affinity_experience
            WHERE ua.user_id = @user_id 
            AND ua.equipment_id = @equipment_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertEquipmentSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@equipment_id", equipment.Id);
                command.Parameters.AddWithValue("@affinity_level", equipment.AffinityLevel);
                command.Parameters.AddWithValue("@affinity_experience", equipment.AffinityExperience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: Equipment không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserEquipmentLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task UpdateUserCurrencyAsync(string userId, string Id, double amount)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Lấy currency_id
                string selectSQL = @"SELECT et.currency_id 
                             FROM equipments e
                             JOIN equipment_trade et ON e.id = et.equipment_id
                             WHERE e.id = @id";
                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@id", Id);
                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        int currencyId = 0;

                        if (await reader.ReadAsync())
                        {
                            currencyId = reader.GetIntSafe("currency_id");
                        }

                        await reader.CloseAsync();

                        // Lấy quantity hiện tại
                        selectSQL = "SELECT quantity FROM user_currencies WHERE user_id = @user_id AND currency_id = @currency_id";
                        await using (MySqlCommand cmd2 = new MySqlCommand(selectSQL, connection))
                        {
                            cmd2.Parameters.AddWithValue("@user_id", userId);
                            cmd2.Parameters.AddWithValue("@currency_id", currencyId);

                            object result = await cmd2.ExecuteScalarAsync();
                            double currentQuantity = result != DBNull.Value && result != null ? Convert.ToDouble(result) : 0;
                            double newQuantity = currentQuantity - amount;

                            // Cập nhật quantity mới
                            string updateSQL = "UPDATE user_currencies uc INNER JOIN currencies c ON c.id = uc.currency_id SET uc.quantity=@quantity WHERE uc.user_id=@user_id AND uc.currency_id=@currency_id AND c.is_active=TRUE AND c.is_deleted=FALSE";
                            await using (MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection))
                            {
                                updateCommand.Parameters.AddWithValue("@quantity", newQuantity);
                                updateCommand.Parameters.AddWithValue("@user_id", userId);
                                updateCommand.Parameters.AddWithValue("@currency_id", currencyId);

                                await updateCommand.ExecuteNonQueryAsync();
                            }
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
    public async Task InsertUserCardHeroEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_heroes_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_heroes_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_heroes_equipment 
                                       (user_id, card_hero_id, equipment_id, position)
                                       VALUES (@user_id, @card_hero_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_hero_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardCaptainEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_captains_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_captains_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_captains_equipment 
                                       (user_id, card_captain_id, equipment_id, position)
                                       VALUES (@user_id, @card_captain_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_captain_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardColonelEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_colonels_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_colonels_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_colonels_equipment 
                                       (user_id, card_colonel_id, equipment_id, position)
                                       VALUES (@user_id, @card_colonel_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_colonel_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardGeneralEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_generals_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_generals_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_generals_equipment 
                                       (user_id, card_general_id, equipment_id, position)
                                       VALUES (@user_id, @card_general_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_general_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardAdmiralEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_admirals_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_admirals_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_admirals_equipment 
                                       (user_id, card_admiral_id, equipment_id, position)
                                       VALUES (@user_id, @card_admiral_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_admiral_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardMonsterEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_monsters_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_monsters_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_monsters_equipment 
                                       (user_id, card_monster_id, equipment_id, position)
                                       VALUES (@user_id, @card_monster_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_monster_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardMilitaryEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_military_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_military_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_military_equipment 
                                       (user_id, card_military_id, equipment_id, position)
                                       VALUES (@user_id, @card_military_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_military_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardSpellEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_spell_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_spell_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_spell_equipment 
                                       (user_id, card_spell_id, equipment_id, position)
                                       VALUES (@user_id, @card_spell_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@card_spell_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserBookEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM books_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM books_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO books_equipment 
                                       (user_id, book_id, equipment_id, position)
                                       VALUES (@user_id, @book_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@book_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserPetEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM pets_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM pets_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO pets_equipment 
                                       (user_id, pet_id, equipment_id, position)
                                       VALUES (@user_id, @pet_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@pet_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task InsertUserCardSoldierEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                // Kiểm tra xem equipment_id   có tồn tại trong bảng không
                string checkSQL = @"SELECT COUNT(*) FROM card_soldiers_equipment 
                                  WHERE equipment_id = @equipment_id";
                await using (MySqlCommand checkCommand = new MySqlCommand(checkSQL, connection))
                {
                    checkCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);

                    int count = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

                    // Nếu tồn tại, xóa các bản ghi cũ trước
                    if (count > 0)
                    {
                        string deleteSQL = @"DELETE FROM card_soldiers_equipment 
                                           WHERE equipment_id = @equipment_id";
                        await using (MySqlCommand deleteCommand = new MySqlCommand(deleteSQL, connection))
                        {
                            deleteCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                            await deleteCommand.ExecuteNonQueryAsync();
                        }
                    }

                    // Chèn dữ liệu mới vào bảng
                    string insertSQL = @"INSERT INTO card_soldiers_equipment 
                                       (user_id, soldier_id, equipment_id, position)
                                       VALUES (@user_id, @pet_id, @equipment_id, @position)";
                    await using (MySqlCommand insertCommand = new MySqlCommand(insertSQL, connection))
                    {
                        insertCommand.Parameters.AddWithValue("@user_id", userId);
                        insertCommand.Parameters.AddWithValue("@soldier_id", Id);
                        insertCommand.Parameters.AddWithValue("@equipment_id", equipment.Id);
                        insertCommand.Parameters.AddWithValue("@position", position);

                        await insertCommand.ExecuteNonQueryAsync();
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
    public async Task<List<Equipments>> GetUserCardHeroesEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_hero_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_hero_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id,  
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_heroes_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_hero_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_hero_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardCaptainsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_captain_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_captain_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_captains_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_captain_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_captain_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardColonelsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_hero_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_colonel_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_colonels_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_colonel_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_colonel_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardGeneralsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_hero_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_general_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_generals_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_general_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_general_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardAdmiralsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_hero_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_admiral_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_admirals_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_admiral_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_admiral_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardMonstersEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_monster_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_monster_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_monsters_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_monster_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_monster_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardMilitariesEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_military_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_military_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_militaries_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_military_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_military_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardSoldiersEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_soldier_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_soldier_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_soldiers_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_soldier_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_soldier_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserCardSpellsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@card_spell_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.card_spell_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN card_spells_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.card_spell_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("card_spell_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserBooksEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@book_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.book_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN books_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.book_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("book_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetUserPetsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        if (cardIdList == null || !cardIdList.Any())
        {
            return equipments;
        }

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                var cardIdParameters = cardIdList
                .Select((id, index) => $"@pet_id_{index}")
                .ToList();

                string inClause = string.Join(", ", cardIdParameters);

                string selectSQL = $@"
                SELECT 
                    che.pet_id, -- Nhận biết trang bị thuộc về Card Hero nào
                    che.position,
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_module WHERE user_equipment_id = ue.equipment_id), 0) AS module_multiplier,
                    COALESCE((SELECT SUM(current_multiplier) FROM user_equipments_upgrade WHERE user_equipment_id = ue.equipment_id), 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN Equipments e ON ue.equipment_id = e.id
                INNER JOIN pets_equipment che ON che.equipment_id = ue.equipment_id

                WHERE ue.user_id = @user_id 
                AND che.pet_id IN ({inClause})";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    for (int i = 0; i < cardIdList.Count; i++)
                    {
                        selectCommand.Parameters.AddWithValue(cardIdParameters[i], cardIdList[i]);
                    }

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                ObjectId = reader.GetStringSafe("pet_id"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardHeroesEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_heroes_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.IsDBNull(reader.GetOrdinal("equipment_id")) ? null : reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardCaptainsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_captains_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.IsDBNull(reader.GetOrdinal("equipment_id")) ? null : reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardColonelsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN colonels_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardGeneralsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_generals_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Debug.LogError("Error: " + ex.Message);
            }
        }

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardAdmiralsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_admirals_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardMonstersEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block, 
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_monsters_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardMilitariesEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_militaries_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardSpellsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_spells_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserBooksEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN books_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserPetsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN pets_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<List<Equipments>> GetAllUserCardSoldiersEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        List<Equipments> equipments = new List<Equipments>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id, 
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    CASE WHEN che.equipment_id IS NULL THEN 'NOT EQUIP' ELSE 'EQUIP' END AS status,

                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_equipments ue
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN card_soldiers_equipment che 
                    ON che.equipment_id = ue.equipment_id 
                AND che.user_id = ue.user_id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE ue.user_id = @user_id
                AND (
                        @status = 'ALL' 
                    OR (@status = 'EQUIP' AND che.equipment_id IS NOT NULL) 
                    OR (@status = 'NOT EQUIP' AND che.equipment_id IS NULL)
                )";

                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
                    }

                    if (!string.IsNullOrEmpty(search))
                    {
                        selectCommand.Parameters.AddWithValue("@search", search);
                    }

                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@limit", limit);
                    selectCommand.Parameters.AddWithValue("@offset", offset);
                    selectCommand.Parameters.AddWithValue("@status", status);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments equipment = new Equipments
                            {
                                Id = reader.GetStringSafe("equipment_id"),
                                Name = reader.GetStringSafe("name"),
                                Image = reader.GetStringSafe("image"),
                                Rarity = reader.GetStringSafe("rare"),
                                Type = reader.GetStringSafe("type"),
                                Set = reader.GetStringSafe("equipmentSet"),
                                Level = reader.GetIntSafe("level"),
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
                                SpecialHealth = reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.GetDoubleSafe("special_speed"),
                                Position = reader.IsDBNull(reader.GetOrdinal("position")) ? 0 : reader.GetIntSafe("position"),
                            };

                            UserModules userModule = new UserModules
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                            };

                            UserUpgrades userUpgrade = new UserUpgrades
                            {
                                CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                            };

                            equipment.UserModules = userModule;
                            equipment.UserUpgrades = userUpgrade;

                            equipments.Add(equipment);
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

        return equipments;
    }
    public async Task<int> GetUserCardHeroesEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardCaptainsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardColonelsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardGeneralsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardAdmiralsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardMonstersEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardMilitariesEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardSoldiersEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserCardSpellsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserBooksEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public async Task<int> GetUserPetsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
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
                FROM equipments e
                JOIN user_equipments ue ON e.id = ue.equipment_id
                WHERE ue.user_id = @userId";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND e.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND e.rare = @rare";
                }

                if (!string.IsNullOrEmpty(set) && set != "All")
                {
                    selectSQL += " AND e.equipmentSet = @set";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND e.name LIKE CONCAT('%', @search, '%')";
                }

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@userId", userId);
                    if (!string.IsNullOrEmpty(type) && type != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@type", type);
                    }

                    if (!string.IsNullOrEmpty(rare) && rare != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@rare", rare);
                    }

                    if (!string.IsNullOrEmpty(set) && set != "All")
                    {
                        selectCommand.Parameters.AddWithValue("@set", set);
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
    public Equipments ChangeValueToZero(Equipments equipment)
    {
        equipment.Power = 0;
        equipment.Health = 0;
        equipment.PhysicalAttack = 0;
        equipment.PhysicalDefense = 0;
        equipment.MagicalAttack = 0;
        equipment.MagicalDefense = 0;
        equipment.ChemicalAttack = 0;
        equipment.ChemicalDefense = 0;
        equipment.AtomicAttack = 0;
        equipment.AtomicDefense = 0;
        equipment.MentalAttack = 0;
        equipment.MentalDefense = 0;
        equipment.Speed = 0;
        equipment.CriticalDamageRate = 0;
        equipment.CriticalRate = 0;
        equipment.PenetrationRate = 0;
        equipment.EvasionRate = 0;
        equipment.DamageAbsorptionRate = 0;
        equipment.VitalityRegenerationRate = 0;
        equipment.AccuracyRate = 0;
        equipment.LifestealRate = 0;
        equipment.ShieldStrength = 0;
        equipment.Tenacity = 0;
        equipment.ResistanceRate = 0;
        equipment.ComboRate = 0;
        equipment.ReflectionRate = 0;
        equipment.VitalEnergy = 0;
        equipment.SpiritEnergy = 0;
        equipment.ArcaneEnergy = 0;
        equipment.VitalEnergyRegenerationRate = 0;
        equipment.SpiritEnergyRegenerationRate = 0;
        equipment.ArcaneEnergyRegenerationRate = 0;
        equipment.DamageToDifferentFactionRate = 0;
        equipment.ResistanceToDifferentFactionRate = 0;
        equipment.DamageToSameFactionRate = 0;
        equipment.ResistanceToSameFactionRate = 0;
        equipment.SpecialHealth = 0;
        equipment.SpecialPhysicalAttack = 0;
        equipment.SpecialPhysicalDefense = 0;
        equipment.SpecialMagicalAttack = 0;
        equipment.SpecialMagicalDefense = 0;
        equipment.SpecialChemicalAttack = 0;
        equipment.SpecialChemicalDefense = 0;
        equipment.SpecialAtomicAttack = 0;
        equipment.SpecialAtomicDefense = 0;
        equipment.SpecialMentalAttack = 0;
        equipment.SpecialMentalDefense = 0;
        equipment.SpecialSpeed = 0;
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardHeroIdAsync(string userId, string cardHeroId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_heroes uc
                INNER JOIN card_heroes_equipment che 
                    ON uc.card_hero_id = che.card_hero_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_hero_id = @card_hero_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_hero_id", cardHeroId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardCaptainIdAsync(string userId, string cardCaptainId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_captains uc
                INNER JOIN card_captains_equipment che 
                    ON uc.card_captain_id = che.card_captain_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_captain_id = @card_captain_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_captain_id", cardCaptainId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardColonelIdAsync(string userId, string cardColonelId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_colonels uc
                INNER JOIN card_colonels_equipment che 
                    ON uc.card_colonel_id = che.card_colonel_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_colonel_id = @card_colonel_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_colonel_id", cardColonelId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardGeneralIdAsync(string userId, string cardGeneralId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_generals uc
                INNER JOIN card_generals_equipment che 
                    ON uc.card_general_id = che.card_general_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_general_id = @card_general_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_general_id", cardGeneralId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardAdmiralIdAsync(string userId, string cardAdmiralId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_admirals uc
                INNER JOIN card_admirals_equipment che 
                    ON uc.card_admiral_id = che.card_admiral_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_admiral_id = @card_admiral_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_admiral_id", cardAdmiralId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardMonsterIdAsync(string userId, string cardMonsterId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_monsters uc
                INNER JOIN card_monsters_equipment che 
                    ON uc.card_monster_id = che.card_monster_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_monster_id = @card_monster_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_monster_id", cardMonsterId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardMilitaryIdAsync(string userId, string cardMilitaryId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_militaries uc
                INNER JOIN card_militaries_equipment che 
                    ON uc.card_military_id = che.card_military_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_military_id = @card_military_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_military_id", cardMilitaryId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardSpellIdAsync(string userId, string cardSpellId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_spells uc
                INNER JOIN card_spells_equipment che 
                    ON uc.card_spell_id = che.card_spell_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_spell_id = @card_spell_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_spell_id", cardSpellId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByBookIdAsync(string userId, string bookId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_books uc
                INNER JOIN books_equipment che 
                    ON uc.book_id = che.book_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.book_id = @book_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@book_id", bookId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByPetIdAsync(string userId, string petId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_pets uc
                INNER JOIN pets_equipment che 
                    ON uc.pet_id = che.pet_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.pet_id = @pet_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@pet_id", petId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }
    public async Task<Equipments> GetAllUserEquipmentsByCardSoldierIdAsync(string userId, string cardSoldierId)
    {
        Equipments equipment = new Equipments();
        equipment = ChangeValueToZero(equipment); // reset tất cả giá trị về 0
        List<Equipments> equipments = new List<Equipments>();

        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_module_mult
                    FROM user_equipments_module
                    GROUP BY user_equipment_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_equipment_id, SUM(COALESCE(current_multiplier, 0)) AS total_upgrade_mult
                    FROM user_equipments_upgrade
                    GROUP BY user_equipment_id
                )
                SELECT 
                    ue.equipment_id,
                    ue.level, ue.quality, ue.experience, ue.star, ue.rare, ue.block,
                    e.*,
                    che.position,
                    
                    -- Multiplier từ Module và Upgrade (Tự động = 0 nếu NULL)
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier

                FROM user_card_soldiers uc
                INNER JOIN card_soldiers_equipment che 
                    ON uc.card_soldier_id = che.card_soldier_id 
                AND uc.user_id = che.user_id
                INNER JOIN user_equipments ue 
                    ON che.equipment_id = ue.equipment_id  AND uc.user_id = ue.user_id
                INNER JOIN equipments e ON ue.equipment_id = e.id
                LEFT JOIN AggregatedModules am ON ue.equipment_id = am.user_equipment_id
                LEFT JOIN AggregatedUpgrades au ON ue.equipment_id = au.user_equipment_id

                WHERE uc.user_id = @user_id  AND uc.card_soldier_id = @card_soldier_id;";

                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);
                    selectCommand.Parameters.AddWithValue("@card_soldier_id", cardSoldierId);

                    await using (MySqlDataReader reader = await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            Equipments tmpEquipments = new Equipments
                            {
                                Power = reader.IsDBNull(reader.GetOrdinal("power")) ? 0 : reader.GetDoubleSafe("power"),
                                Health = reader.IsDBNull(reader.GetOrdinal("health")) ? 0 : reader.GetDoubleSafe("health"),
                                PhysicalAttack = reader.IsDBNull(reader.GetOrdinal("physical_attack")) ? 0 : reader.GetDoubleSafe("physical_attack"),
                                PhysicalDefense = reader.IsDBNull(reader.GetOrdinal("physical_defense")) ? 0 : reader.GetDoubleSafe("physical_defense"),
                                MagicalAttack = reader.IsDBNull(reader.GetOrdinal("magical_attack")) ? 0 : reader.GetDoubleSafe("magical_attack"),
                                MagicalDefense = reader.IsDBNull(reader.GetOrdinal("magical_defense")) ? 0 : reader.GetDoubleSafe("magical_defense"),
                                ChemicalAttack = reader.IsDBNull(reader.GetOrdinal("chemical_attack")) ? 0 : reader.GetDoubleSafe("chemical_attack"),
                                ChemicalDefense = reader.IsDBNull(reader.GetOrdinal("chemical_defense")) ? 0 : reader.GetDoubleSafe("chemical_defense"),
                                AtomicAttack = reader.IsDBNull(reader.GetOrdinal("atomic_attack")) ? 0 : reader.GetDoubleSafe("atomic_attack"),
                                AtomicDefense = reader.IsDBNull(reader.GetOrdinal("atomic_defense")) ? 0 : reader.GetDoubleSafe("atomic_defense"),
                                MentalAttack = reader.IsDBNull(reader.GetOrdinal("mental_attack")) ? 0 : reader.GetDoubleSafe("mental_attack"),
                                MentalDefense = reader.IsDBNull(reader.GetOrdinal("mental_defense")) ? 0 : reader.GetDoubleSafe("mental_defense"),
                                Speed = reader.IsDBNull(reader.GetOrdinal("speed")) ? 0 : reader.GetDoubleSafe("speed"),
                                CriticalDamageRate = reader.IsDBNull(reader.GetOrdinal("critical_damage_rate")) ? 0 : reader.GetDoubleSafe("critical_damage_rate"),
                                CriticalRate = reader.IsDBNull(reader.GetOrdinal("critical_rate")) ? 0 : reader.GetDoubleSafe("critical_rate"),
                                CriticalResistanceRate = reader.IsDBNull(reader.GetOrdinal("critical_resistance_rate")) ? 0 : reader.GetDoubleSafe("critical_resistance_rate"),
                                IgnoreCriticalRate = reader.IsDBNull(reader.GetOrdinal("ignore_critical_rate")) ? 0 : reader.GetDoubleSafe("ignore_critical_rate"),
                                PenetrationRate = reader.IsDBNull(reader.GetOrdinal("penetration_rate")) ? 0 : reader.GetDoubleSafe("penetration_rate"),
                                PenetrationResistanceRate = reader.IsDBNull(reader.GetOrdinal("penetration_resistance_rate")) ? 0 : reader.GetDoubleSafe("penetration_resistance_rate"),
                                EvasionRate = reader.IsDBNull(reader.GetOrdinal("evasion_rate")) ? 0 : reader.GetDoubleSafe("evasion_rate"),
                                DamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("damage_absorption_rate"),
                                IgnoreDamageAbsorptionRate = reader.IsDBNull(reader.GetOrdinal("ignore_damage_absorption_rate")) ? 0 : reader.GetDoubleSafe("ignore_damage_absorption_rate"),
                                AbsorbedDamageRate = reader.IsDBNull(reader.GetOrdinal("absorbed_damage_rate")) ? 0 : reader.GetDoubleSafe("absorbed_damage_rate"),
                                VitalityRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_rate"),
                                VitalityRegenerationResistanceRate = reader.IsDBNull(reader.GetOrdinal("vitality_regeneration_resistance_rate")) ? 0 : reader.GetDoubleSafe("vitality_regeneration_resistance_rate"),
                                AccuracyRate = reader.IsDBNull(reader.GetOrdinal("accuracy_rate")) ? 0 : reader.GetDoubleSafe("accuracy_rate"),
                                LifestealRate = reader.IsDBNull(reader.GetOrdinal("lifesteal_rate")) ? 0 : reader.GetDoubleSafe("lifesteal_rate"),
                                ShieldStrength = reader.IsDBNull(reader.GetOrdinal("shield_strength")) ? 0 : reader.GetDoubleSafe("shield_strength"),
                                Tenacity = reader.IsDBNull(reader.GetOrdinal("tenacity")) ? 0 : reader.GetDoubleSafe("tenacity"),
                                ResistanceRate = reader.IsDBNull(reader.GetOrdinal("resistance_rate")) ? 0 : reader.GetDoubleSafe("resistance_rate"),
                                ComboRate = reader.IsDBNull(reader.GetOrdinal("combo_rate")) ? 0 : reader.GetDoubleSafe("combo_rate"),
                                IgnoreComboRate = reader.IsDBNull(reader.GetOrdinal("ignore_combo_rate")) ? 0 : reader.GetDoubleSafe("ignore_combo_rate"),
                                ComboDamageRate = reader.IsDBNull(reader.GetOrdinal("combo_damage_rate")) ? 0 : reader.GetDoubleSafe("combo_damage_rate"),
                                ComboResistanceRate = reader.IsDBNull(reader.GetOrdinal("combo_resistance_rate")) ? 0 : reader.GetDoubleSafe("combo_resistance_rate"),
                                StunRate = reader.IsDBNull(reader.GetOrdinal("stun_rate")) ? 0 : reader.GetDoubleSafe("stun_rate"),
                                IgnoreStunRate = reader.IsDBNull(reader.GetOrdinal("ignore_stun_rate")) ? 0 : reader.GetDoubleSafe("ignore_stun_rate"),
                                ReflectionRate = reader.IsDBNull(reader.GetOrdinal("reflection_rate")) ? 0 : reader.GetDoubleSafe("reflection_rate"),
                                IgnoreReflectionRate = reader.IsDBNull(reader.GetOrdinal("ignore_reflection_rate")) ? 0 : reader.GetDoubleSafe("ignore_reflection_rate"),
                                ReflectionDamageRate = reader.IsDBNull(reader.GetOrdinal("reflection_damage_rate")) ? 0 : reader.GetDoubleSafe("reflection_damage_rate"),
                                ReflectionResistanceRate = reader.IsDBNull(reader.GetOrdinal("reflection_resistance_rate")) ? 0 : reader.GetDoubleSafe("reflection_resistance_rate"),
                                VitalEnergy = reader.IsDBNull(reader.GetOrdinal("vital_energy")) ? 0 : reader.GetDoubleSafe("vital_energy"),
                                VitalEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("vital_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("vital_energy_regeneration_rate"),
                                SpiritEnergy = reader.IsDBNull(reader.GetOrdinal("spirit_energy")) ? 0 : reader.GetDoubleSafe("spirit_energy"),
                                SpiritEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("spirit_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("spirit_energy_regeneration_rate"),
                                ArcaneEnergy = reader.IsDBNull(reader.GetOrdinal("arcane_energy")) ? 0 : reader.GetDoubleSafe("arcane_energy"),
                                ArcaneEnergyRegenerationRate = reader.IsDBNull(reader.GetOrdinal("arcane_energy_regeneration_rate")) ? 0 : reader.GetDoubleSafe("arcane_energy_regeneration_rate"),
                                DamageToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_different_faction_rate"),
                                ResistanceToDifferentFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_different_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_different_faction_rate"),
                                DamageToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("damage_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("damage_to_same_faction_rate"),
                                ResistanceToSameFactionRate = reader.IsDBNull(reader.GetOrdinal("resistance_to_same_faction_rate")) ? 0 : reader.GetDoubleSafe("resistance_to_same_faction_rate"),
                                NormalDamageRate = reader.IsDBNull(reader.GetOrdinal("normal_damage_rate")) ? 0 : reader.GetDoubleSafe("normal_damage_rate"),
                                NormalResistanceRate = reader.IsDBNull(reader.GetOrdinal("normal_resistance_rate")) ? 0 : reader.GetDoubleSafe("normal_resistance_rate"),
                                SkillDamageRate = reader.IsDBNull(reader.GetOrdinal("skill_damage_rate")) ? 0 : reader.GetDoubleSafe("skill_damage_rate"),
                                SkillResistanceRate = reader.IsDBNull(reader.GetOrdinal("skill_resistance_rate")) ? 0 : reader.GetDoubleSafe("skill_resistance_rate"),
                                SpecialHealth = reader.IsDBNull(reader.GetOrdinal("special_health")) ? 0 : reader.GetDoubleSafe("special_health"),
                                SpecialPhysicalAttack = reader.IsDBNull(reader.GetOrdinal("special_physical_attack")) ? 0 : reader.GetDoubleSafe("special_physical_attack"),
                                SpecialPhysicalDefense = reader.IsDBNull(reader.GetOrdinal("special_physical_defense")) ? 0 : reader.GetDoubleSafe("special_physical_defense"),
                                SpecialMagicalAttack = reader.IsDBNull(reader.GetOrdinal("special_magical_attack")) ? 0 : reader.GetDoubleSafe("special_magical_attack"),
                                SpecialMagicalDefense = reader.IsDBNull(reader.GetOrdinal("special_magical_defense")) ? 0 : reader.GetDoubleSafe("special_magical_defense"),
                                SpecialChemicalAttack = reader.IsDBNull(reader.GetOrdinal("special_chemical_attack")) ? 0 : reader.GetDoubleSafe("special_chemical_attack"),
                                SpecialChemicalDefense = reader.IsDBNull(reader.GetOrdinal("special_chemical_defense")) ? 0 : reader.GetDoubleSafe("special_chemical_defense"),
                                SpecialAtomicAttack = reader.IsDBNull(reader.GetOrdinal("special_atomic_attack")) ? 0 : reader.GetDoubleSafe("special_atomic_attack"),
                                SpecialAtomicDefense = reader.IsDBNull(reader.GetOrdinal("special_atomic_defense")) ? 0 : reader.GetDoubleSafe("special_atomic_defense"),
                                SpecialMentalAttack = reader.IsDBNull(reader.GetOrdinal("special_mental_attack")) ? 0 : reader.GetDoubleSafe("special_mental_attack"),
                                SpecialMentalDefense = reader.IsDBNull(reader.GetOrdinal("special_mental_defense")) ? 0 : reader.GetDoubleSafe("special_mental_defense"),
                                SpecialSpeed = reader.IsDBNull(reader.GetOrdinal("special_speed")) ? 0 : reader.GetDoubleSafe("special_speed")
                            };

                            equipments.Add(tmpEquipments);
                        }
                        foreach (Equipments e in equipments)
                        {
                            equipment.Power += e.Power;
                            equipment.Health += e.Health;
                            equipment.PhysicalAttack += e.PhysicalAttack;
                            equipment.PhysicalDefense += e.PhysicalDefense;
                            equipment.MagicalAttack += e.MagicalAttack;
                            equipment.MagicalDefense += e.MagicalDefense;
                            equipment.ChemicalAttack += e.ChemicalAttack;
                            equipment.ChemicalDefense += e.ChemicalDefense;
                            equipment.AtomicAttack += e.AtomicAttack;
                            equipment.AtomicDefense += e.AtomicDefense;
                            equipment.MentalAttack += e.MentalAttack;
                            equipment.MentalDefense += e.MentalDefense;
                            equipment.Speed += e.Speed;
                            equipment.CriticalDamageRate += e.CriticalDamageRate;
                            equipment.CriticalRate += e.CriticalRate;
                            equipment.CriticalResistanceRate += e.CriticalResistanceRate;
                            equipment.IgnoreCriticalRate += e.IgnoreCriticalRate;
                            equipment.PenetrationRate += e.PenetrationRate;
                            equipment.PenetrationResistanceRate += e.PenetrationResistanceRate;
                            equipment.EvasionRate += e.EvasionRate;
                            equipment.DamageAbsorptionRate += e.DamageAbsorptionRate;
                            equipment.IgnoreDamageAbsorptionRate += e.IgnoreDamageAbsorptionRate;
                            equipment.AbsorbedDamageRate += e.AbsorbedDamageRate;
                            equipment.VitalityRegenerationRate += e.VitalityRegenerationRate;
                            equipment.VitalityRegenerationResistanceRate += e.VitalityRegenerationResistanceRate;
                            equipment.AccuracyRate += e.AccuracyRate;
                            equipment.LifestealRate += e.LifestealRate;
                            equipment.ShieldStrength += e.ShieldStrength;
                            equipment.Tenacity += e.Tenacity;
                            equipment.ResistanceRate += e.ResistanceRate;
                            equipment.ComboRate += e.ComboRate;
                            equipment.IgnoreComboRate += e.IgnoreComboRate;
                            equipment.ComboDamageRate += e.ComboDamageRate;
                            equipment.ComboResistanceRate += e.ComboResistanceRate;
                            equipment.StunRate += e.StunRate;
                            equipment.IgnoreStunRate += e.IgnoreStunRate;
                            equipment.ReflectionRate += e.ReflectionRate;
                            equipment.IgnoreReflectionRate += e.IgnoreReflectionRate;
                            equipment.ReflectionDamageRate += e.ReflectionDamageRate;
                            equipment.ReflectionResistanceRate += e.ReflectionResistanceRate;
                            equipment.VitalEnergy += e.VitalEnergy;
                            equipment.SpiritEnergy += e.SpiritEnergy;
                            equipment.ArcaneEnergy += e.ArcaneEnergy;
                            equipment.VitalEnergyRegenerationRate += e.VitalEnergyRegenerationRate;
                            equipment.SpiritEnergyRegenerationRate += e.SpiritEnergyRegenerationRate;
                            equipment.ArcaneEnergyRegenerationRate += e.ArcaneEnergyRegenerationRate;
                            equipment.DamageToDifferentFactionRate += e.DamageToDifferentFactionRate;
                            equipment.ResistanceToDifferentFactionRate += e.ResistanceToDifferentFactionRate;
                            equipment.DamageToSameFactionRate += e.DamageToSameFactionRate;
                            equipment.ResistanceToSameFactionRate += e.ResistanceToSameFactionRate;
                            equipment.NormalDamageRate += e.NormalDamageRate;
                            equipment.NormalResistanceRate += e.NormalResistanceRate;
                            equipment.SkillDamageRate += e.SkillDamageRate;
                            equipment.SkillResistanceRate += e.SkillResistanceRate;
                            equipment.SpecialHealth += e.SpecialHealth;
                            equipment.SpecialPhysicalAttack += e.SpecialPhysicalAttack;
                            equipment.SpecialPhysicalDefense += e.SpecialPhysicalDefense;
                            equipment.SpecialMagicalAttack += e.SpecialMagicalAttack;
                            equipment.SpecialMagicalDefense += e.SpecialMagicalDefense;
                            equipment.SpecialChemicalAttack += e.SpecialChemicalAttack;
                            equipment.SpecialChemicalDefense += e.SpecialChemicalDefense;
                            equipment.SpecialAtomicAttack += e.SpecialAtomicAttack;
                            equipment.SpecialAtomicDefense += e.SpecialAtomicDefense;
                            equipment.SpecialMentalAttack += e.SpecialMentalAttack;
                            equipment.SpecialMentalDefense += e.SpecialMentalDefense;
                            equipment.SpecialSpeed += e.Speed;
                        }

                        UserModules userModule = new UserModules
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                        };

                        UserUpgrades userUpgrade = new UserUpgrades
                        {
                            CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                        };

                        equipment.UserModules = userModule;
                        equipment.UserUpgrades = userUpgrade;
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
        return equipment;
    }

}
