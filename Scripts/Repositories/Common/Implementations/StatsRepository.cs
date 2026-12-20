using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using MySqlConnector;
using UnityEngine;

public class StatsRepository : IStatsRepository
{
    public async Task<Stats> GetStatByIdAsync(string id)
    {
        Stats stat = null;
        if (string.IsNullOrWhiteSpace(id))
        {
            return stat;
        }

        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT * FROM stats
            WHERE id = @id AND is_deleted = FALSE
            LIMIT 1;";

            await using var selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@id", id);

            await using var reader = await selectCommand.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                stat = MapStatsFromReader(reader);
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"GetStatByIdAsync Error: {ex.Message}");
        }

        return stat;
    }

    public async Task<List<Stats>> GetAllStatsAsync()
    {
        List<Stats> stats = new List<Stats>();

        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
        SELECT * FROM stats
        WHERE is_deleted = FALSE;";

            await using var selectCommand = new MySqlCommand(selectSQL, connection);

            await using var reader = await selectCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                Stats stat = MapStatsFromReader(reader);
                if (stat != null)
                {
                    stats.Add(stat);
                }
            }
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"GetAllStatsAsync Error: {ex.Message}");
        }

        return stats;
    }

    private static Stats MapStatsFromReader(MySqlDataReader reader)
    {
        return new Stats
        {
            Id = reader.GetStringSafe("id"),
            Name = reader.GetStringSafe("name"),
            CodeName = reader.GetStringSafe("code_name"),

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

    public async Task<Stats> GetStatsByCodeNameAsync(string codeName)
    {
        Stats stat = new Stats();
        string connectionString = DatabaseConfig.ConnectionString;

        try
        {
            await using var connection = new MySqlConnection(connectionString);
            await connection.OpenAsync();

            string selectSQL = @"
            SELECT * FROM stats
            WHERE code_name = @codeName AND is_deleted = FALSE";

            await using var selectCommand = new MySqlCommand(selectSQL, connection);
            selectCommand.Parameters.AddWithValue("@codeName", codeName);

            await using var reader = await selectCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                stat = new Stats
                {
                    Id = reader.GetStringSafe("id"),
                    Name = reader.GetStringSafe("name"),
                    CodeName = reader.GetStringSafe("code_name"),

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
        }
        catch (MySqlException ex)
        {
            Debug.LogError("Error: " + ex.Message);
        }

        return stat;
    }

    public async Task<DatabaseResponseResultDTO<Stats>> InsertStatsAsync(Stats stat)
    {
        if (stat == null)
        {
            return DatabaseResponseResultDTO<Stats>.Failure("Stats data is null.");
        }

        string id = string.IsNullOrWhiteSpace(stat.Id)
            ? Guid.NewGuid().ToString("N")
            : stat.Id;

        string insertSQL = @"
    INSERT INTO stats (
        id, name, code_name,
        power, health,
        physical_attack, physical_defense,
        magical_attack, magical_defense,
        chemical_attack, chemical_defense,
        atomic_attack, atomic_defense,
        mental_attack, mental_defense,
        speed, critical_damage_rate, critical_rate, critical_resistance_rate, ignore_critical_rate,
        penetration_rate, penetration_resistance_rate,
        evasion_rate, damage_absorption_rate, ignore_damage_absorption_rate, absorbed_damage_rate,
        vitality_regeneration_rate, vitality_regeneration_resistance_rate,
        accuracy_rate, lifesteal_rate, shield_strength, tenacity, resistance_rate,
        combo_rate, ignore_combo_rate, combo_damage_rate, combo_resistance_rate,
        stun_rate, ignore_stun_rate,
        reflection_rate, ignore_reflection_rate, reflection_damage_rate, reflection_resistance_rate,
        vital_energy, vital_energy_regeneration_rate,
        spirit_energy, spirit_energy_regeneration_rate,
        arcane_energy, arcane_energy_regeneration_rate,
        damage_to_different_faction_rate, resistance_to_different_faction_rate,
        damage_to_same_faction_rate, resistance_to_same_faction_rate,
        normal_damage_rate, normal_resistance_rate,
        skill_damage_rate, skill_resistance_rate,
        percent_all_health,
        percent_all_physical_attack, percent_all_physical_defense,
        percent_all_magical_attack, percent_all_magical_defense,
        percent_all_chemical_attack, percent_all_chemical_defense,
        percent_all_atomic_attack, percent_all_atomic_defense,
        percent_all_mental_attack, percent_all_mental_defense,
        is_deleted, is_active
    ) VALUES (
        @id, @name, @code_name,
        @power, @health,
        @physical_attack, @physical_defense,
        @magical_attack, @magical_defense,
        @chemical_attack, @chemical_defense,
        @atomic_attack, @atomic_defense,
        @mental_attack, @mental_defense,
        @speed, @critical_damage_rate, @critical_rate, @critical_resistance_rate, @ignore_critical_rate,
        @penetration_rate, @penetration_resistance_rate,
        @evasion_rate, @damage_absorption_rate, @ignore_damage_absorption_rate, @absorbed_damage_rate,
        @vitality_regeneration_rate, @vitality_regeneration_resistance_rate,
        @accuracy_rate, @lifesteal_rate, @shield_strength, @tenacity, @resistance_rate,
        @combo_rate, @ignore_combo_rate, @combo_damage_rate, @combo_resistance_rate,
        @stun_rate, @ignore_stun_rate,
        @reflection_rate, @ignore_reflection_rate, @reflection_damage_rate, @reflection_resistance_rate,
        @vital_energy, @vital_energy_regeneration_rate,
        @spirit_energy, @spirit_energy_regeneration_rate,
        @arcane_energy, @arcane_energy_regeneration_rate,
        @damage_to_different_faction_rate, @resistance_to_different_faction_rate,
        @damage_to_same_faction_rate, @resistance_to_same_faction_rate,
        @normal_damage_rate, @normal_resistance_rate,
        @skill_damage_rate, @skill_resistance_rate,
        @percent_all_health,
        @percent_all_physical_attack, @percent_all_physical_defense,
        @percent_all_magical_attack, @percent_all_magical_defense,
        @percent_all_chemical_attack, @percent_all_chemical_defense,
        @percent_all_atomic_attack, @percent_all_atomic_defense,
        @percent_all_mental_attack, @percent_all_mental_defense,
        FALSE, TRUE
    );";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var cmd = new MySqlCommand(insertSQL, connection);
            cmd.Parameters.AddWithValue("@id", id);
            BindStatsParameters(cmd, stat);

            int affected = await cmd.ExecuteNonQueryAsync();
            if (affected <= 0)
            {
                var fail = DatabaseResponseResultDTO<Stats>.Failure(MessageConstants.FAILED_TO_EXECUTE_ACTION);
                fail.AffectedRows = 0;
                return fail;
            }

            stat.Id = id;
            var result = DatabaseResponseResultDTO<Stats>.Inserted(stat, isChangePower: true);
            result.AffectedRows = affected;
            return result;
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"InsertStatsAsync Error: {ex.Message}");
            return DatabaseResponseResultDTO<Stats>.Failure(
                ex.Message,
                errorCode: ex.Number.ToString());
        }
    }

    public async Task<DatabaseResponseResultDTO<Stats>> UpdateStatsAsync(Stats stat)
    {
        if (stat == null || string.IsNullOrWhiteSpace(stat.Id))
        {
            return DatabaseResponseResultDTO<Stats>.Failure("Stats or Stats.Id is invalid.");
        }

        string updateSQL = @"
    UPDATE stats SET
        name = @name,
        code_name = @code_name,
        power = @power,
        health = @health,
        physical_attack = @physical_attack,
        physical_defense = @physical_defense,
        magical_attack = @magical_attack,
        magical_defense = @magical_defense,
        chemical_attack = @chemical_attack,
        chemical_defense = @chemical_defense,
        atomic_attack = @atomic_attack,
        atomic_defense = @atomic_defense,
        mental_attack = @mental_attack,
        mental_defense = @mental_defense,
        speed = @speed,
        critical_damage_rate = @critical_damage_rate,
        critical_rate = @critical_rate,
        critical_resistance_rate = @critical_resistance_rate,
        ignore_critical_rate = @ignore_critical_rate,
        penetration_rate = @penetration_rate,
        penetration_resistance_rate = @penetration_resistance_rate,
        evasion_rate = @evasion_rate,
        damage_absorption_rate = @damage_absorption_rate,
        ignore_damage_absorption_rate = @ignore_damage_absorption_rate,
        absorbed_damage_rate = @absorbed_damage_rate,
        vitality_regeneration_rate = @vitality_regeneration_rate,
        vitality_regeneration_resistance_rate = @vitality_regeneration_resistance_rate,
        accuracy_rate = @accuracy_rate,
        lifesteal_rate = @lifesteal_rate,
        shield_strength = @shield_strength,
        tenacity = @tenacity,
        resistance_rate = @resistance_rate,
        combo_rate = @combo_rate,
        ignore_combo_rate = @ignore_combo_rate,
        combo_damage_rate = @combo_damage_rate,
        combo_resistance_rate = @combo_resistance_rate,
        stun_rate = @stun_rate,
        ignore_stun_rate = @ignore_stun_rate,
        reflection_rate = @reflection_rate,
        ignore_reflection_rate = @ignore_reflection_rate,
        reflection_damage_rate = @reflection_damage_rate,
        reflection_resistance_rate = @reflection_resistance_rate,
        vital_energy = @vital_energy,
        vital_energy_regeneration_rate = @vital_energy_regeneration_rate,
        spirit_energy = @spirit_energy,
        spirit_energy_regeneration_rate = @spirit_energy_regeneration_rate,
        arcane_energy = @arcane_energy,
        arcane_energy_regeneration_rate = @arcane_energy_regeneration_rate,
        damage_to_different_faction_rate = @damage_to_different_faction_rate,
        resistance_to_different_faction_rate = @resistance_to_different_faction_rate,
        damage_to_same_faction_rate = @damage_to_same_faction_rate,
        resistance_to_same_faction_rate = @resistance_to_same_faction_rate,
        normal_damage_rate = @normal_damage_rate,
        normal_resistance_rate = @normal_resistance_rate,
        skill_damage_rate = @skill_damage_rate,
        skill_resistance_rate = @skill_resistance_rate,
        percent_all_health = @percent_all_health,
        percent_all_physical_attack = @percent_all_physical_attack,
        percent_all_physical_defense = @percent_all_physical_defense,
        percent_all_magical_attack = @percent_all_magical_attack,
        percent_all_magical_defense = @percent_all_magical_defense,
        percent_all_chemical_attack = @percent_all_chemical_attack,
        percent_all_chemical_defense = @percent_all_chemical_defense,
        percent_all_atomic_attack = @percent_all_atomic_attack,
        percent_all_atomic_defense = @percent_all_atomic_defense,
        percent_all_mental_attack = @percent_all_mental_attack,
        percent_all_mental_defense = @percent_all_mental_defense
    WHERE id = @id AND is_deleted = FALSE;";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var cmd = new MySqlCommand(updateSQL, connection);
            cmd.Parameters.AddWithValue("@id", stat.Id);
            BindStatsParameters(cmd, stat);

            int affected = await cmd.ExecuteNonQueryAsync();
            if (affected <= 0)
            {
                var fail = DatabaseResponseResultDTO<Stats>.Failure("No stats record found to update.");
                fail.AffectedRows = 0;
                return fail;
            }

            var result = DatabaseResponseResultDTO<Stats>.Updated(stat, isChangePower: true);
            result.AffectedRows = affected;
            return result;
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"UpdateStatsAsync Error: {ex.Message}");
            return DatabaseResponseResultDTO<Stats>.Failure(
                ex.Message,
                errorCode: ex.Number.ToString());
        }
    }

    public async Task<DatabaseResponseResultDTO<bool>> DeleteStatsAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            return DatabaseResponseResultDTO<bool>.Failure("Stats id is invalid.");
        }

        string deleteSQL = @"
    UPDATE stats
    SET is_deleted = TRUE, is_active = FALSE
    WHERE id = @id AND is_deleted = FALSE;";

        try
        {
            await using var connection = new MySqlConnection(DatabaseConfig.ConnectionString);
            await connection.OpenAsync();

            await using var cmd = new MySqlCommand(deleteSQL, connection);
            cmd.Parameters.AddWithValue("@id", id);

            int affected = await cmd.ExecuteNonQueryAsync();
            if (affected <= 0)
            {
                var fail = DatabaseResponseResultDTO<bool>.Failure("No stats record found to delete.");
                fail.AffectedRows = 0;
                return fail;
            }

            var result = DatabaseResponseResultDTO<bool>.Deleted(
                true,
                message: "Deleted successfully.",
                isChangePower: true);
            result.AffectedRows = affected;
            return result;
        }
        catch (MySqlException ex)
        {
            Debug.LogError($"DeleteStatsAsync Error: {ex.Message}");
            return DatabaseResponseResultDTO<bool>.Failure(
                ex.Message,
                errorCode: ex.Number.ToString());
        }
    }

    private static void BindStatsParameters(MySqlCommand cmd, Stats stat)
    {
        cmd.Parameters.AddWithValue("@name", stat.Name ?? string.Empty);
        cmd.Parameters.AddWithValue("@code_name", (object)stat.CodeName ?? DBNull.Value);

        cmd.Parameters.AddWithValue("@power", stat.Power);
        cmd.Parameters.AddWithValue("@health", stat.Health);
        cmd.Parameters.AddWithValue("@physical_attack", stat.PhysicalAttack);
        cmd.Parameters.AddWithValue("@physical_defense", stat.PhysicalDefense);
        cmd.Parameters.AddWithValue("@magical_attack", stat.MagicalAttack);
        cmd.Parameters.AddWithValue("@magical_defense", stat.MagicalDefense);
        cmd.Parameters.AddWithValue("@chemical_attack", stat.ChemicalAttack);
        cmd.Parameters.AddWithValue("@chemical_defense", stat.ChemicalDefense);
        cmd.Parameters.AddWithValue("@atomic_attack", stat.AtomicAttack);
        cmd.Parameters.AddWithValue("@atomic_defense", stat.AtomicDefense);
        cmd.Parameters.AddWithValue("@mental_attack", stat.MentalAttack);
        cmd.Parameters.AddWithValue("@mental_defense", stat.MentalDefense);
        cmd.Parameters.AddWithValue("@speed", stat.Speed);
        cmd.Parameters.AddWithValue("@critical_damage_rate", stat.CriticalDamageRate);
        cmd.Parameters.AddWithValue("@critical_rate", stat.CriticalRate);
        cmd.Parameters.AddWithValue("@critical_resistance_rate", stat.CriticalResistanceRate);
        cmd.Parameters.AddWithValue("@ignore_critical_rate", stat.IgnoreCriticalRate);
        cmd.Parameters.AddWithValue("@penetration_rate", stat.PenetrationRate);
        cmd.Parameters.AddWithValue("@penetration_resistance_rate", stat.PenetrationResistanceRate);
        cmd.Parameters.AddWithValue("@evasion_rate", stat.EvasionRate);
        cmd.Parameters.AddWithValue("@damage_absorption_rate", stat.DamageAbsorptionRate);
        cmd.Parameters.AddWithValue("@ignore_damage_absorption_rate", stat.IgnoreDamageAbsorptionRate);
        cmd.Parameters.AddWithValue("@absorbed_damage_rate", stat.AbsorbedDamageRate);
        cmd.Parameters.AddWithValue("@vitality_regeneration_rate", stat.VitalityRegenerationRate);
        cmd.Parameters.AddWithValue("@vitality_regeneration_resistance_rate", stat.VitalityRegenerationResistanceRate);
        cmd.Parameters.AddWithValue("@accuracy_rate", stat.AccuracyRate);
        cmd.Parameters.AddWithValue("@lifesteal_rate", stat.LifestealRate);
        cmd.Parameters.AddWithValue("@shield_strength", stat.ShieldStrength);
        cmd.Parameters.AddWithValue("@tenacity", stat.Tenacity);
        cmd.Parameters.AddWithValue("@resistance_rate", stat.ResistanceRate);
        cmd.Parameters.AddWithValue("@combo_rate", stat.ComboRate);
        cmd.Parameters.AddWithValue("@ignore_combo_rate", stat.IgnoreComboRate);
        cmd.Parameters.AddWithValue("@combo_damage_rate", stat.ComboDamageRate);
        cmd.Parameters.AddWithValue("@combo_resistance_rate", stat.ComboResistanceRate);
        cmd.Parameters.AddWithValue("@stun_rate", stat.StunRate);
        cmd.Parameters.AddWithValue("@ignore_stun_rate", stat.IgnoreStunRate);
        cmd.Parameters.AddWithValue("@reflection_rate", stat.ReflectionRate);
        cmd.Parameters.AddWithValue("@ignore_reflection_rate", stat.IgnoreReflectionRate);
        cmd.Parameters.AddWithValue("@reflection_damage_rate", stat.ReflectionDamageRate);
        cmd.Parameters.AddWithValue("@reflection_resistance_rate", stat.ReflectionResistanceRate);
        cmd.Parameters.AddWithValue("@vital_energy", stat.VitalEnergy);
        cmd.Parameters.AddWithValue("@vital_energy_regeneration_rate", stat.VitalEnergyRegenerationRate);
        cmd.Parameters.AddWithValue("@spirit_energy", stat.SpiritEnergy);
        cmd.Parameters.AddWithValue("@spirit_energy_regeneration_rate", stat.SpiritEnergyRegenerationRate);
        cmd.Parameters.AddWithValue("@arcane_energy", stat.ArcaneEnergy);
        cmd.Parameters.AddWithValue("@arcane_energy_regeneration_rate", stat.ArcaneEnergyRegenerationRate);
        cmd.Parameters.AddWithValue("@damage_to_different_faction_rate", stat.DamageToDifferentFactionRate);
        cmd.Parameters.AddWithValue("@resistance_to_different_faction_rate", stat.ResistanceToDifferentFactionRate);
        cmd.Parameters.AddWithValue("@damage_to_same_faction_rate", stat.DamageToSameFactionRate);
        cmd.Parameters.AddWithValue("@resistance_to_same_faction_rate", stat.ResistanceToSameFactionRate);
        cmd.Parameters.AddWithValue("@normal_damage_rate", stat.NormalDamageRate);
        cmd.Parameters.AddWithValue("@normal_resistance_rate", stat.NormalResistanceRate);
        cmd.Parameters.AddWithValue("@skill_damage_rate", stat.SkillDamageRate);
        cmd.Parameters.AddWithValue("@skill_resistance_rate", stat.SkillResistanceRate);
        cmd.Parameters.AddWithValue("@percent_all_health", stat.PercentAllHealth);
        cmd.Parameters.AddWithValue("@percent_all_physical_attack", stat.PercentAllPhysicalAttack);
        cmd.Parameters.AddWithValue("@percent_all_physical_defense", stat.PercentAllPhysicalDefense);
        cmd.Parameters.AddWithValue("@percent_all_magical_attack", stat.PercentAllMagicalAttack);
        cmd.Parameters.AddWithValue("@percent_all_magical_defense", stat.PercentAllMagicalDefense);
        cmd.Parameters.AddWithValue("@percent_all_chemical_attack", stat.PercentAllChemicalAttack);
        cmd.Parameters.AddWithValue("@percent_all_chemical_defense", stat.PercentAllChemicalDefense);
        cmd.Parameters.AddWithValue("@percent_all_atomic_attack", stat.PercentAllAtomicAttack);
        cmd.Parameters.AddWithValue("@percent_all_atomic_defense", stat.PercentAllAtomicDefense);
        cmd.Parameters.AddWithValue("@percent_all_mental_attack", stat.PercentAllMentalAttack);
        cmd.Parameters.AddWithValue("@percent_all_mental_defense", stat.PercentAllMentalDefense);
    }
}
