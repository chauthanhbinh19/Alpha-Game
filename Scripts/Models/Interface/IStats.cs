using System;

public interface IStats
{
    public string Id { get; set; }
    public string CodeName { get; set; }
    public string AvailabilityType { get; set; }
    public int Star { get; set; }
    public int CurrentStar { get; set; }
    public int Level { get; set; }
    public double Experience { get; set; }
    public int AffinityLevel { get; set; }
    public double AffinityExperience { get; set; }
    public double Quality { get; set; }
    public int Quantity { get; set; }
    public double Power { get; set; }
    public double Health { get; set; }
    public double PhysicalAttack { get; set; }
    public double PhysicalDefense { get; set; }
    public double MagicalAttack { get; set; }
    public double MagicalDefense { get; set; }
    public double ChemicalAttack { get; set; }
    public double ChemicalDefense { get; set; }
    public double AtomicAttack { get; set; }
    public double AtomicDefense { get; set; }
    public double MentalAttack { get; set; }
    public double MentalDefense { get; set; }
    public double Speed { get; set; }
    public double CriticalDamageRate { get; set; }
    public double CriticalRate { get; set; }
    public double CriticalResistanceRate { get; set; }
    public double IgnoreCriticalRate { get; set; }
    public double PenetrationRate { get; set; }
    public double PenetrationResistanceRate { get; set; }
    public double EvasionRate { get; set; }
    public double DamageAbsorptionRate { get; set; }
    public double IgnoreDamageAbsorptionRate { get; set; }
    public double AbsorbedDamageRate { get; set; }
    public double VitalityRegenerationRate { get; set; }
    public double VitalityRegenerationResistanceRate { get; set; }
    public double AccuracyRate { get; set; }
    public double LifestealRate { get; set; }
    public double VitalEnergy { get; set; }
    public double VitalEnergyRegenerationRate { get; set; }
    public double SpiritEnergy { get; set; }
    public double SpiritEnergyRegenerationRate { get; set; }
    public double ArcaneEnergy { get; set; }
    public double ArcaneEnergyRegenerationRate { get; set; }
    public double ShieldStrength { get; set; }
    public double Tenacity { get; set; }
    public double ResistanceRate { get; set; }
    public double ComboRate { get; set; }
    public double IgnoreComboRate { get; set; }
    public double ComboDamageRate { get; set; }
    public double ComboResistanceRate { get; set; }
    public double StunRate { get; set; }
    public double IgnoreStunRate { get; set; }
    public double ReflectionRate { get; set; }
    public double IgnoreReflectionRate { get; set; }
    public double ReflectionDamageRate { get; set; }
    public double ReflectionResistanceRate { get; set; }
    public double DamageToDifferentFactionRate { get; set; }
    public double ResistanceToDifferentFactionRate { get; set; }
    public double DamageToSameFactionRate { get; set; }
    public double ResistanceToSameFactionRate { get; set; }
    public double NormalDamageRate { get; set; }
    public double NormalResistanceRate { get; set; }
    public double SkillDamageRate { get; set; }
    public double SkillResistanceRate { get; set; }

    public double PercentAllHealth { get; set; }
    public double PercentAllPhysicalAttack { get; set; }
    public double PercentAllPhysicalDefense { get; set; }
    public double PercentAllMagicalAttack { get; set; }
    public double PercentAllMagicalDefense { get; set; }
    public double PercentAllChemicalAttack { get; set; }
    public double PercentAllChemicalDefense { get; set; }
    public double PercentAllAtomicAttack { get; set; }
    public double PercentAllAtomicDefense { get; set; }
    public double PercentAllMentalAttack { get; set; }
    public double PercentAllMentalDefense { get; set; }

    public string StatType => GetType().Name;
    public UserModules UserModules { get; set; }
    public UserUpgrades UserUpgrades { get; set; }
}