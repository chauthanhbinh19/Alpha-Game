using System;
using System.Collections.Generic;

public static class PowerEvaluatorHelper
{
    public static double CalculateTotalMultiplier<T>(T item) where T : IStats
    {
        double qualityBonus = item.Quality / 10.0;
        double starBonus = item.Star;
        double levelBonus = item.Level / 100.0;
        double moduleBonus = (item.UserModules?.CurrentMultiplier ?? 0) / 100.0;
        double upgradeBonus = (item.UserUpgrades?.CurrentMultiplier ?? 0) / 100.0;

        return 1.0 + qualityBonus + starBonus + levelBonus + moduleBonus + upgradeBonus;
    }

    public static T EvaluatePower<T>(T item) where T : IStats
    {
        if (item == null) return default;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );

        return item;
    }

    public static void EvaluatePower(this CardHeroes item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardAdmirals item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardCaptains item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardColonels item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardGenerals item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardMilitaries item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardMonsters item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardSoldiers item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this CardSpells item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }
    public static void EvaluatePower(this Objects item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }

    public static void EvaluatePower(this IStats item)
    {
        if (item == null) return;

        double multiplier = CalculateTotalMultiplier(item);
            
        item.Health *= multiplier;
        item.PhysicalAttack *= multiplier;
        item.PhysicalDefense *= multiplier;
        item.MagicalAttack *= multiplier;
        item.MagicalDefense *= multiplier;
        item.ChemicalAttack *= multiplier;
        item.ChemicalDefense *= multiplier;
        item.AtomicAttack *= multiplier;
        item.AtomicDefense *= multiplier;
        item.MentalAttack *= multiplier;
        item.MentalDefense *= multiplier;
        item.Speed *= multiplier;
        item.CriticalDamageRate *= multiplier;
        item.CriticalRate *= multiplier;
        item.CriticalResistanceRate *= multiplier;
        item.IgnoreCriticalRate *= multiplier;
        item.PenetrationRate *= multiplier;
        item.PenetrationResistanceRate *= multiplier;
        item.EvasionRate *= multiplier;
        item.DamageAbsorptionRate *= multiplier;
        item.IgnoreDamageAbsorptionRate *= multiplier;
        item.AbsorbedDamageRate *= multiplier;
        item.VitalityRegenerationRate *= multiplier;
        item.VitalityRegenerationResistanceRate *= multiplier;
        item.AccuracyRate *= multiplier;
        item.LifestealRate *= multiplier;
        item.VitalEnergy = item.VitalEnergy * multiplier;
        item.VitalEnergyRegenerationRate *= multiplier;
        item.SpiritEnergy = item.SpiritEnergy * multiplier;
        item.SpiritEnergyRegenerationRate *= multiplier;
        item.ArcaneEnergy = item.ArcaneEnergy * multiplier;
        item.ArcaneEnergyRegenerationRate *= multiplier;
        item.ShieldStrength *= multiplier;
        item.Tenacity *= multiplier;
        item.ResistanceRate *= multiplier;
        item.ComboRate *= multiplier;
        item.IgnoreComboRate *= multiplier;
        item.ComboDamageRate *= multiplier;
        item.ComboResistanceRate *= multiplier;
        item.StunRate *= multiplier;
        item.IgnoreStunRate *= multiplier;
        item.ReflectionRate *= multiplier;
        item.IgnoreReflectionRate *= multiplier;
        item.ReflectionDamageRate *= multiplier;
        item.ReflectionResistanceRate *= multiplier;
        item.DamageToDifferentFactionRate *= multiplier;
        item.ResistanceToDifferentFactionRate *= multiplier;
        item.DamageToSameFactionRate *= multiplier;
        item.ResistanceToSameFactionRate *= multiplier;
        item.NormalDamageRate *= multiplier;
        item.NormalResistanceRate *= multiplier;
        item.SkillDamageRate *= multiplier;
        item.SkillResistanceRate *= multiplier;

        item.Power = PowerHelper.CalculatePower(
            item.Health,
            item.PhysicalAttack, item.PhysicalDefense,
            item.MagicalAttack, item.MagicalDefense,
            item.ChemicalAttack, item.ChemicalDefense,
            item.AtomicAttack, item.AtomicDefense,
            item.MentalAttack, item.MentalDefense,
            item.Speed,
            item.CriticalDamageRate, item.CriticalRate, item.CriticalResistanceRate, item.IgnoreCriticalRate,
            item.PenetrationRate, item.PenetrationResistanceRate, item.EvasionRate,
            item.DamageAbsorptionRate, item.IgnoreDamageAbsorptionRate, item.AbsorbedDamageRate,
            item.VitalityRegenerationRate, item.VitalityRegenerationResistanceRate,
            item.AccuracyRate, item.LifestealRate,
            item.ShieldStrength, item.Tenacity, item.ResistanceRate,
            item.ComboRate, item.IgnoreComboRate, item.ComboDamageRate, item.ComboResistanceRate,
            item.StunRate, item.IgnoreStunRate,
            item.ReflectionRate, item.IgnoreReflectionRate, item.ReflectionDamageRate, item.ReflectionResistanceRate,
            item.VitalEnergy, item.VitalEnergyRegenerationRate,
            item.SpiritEnergy, item.SpiritEnergyRegenerationRate,
            item.ArcaneEnergy, item.ArcaneEnergyRegenerationRate,
            item.DamageToDifferentFactionRate, item.ResistanceToDifferentFactionRate,
            item.DamageToSameFactionRate, item.ResistanceToSameFactionRate,
            item.NormalDamageRate, item.NormalResistanceRate,
            item.SkillDamageRate, item.SkillResistanceRate
        );
    }

    public static List<T> EvaluatePower<T>(List<T> list) where T : IStats
    {
        if (list == null) return null;

        foreach (var item in list)
        {
            EvaluatePower(item);
        }

        return list;
    }
}