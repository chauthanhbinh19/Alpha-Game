using System.ComponentModel.DataAnnotations;

public class StatsBaseDTO
{
    [Required]
    [StringLength(255)]
    public string Name { get; set; }

    [StringLength(255)]
    public string CodeName { get; set; }

    [Range(0, double.MaxValue)]
    public double Power { get; set; }

    [Range(0, double.MaxValue)]
    public double Health { get; set; }

    [Range(0, double.MaxValue)]
    public double PhysicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PhysicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double MagicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double MagicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double ChemicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double ChemicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double AtomicAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double AtomicDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double MentalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double MentalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double Speed { get; set; }

    [Range(0, double.MaxValue)]
    public double CriticalDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double CriticalRate { get; set; }

    [Range(0, double.MaxValue)]
    public double CriticalResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double IgnoreCriticalRate { get; set; }

    [Range(0, double.MaxValue)]
    public double PenetrationRate { get; set; }

    [Range(0, double.MaxValue)]
    public double PenetrationResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double EvasionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double DamageAbsorptionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double IgnoreDamageAbsorptionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double AbsorbedDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double VitalityRegenerationRate { get; set; }

    [Range(0, double.MaxValue)]
    public double VitalityRegenerationResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double AccuracyRate { get; set; }

    [Range(0, double.MaxValue)]
    public double LifestealRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ShieldStrength { get; set; }

    [Range(0, double.MaxValue)]
    public double Tenacity { get; set; }

    [Range(0, double.MaxValue)]
    public double ResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ComboRate { get; set; }

    [Range(0, double.MaxValue)]
    public double IgnoreComboRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ComboDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ComboResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double StunRate { get; set; }

    [Range(0, double.MaxValue)]
    public double IgnoreStunRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ReflectionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double IgnoreReflectionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ReflectionDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ReflectionResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double VitalEnergy { get; set; }

    [Range(0, double.MaxValue)]
    public double VitalEnergyRegenerationRate { get; set; }

    [Range(0, double.MaxValue)]
    public double SpiritEnergy { get; set; }

    [Range(0, double.MaxValue)]
    public double SpiritEnergyRegenerationRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ArcaneEnergy { get; set; }

    [Range(0, double.MaxValue)]
    public double ArcaneEnergyRegenerationRate { get; set; }

    [Range(0, double.MaxValue)]
    public double DamageToDifferentFactionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ResistanceToDifferentFactionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double DamageToSameFactionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double ResistanceToSameFactionRate { get; set; }

    [Range(0, double.MaxValue)]
    public double NormalDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double NormalResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double SkillDamageRate { get; set; }

    [Range(0, double.MaxValue)]
    public double SkillResistanceRate { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllHealth { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllPhysicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllPhysicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllMagicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllMagicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllChemicalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllChemicalDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllAtomicAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllAtomicDefense { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllMentalAttack { get; set; }

    [Range(0, double.MaxValue)]
    public double PercentAllMentalDefense { get; set; }
}