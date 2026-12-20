public static class StatMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static Stats ToEntity(StatsCreateDTO dto)
    {
        if (dto == null) return null;

        Stats entity = new Stats
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static Stats UpdateEntity(Stats entity, StatsUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static Stats ApplyToEntity(Stats entity, StatsCreateDTO dto)
    {
        entity.IsActive = dto.IsActive;
        return ApplyBaseToEntity(entity, dto);
    }

    private static Stats ApplyToEntity(Stats entity, StatsUpdateDTO dto)
    {
        entity.IsActive = dto.IsActive;
        return ApplyBaseToEntity(entity, dto);
    }

    private static Stats ApplyBaseToEntity(Stats entity, StatsBaseDTO dto)
    {
        entity.Name = dto.Name;
        entity.CodeName = dto.CodeName;

        entity.Power = dto.Power;
        entity.Health = dto.Health;
        entity.PhysicalAttack = dto.PhysicalAttack;
        entity.PhysicalDefense = dto.PhysicalDefense;
        entity.MagicalAttack = dto.MagicalAttack;
        entity.MagicalDefense = dto.MagicalDefense;
        entity.ChemicalAttack = dto.ChemicalAttack;
        entity.ChemicalDefense = dto.ChemicalDefense;
        entity.AtomicAttack = dto.AtomicAttack;
        entity.AtomicDefense = dto.AtomicDefense;
        entity.MentalAttack = dto.MentalAttack;
        entity.MentalDefense = dto.MentalDefense;
        entity.Speed = dto.Speed;

        entity.CriticalDamageRate = dto.CriticalDamageRate;
        entity.CriticalRate = dto.CriticalRate;
        entity.CriticalResistanceRate = dto.CriticalResistanceRate;
        entity.IgnoreCriticalRate = dto.IgnoreCriticalRate;

        entity.PenetrationRate = dto.PenetrationRate;
        entity.PenetrationResistanceRate = dto.PenetrationResistanceRate;

        entity.EvasionRate = dto.EvasionRate;
        entity.DamageAbsorptionRate = dto.DamageAbsorptionRate;
        entity.IgnoreDamageAbsorptionRate = dto.IgnoreDamageAbsorptionRate;
        entity.AbsorbedDamageRate = dto.AbsorbedDamageRate;

        entity.VitalityRegenerationRate = dto.VitalityRegenerationRate;
        entity.VitalityRegenerationResistanceRate = dto.VitalityRegenerationResistanceRate;

        entity.AccuracyRate = dto.AccuracyRate;
        entity.LifestealRate = dto.LifestealRate;
        entity.ShieldStrength = dto.ShieldStrength;
        entity.Tenacity = dto.Tenacity;
        entity.ResistanceRate = dto.ResistanceRate;

        entity.ComboRate = dto.ComboRate;
        entity.IgnoreComboRate = dto.IgnoreComboRate;
        entity.ComboDamageRate = dto.ComboDamageRate;
        entity.ComboResistanceRate = dto.ComboResistanceRate;

        entity.StunRate = dto.StunRate;
        entity.IgnoreStunRate = dto.IgnoreStunRate;

        entity.ReflectionRate = dto.ReflectionRate;
        entity.IgnoreReflectionRate = dto.IgnoreReflectionRate;
        entity.ReflectionDamageRate = dto.ReflectionDamageRate;
        entity.ReflectionResistanceRate = dto.ReflectionResistanceRate;

        entity.VitalEnergy = dto.VitalEnergy;
        entity.VitalEnergyRegenerationRate = dto.VitalEnergyRegenerationRate;
        entity.SpiritEnergy = dto.SpiritEnergy;
        entity.SpiritEnergyRegenerationRate = dto.SpiritEnergyRegenerationRate;
        entity.ArcaneEnergy = dto.ArcaneEnergy;
        entity.ArcaneEnergyRegenerationRate = dto.ArcaneEnergyRegenerationRate;

        entity.DamageToDifferentFactionRate = dto.DamageToDifferentFactionRate;
        entity.ResistanceToDifferentFactionRate = dto.ResistanceToDifferentFactionRate;
        entity.DamageToSameFactionRate = dto.DamageToSameFactionRate;
        entity.ResistanceToSameFactionRate = dto.ResistanceToSameFactionRate;

        entity.NormalDamageRate = dto.NormalDamageRate;
        entity.NormalResistanceRate = dto.NormalResistanceRate;
        entity.SkillDamageRate = dto.SkillDamageRate;
        entity.SkillResistanceRate = dto.SkillResistanceRate;

        entity.PercentAllHealth = dto.PercentAllHealth;
        entity.PercentAllPhysicalAttack = dto.PercentAllPhysicalAttack;
        entity.PercentAllPhysicalDefense = dto.PercentAllPhysicalDefense;
        entity.PercentAllMagicalAttack = dto.PercentAllMagicalAttack;
        entity.PercentAllMagicalDefense = dto.PercentAllMagicalDefense;
        entity.PercentAllChemicalAttack = dto.PercentAllChemicalAttack;
        entity.PercentAllChemicalDefense = dto.PercentAllChemicalDefense;
        entity.PercentAllAtomicAttack = dto.PercentAllAtomicAttack;
        entity.PercentAllAtomicDefense = dto.PercentAllAtomicDefense;
        entity.PercentAllMentalAttack = dto.PercentAllMentalAttack;
        entity.PercentAllMentalDefense = dto.PercentAllMentalDefense;

        return entity;
    }
}
