
public static class CollaborationEquipmentMapperHelper
{
    // =====================================================
    // CREATE
    // =====================================================

    public static CollaborationEquipments ToEntity(CollaborationEquipmentCreateDTO dto)
    {
        if (dto == null) return null;

        CollaborationEquipments entity = new CollaborationEquipments
        {
            Id = dto.Id
        };

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // UPDATE
    // =====================================================

    public static CollaborationEquipments UpdateEntity(CollaborationEquipments entity, CollaborationEquipmentUpdateDTO dto)
    {
        if (entity == null || dto == null) return null;

        entity = ApplyToEntity(entity, dto);

        return entity;
    }

    // =====================================================
    // MAPPING
    // =====================================================

    private static CollaborationEquipments ApplyToEntity(CollaborationEquipments entity, CollaborationEquipmentCreateDTO dto)
    {
        entity.Name = dto.Name;
        entity.Image = dto.Image;
        entity.Rarity = dto.Rare;
        entity.Quality = dto.Quality;
        entity.Description = dto.Description;

        if (dto.Stats == null) return entity;

        entity.Power = dto.Stats.Power;
        entity.Health = dto.Stats.Health;
        entity.PhysicalDefense = dto.Stats.PhysicalDefense;
        entity.MagicalAttack = dto.Stats.MagicalAttack;
        entity.MagicalDefense = dto.Stats.MagicalDefense;
        entity.ChemicalAttack = dto.Stats.ChemicalAttack;
        entity.ChemicalDefense = dto.Stats.ChemicalDefense;
        entity.AtomicAttack = dto.Stats.AtomicAttack;
        entity.AtomicDefense = dto.Stats.AtomicDefense;
        entity.MentalAttack = dto.Stats.MentalAttack;
        entity.PhysicalAttack = dto.Stats.PhysicalAttack;
        entity.MentalDefense = dto.Stats.MentalDefense;

        entity.Speed = dto.Stats.Speed;

        entity.CriticalDamageRate = dto.Stats.CriticalDamageRate;
        entity.CriticalRate = dto.Stats.CriticalRate;
        entity.CriticalResistanceRate = dto.Stats.CriticalResistanceRate;
        entity.IgnoreCriticalRate = dto.Stats.IgnoreCriticalRate;

        entity.PenetrationRate = dto.Stats.PenetrationRate;
        entity.PenetrationResistanceRate = dto.Stats.PenetrationResistanceRate;

        entity.EvasionRate = dto.Stats.EvasionRate;

        entity.DamageAbsorptionRate = dto.Stats.DamageAbsorptionRate;
        entity.IgnoreDamageAbsorptionRate = dto.Stats.IgnoreDamageAbsorptionRate;
        entity.AbsorbedDamageRate = dto.Stats.AbsorbedDamageRate;

        entity.VitalityRegenerationRate = dto.Stats.VitalityRegenerationRate;
        entity.VitalityRegenerationResistanceRate = dto.Stats.VitalityRegenerationResistanceRate;

        entity.AccuracyRate = dto.Stats.AccuracyRate;
        entity.LifestealRate = dto.Stats.LifestealRate;

        entity.VitalEnergy = dto.Stats.VitalEnergy;
        entity.VitalEnergyRegenerationRate = dto.Stats.VitalEnergyRegenerationRate;

        entity.SpiritEnergy = dto.Stats.SpiritEnergy;
        entity.SpiritEnergyRegenerationRate = dto.Stats.SpiritEnergyRegenerationRate;

        entity.ArcaneEnergy = dto.Stats.ArcaneEnergy;
        entity.ArcaneEnergyRegenerationRate = dto.Stats.ArcaneEnergyRegenerationRate;

        entity.ShieldStrength = dto.Stats.ShieldStrength;
        entity.Tenacity = dto.Stats.Tenacity;
        entity.ResistanceRate = dto.Stats.ResistanceRate;

        entity.ComboRate = dto.Stats.ComboRate;
        entity.IgnoreComboRate = dto.Stats.IgnoreComboRate;
        entity.ComboDamageRate = dto.Stats.ComboDamageRate;
        entity.ComboResistanceRate = dto.Stats.ComboResistanceRate;

        entity.StunRate = dto.Stats.StunRate;
        entity.IgnoreStunRate = dto.Stats.IgnoreStunRate;

        entity.ReflectionRate = dto.Stats.ReflectionRate;
        entity.IgnoreReflectionRate = dto.Stats.IgnoreReflectionRate;
        entity.ReflectionDamageRate = dto.Stats.ReflectionDamageRate;
        entity.ReflectionResistanceRate = dto.Stats.ReflectionResistanceRate;

        entity.DamageToDifferentFactionRate = dto.Stats.DamageToDifferentFactionRate;
        entity.ResistanceToDifferentFactionRate = dto.Stats.ResistanceToDifferentFactionRate;

        entity.DamageToSameFactionRate = dto.Stats.DamageToSameFactionRate;
        entity.ResistanceToSameFactionRate = dto.Stats.ResistanceToSameFactionRate;

        entity.NormalDamageRate = dto.Stats.NormalDamageRate;
        entity.NormalResistanceRate = dto.Stats.NormalResistanceRate;

        entity.SkillDamageRate = dto.Stats.SkillDamageRate;
        entity.SkillResistanceRate = dto.Stats.SkillResistanceRate;

        entity.PercentAllHealth = dto.Stats.PercentAllHealth;
        entity.PercentAllPhysicalAttack = dto.Stats.PercentAllPhysicalAttack;
        entity.PercentAllPhysicalDefense = dto.Stats.PercentAllPhysicalDefense;
        entity.PercentAllMagicalAttack = dto.Stats.PercentAllMagicalAttack;
        entity.PercentAllMagicalDefense = dto.Stats.PercentAllMagicalDefense;
        entity.PercentAllChemicalAttack = dto.Stats.PercentAllChemicalAttack;
        entity.PercentAllChemicalDefense = dto.Stats.PercentAllChemicalDefense;
        entity.PercentAllAtomicAttack = dto.Stats.PercentAllAtomicAttack;
        entity.PercentAllAtomicDefense = dto.Stats.PercentAllAtomicDefense;
        entity.PercentAllMentalAttack = dto.Stats.PercentAllMentalAttack;
        entity.PercentAllMentalDefense = dto.Stats.PercentAllMentalDefense;

        return entity;
    }

    private static CollaborationEquipments ApplyToEntity(CollaborationEquipments entity, CollaborationEquipmentUpdateDTO dto)
    {
        entity.Name = dto.Name;
        entity.Image = dto.Image;
        entity.Rarity = dto.Rare;
        entity.Quality = dto.Quality;
        entity.Description = dto.Description;

        if (dto.Stats == null) return entity;

        entity.Power = dto.Stats.Power;
        entity.Health = dto.Stats.Health;
        entity.PhysicalDefense = dto.Stats.PhysicalDefense;
        entity.MagicalAttack = dto.Stats.MagicalAttack;
        entity.MagicalDefense = dto.Stats.MagicalDefense;
        entity.ChemicalAttack = dto.Stats.ChemicalAttack;
        entity.ChemicalDefense = dto.Stats.ChemicalDefense;
        entity.AtomicAttack = dto.Stats.AtomicAttack;
        entity.AtomicDefense = dto.Stats.AtomicDefense;
        entity.MentalAttack = dto.Stats.MentalAttack;
        entity.PhysicalAttack = dto.Stats.PhysicalAttack;
        entity.MentalDefense = dto.Stats.MentalDefense;

        entity.Speed = dto.Stats.Speed;

        entity.CriticalDamageRate = dto.Stats.CriticalDamageRate;
        entity.CriticalRate = dto.Stats.CriticalRate;
        entity.CriticalResistanceRate = dto.Stats.CriticalResistanceRate;
        entity.IgnoreCriticalRate = dto.Stats.IgnoreCriticalRate;

        entity.PenetrationRate = dto.Stats.PenetrationRate;
        entity.PenetrationResistanceRate = dto.Stats.PenetrationResistanceRate;

        entity.EvasionRate = dto.Stats.EvasionRate;

        entity.DamageAbsorptionRate = dto.Stats.DamageAbsorptionRate;
        entity.IgnoreDamageAbsorptionRate = dto.Stats.IgnoreDamageAbsorptionRate;
        entity.AbsorbedDamageRate = dto.Stats.AbsorbedDamageRate;

        entity.VitalityRegenerationRate = dto.Stats.VitalityRegenerationRate;
        entity.VitalityRegenerationResistanceRate = dto.Stats.VitalityRegenerationResistanceRate;

        entity.AccuracyRate = dto.Stats.AccuracyRate;
        entity.LifestealRate = dto.Stats.LifestealRate;

        entity.VitalEnergy = dto.Stats.VitalEnergy;
        entity.VitalEnergyRegenerationRate = dto.Stats.VitalEnergyRegenerationRate;

        entity.SpiritEnergy = dto.Stats.SpiritEnergy;
        entity.SpiritEnergyRegenerationRate = dto.Stats.SpiritEnergyRegenerationRate;

        entity.ArcaneEnergy = dto.Stats.ArcaneEnergy;
        entity.ArcaneEnergyRegenerationRate = dto.Stats.ArcaneEnergyRegenerationRate;

        entity.ShieldStrength = dto.Stats.ShieldStrength;
        entity.Tenacity = dto.Stats.Tenacity;
        entity.ResistanceRate = dto.Stats.ResistanceRate;

        entity.ComboRate = dto.Stats.ComboRate;
        entity.IgnoreComboRate = dto.Stats.IgnoreComboRate;
        entity.ComboDamageRate = dto.Stats.ComboDamageRate;
        entity.ComboResistanceRate = dto.Stats.ComboResistanceRate;

        entity.StunRate = dto.Stats.StunRate;
        entity.IgnoreStunRate = dto.Stats.IgnoreStunRate;

        entity.ReflectionRate = dto.Stats.ReflectionRate;
        entity.IgnoreReflectionRate = dto.Stats.IgnoreReflectionRate;
        entity.ReflectionDamageRate = dto.Stats.ReflectionDamageRate;
        entity.ReflectionResistanceRate = dto.Stats.ReflectionResistanceRate;

        entity.DamageToDifferentFactionRate = dto.Stats.DamageToDifferentFactionRate;
        entity.ResistanceToDifferentFactionRate = dto.Stats.ResistanceToDifferentFactionRate;

        entity.DamageToSameFactionRate = dto.Stats.DamageToSameFactionRate;
        entity.ResistanceToSameFactionRate = dto.Stats.ResistanceToSameFactionRate;

        entity.NormalDamageRate = dto.Stats.NormalDamageRate;
        entity.NormalResistanceRate = dto.Stats.NormalResistanceRate;

        entity.SkillDamageRate = dto.Stats.SkillDamageRate;
        entity.SkillResistanceRate = dto.Stats.SkillResistanceRate;

        entity.PercentAllHealth = dto.Stats.PercentAllHealth;
        entity.PercentAllPhysicalAttack = dto.Stats.PercentAllPhysicalAttack;
        entity.PercentAllPhysicalDefense = dto.Stats.PercentAllPhysicalDefense;
        entity.PercentAllMagicalAttack = dto.Stats.PercentAllMagicalAttack;
        entity.PercentAllMagicalDefense = dto.Stats.PercentAllMagicalDefense;
        entity.PercentAllChemicalAttack = dto.Stats.PercentAllChemicalAttack;
        entity.PercentAllChemicalDefense = dto.Stats.PercentAllChemicalDefense;
        entity.PercentAllAtomicAttack = dto.Stats.PercentAllAtomicAttack;
        entity.PercentAllAtomicDefense = dto.Stats.PercentAllAtomicDefense;
        entity.PercentAllMentalAttack = dto.Stats.PercentAllMentalAttack;
        entity.PercentAllMentalDefense = dto.Stats.PercentAllMentalDefense;

        return entity;
    }
}
