using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;
using System.Linq;
public class UserCardAdmiralsRepository : IUserCardAdmiralsRepository
{
    public async Task<List<CardAdmirals>> GetUserCardAdmiralsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_card_admirals_module
                    GROUP BY user_card_admiral_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_card_admirals_upgrade
                    GROUP BY user_card_admiral_id
                )
                SELECT 
                    uc.card_admiral_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block, uc.team_id, uc.position,
                    uc.quantity,
                    c.*,
                    COALESCE(t.team_number, 0) AS team_number,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN AggregatedModules am ON uc.card_admiral_id = am.user_card_admiral_id
                LEFT JOIN AggregatedUpgrades au ON uc.card_admiral_id = au.user_card_admiral_id
                LEFT JOIN teams t ON t.team_id = uc.team_id AND t.user_id = uc.user_id
                WHERE uc.user_id = @userId AND c.is_active = TRUE AND c.is_deleted = FALSE";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND c.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND c.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND c.name LIKE CONCAT('%', @search, '%')";
                }

                selectSQL += " LIMIT @limit OFFSET @offset";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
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

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    CardAdmirals cardAdmiral = new CardAdmirals
                    {
                        Id = reader.GetStringSafe("card_admiral_id"),
                        Name = reader.GetStringSafe("name"),
                        Image = reader.GetStringSafe("image"),
                        Rarity = reader.GetStringSafe("rare"),
                        Quality = reader.GetDoubleSafe("quality"),
                        Type = reader.GetStringSafe("type"),
                        Star = reader.GetIntSafe("star"),
                        Level = reader.GetIntSafe("level"),
                        Experience = reader.GetDoubleSafe("experience"),
                        Quantity = reader.GetIntSafe("quantity"),
                        Block = reader.GetBoolean("block"),
                        TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                        Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position"),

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
                        Description = reader.GetStringSafe("description"),

                        Team = new Teams
                        {
                            TeamNumber = reader.GetIntSafe("team_number")
                        },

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

                    // Đọc chuỗi JSON từ Database
                    // string emblemsJson = reader.GetStringSafe("emblems_json");

                    // if (!string.IsNullOrEmpty(emblemsJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Emblem> trong C#
                    //         cardAdmiral.Emblems = JsonHelper.DeserializeEmblems(emblemsJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có emblem, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Emblems = new List<Emblems>();
                    //     }
                    // }

                    // string classesJson = reader.GetStringSafe("classes_json");

                    // if (!string.IsNullOrEmpty(classesJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Classes> trong C#
                    //         cardAdmiral.Class = JsonHelper.DeserializeClasses(classesJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có class, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Class = new Classes();
                    //     }
                    // }

                    UserModules userModule = new UserModules
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                    };

                    UserUpgrades userUpgrade = new UserUpgrades
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                    };

                    cardAdmiral.UserModules = userModule;
                    cardAdmiral.UserUpgrades = userUpgrade;

                    cardAdmirals.Add(cardAdmiral);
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
        return cardAdmirals;
    }
    public async Task<List<CardAdmirals>> GetUserCardAdmiralsTeamAsync(string userId, string teamId, string position)
    {
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_card_admirals_module
                    GROUP BY user_card_admiral_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_card_admirals_upgrade
                    GROUP BY user_card_admiral_id
                )
                SELECT 
                    uc.card_admiral_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block, uc.team_id, uc.position,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN AggregatedModules am ON uc.card_admiral_id = am.user_card_admiral_id
                LEFT JOIN AggregatedUpgrades au ON uc.card_admiral_id = au.user_card_admiral_id
                LEFT JOIN teams t ON t.team_id = uc.team_id
                WHERE uc.user_id = @userId AND uc.team_id = @team_id AND SUBSTRING_INDEX(uc.position, '-', 1) = @position AND c.is_active = TRUE AND c.is_deleted = FALSE";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);
                selectCommand.Parameters.AddWithValue("@team_id", teamId);
                selectCommand.Parameters.AddWithValue("@position", position);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    CardAdmirals cardAdmiral = new CardAdmirals
                    {
                        Id = reader.GetStringSafe("card_admiral_id"),
                        Name = reader.GetStringSafe("name"),
                        Image = reader.GetStringSafe("image"),
                        Rarity = reader.GetStringSafe("rare"),
                        Quality = reader.GetDoubleSafe("quality"),
                        Type = reader.GetStringSafe("type"),
                        Star = reader.GetIntSafe("star"),
                        Level = reader.GetIntSafe("level"),
                        Experience = reader.GetDoubleSafe("experience"),
                        Quantity = reader.GetIntSafe("quantity"),
                        Block = reader.GetBoolean("block"),
                        TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                        Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position"),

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
                        Description = reader.GetStringSafe("description"),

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

                    // Đọc chuỗi JSON từ Database
                    // string emblemsJson = reader.GetStringSafe("emblems_json");

                    // if (!string.IsNullOrEmpty(emblemsJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Emblem> trong C#
                    //         cardAdmiral.Emblems = JsonHelper.DeserializeEmblems(emblemsJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có emblem, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Emblems = new List<Emblems>();
                    //     }
                    // }

                    // string classesJson = reader.GetStringSafe("classes_json");

                    // if (!string.IsNullOrEmpty(classesJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Classes> trong C#
                    //         cardAdmiral.Class = JsonHelper.DeserializeClasses(classesJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có class, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Class = new Classes();
                    //     }
                    // }

                    UserModules userModule = new UserModules
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                    };

                    UserUpgrades userUpgrade = new UserUpgrades
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                    };

                    cardAdmiral.UserModules = userModule;
                    cardAdmiral.UserUpgrades = userUpgrade;

                    cardAdmirals.Add(cardAdmiral);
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
        return cardAdmirals;
    }
    public async Task<List<CardAdmirals>> GetUserCardAdmiralsTeamWithoutPositionAsync(string userId, string teamId)
    {
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_card_admirals_module
                    GROUP BY user_card_admiral_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_card_admirals_upgrade
                    GROUP BY user_card_admiral_id
                )
                SELECT  distinct
                    uc.card_admiral_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block, uc.team_id, uc.position,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN AggregatedModules am ON uc.card_admiral_id = am.user_card_admiral_id
                LEFT JOIN AggregatedUpgrades au ON uc.card_admiral_id = au.user_card_admiral_id
                LEFT JOIN teams t ON t.team_id = uc.team_id
                WHERE uc.user_id = @userId AND uc.team_id = @team_id AND c.is_active = TRUE AND c.is_deleted = FALSE";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);
                selectCommand.Parameters.AddWithValue("@team_id", teamId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    CardAdmirals cardAdmiral = new CardAdmirals
                    {
                        Id = reader.GetStringSafe("card_admiral_id"),
                        Name = reader.GetStringSafe("name"),
                        Image = reader.GetStringSafe("image"),
                        Rarity = reader.GetStringSafe("rare"),
                        Quality = reader.GetDoubleSafe("quality"),
                        Type = reader.GetStringSafe("type"),
                        Star = reader.GetIntSafe("star"),
                        Level = reader.GetIntSafe("level"),
                        Experience = reader.GetDoubleSafe("experience"),
                        // Quantity = reader.GetIntSafe("quantity"),
                        Block = reader.GetBoolean("block"),
                        TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                        Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position"),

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
                        Description = reader.GetStringSafe("description"),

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

                    // Đọc chuỗi JSON từ Database
                    // string emblemsJson = reader.GetStringSafe("emblems_json");

                    // if (!string.IsNullOrEmpty(emblemsJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Emblem> trong C#
                    //         cardAdmiral.Emblems = JsonHelper.DeserializeEmblems(emblemsJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có emblem, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Emblems = new List<Emblems>();
                    //     }
                    // }

                    // string classesJson = reader.GetStringSafe("classes_json");

                    // if (!string.IsNullOrEmpty(classesJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Classes> trong C#
                    //         cardAdmiral.Class = JsonHelper.DeserializeClasses(classesJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có class, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Class = new Classes();
                    //     }
                    // }

                    UserModules userModule = new UserModules
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                    };

                    UserUpgrades userUpgrade = new UserUpgrades
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                    };

                    cardAdmiral.UserModules = userModule;
                    cardAdmiral.UserUpgrades = userUpgrade;

                    cardAdmirals.Add(cardAdmiral);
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
        return cardAdmirals;
    }
    public async Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamAsync(string userId)
    {
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_card_admirals_module
                    GROUP BY user_card_admiral_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_card_admirals_upgrade
                    GROUP BY user_card_admiral_id
                )
                SELECT  distinct
                    uc.card_admiral_id, 
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block, uc.team_id, uc.position, uc.quantity,
                    c.*,
                    COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN AggregatedModules am ON uc.card_admiral_id = am.user_card_admiral_id
                LEFT JOIN AggregatedUpgrades au ON uc.card_admiral_id = au.user_card_admiral_id
                LEFT JOIN teams t ON t.team_id = uc.team_id
                WHERE uc.user_id = @userId 
                    AND t.is_main = 1
                    AND c.is_active = TRUE AND c.is_deleted = FALSE";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    CardAdmirals cardAdmiral = new CardAdmirals
                    {
                        Id = reader.GetStringSafe("card_admiral_id"),
                        Name = reader.GetStringSafe("name"),
                        Image = reader.GetStringSafe("image"),
                        Rarity = reader.GetStringSafe("rare"),
                        Quality = reader.GetDoubleSafe("quality"),
                        Type = reader.GetStringSafe("type"),
                        Star = reader.GetIntSafe("star"),
                        Level = reader.GetIntSafe("level"),
                        Experience = reader.GetDoubleSafe("experience"),
                        Quantity = reader.GetIntSafe("quantity"),
                        Block = reader.GetBoolean("block"),
                        TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                        Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position"),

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
                        Description = reader.GetStringSafe("description"),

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

                    // Đọc chuỗi JSON từ Database
                    // string emblemsJson = reader.GetStringSafe("emblems_json");

                    // if (!string.IsNullOrEmpty(emblemsJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Emblem> trong C#
                    //         cardAdmiral.Emblems = JsonHelper.DeserializeEmblems(emblemsJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có emblem, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Emblems = new List<Emblems>();
                    //     }
                    // }

                    // string classesJson = reader.GetStringSafe("classes_json");

                    // if (!string.IsNullOrEmpty(classesJson))
                    // {
                    //     try
                    //     {
                    //         // Chuyển đổi chuỗi JSON thành List<Classes> trong C#
                    //         cardAdmiral.Class = JsonHelper.DeserializeClasses(classesJson);
                    //     }
                    //     catch
                    //     {
                    //         // Phòng trường hợp Hero không có class, MySQL sinh ra chuỗi "[null]"
                    //         cardAdmiral.Class = new Classes();
                    //     }
                    // }

                    UserModules userModule = new UserModules
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                    };

                    UserUpgrades userUpgrade = new UserUpgrades
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                    };

                    cardAdmiral.UserModules = userModule;
                    cardAdmiral.UserUpgrades = userUpgrade;

                    cardAdmirals.Add(cardAdmiral);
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
        return cardAdmirals;
    }
    public async Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamSimpleAsync(string userId, string teamId)
    {
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT distinct
                    uc.card_admiral_id, 
                    c.name, 
                    c.image, 
                    c.type,
                    uc.rare,
                    uc.quality,
                    uc.star,
                    uc.level,
                    uc.experience,
                    uc.quantity,
                    uc.block,
                    uc.team_id,
                    uc.position
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN teams t ON t.team_id = uc.team_id
            WHERE uc.user_id = @userId 
                AND t.team_id = @team_id
                AND c.is_active = TRUE AND c.is_deleted = FALSE
        ";

            await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@userId", userId);
            selectCommand.Parameters.AddWithValue("@team_id", teamId);

            await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                CardAdmirals cardAdmiral = new CardAdmirals
                {
                    Id = reader.GetStringSafe("card_admiral_id"),
                    Name = reader.GetStringSafe("name"),
                    Image = reader.GetStringSafe("image"),
                    Rarity = reader.GetStringSafe("rare"),
                    Quality = reader.GetDoubleSafe("quality"),
                    Type = reader.GetStringSafe("type"),
                    Star = reader.GetIntSafe("star"),
                    Level = reader.GetIntSafe("level"),
                    Experience = reader.GetDoubleSafe("experience"),
                    Quantity = reader.GetIntSafe("quantity"),
                    Block = reader.GetBoolean("block"),
                    TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                    Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position")
                };

                cardAdmirals.Add(cardAdmiral);
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
        }

        return cardAdmirals;
    }
    public async Task<Dictionary<string, int>> GetUniqueUserCardAdmiralsTypesTeamAsync(string userId, string teamId)
    {
        var result = new Dictionary<string, int>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                SELECT c.type, COUNT(c.type) AS number
                FROM user_card_admirals uc
                LEFT JOIN card_admirals c ON uc.card_admiral_id = c.id 
                WHERE uc.user_id = @userId AND uc.team_id = @team_id AND c.is_active = TRUE AND c.is_deleted = FALSE
                GROUP BY c.type;
            ";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);
                selectCommand.Parameters.AddWithValue("@team_id", teamId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    string type = reader["type"].ToString();
                    int number = Convert.ToInt32(reader["number"]);

                    result[type] = number;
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
        return result;
    }
    public async Task<bool> UpdateTeamUserCardAdmiralAsync(string userId, string teamId, string position, string cardId)
    {
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string updateSQL = @"
            UPDATE user_card_admirals uc INNER JOIN card_admirals c ON c.id = uc.card_admiral_id 
            SET team_id = @team_id, position = @position 
            WHERE uc.user_id = @user_id AND uc.card_admiral_id = @card_admiral_id AND c.is_active = TRUE AND c.is_deleted = FALSE;
        ";

                await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);
                updateCommand.Parameters.AddWithValue("@team_id", teamId);
                updateCommand.Parameters.AddWithValue("@position", position);
                updateCommand.Parameters.AddWithValue("@user_id", userId);
                updateCommand.Parameters.AddWithValue("@card_admiral_id", cardId);

                await updateCommand.ExecuteNonQueryAsync();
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
    public async Task<bool> IsCardInTeamAsync(string userId, string cardId)
    {
        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(cardId))
            return false;

        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Kiểm tra team_id vừa không NULL vừa khác chuỗi rỗng
            string checkSQL = @"
            SELECT 1 
            FROM user_card_admirals 
            WHERE user_id = @user_id 
              AND card_admiral_id = @card_admiral_id 
              AND team_id IS NOT NULL 
              AND team_id != ''
            LIMIT 1;
        ";

            await using MySqlCommand command = new MySqlCommand(checkSQL, connection);
            command.Parameters.AddWithValue("@user_id", userId);
            command.Parameters.AddWithValue("@card_admiral_id", cardId);

            var result = await command.ExecuteScalarAsync();

            // Nếu result khác null tức là card đã được xếp vào một team nào đó
            return result != null && result != DBNull.Value;
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error IsCardInTeam: " + ex.Message);
            return false;
        }
    }
    public async Task<int> GetUserCardAdmiralsCountAsync(string userId, string search, string type, string rare)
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
                FROM card_admirals c
                JOIN user_card_admirals uc ON c.id = uc.card_admiral_id AND c.is_active = TRUE AND c.is_deleted = FALSE
                WHERE uc.user_id = @userId  AND c.is_active = TRUE AND c.is_deleted = FALSE";
                if (!string.IsNullOrEmpty(type) && type != "All")
                {
                    selectSQL += " AND c.type = @type";
                }

                if (!string.IsNullOrEmpty(rare) && rare != "All")
                {
                    selectSQL += " AND c.rare = @rare";
                }

                if (!string.IsNullOrEmpty(search))
                {
                    selectSQL += " AND c.name LIKE CONCAT('%', @search, '%')";
                }

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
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
    public async Task<int> GetUserCardAdmiralsTeamsPositionCountAsync(string userId, string teamId, string position)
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
                FROM user_card_admirals
                WHERE team_id = @team_id 
                AND SUBSTRING_INDEX(position, '-', 1) = @position 
                AND user_id = @userId
                AND is_active = TRUE
                AND is_deleted = FALSE;
            ";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);
                selectCommand.Parameters.AddWithValue("@team_id", teamId);
                selectCommand.Parameters.AddWithValue("@position", position);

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
    public async Task<int> GetUserCardAdmiralsTeamsCountAsync(string userId, string teamId)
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
                FROM user_card_admirals
                WHERE team_id = @team_id 
                AND user_id = @userId
                AND is_active = TRUE
                AND is_deleted = FALSE;
            ";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@userId", userId);
                selectCommand.Parameters.AddWithValue("@team_id", teamId);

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
    public async Task<DatabaseResponseResultDTO<CardAdmirals>> InsertOrUpdateUserCardAdmiralAsync(string userId, CardAdmirals cardAdmiral)
    {
        string connectionString = DatabaseConfig.ConnectionString;
        await using MySqlConnection connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // Query thực hiện Insert hoặc Update nếu đã tồn tại Composite Primary Key (user_id, card_admiral_id)
            string upsertSQL = @"
            INSERT INTO user_card_admirals (
                user_id, card_admiral_id, rare, level, experience, star, quality, block, quantity,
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
                @user_id, @card_admiral_id, @rare, 0, 0, 0, @quality, false, @quantity,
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
            command.Parameters.AddWithValue("@card_admiral_id", cardAdmiral.Id);
            command.Parameters.AddWithValue("@rare", cardAdmiral.Rarity);
            command.Parameters.AddWithValue("@quality", QualityEvaluatorHelper.CheckQuality(cardAdmiral.Rarity));
            command.Parameters.AddWithValue("@quantity", cardAdmiral.Quantity);
            command.Parameters.AddWithValue("@power", cardAdmiral.Power);
            command.Parameters.AddWithValue("@health", cardAdmiral.Health);
            command.Parameters.AddWithValue("@physical_attack", cardAdmiral.PhysicalAttack);
            command.Parameters.AddWithValue("@physical_defense", cardAdmiral.PhysicalDefense);
            command.Parameters.AddWithValue("@magical_attack", cardAdmiral.MagicalAttack);
            command.Parameters.AddWithValue("@magical_defense", cardAdmiral.MagicalDefense);
            command.Parameters.AddWithValue("@chemical_attack", cardAdmiral.ChemicalAttack);
            command.Parameters.AddWithValue("@chemical_defense", cardAdmiral.ChemicalDefense);
            command.Parameters.AddWithValue("@atomic_attack", cardAdmiral.AtomicAttack);
            command.Parameters.AddWithValue("@atomic_defense", cardAdmiral.AtomicDefense);
            command.Parameters.AddWithValue("@mental_attack", cardAdmiral.MentalAttack);
            command.Parameters.AddWithValue("@mental_defense", cardAdmiral.MentalDefense);
            command.Parameters.AddWithValue("@speed", cardAdmiral.Speed);
            command.Parameters.AddWithValue("@critical_damage_rate", cardAdmiral.CriticalDamageRate);
            command.Parameters.AddWithValue("@critical_rate", cardAdmiral.CriticalRate);
            command.Parameters.AddWithValue("@critical_resistance_rate", cardAdmiral.CriticalResistanceRate);
            command.Parameters.AddWithValue("@ignore_critical_rate", cardAdmiral.IgnoreCriticalRate);
            command.Parameters.AddWithValue("@penetration_rate", cardAdmiral.PenetrationRate);
            command.Parameters.AddWithValue("@penetration_resistance_rate", cardAdmiral.PenetrationResistanceRate);
            command.Parameters.AddWithValue("@evasion_rate", cardAdmiral.EvasionRate);
            command.Parameters.AddWithValue("@damage_absorption_rate", cardAdmiral.DamageAbsorptionRate);
            command.Parameters.AddWithValue("@ignore_damage_absorption_rate", cardAdmiral.IgnoreDamageAbsorptionRate);
            command.Parameters.AddWithValue("@absorbed_damage_rate", cardAdmiral.AbsorbedDamageRate);
            command.Parameters.AddWithValue("@vitality_regeneration_rate", cardAdmiral.VitalityRegenerationRate);
            command.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", cardAdmiral.VitalityRegenerationResistanceRate);
            command.Parameters.AddWithValue("@accuracy_rate", cardAdmiral.AccuracyRate);
            command.Parameters.AddWithValue("@lifesteal_rate", cardAdmiral.LifestealRate);
            command.Parameters.AddWithValue("@shield_strength", cardAdmiral.ShieldStrength);
            command.Parameters.AddWithValue("@tenacity", cardAdmiral.Tenacity);
            command.Parameters.AddWithValue("@resistance_rate", cardAdmiral.ResistanceRate);
            command.Parameters.AddWithValue("@combo_rate", cardAdmiral.ComboRate);
            command.Parameters.AddWithValue("@ignore_combo_rate", cardAdmiral.IgnoreComboRate);
            command.Parameters.AddWithValue("@combo_damage_rate", cardAdmiral.ComboDamageRate);
            command.Parameters.AddWithValue("@combo_resistance_rate", cardAdmiral.ComboResistanceRate);
            command.Parameters.AddWithValue("@stun_rate", cardAdmiral.StunRate);
            command.Parameters.AddWithValue("@ignore_stun_rate", cardAdmiral.IgnoreStunRate);
            command.Parameters.AddWithValue("@reflection_rate", cardAdmiral.ReflectionRate);
            command.Parameters.AddWithValue("@ignore_reflection_rate", cardAdmiral.IgnoreReflectionRate);
            command.Parameters.AddWithValue("@reflection_damage_rate", cardAdmiral.ReflectionDamageRate);
            command.Parameters.AddWithValue("@reflection_resistance_rate", cardAdmiral.ReflectionResistanceRate);
            command.Parameters.AddWithValue("@vital_energy", cardAdmiral.VitalEnergy);
            command.Parameters.AddWithValue("@vital_energy_regeneration_rate", cardAdmiral.VitalEnergyRegenerationRate);
            command.Parameters.AddWithValue("@spirit_energy", cardAdmiral.SpiritEnergy);
            command.Parameters.AddWithValue("@spirit_energy_regeneration_rate", cardAdmiral.SpiritEnergyRegenerationRate);
            command.Parameters.AddWithValue("@arcane_energy", cardAdmiral.ArcaneEnergy);
            command.Parameters.AddWithValue("@arcane_energy_regeneration_rate", cardAdmiral.ArcaneEnergyRegenerationRate);
            command.Parameters.AddWithValue("@damage_to_different_faction_rate", cardAdmiral.DamageToDifferentFactionRate);
            command.Parameters.AddWithValue("@resistance_to_different_faction_rate", cardAdmiral.ResistanceToDifferentFactionRate);
            command.Parameters.AddWithValue("@damage_to_same_faction_rate", cardAdmiral.DamageToSameFactionRate);
            command.Parameters.AddWithValue("@resistance_to_same_faction_rate", cardAdmiral.ResistanceToSameFactionRate);
            command.Parameters.AddWithValue("@normal_damage_rate", cardAdmiral.NormalDamageRate);
            command.Parameters.AddWithValue("@normal_resistance_rate", cardAdmiral.NormalResistanceRate);
            command.Parameters.AddWithValue("@skill_damage_rate", cardAdmiral.SkillDamageRate);
            command.Parameters.AddWithValue("@skill_resistance_rate", cardAdmiral.SkillResistanceRate);

            int rowsAffected = await command.ExecuteNonQueryAsync();

            // MySQL quy ước: Insert mới = 1, Update = 2, Không thay đổi = 0
            if (rowsAffected == 1)
            {
                return DatabaseResponseResultDTO<CardAdmirals>.Inserted(cardAdmiral);
            }
            else if (rowsAffected == 2 || rowsAffected == 0)
            {
                return DatabaseResponseResultDTO<CardAdmirals>.Updated(cardAdmiral);
            }

            return DatabaseResponseResultDTO<CardAdmirals>.Failure();
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Database Error: " + ex.Message);
            return DatabaseResponseResultDTO<CardAdmirals>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardAdmirals>>> InsertOrUpdateUserCardAdmiralsBatchAsync(string userId, List<CardAdmirals> cardAdmirals)
    {
        if (cardAdmirals == null || cardAdmirals.Count == 0)
        {
            return new DatabaseResponseResultDTO<BatchOperationResultDTO<CardAdmirals>>
            {
                Data = new BatchOperationResultDTO<CardAdmirals>(),
                OperationType = DatabaseOperationType.None,
                Message = MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        string connectionString = DatabaseConfig.ConnectionString;
        await using var connection = new MySqlConnection(connectionString);

        try
        {
            await connection.OpenAsync();

            // 1. SELECT chỉ đúng 1 cột ID duy nhất để tối ưu RAM và I/O
            var existingIds = new HashSet<string>();
            string checkSql = "SELECT card_admiral_id FROM user_card_admirals WHERE user_id = @user_id;";

            await using (var checkCmd = new MySqlCommand(checkSql, connection))
            {
                checkCmd.Parameters.AddWithValue("@user_id", userId);
                await using var reader = await checkCmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    existingIds.Add(reader.GetString(0));
                }
            }

            // 2. Phân loại Card Heroes trong RAM C#
            var batchResult = new BatchOperationResultDTO<CardAdmirals>();
            foreach (var card in cardAdmirals)
            {
                if (existingIds.Contains(card.Id))
                    batchResult.UpdatedItems.Add(card);
                else
                    batchResult.InsertedItems.Add(card);
            }

            // 3. Thực hiện Bulk Insert/Update
            await using var transaction = await connection.BeginTransactionAsync();

            int batchSize = 200; // Mức an toàn và tối ưu nhất cho ~60 parameters/row
            int totalCards = cardAdmirals.Count;

            // Bỏ Skip().Take(), dùng vòng lặp bước nhảy i += batchSize
            for (int i = 0; i < totalCards; i += batchSize)
            {
                int currentBatchCount = Math.Min(batchSize, totalCards - i);

                var stringBuilder = new System.Text.StringBuilder();
                await using var command = new MySqlCommand { Connection = connection, Transaction = (MySqlTransaction)transaction };

                stringBuilder.Append(@"
            INSERT INTO user_card_admirals (
                user_id, card_admiral_id, rare, level, experience, star, quality, block, quantity,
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

                for (int j = 0; j < currentBatchCount; j++)
                {
                    // Truy cập thẳng index O(1) thay vì Skip/Take
                    var c = cardAdmirals[i + j];

                    stringBuilder.Append($"(@user_id, @card_admiral_id_{j}, @rare_{j}, 0, 0, 0, @quality_{j}, 0, @quantity_{j}, ")
                                 .Append($"@power_{j}, @health_{j}, @physical_attack_{j}, @physical_defense_{j}, @magical_attack_{j}, @magical_defense_{j}, ")
                                 .Append($"@chemical_attack_{j}, @chemical_defense_{j}, @atomic_attack_{j}, @atomic_defense_{j}, @mental_attack_{j}, @mental_defense_{j}, ")
                                 .Append($"@speed_{j}, @critical_damage_rate_{j}, @critical_rate_{j}, @critical_resistance_rate_{j}, @ignore_critical_rate_{j}, ")
                                 .Append($"@penetration_rate_{j}, @penetration_resistance_rate_{j}, ")
                                 .Append($"@evasion_rate_{j}, @damage_absorption_rate_{j}, @ignore_damage_absorption_rate_{j}, @absorbed_damage_rate_{j}, ")
                                 .Append($"@vitality_regeneration_rate_{j}, @vitality_regeneration_resistance_rate_{j}, ")
                                 .Append($"@accuracy_rate_{j}, @lifesteal_rate_{j}, @shield_strength_{j}, @tenacity_{j}, @resistance_rate_{j}, ")
                                 .Append($"@combo_rate_{j}, @ignore_combo_rate_{j}, @combo_damage_rate_{j}, @combo_resistance_rate_{j}, ")
                                 .Append($"@stun_rate_{j}, @ignore_stun_rate_{j}, ")
                                 .Append($"@reflection_rate_{j}, @ignore_reflection_rate_{j}, @reflection_damage_rate_{j}, @reflection_resistance_rate_{j}, ")
                                 .Append($"@vital_energy_{j}, @vital_energy_regeneration_rate_{j}, @spirit_energy_{j}, @spirit_energy_regeneration_rate_{j}, @arcane_energy_{j}, @arcane_energy_regeneration_rate_{j}, ")
                                 .Append($"@damage_to_different_faction_rate_{j}, @resistance_to_different_faction_rate_{j}, ")
                                 .Append($"@damage_to_same_faction_rate_{j}, @resistance_to_same_faction_rate_{j}, ")
                                 .Append($"@normal_damage_rate_{j}, @normal_resistance_rate_{j}, ")
                                 .Append($"@skill_damage_rate_{j}, @skill_resistance_rate_{j}),");

                    // Thêm trực tiếp vào Parameters collection của Command (Không tạo new[] Array phụ)
                    var p = command.Parameters;
                    p.AddWithValue($"@card_admiral_id_{j}", c.Id);
                    p.AddWithValue($"@rare_{j}", c.Rarity);
                    p.AddWithValue($"@quality_{j}", QualityEvaluatorHelper.CheckQuality(c.Rarity));
                    p.AddWithValue($"@quantity_{j}", c.Quantity);
                    p.AddWithValue($"@power_{j}", c.Power);
                    p.AddWithValue($"@health_{j}", c.Health);
                    p.AddWithValue($"@physical_attack_{j}", c.PhysicalAttack);
                    p.AddWithValue($"@physical_defense_{j}", c.PhysicalDefense);
                    p.AddWithValue($"@magical_attack_{j}", c.MagicalAttack);
                    p.AddWithValue($"@magical_defense_{j}", c.MagicalDefense);
                    p.AddWithValue($"@chemical_attack_{j}", c.ChemicalAttack);
                    p.AddWithValue($"@chemical_defense_{j}", c.ChemicalDefense);
                    p.AddWithValue($"@atomic_attack_{j}", c.AtomicAttack);
                    p.AddWithValue($"@atomic_defense_{j}", c.AtomicDefense);
                    p.AddWithValue($"@mental_attack_{j}", c.MentalAttack);
                    p.AddWithValue($"@mental_defense_{j}", c.MentalDefense);
                    p.AddWithValue($"@speed_{j}", c.Speed);
                    p.AddWithValue($"@critical_damage_rate_{j}", c.CriticalDamageRate);
                    p.AddWithValue($"@critical_rate_{j}", c.CriticalRate);
                    p.AddWithValue($"@critical_resistance_rate_{j}", c.CriticalResistanceRate);
                    p.AddWithValue($"@ignore_critical_rate_{j}", c.IgnoreCriticalRate);
                    p.AddWithValue($"@penetration_rate_{j}", c.PenetrationRate);
                    p.AddWithValue($"@penetration_resistance_rate_{j}", c.PenetrationResistanceRate);
                    p.AddWithValue($"@evasion_rate_{j}", c.EvasionRate);
                    p.AddWithValue($"@damage_absorption_rate_{j}", c.DamageAbsorptionRate);
                    p.AddWithValue($"@ignore_damage_absorption_rate_{j}", c.IgnoreDamageAbsorptionRate);
                    p.AddWithValue($"@absorbed_damage_rate_{j}", c.AbsorbedDamageRate);
                    p.AddWithValue($"@vitality_regeneration_rate_{j}", c.VitalityRegenerationRate);
                    p.AddWithValue($"@vitality_regeneration_resistance_rate_{j}", c.VitalityRegenerationResistanceRate);
                    p.AddWithValue($"@accuracy_rate_{j}", c.AccuracyRate);
                    p.AddWithValue($"@lifesteal_rate_{j}", c.LifestealRate);
                    p.AddWithValue($"@shield_strength_{j}", c.ShieldStrength);
                    p.AddWithValue($"@tenacity_{j}", c.Tenacity);
                    p.AddWithValue($"@resistance_rate_{j}", c.ResistanceRate);
                    p.AddWithValue($"@combo_rate_{j}", c.ComboRate);
                    p.AddWithValue($"@ignore_combo_rate_{j}", c.IgnoreComboRate);
                    p.AddWithValue($"@combo_damage_rate_{j}", c.ComboDamageRate);
                    p.AddWithValue($"@combo_resistance_rate_{j}", c.ComboResistanceRate);
                    p.AddWithValue($"@stun_rate_{j}", c.StunRate);
                    p.AddWithValue($"@ignore_stun_rate_{j}", c.IgnoreStunRate);
                    p.AddWithValue($"@reflection_rate_{j}", c.ReflectionRate);
                    p.AddWithValue($"@ignore_reflection_rate_{j}", c.IgnoreReflectionRate);
                    p.AddWithValue($"@reflection_damage_rate_{j}", c.ReflectionDamageRate);
                    p.AddWithValue($"@reflection_resistance_rate_{j}", c.ReflectionResistanceRate);
                    p.AddWithValue($"@vital_energy_{j}", c.VitalEnergy);
                    p.AddWithValue($"@vital_energy_regeneration_rate_{j}", c.VitalEnergyRegenerationRate);
                    p.AddWithValue($"@spirit_energy_{j}", c.SpiritEnergy);
                    p.AddWithValue($"@spirit_energy_regeneration_rate_{j}", c.SpiritEnergyRegenerationRate);
                    p.AddWithValue($"@arcane_energy_{j}", c.ArcaneEnergy);
                    p.AddWithValue($"@arcane_energy_regeneration_rate_{j}", c.ArcaneEnergyRegenerationRate);
                    p.AddWithValue($"@damage_to_different_faction_rate_{j}", c.DamageToDifferentFactionRate);
                    p.AddWithValue($"@resistance_to_different_faction_rate_{j}", c.ResistanceToDifferentFactionRate);
                    p.AddWithValue($"@damage_to_same_faction_rate_{j}", c.DamageToSameFactionRate);
                    p.AddWithValue($"@resistance_to_same_faction_rate_{j}", c.ResistanceToSameFactionRate);
                    p.AddWithValue($"@normal_damage_rate_{j}", c.NormalDamageRate);
                    p.AddWithValue($"@normal_resistance_rate_{j}", c.NormalResistanceRate);
                    p.AddWithValue($"@skill_damage_rate_{j}", c.SkillDamageRate);
                    p.AddWithValue($"@skill_resistance_rate_{j}", c.SkillResistanceRate);
                }

                stringBuilder.Length--; // Xóa dấu phẩy thừa cuối cùng

                stringBuilder.Append(@"
            ON DUPLICATE KEY UPDATE
                quantity = COALESCE(user_card_admirals.quantity, 0) + VALUES(quantity);");

                command.CommandText = stringBuilder.ToString();
                command.Parameters.AddWithValue("@user_id", userId);

                await command.ExecuteNonQueryAsync();
            }

            await transaction.CommitAsync();

            // 4. Trả về kết quả
            var operationType = DatabaseOperationType.None;
            if (batchResult.InsertedItems.Count > 0 && batchResult.UpdatedItems.Count > 0)
                operationType = DatabaseOperationType.Mixed;
            else if (batchResult.InsertedItems.Count > 0)
                operationType = DatabaseOperationType.Inserted;
            else if (batchResult.UpdatedItems.Count > 0)
                operationType = DatabaseOperationType.Updated;

            return new DatabaseResponseResultDTO<BatchOperationResultDTO<CardAdmirals>>
            {
                Data = batchResult,
                OperationType = operationType
            };
        }
        catch (Exception ex)
        {
            Debug.LogError("Batch Error: " + ex.Message);
            return DatabaseResponseResultDTO<BatchOperationResultDTO<CardAdmirals>>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralLevelAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (cardAdmiral == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardAdmiral.Id) || cardAdmiral.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ cardAdmiral không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserCardAdmiralsAsync)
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
            string upsertCardAdmiralSQL = @"
            UPDATE user_card_admirals ua
            JOIN card_admirals a ON ua.card_admiral_id = a.id
            SET ua.level = @level, 
                ua.experience = @experience
            WHERE ua.user_id = @user_id 
            AND ua.card_admiral_id = @card_admiral_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertCardAdmiralSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@card_admiral_id", cardAdmiral.Id);
                command.Parameters.AddWithValue("@level", cardAdmiral.Level);
                command.Parameters.AddWithValue("@experience", cardAdmiral.Experience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: CardAdmiral không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralStarAsync(string userId, CardAdmirals cardAdmiral)
    {
        if (cardAdmiral == null)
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
            UPDATE user_card_admirals uc INNER JOIN card_admirals c ON c.id = uc.card_admiral_id
            SET 
                uc.star = @star, 
                uc.quantity = @quantity
            WHERE uc.user_id = @user_id 
              AND uc.card_admiral_id = @card_admiral_id
              AND (uc.star != @star OR uc.quantity != @quantity)

 AND c.is_active = TRUE AND c.is_deleted = FALSE;
        ";

            await using MySqlCommand updateCommand = new MySqlCommand(updateSQL, connection);

            updateCommand.Parameters.AddWithValue("@user_id", userId);
            updateCommand.Parameters.AddWithValue("@card_admiral_id", cardAdmiral.Id);
            updateCommand.Parameters.AddWithValue("@star", cardAdmiral.Star);
            updateCommand.Parameters.AddWithValue("@quantity", cardAdmiral.Quantity);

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
            Debug.LogError("Error UpdateUserCardAdmiralStar: " + ex.Message);
            return DatabaseResponseResultDTO<bool>.Failure(ex.Message);
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralQuantityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (cardAdmiral == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardAdmiral.Id) || cardAdmiral.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ cardAdmiral không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserCardAdmiralsAsync)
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
            string upsertCardAdmiralSQL = @"
            UPDATE user_card_admirals ua
            JOIN card_admirals a ON ua.card_admiral_id = a.id
            SET ua.quantity = @quantity
            WHERE ua.user_id = @user_id 
            AND ua.card_admiral_id = @card_admiral_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertCardAdmiralSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@card_admiral_id", cardAdmiral.Id);
                command.Parameters.AddWithValue("@quantity", cardAdmiral.Quantity);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: CardAdmiral không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralAffinityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        // 1. Guard Clauses
        if (cardAdmiral == null || string.IsNullOrWhiteSpace(userId) || string.IsNullOrWhiteSpace(cardAdmiral.Id) || cardAdmiral.Level < 1)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Dữ liệu đầu vào hoặc cấp độ cardAdmiral không hợp lệ.");
        }

        string connectionString = DatabaseConfig.ConnectionString;

        await using var connection = new MySqlConnection(connectionString);
        await connection.OpenAsync();

        await using var transaction = await connection.BeginTransactionAsync();

        try
        {
            // -------------------------------------------------------------------------------------
            // BƯỚC 1: NHÓM NGUYÊN LIỆU THEO OBJECT_TYPE VÀ KHẤU TRỪ TỐI ƯU (IN + CASE WHEN)
            // (Được bốc nguyên cấu trúc tối ưu từ InsertOrUpdateUserCardAdmiralsAsync)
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
            string upsertCardAdmiralSQL = @"
            UPDATE user_card_admirals ua
            JOIN card_admirals a ON ua.card_admiral_id = a.id
            SET ua.affinity_level = @affinity_level, 
                ua.affinity_experience = @affinity_experience
            WHERE ua.user_id = @user_id 
            AND ua.card_admiral_id = @card_admiral_id
            AND a.is_active = TRUE 
            AND a.is_deleted = FALSE;";

            int rowsAffected = 0;
            await using (var command = new MySqlCommand(upsertCardAdmiralSQL, connection, transaction))
            {
                command.Parameters.AddWithValue("@user_id", userId);
                command.Parameters.AddWithValue("@card_admiral_id", cardAdmiral.Id);
                command.Parameters.AddWithValue("@affinity_level", cardAdmiral.AffinityLevel);
                command.Parameters.AddWithValue("@affinity_experience", cardAdmiral.AffinityExperience);

                rowsAffected = await command.ExecuteNonQueryAsync();
            }

            if (rowsAffected == 0)
            {
                await transaction.RollbackAsync();
                return DatabaseResponseResultDTO<bool>.Failure("Thất bại: CardAdmiral không tồn tại hoặc đã bị khóa/xóa.");
            }

            await transaction.CommitAsync();

            // Trả về kết quả Thành công (nếu rowsAffected == 1 là insert mới, > 1 là update)
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }
        catch (MySqlException ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync MySqlException]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi Database: {ex.Message}");
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync();
            Debug.LogError($"[UpdateUserCardAdmiralLevelAsync Exception]: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure($"Lỗi hệ thống: {ex.Message}");
        }
    }
    public async Task<CardAdmirals> GetUserCardAdmiralByIdAsync(string userId, string Id)
    {
        CardAdmirals cardAdmiral = new CardAdmirals();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH AggregatedModules AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_module_mult
                    FROM user_card_admirals_module
                    GROUP BY user_card_admiral_id
                ),
                AggregatedUpgrades AS (
                    SELECT user_card_admiral_id, SUM(current_multiplier) AS total_upgrade_mult
                    FROM user_card_admirals_upgrade
                    GROUP BY user_card_admiral_id
                )
                SELECT uc.card_admiral_id,
                    uc.level, uc.quality, uc.experience, uc.star, uc.rare, uc.block, uc.team_id, uc.position,
                    c.*,
                COALESCE(am.total_module_mult, 0) AS module_multiplier,
                    COALESCE(au.total_upgrade_mult, 0) AS upgrade_multiplier,
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                LEFT JOIN AggregatedModules am ON uc.card_admiral_id = am.user_card_admiral_id
                LEFT JOIN AggregatedUpgrades au ON uc.card_admiral_id = au.user_card_admiral_id
                WHERE uc.card_admiral_id = @id AND uc.user_id = @user_id AND c.is_active = TRUE AND c.is_deleted = FALSE";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@id", Id);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    cardAdmiral = new CardAdmirals
                    {
                        Id = reader.GetStringSafe("card_admiral_id"),
                        Image = reader.GetStringSafe("image"),
                        Level = reader.GetIntSafe("level"),
                        Quality = reader.GetDoubleSafe("quality"),
                        Experience = reader.GetDoubleSafe("experience"),
                        Star = reader.GetIntSafe("star"),
                        Block = reader.GetBoolean("block"),
                        TeamId = reader.IsDBNull(reader.GetOrdinal("team_id")) ? null : reader.GetStringSafe("team_id"),
                        Position = reader.IsDBNull(reader.GetOrdinal("position")) ? null : reader.GetStringSafe("position"),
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
                    UserModules userModule = new UserModules
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("module_multiplier"),
                    };

                    UserUpgrades userUpgrade = new UserUpgrades
                    {
                        CurrentMultiplier = reader.GetDoubleSafe("upgrade_multiplier"),
                    };

                    cardAdmiral.UserModules = userModule;
                    cardAdmiral.UserUpgrades = userUpgrade;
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
        return cardAdmiral;
    }
    public async Task<List<string>> GetTeamIdsAsync(string userId)
    {
        List<string> cardAdmiralIds = new List<string>();
        string connectionString = DatabaseConfig.ConnectionString;

        string selectSQL = @"
        SELECT uc.card_admiral_id
        FROM user_card_admirals uc
        INNER JOIN teams t ON uc.team_id = t.team_id AND t.is_main = 1
        WHERE uc.user_id = @user_id AND uc.team_id IS NOT NULL;";

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();
                await using (MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection))
                {
                    selectCommand.Parameters.AddWithValue("@user_id", userId);

                    await using (MySqlDataReader reader = (MySqlDataReader)await selectCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("card_admiral_id")))
                            {
                                cardAdmiralIds.Add(reader.GetString("card_admiral_id"));
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                UnityEngine.Debug.LogError("Error getting team hero IDs: " + ex.Message);
            }
        }

        return cardAdmiralIds;
    }
    public async Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        BaseStats totalStats = new BaseStats();
        List<CardAdmirals> cardAdmirals = new List<CardAdmirals>();
        string connectionString = DatabaseConfig.ConnectionString;

        await using (MySqlConnection connection = new MySqlConnection(connectionString))
        {
            try
            {
                await connection.OpenAsync();

                string selectSQL = @"
                WITH CalculatedCards AS (
                SELECT 
                    c.*,
                    (
                        -- Quality: 0 -> 1.0, 1 -> 1.1
                        (1 + COALESCE(uc.quality, 0) / 10.0) 
                        
                        -- Star: 0 -> 1.0, 1 -> 2.0, 2 -> 3.0
                        * (1 + COALESCE(uc.star, 0)) 
                        
                        -- Level: 0 -> 1.0, 10 -> 1.1
                        * (1 + COALESCE(uc.level, 0) / 100.0) 
                        
                        -- Module: 0/NULL -> 1.0
                        * (1 + COALESCE(ubm.current_multiplier, 0) / 100.0) 
                        
                        -- Upgrade: 0/NULL -> 1.0
                        * (1 + COALESCE(ubu.current_multiplier, 0) / 100.0)
                    ) AS total_multiplier
                FROM user_card_admirals uc
                INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
                INNER JOIN teams t ON uc.team_id = t.team_id AND t.is_main = 1
                LEFT JOIN user_card_admirals_module ubm ON uc.card_admiral_id = ubm.user_card_admiral_id
                LEFT JOIN user_card_admirals_upgrade ubu ON uc.card_admiral_id = ubu.user_card_admiral_id
                WHERE uc.user_id = @user_id AND uc.team_id IS NOT NULL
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
            FROM CalculatedCards;";

                await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
                selectCommand.Parameters.AddWithValue("@user_id", userId);

                await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
                // Chỉ có đúng 1 dòng trả về
                if (await reader.ReadAsync())
                {
                    totalStats.Health = reader.GetDoubleSafe("health");
                    totalStats.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                    totalStats.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                    totalStats.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                    totalStats.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                    totalStats.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                    totalStats.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                    totalStats.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                    totalStats.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                    totalStats.MentalAttack = reader.GetDoubleSafe("mental_attack");
                    totalStats.MentalDefense = reader.GetDoubleSafe("mental_defense");
                    totalStats.Speed = reader.GetDoubleSafe("speed");
                    totalStats.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                    totalStats.CriticalRate = reader.GetDoubleSafe("critical_rate");
                    totalStats.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                    totalStats.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                    totalStats.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                    totalStats.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                    totalStats.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                    totalStats.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                    totalStats.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                    totalStats.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                    totalStats.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                    totalStats.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                    totalStats.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                    totalStats.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                    totalStats.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                    totalStats.Tenacity = reader.GetDoubleSafe("tenacity");
                    totalStats.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                    totalStats.ComboRate = reader.GetDoubleSafe("combo_rate");
                    totalStats.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                    totalStats.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                    totalStats.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                    totalStats.StunRate = reader.GetDoubleSafe("stun_rate");
                    totalStats.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                    totalStats.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                    totalStats.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                    totalStats.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                    totalStats.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                    totalStats.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                    totalStats.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                    totalStats.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                    totalStats.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                    totalStats.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                    totalStats.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                    totalStats.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                    totalStats.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                    totalStats.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                    totalStats.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                    totalStats.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                    totalStats.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                    totalStats.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                    totalStats.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");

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
        return totalStats;
    }
    public async Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId)
    {
        BaseStats totalStats = new BaseStats();
        string connectionString = DatabaseConfig.ConnectionString;

        await using MySqlConnection connection = new MySqlConnection(connectionString);
        try
        {
            await connection.OpenAsync();

            string selectSQL = @"
           SELECT 
                SUM(c.health) AS health,
                SUM(c.physical_attack) AS physical_attack,
                SUM(c.physical_defense) AS physical_defense,
                SUM(c.magical_attack) AS magical_attack,
                SUM(c.magical_defense) AS magical_defense,
                SUM(c.chemical_attack) AS chemical_attack,
                SUM(c.chemical_defense) AS chemical_defense,
                SUM(c.atomic_attack) AS atomic_attack,
                SUM(c.atomic_defense) AS atomic_defense,
                SUM(c.mental_attack) AS mental_attack,
                SUM(c.mental_defense) AS mental_defense,
                SUM(c.speed) AS speed,
                SUM(c.critical_damage_rate) AS critical_damage_rate,
                SUM(c.critical_rate) AS critical_rate,
                SUM(c.critical_resistance_rate) AS critical_resistance_rate,
                SUM(c.ignore_critical_rate) AS ignore_critical_rate,
                SUM(c.penetration_rate) AS penetration_rate,
                SUM(c.penetration_resistance_rate) AS penetration_resistance_rate,
                SUM(c.evasion_rate) AS evasion_rate,
                SUM(c.damage_absorption_rate) AS damage_absorption_rate,
                SUM(c.ignore_damage_absorption_rate) AS ignore_damage_absorption_rate,
                SUM(c.absorbed_damage_rate) AS absorbed_damage_rate,
                SUM(c.vitality_regeneration_rate) AS vitality_regeneration_rate,
                SUM(c.vitality_regeneration_resistance_rate) AS vitality_regeneration_resistance_rate,
                SUM(c.accuracy_rate) AS accuracy_rate,
                SUM(c.lifesteal_rate) AS lifesteal_rate,
                SUM(c.shield_strength) AS shield_strength,
                SUM(c.tenacity) AS tenacity,
                SUM(c.resistance_rate) AS resistance_rate,
                SUM(c.combo_rate) AS combo_rate,
                SUM(c.ignore_combo_rate) AS ignore_combo_rate,
                SUM(c.combo_damage_rate) AS combo_damage_rate,
                SUM(c.combo_resistance_rate) AS combo_resistance_rate,
                SUM(c.stun_rate) AS stun_rate,
                SUM(c.ignore_stun_rate) AS ignore_stun_rate,
                SUM(c.reflection_rate) AS reflection_rate,
                SUM(c.ignore_reflection_rate) AS ignore_reflection_rate,
                SUM(c.reflection_damage_rate) AS reflection_damage_rate,
                SUM(c.reflection_resistance_rate) AS reflection_resistance_rate,
                SUM(c.vital_energy) AS vital_energy,
                SUM(c.vital_energy_regeneration_rate) AS vital_energy_regeneration_rate,
                SUM(c.spirit_energy) AS spirit_energy,
                SUM(c.spirit_energy_regeneration_rate) AS spirit_energy_regeneration_rate,
                SUM(c.arcane_energy) AS arcane_energy,
                SUM(c.arcane_energy_regeneration_rate) AS arcane_energy_regeneration_rate,
                SUM(c.damage_to_different_faction_rate) AS damage_to_different_faction_rate,
                SUM(c.resistance_to_different_faction_rate) AS resistance_to_different_faction_rate,
                SUM(c.damage_to_same_faction_rate) AS damage_to_same_faction_rate,
                SUM(c.resistance_to_same_faction_rate) AS resistance_to_same_faction_rate,
                SUM(c.normal_damage_rate) AS normal_damage_rate,
                SUM(c.normal_resistance_rate) AS normal_resistance_rate,
                SUM(c.skill_damage_rate) AS skill_damage_rate,
                SUM(c.skill_resistance_rate) AS skill_resistance_rate
            FROM user_card_admirals uc
            INNER JOIN card_admirals c ON uc.card_admiral_id = c.id
            WHERE uc.user_id = @user_id AND uc.team_id IS NOT NULL
                AND c.is_active = TRUE AND c.is_deleted = FALSE;";

            await using MySqlCommand selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@user_id", userId);

            await using MySqlDataReader reader = await selectCommand.ExecuteReaderAsync();
            // Chỉ có đúng 1 dòng trả về
            if (await reader.ReadAsync())
            {
                totalStats.Health = reader.GetDoubleSafe("health");
                totalStats.PhysicalAttack = reader.GetDoubleSafe("physical_attack");
                totalStats.PhysicalDefense = reader.GetDoubleSafe("physical_defense");
                totalStats.MagicalAttack = reader.GetDoubleSafe("magical_attack");
                totalStats.MagicalDefense = reader.GetDoubleSafe("magical_defense");
                totalStats.ChemicalAttack = reader.GetDoubleSafe("chemical_attack");
                totalStats.ChemicalDefense = reader.GetDoubleSafe("chemical_defense");
                totalStats.AtomicAttack = reader.GetDoubleSafe("atomic_attack");
                totalStats.AtomicDefense = reader.GetDoubleSafe("atomic_defense");
                totalStats.MentalAttack = reader.GetDoubleSafe("mental_attack");
                totalStats.MentalDefense = reader.GetDoubleSafe("mental_defense");
                totalStats.Speed = reader.GetDoubleSafe("speed");
                totalStats.CriticalDamageRate = reader.GetDoubleSafe("critical_damage_rate");
                totalStats.CriticalRate = reader.GetDoubleSafe("critical_rate");
                totalStats.CriticalResistanceRate = reader.GetDoubleSafe("critical_resistance_rate");
                totalStats.IgnoreCriticalRate = reader.GetDoubleSafe("ignore_critical_rate");
                totalStats.PenetrationRate = reader.GetDoubleSafe("penetration_rate");
                totalStats.PenetrationResistanceRate = reader.GetDoubleSafe("penetration_resistance_rate");
                totalStats.EvasionRate = reader.GetDoubleSafe("evasion_rate");
                totalStats.DamageAbsorptionRate = reader.GetDoubleSafe("damage_absorption_rate");
                totalStats.IgnoreDamageAbsorptionRate = reader.GetDoubleSafe("ignore_damage_absorption_rate");
                totalStats.AbsorbedDamageRate = reader.GetDoubleSafe("absorbed_damage_rate");
                totalStats.VitalityRegenerationRate = reader.GetDoubleSafe("vitality_regeneration_rate");
                totalStats.VitalityRegenerationResistanceRate = reader.GetDoubleSafe("vitality_regeneration_resistance_rate");
                totalStats.AccuracyRate = reader.GetDoubleSafe("accuracy_rate");
                totalStats.LifestealRate = reader.GetDoubleSafe("lifesteal_rate");
                totalStats.ShieldStrength = reader.GetDoubleSafe("shield_strength");
                totalStats.Tenacity = reader.GetDoubleSafe("tenacity");
                totalStats.ResistanceRate = reader.GetDoubleSafe("resistance_rate");
                totalStats.ComboRate = reader.GetDoubleSafe("combo_rate");
                totalStats.IgnoreComboRate = reader.GetDoubleSafe("ignore_combo_rate");
                totalStats.ComboDamageRate = reader.GetDoubleSafe("combo_damage_rate");
                totalStats.ComboResistanceRate = reader.GetDoubleSafe("combo_resistance_rate");
                totalStats.StunRate = reader.GetDoubleSafe("stun_rate");
                totalStats.IgnoreStunRate = reader.GetDoubleSafe("ignore_stun_rate");
                totalStats.ReflectionRate = reader.GetDoubleSafe("reflection_rate");
                totalStats.IgnoreReflectionRate = reader.GetDoubleSafe("ignore_reflection_rate");
                totalStats.ReflectionDamageRate = reader.GetDoubleSafe("reflection_damage_rate");
                totalStats.ReflectionResistanceRate = reader.GetDoubleSafe("reflection_resistance_rate");
                totalStats.VitalEnergy = reader.GetDoubleSafe("vital_energy");
                totalStats.VitalEnergyRegenerationRate = reader.GetDoubleSafe("vital_energy_regeneration_rate");
                totalStats.SpiritEnergy = reader.GetDoubleSafe("spirit_energy");
                totalStats.SpiritEnergyRegenerationRate = reader.GetDoubleSafe("spirit_energy_regeneration_rate");
                totalStats.ArcaneEnergy = reader.GetDoubleSafe("arcane_energy");
                totalStats.ArcaneEnergyRegenerationRate = reader.GetDoubleSafe("arcane_energy_regeneration_rate");
                totalStats.DamageToDifferentFactionRate = reader.GetDoubleSafe("damage_to_different_faction_rate");
                totalStats.ResistanceToDifferentFactionRate = reader.GetDoubleSafe("resistance_to_different_faction_rate");
                totalStats.DamageToSameFactionRate = reader.GetDoubleSafe("damage_to_same_faction_rate");
                totalStats.ResistanceToSameFactionRate = reader.GetDoubleSafe("resistance_to_same_faction_rate");
                totalStats.NormalDamageRate = reader.GetDoubleSafe("normal_damage_rate");
                totalStats.NormalResistanceRate = reader.GetDoubleSafe("normal_resistance_rate");
                totalStats.SkillDamageRate = reader.GetDoubleSafe("skill_damage_rate");
                totalStats.SkillResistanceRate = reader.GetDoubleSafe("skill_resistance_rate");

            }

        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
        }

        return totalStats;
    }
}
