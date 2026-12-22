using System;
using System.Collections.Generic;

public class CardStatRegistry : ICardStatAccessor
{
    private readonly struct StatBinding
    {
        public readonly Func<CardBase, double> GetBase;
        public readonly Func<CardBase, double> GetCurrent;
        public readonly Action<CardBase, double, CardBase> SetCurrent;

        public StatBinding(
            Func<CardBase, double> getBase,
            Func<CardBase, double> getCurrent,
            Action<CardBase, double, CardBase> setCurrent)
        {
            GetBase = getBase;
            GetCurrent = getCurrent;
            SetCurrent = setCurrent;
        }
    }

    private readonly Dictionary<string, StatBinding> _bindings = new()
    {
        { AppConstants.EffectProperty.HEALTH, new(c => c.Health, c => c.CurrentHealth, (c, v, s) => c.SetCurrentHealth(v, s)) },
        { AppConstants.EffectProperty.PHYSICAL_ATTACK, new(c => c.PhysicalAttack, c => c.CurrentPhysicalAttack, (c, v, _) => c.CurrentPhysicalAttack = v) },
        { AppConstants.EffectProperty.PHYSICAL_DEFENSE, new(c => c.PhysicalDefense, c => c.CurrentPhysicalDefense, (c, v, _) => c.CurrentPhysicalDefense = v) },
        { AppConstants.EffectProperty.MAGICAL_ATTACK, new(c => c.MagicalAttack, c => c.CurrentMagicalAttack, (c, v, _) => c.CurrentMagicalAttack = v) },
        { AppConstants.EffectProperty.MAGICAL_DEFENSE, new(c => c.MagicalDefense, c => c.CurrentMagicalDefense, (c, v, _) => c.CurrentMagicalDefense = v) },
        { AppConstants.EffectProperty.CHEMICAL_ATTACK, new(c => c.ChemicalAttack, c => c.CurrentChemicalAttack, (c, v, _) => c.CurrentChemicalAttack = v) },
        { AppConstants.EffectProperty.CHEMICAL_DEFENSE, new(c => c.ChemicalDefense, c => c.CurrentChemicalDefense, (c, v, _) => c.CurrentChemicalDefense = v) },
        { AppConstants.EffectProperty.ATOMIC_ATTACK, new(c => c.AtomicAttack, c => c.CurrentAtomicAttack, (c, v, _) => c.CurrentAtomicAttack = v) },
        { AppConstants.EffectProperty.ATOMIC_DEFENSE, new(c => c.AtomicDefense, c => c.CurrentAtomicDefense, (c, v, _) => c.CurrentAtomicDefense = v) },
        { AppConstants.EffectProperty.MENTAL_ATTACK, new(c => c.MentalAttack, c => c.CurrentMentalAttack, (c, v, _) => c.CurrentMentalAttack = v) },
        { AppConstants.EffectProperty.MENTAL_DEFENSE, new(c => c.MentalDefense, c => c.CurrentMentalDefense, (c, v, _) => c.CurrentMentalDefense = v) },
        { AppConstants.EffectProperty.SPEED, new(c => c.Speed, c => c.CurrentSpeed, (c, v, _) => c.CurrentSpeed = v) },
        { AppConstants.EffectProperty.CRITICAL_DAMAGE_RATE, new(c => c.CriticalDamageRate, c => c.CurrentCriticalDamageRate, (c, v, _) => c.CurrentCriticalDamageRate = v) },
        { AppConstants.EffectProperty.CRITICAL_RATE, new(c => c.CriticalRate, c => c.CurrentCriticalRate, (c, v, _) => c.CurrentCriticalRate = v) },
        { AppConstants.EffectProperty.CRITICAL_RESISTANCE_RATE, new(c => c.CriticalResistanceRate, c => c.CurrentCriticalResistanceRate, (c, v, _) => c.CurrentCriticalResistanceRate = v) },
        { AppConstants.EffectProperty.IGNORE_CRITICAL_RATE, new(c => c.IgnoreCriticalRate, c => c.CurrentIgnoreCriticalRate, (c, v, _) => c.CurrentIgnoreCriticalRate = v) },
        { AppConstants.EffectProperty.PENETRATION_RATE, new(c => c.PenetrationRate, c => c.CurrentPenetrationRate, (c, v, _) => c.CurrentPenetrationRate = v) },
        { AppConstants.EffectProperty.PENETRATION_RESISTANCE_RATE, new(c => c.PenetrationResistanceRate, c => c.CurrentPenetrationResistanceRate, (c, v, _) => c.CurrentPenetrationResistanceRate = v) },
        { AppConstants.EffectProperty.EVASION_RATE, new(c => c.EvasionRate, c => c.CurrentEvasionRate, (c, v, _) => c.CurrentEvasionRate = v) },
        { AppConstants.EffectProperty.DAMAGE_ABSORPTION_RATE, new(c => c.DamageAbsorptionRate, c => c.CurrentDamageAbsorptionRate, (c, v, _) => c.CurrentDamageAbsorptionRate = v) },
        { AppConstants.EffectProperty.IGNORE_DAMAGE_ABSORPTION_RATE, new(c => c.IgnoreDamageAbsorptionRate, c => c.CurrentIgnoreDamageAbsorptionRate, (c, v, _) => c.CurrentIgnoreDamageAbsorptionRate = v) },
        { AppConstants.EffectProperty.ABSORBED_DAMAGE_RATE, new(c => c.AbsorbedDamageRate, c => c.CurrentAbsorbedDamageRate, (c, v, _) => c.CurrentAbsorbedDamageRate = v) },
        { AppConstants.EffectProperty.VITALITY_REGENERATION_RATE, new(c => c.VitalityRegenerationRate, c => c.CurrentVitalityRegenerationRate, (c, v, _) => c.CurrentVitalityRegenerationRate = v) },
        { AppConstants.EffectProperty.VITALITY_REGENERATION_RESISTANCE_RATE, new(c => c.VitalityRegenerationResistanceRate, c => c.CurrentVitalityRegenerationResistanceRate, (c, v, _) => c.CurrentVitalityRegenerationResistanceRate = v) },
        { AppConstants.EffectProperty.ACCURACY_RATE, new(c => c.AccuracyRate, c => c.CurrentAccuracyRate, (c, v, _) => c.CurrentAccuracyRate = v) },
        { AppConstants.EffectProperty.LIFESTEAL_RATE, new(c => c.LifestealRate, c => c.CurrentLifestealRate, (c, v, _) => c.CurrentLifestealRate = v) },
        { AppConstants.EffectProperty.VITAL_ENERGY, new(c => c.VitalEnergy, c => c.CurrentVitalEnergy, (c, v, _) => c.CurrentVitalEnergy = v) },
        { AppConstants.EffectProperty.VITAL_ENERGY_REGENERATION_RATE, new(c => c.VitalEnergyRegenerationRate, c => c.CurrentVitalEnergyRegenerationRate, (c, v, _) => c.CurrentVitalEnergyRegenerationRate = v) },
        { AppConstants.EffectProperty.SPIRIT_ENERGY, new(c => c.SpiritEnergy, c => c.CurrentSpiritEnergy, (c, v, _) => c.CurrentSpiritEnergy = v) },
        { AppConstants.EffectProperty.SPIRIT_ENERGY_REGENERATION_RATE, new(c => c.SpiritEnergyRegenerationRate, c => c.CurrentSpiritEnergyRegenerationRate, (c, v, _) => c.CurrentSpiritEnergyRegenerationRate = v) },
        { AppConstants.EffectProperty.ARCANE_ENERGY, new(c => c.ArcaneEnergy, c => c.CurrentArcaneEnergy, (c, v, _) => c.CurrentArcaneEnergy = v) },
        { AppConstants.EffectProperty.ARCANE_ENERGY_REGENERATION_RATE, new(c => c.ArcaneEnergyRegenerationRate, c => c.CurrentArcaneEnergyRegenerationRate, (c, v, _) => c.CurrentArcaneEnergyRegenerationRate = v) },
        { AppConstants.EffectProperty.SHIELD_STRENGTH, new(c => c.ShieldStrength, c => c.CurrentShieldStrength, (c, v, _) => c.CurrentShieldStrength = v) },
        { AppConstants.EffectProperty.TENACITY, new(c => c.Tenacity, c => c.CurrentTenacity, (c, v, _) => c.CurrentTenacity = v) },
        { AppConstants.EffectProperty.RESISTANCE_RATE, new(c => c.ResistanceRate, c => c.CurrentResistanceRate, (c, v, _) => c.CurrentResistanceRate = v) },
        { AppConstants.EffectProperty.COMBO_RATE, new(c => c.ComboRate, c => c.CurrentComboRate, (c, v, _) => c.CurrentComboRate = v) },
        { AppConstants.EffectProperty.IGNORE_COMBO_RATE, new(c => c.IgnoreComboRate, c => c.CurrentIgnoreComboRate, (c, v, _) => c.CurrentIgnoreComboRate = v) },
        { AppConstants.EffectProperty.COMBO_DAMAGE_RATE, new(c => c.ComboDamageRate, c => c.CurrentComboDamageRate, (c, v, _) => c.CurrentComboDamageRate = v) },
        { AppConstants.EffectProperty.COMBO_RESISTANCE_RATE, new(c => c.ComboResistanceRate, c => c.CurrentComboResistanceRate, (c, v, _) => c.CurrentComboResistanceRate = v) },
        { AppConstants.EffectProperty.STUN_RATE, new(c => c.StunRate, c => c.CurrentStunRate, (c, v, _) => c.CurrentStunRate = v) },
        { AppConstants.EffectProperty.IGNORE_STUN_RATE, new(c => c.IgnoreStunRate, c => c.CurrentIgnoreStunRate, (c, v, _) => c.CurrentIgnoreStunRate = v) },
        { AppConstants.EffectProperty.REFLECTION_RATE, new(c => c.ReflectionRate, c => c.CurrentReflectionRate, (c, v, _) => c.CurrentReflectionRate = v) },
        { AppConstants.EffectProperty.IGNORE_REFLECTION_RATE, new(c => c.IgnoreReflectionRate, c => c.CurrentIgnoreReflectionRate, (c, v, _) => c.CurrentIgnoreReflectionRate = v) },
        { AppConstants.EffectProperty.REFLECTION_DAMAGE_RATE, new(c => c.ReflectionDamageRate, c => c.CurrentReflectionDamageRate, (c, v, _) => c.CurrentReflectionDamageRate = v) },
        { AppConstants.EffectProperty.REFLECTION_RESISTANCE_RATE, new(c => c.ReflectionResistanceRate, c => c.CurrentReflectionResistanceRate, (c, v, _) => c.CurrentReflectionResistanceRate = v) },
        { AppConstants.EffectProperty.DAMAGE_TO_DIFFERENT_FACTION_RATE, new(c => c.DamageToDifferentFactionRate, c => c.CurrentDamageToDifferentFactionRate, (c, v, _) => c.CurrentDamageToDifferentFactionRate = v) },
        { AppConstants.EffectProperty.RESISTANCE_TO_DIFFERENT_FACTION_RATE, new(c => c.ResistanceToDifferentFactionRate, c => c.CurrentResistanceToDifferentFactionRate, (c, v, _) => c.CurrentResistanceToDifferentFactionRate = v) },
        { AppConstants.EffectProperty.DAMAGE_TO_SAME_FACTION_RATE, new(c => c.DamageToSameFactionRate, c => c.CurrentDamageToSameFactionRate, (c, v, _) => c.CurrentDamageToSameFactionRate = v) },
        { AppConstants.EffectProperty.RESISTANCE_TO_SAME_FACTION_RATE, new(c => c.ResistanceToSameFactionRate, c => c.CurrentResistanceToSameFactionRate, (c, v, _) => c.CurrentResistanceToSameFactionRate = v) },
        { AppConstants.EffectProperty.NORMAL_DAMAGE_RATE, new(c => c.NormalDamageRate, c => c.CurrentNormalDamageRate, (c, v, _) => c.CurrentNormalDamageRate = v) },
        { AppConstants.EffectProperty.NORMAL_RESISTANCE_RATE, new(c => c.NormalResistanceRate, c => c.CurrentNormalResistanceRate, (c, v, _) => c.CurrentNormalResistanceRate = v) },
        { AppConstants.EffectProperty.SKILL_DAMAGE_RATE, new(c => c.SkillDamageRate, c => c.CurrentSkillDamageRate, (c, v, _) => c.CurrentSkillDamageRate = v) },
        { AppConstants.EffectProperty.SKILL_RESISTANCE_RATE, new(c => c.SkillResistanceRate, c => c.CurrentSkillResistanceRate, (c, v, _) => c.CurrentSkillResistanceRate = v) }
    };

    public bool HasStat(string propertyCode) => !string.IsNullOrEmpty(propertyCode) && _bindings.ContainsKey(propertyCode);

    public double GetBase(CardBase card, string propertyCode) => _bindings[propertyCode].GetBase(card);

    public double GetCurrent(CardBase card, string propertyCode) => _bindings[propertyCode].GetCurrent(card);

    public void SetCurrent(CardBase card, string propertyCode, double value, CardBase source = null)
        => _bindings[propertyCode].SetCurrent(card, value, source);
}
