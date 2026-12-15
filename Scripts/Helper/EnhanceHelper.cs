public static class EnhanceHelper
{
    public static UserRanks EnhanceRanks(UserRanks userRank, int level, double multiplier = 1)
    {
        int startLevel = userRank.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userRank.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userRank.PhysicalAttack += 15000000 * statMultiplier;
                userRank.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userRank.MagicalAttack += 15000000 * statMultiplier;
                userRank.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userRank.ChemicalAttack += 15000000 * statMultiplier;
                userRank.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userRank.AtomicAttack += 15000000 * statMultiplier;
                userRank.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userRank.MentalAttack += 15000000 * statMultiplier;
                userRank.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userRank.Speed += 15000000 * statMultiplier;
                userRank.CriticalDamageRate += 0.1 * statMultiplier;
                userRank.CriticalRate += 0.1 * statMultiplier;
                userRank.CriticalResistanceRate += 0.1 * statMultiplier;
                userRank.IgnoreCriticalRate += 0.1 * statMultiplier;
                userRank.PenetrationRate += 0.1 * statMultiplier;
                userRank.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userRank.EvasionRate += 0.1 * statMultiplier;
                userRank.DamageAbsorptionRate += 0.1 * statMultiplier;
                userRank.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userRank.AbsorbedDamageRate += 0.1 * statMultiplier;
                userRank.VitalityRegenerationRate += 0.1 * statMultiplier;
                userRank.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userRank.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userRank.LifestealRate += 0.1 * statMultiplier;
                userRank.VitalEnergy += 15000000 * statMultiplier;
                userRank.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.SpiritEnergy += 15000000 * statMultiplier;
                userRank.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.ArcaneEnergy += 15000000 * statMultiplier;
                userRank.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userRank.Tenacity += 0.5 * statMultiplier;
                userRank.ResistanceRate += 0.1 * statMultiplier;
                userRank.ComboRate += 0.1 * statMultiplier;
                userRank.IgnoreComboRate += 0.1 * statMultiplier;
                userRank.ComboDamageRate += 0.1 * statMultiplier;
                userRank.ComboResistanceRate += 0.1 * statMultiplier;
                userRank.StunRate += 0.1 * statMultiplier;
                userRank.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userRank.ReflectionRate += 0.1 * statMultiplier;
                userRank.IgnoreReflectionRate += 0.1 * statMultiplier;
                userRank.ReflectionDamageRate += 0.1 * statMultiplier;
                userRank.ReflectionResistanceRate += 0.1 * statMultiplier;
                userRank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userRank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userRank.DamageToSameFactionRate += 0.1 * statMultiplier;
                userRank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userRank.NormalDamageRate += 0.1 * statMultiplier;
                userRank.NormalResistanceRate += 0.1 * statMultiplier;
                userRank.SkillDamageRate += 0.1 * statMultiplier;
                userRank.SkillResistanceRate += 0.1 * statMultiplier;
                userRank.PercentAllHealth += 5 * statMultiplier;
                userRank.PercentAllPhysicalAttack += 5 * statMultiplier;
                userRank.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userRank.PercentAllMagicalAttack += 5 * statMultiplier;
                userRank.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userRank.PercentAllChemicalAttack += 5 * statMultiplier;
                userRank.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userRank.PercentAllAtomicAttack += 5 * statMultiplier;
                userRank.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userRank.PercentAllMentalAttack += 5 * statMultiplier;
                userRank.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userRank.PhysicalAttack += 15000000 * statMultiplier;
                userRank.MagicalAttack += 15000000 * statMultiplier;
                userRank.ChemicalAttack += 15000000 * statMultiplier;
                userRank.AtomicAttack += 15000000 * statMultiplier;
                userRank.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userRank.PhysicalDefense += 15000000 * statMultiplier;
                userRank.MagicalDefense += 15000000 * statMultiplier;
                userRank.ChemicalDefense += 15000000 * statMultiplier;
                userRank.AtomicDefense += 15000000 * statMultiplier;
                userRank.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userRank.Speed += 15000000 * statMultiplier;
                userRank.CriticalDamageRate += 0.1 * statMultiplier;
                userRank.CriticalRate += 0.1 * statMultiplier;
                userRank.PenetrationRate += 0.1 * statMultiplier;
                userRank.EvasionRate += 0.1 * statMultiplier;
                userRank.DamageAbsorptionRate += 0.1 * statMultiplier;
                userRank.VitalityRegenerationRate += 0.1 * statMultiplier;
                userRank.AccuracyRate += 0.1 * statMultiplier;
                userRank.LifestealRate += 0.1 * statMultiplier;
                userRank.VitalEnergy += 15000000 * statMultiplier;
                userRank.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.SpiritEnergy += 15000000 * statMultiplier;
                userRank.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.ArcaneEnergy += 15000000 * statMultiplier;
                userRank.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userRank.ShieldStrength += 15000000 * statMultiplier;
                userRank.Tenacity += 0.5 * statMultiplier;
                userRank.ResistanceRate += 0.1 * statMultiplier;
                userRank.ComboRate += 0.1 * statMultiplier;
                userRank.ReflectionRate += 0.1 * statMultiplier;
                userRank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userRank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userRank.DamageToSameFactionRate += 0.1 * statMultiplier;
                userRank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userRank.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userRank;
    }
    public static UserMasters EnhanceMasters(UserMasters userMaster, int level, double multiplier = 1)
    {
        int startLevel = userMaster.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userMaster.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userMaster.PhysicalAttack += 15000000 * statMultiplier;
                userMaster.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userMaster.MagicalAttack += 15000000 * statMultiplier;
                userMaster.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userMaster.ChemicalAttack += 15000000 * statMultiplier;
                userMaster.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userMaster.AtomicAttack += 15000000 * statMultiplier;
                userMaster.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userMaster.MentalAttack += 15000000 * statMultiplier;
                userMaster.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userMaster.Speed += 15000000 * statMultiplier;
                userMaster.CriticalDamageRate += 0.1 * statMultiplier;
                userMaster.CriticalRate += 0.1 * statMultiplier;
                userMaster.CriticalResistanceRate += 0.1 * statMultiplier;
                userMaster.IgnoreCriticalRate += 0.1 * statMultiplier;
                userMaster.PenetrationRate += 0.1 * statMultiplier;
                userMaster.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userMaster.EvasionRate += 0.1 * statMultiplier;
                userMaster.DamageAbsorptionRate += 0.1 * statMultiplier;
                userMaster.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userMaster.AbsorbedDamageRate += 0.1 * statMultiplier;
                userMaster.VitalityRegenerationRate += 0.1 * statMultiplier;
                userMaster.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userMaster.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userMaster.LifestealRate += 0.1 * statMultiplier;
                userMaster.VitalEnergy += 15000000 * statMultiplier;
                userMaster.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.SpiritEnergy += 15000000 * statMultiplier;
                userMaster.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.ArcaneEnergy += 15000000 * statMultiplier;
                userMaster.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userMaster.Tenacity += 0.5 * statMultiplier;
                userMaster.ResistanceRate += 0.1 * statMultiplier;
                userMaster.ComboRate += 0.1 * statMultiplier;
                userMaster.IgnoreComboRate += 0.1 * statMultiplier;
                userMaster.ComboDamageRate += 0.1 * statMultiplier;
                userMaster.ComboResistanceRate += 0.1 * statMultiplier;
                userMaster.StunRate += 0.1 * statMultiplier;
                userMaster.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userMaster.ReflectionRate += 0.1 * statMultiplier;
                userMaster.IgnoreReflectionRate += 0.1 * statMultiplier;
                userMaster.ReflectionDamageRate += 0.1 * statMultiplier;
                userMaster.ReflectionResistanceRate += 0.1 * statMultiplier;
                userMaster.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userMaster.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userMaster.DamageToSameFactionRate += 0.1 * statMultiplier;
                userMaster.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userMaster.NormalDamageRate += 0.1 * statMultiplier;
                userMaster.NormalResistanceRate += 0.1 * statMultiplier;
                userMaster.SkillDamageRate += 0.1 * statMultiplier;
                userMaster.SkillResistanceRate += 0.1 * statMultiplier;
                userMaster.PercentAllHealth += 5 * statMultiplier;
                userMaster.PercentAllPhysicalAttack += 5 * statMultiplier;
                userMaster.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userMaster.PercentAllMagicalAttack += 5 * statMultiplier;
                userMaster.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userMaster.PercentAllChemicalAttack += 5 * statMultiplier;
                userMaster.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userMaster.PercentAllAtomicAttack += 5 * statMultiplier;
                userMaster.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userMaster.PercentAllMentalAttack += 5 * statMultiplier;
                userMaster.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userMaster.PhysicalAttack += 15000000 * statMultiplier;
                userMaster.MagicalAttack += 15000000 * statMultiplier;
                userMaster.ChemicalAttack += 15000000 * statMultiplier;
                userMaster.AtomicAttack += 15000000 * statMultiplier;
                userMaster.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userMaster.PhysicalDefense += 15000000 * statMultiplier;
                userMaster.MagicalDefense += 15000000 * statMultiplier;
                userMaster.ChemicalDefense += 15000000 * statMultiplier;
                userMaster.AtomicDefense += 15000000 * statMultiplier;
                userMaster.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userMaster.Speed += 15000000 * statMultiplier;
                userMaster.CriticalDamageRate += 0.1 * statMultiplier;
                userMaster.CriticalRate += 0.1 * statMultiplier;
                userMaster.PenetrationRate += 0.1 * statMultiplier;
                userMaster.EvasionRate += 0.1 * statMultiplier;
                userMaster.DamageAbsorptionRate += 0.1 * statMultiplier;
                userMaster.VitalityRegenerationRate += 0.1 * statMultiplier;
                userMaster.AccuracyRate += 0.1 * statMultiplier;
                userMaster.LifestealRate += 0.1 * statMultiplier;
                userMaster.VitalEnergy += 15000000 * statMultiplier;
                userMaster.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.SpiritEnergy += 15000000 * statMultiplier;
                userMaster.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.ArcaneEnergy += 15000000 * statMultiplier;
                userMaster.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userMaster.ShieldStrength += 15000000 * statMultiplier;
                userMaster.Tenacity += 0.5 * statMultiplier;
                userMaster.ResistanceRate += 0.1 * statMultiplier;
                userMaster.ComboRate += 0.1 * statMultiplier;
                userMaster.ReflectionRate += 0.1 * statMultiplier;
                userMaster.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userMaster.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userMaster.DamageToSameFactionRate += 0.1 * statMultiplier;
                userMaster.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userMaster.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userMaster;
    }
    public static UserAnimes EnhanceAnimes(UserAnimes userAnime, int level, double multiplier = 1)
    {
        int startLevel = userAnime.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userAnime.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userAnime.PhysicalAttack += 15000000 * statMultiplier;
                userAnime.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userAnime.MagicalAttack += 15000000 * statMultiplier;
                userAnime.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userAnime.ChemicalAttack += 15000000 * statMultiplier;
                userAnime.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userAnime.AtomicAttack += 15000000 * statMultiplier;
                userAnime.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userAnime.MentalAttack += 15000000 * statMultiplier;
                userAnime.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userAnime.Speed += 15000000 * statMultiplier;
                userAnime.CriticalDamageRate += 0.1 * statMultiplier;
                userAnime.CriticalRate += 0.1 * statMultiplier;
                userAnime.CriticalResistanceRate += 0.1 * statMultiplier;
                userAnime.IgnoreCriticalRate += 0.1 * statMultiplier;
                userAnime.PenetrationRate += 0.1 * statMultiplier;
                userAnime.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userAnime.EvasionRate += 0.1 * statMultiplier;
                userAnime.DamageAbsorptionRate += 0.1 * statMultiplier;
                userAnime.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userAnime.AbsorbedDamageRate += 0.1 * statMultiplier;
                userAnime.VitalityRegenerationRate += 0.1 * statMultiplier;
                userAnime.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userAnime.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userAnime.LifestealRate += 0.1 * statMultiplier;
                userAnime.VitalEnergy += 15000000 * statMultiplier;
                userAnime.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.SpiritEnergy += 15000000 * statMultiplier;
                userAnime.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.ArcaneEnergy += 15000000 * statMultiplier;
                userAnime.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userAnime.Tenacity += 0.5 * statMultiplier;
                userAnime.ResistanceRate += 0.1 * statMultiplier;
                userAnime.ComboRate += 0.1 * statMultiplier;
                userAnime.IgnoreComboRate += 0.1 * statMultiplier;
                userAnime.ComboDamageRate += 0.1 * statMultiplier;
                userAnime.ComboResistanceRate += 0.1 * statMultiplier;
                userAnime.StunRate += 0.1 * statMultiplier;
                userAnime.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userAnime.ReflectionRate += 0.1 * statMultiplier;
                userAnime.IgnoreReflectionRate += 0.1 * statMultiplier;
                userAnime.ReflectionDamageRate += 0.1 * statMultiplier;
                userAnime.ReflectionResistanceRate += 0.1 * statMultiplier;
                userAnime.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userAnime.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userAnime.DamageToSameFactionRate += 0.1 * statMultiplier;
                userAnime.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userAnime.NormalDamageRate += 0.1 * statMultiplier;
                userAnime.NormalResistanceRate += 0.1 * statMultiplier;
                userAnime.SkillDamageRate += 0.1 * statMultiplier;
                userAnime.SkillResistanceRate += 0.1 * statMultiplier;
                userAnime.PercentAllHealth += 5 * statMultiplier;
                userAnime.PercentAllPhysicalAttack += 5 * statMultiplier;
                userAnime.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userAnime.PercentAllMagicalAttack += 5 * statMultiplier;
                userAnime.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userAnime.PercentAllChemicalAttack += 5 * statMultiplier;
                userAnime.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userAnime.PercentAllAtomicAttack += 5 * statMultiplier;
                userAnime.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userAnime.PercentAllMentalAttack += 5 * statMultiplier;
                userAnime.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userAnime.PhysicalAttack += 15000000 * statMultiplier;
                userAnime.MagicalAttack += 15000000 * statMultiplier;
                userAnime.ChemicalAttack += 15000000 * statMultiplier;
                userAnime.AtomicAttack += 15000000 * statMultiplier;
                userAnime.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userAnime.PhysicalDefense += 15000000 * statMultiplier;
                userAnime.MagicalDefense += 15000000 * statMultiplier;
                userAnime.ChemicalDefense += 15000000 * statMultiplier;
                userAnime.AtomicDefense += 15000000 * statMultiplier;
                userAnime.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userAnime.Speed += 15000000 * statMultiplier;
                userAnime.CriticalDamageRate += 0.1 * statMultiplier;
                userAnime.CriticalRate += 0.1 * statMultiplier;
                userAnime.PenetrationRate += 0.1 * statMultiplier;
                userAnime.EvasionRate += 0.1 * statMultiplier;
                userAnime.DamageAbsorptionRate += 0.1 * statMultiplier;
                userAnime.VitalityRegenerationRate += 0.1 * statMultiplier;
                userAnime.AccuracyRate += 0.1 * statMultiplier;
                userAnime.LifestealRate += 0.1 * statMultiplier;
                userAnime.VitalEnergy += 15000000 * statMultiplier;
                userAnime.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.SpiritEnergy += 15000000 * statMultiplier;
                userAnime.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.ArcaneEnergy += 15000000 * statMultiplier;
                userAnime.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userAnime.ShieldStrength += 15000000 * statMultiplier;
                userAnime.Tenacity += 0.5 * statMultiplier;
                userAnime.ResistanceRate += 0.1 * statMultiplier;
                userAnime.ComboRate += 0.1 * statMultiplier;
                userAnime.ReflectionRate += 0.1 * statMultiplier;
                userAnime.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userAnime.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userAnime.DamageToSameFactionRate += 0.1 * statMultiplier;
                userAnime.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userAnime.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userAnime;
    }
    public static UserRanks EnhanceRank(UserRanks rank, int level, int multiplier = 1)
    {
        int startLevel = rank.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            int statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                rank.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                rank.PhysicalAttack += 15000000 * statMultiplier;
                rank.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                rank.MagicalAttack += 15000000 * statMultiplier;
                rank.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                rank.ChemicalAttack += 15000000 * statMultiplier;
                rank.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                rank.AtomicAttack += 15000000 * statMultiplier;
                rank.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                rank.MentalAttack += 15000000 * statMultiplier;
                rank.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                rank.Speed += 15000000 * statMultiplier;
                rank.CriticalDamageRate += 0.1 * statMultiplier;
                rank.CriticalRate += 0.1 * statMultiplier;
                rank.CriticalResistanceRate += 0.1 * statMultiplier;
                rank.IgnoreCriticalRate += 0.1 * statMultiplier;
                rank.PenetrationRate += 0.1 * statMultiplier;
                rank.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                rank.EvasionRate += 0.1 * statMultiplier;
                rank.DamageAbsorptionRate += 0.1 * statMultiplier;
                rank.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                rank.AbsorbedDamageRate += 0.1 * statMultiplier;
                rank.VitalityRegenerationRate += 0.1 * statMultiplier;
                rank.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                rank.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                rank.LifestealRate += 0.1 * statMultiplier;
                rank.VitalEnergy += 15000000 * statMultiplier;
                rank.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.SpiritEnergy += 15000000 * statMultiplier;
                rank.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.ArcaneEnergy += 15000000 * statMultiplier;
                rank.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                rank.Tenacity += 0.5 * statMultiplier;
                rank.ResistanceRate += 0.1 * statMultiplier;
                rank.ComboRate += 0.1 * statMultiplier;
                rank.IgnoreComboRate += 0.1 * statMultiplier;
                rank.ComboDamageRate += 0.1 * statMultiplier;
                rank.ComboResistanceRate += 0.1 * statMultiplier;
                rank.StunRate += 0.1 * statMultiplier;
                rank.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                rank.ReflectionRate += 0.1 * statMultiplier;
                rank.IgnoreReflectionRate += 0.1 * statMultiplier;
                rank.ReflectionDamageRate += 0.1 * statMultiplier;
                rank.ReflectionResistanceRate += 0.1 * statMultiplier;
                rank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                rank.DamageToSameFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                rank.NormalDamageRate += 0.1 * statMultiplier;
                rank.NormalResistanceRate += 0.1 * statMultiplier;
                rank.SkillDamageRate += 0.1 * statMultiplier;
                rank.SkillResistanceRate += 0.1 * statMultiplier;
                rank.PercentAllHealth += 5 * statMultiplier;
                rank.PercentAllPhysicalAttack += 5 * statMultiplier;
                rank.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                rank.PercentAllMagicalAttack += 5 * statMultiplier;
                rank.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                rank.PercentAllChemicalAttack += 5 * statMultiplier;
                rank.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                rank.PercentAllAtomicAttack += 5 * statMultiplier;
                rank.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                rank.PercentAllMentalAttack += 5 * statMultiplier;
                rank.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                rank.PhysicalAttack += 15000000 * statMultiplier;
                rank.MagicalAttack += 15000000 * statMultiplier;
                rank.ChemicalAttack += 15000000 * statMultiplier;
                rank.AtomicAttack += 15000000 * statMultiplier;
                rank.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                rank.PhysicalDefense += 15000000 * statMultiplier;
                rank.MagicalDefense += 15000000 * statMultiplier;
                rank.ChemicalDefense += 15000000 * statMultiplier;
                rank.AtomicDefense += 15000000 * statMultiplier;
                rank.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                rank.Speed += 15000000 * statMultiplier;
                rank.CriticalDamageRate += 0.1 * statMultiplier;
                rank.CriticalRate += 0.1 * statMultiplier;
                rank.PenetrationRate += 0.1 * statMultiplier;
                rank.EvasionRate += 0.1 * statMultiplier;
                rank.DamageAbsorptionRate += 0.1 * statMultiplier;
                rank.VitalityRegenerationRate += 0.1 * statMultiplier;
                rank.AccuracyRate += 0.1 * statMultiplier;
                rank.LifestealRate += 0.1 * statMultiplier;
                rank.VitalEnergy += 15000000 * statMultiplier;
                rank.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.SpiritEnergy += 15000000 * statMultiplier;
                rank.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.ArcaneEnergy += 15000000 * statMultiplier;
                rank.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                rank.ShieldStrength += 15000000 * statMultiplier;
                rank.Tenacity += 0.5 * statMultiplier;
                rank.ResistanceRate += 0.1 * statMultiplier;
                rank.ComboRate += 0.1 * statMultiplier;
                rank.ReflectionRate += 0.1 * statMultiplier;
                rank.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                rank.DamageToSameFactionRate += 0.1 * statMultiplier;
                rank.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        rank.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return rank;
    }
    public static UserScienceFictions EnhanceScienceFictions(UserScienceFictions userScienceFiction, int level, double multiplier = 1)
    {
        int startLevel = userScienceFiction.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userScienceFiction.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userScienceFiction.PhysicalAttack += 15000000 * statMultiplier;
                userScienceFiction.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userScienceFiction.MagicalAttack += 15000000 * statMultiplier;
                userScienceFiction.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userScienceFiction.ChemicalAttack += 15000000 * statMultiplier;
                userScienceFiction.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userScienceFiction.AtomicAttack += 15000000 * statMultiplier;
                userScienceFiction.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userScienceFiction.MentalAttack += 15000000 * statMultiplier;
                userScienceFiction.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userScienceFiction.Speed += 15000000 * statMultiplier;
                userScienceFiction.CriticalDamageRate += 0.1 * statMultiplier;
                userScienceFiction.CriticalRate += 0.1 * statMultiplier;
                userScienceFiction.CriticalResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.IgnoreCriticalRate += 0.1 * statMultiplier;
                userScienceFiction.PenetrationRate += 0.1 * statMultiplier;
                userScienceFiction.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userScienceFiction.EvasionRate += 0.1 * statMultiplier;
                userScienceFiction.DamageAbsorptionRate += 0.1 * statMultiplier;
                userScienceFiction.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userScienceFiction.AbsorbedDamageRate += 0.1 * statMultiplier;
                userScienceFiction.VitalityRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userScienceFiction.LifestealRate += 0.1 * statMultiplier;
                userScienceFiction.VitalEnergy += 15000000 * statMultiplier;
                userScienceFiction.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.SpiritEnergy += 15000000 * statMultiplier;
                userScienceFiction.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.ArcaneEnergy += 15000000 * statMultiplier;
                userScienceFiction.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userScienceFiction.Tenacity += 0.5 * statMultiplier;
                userScienceFiction.ResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.ComboRate += 0.1 * statMultiplier;
                userScienceFiction.IgnoreComboRate += 0.1 * statMultiplier;
                userScienceFiction.ComboDamageRate += 0.1 * statMultiplier;
                userScienceFiction.ComboResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.StunRate += 0.1 * statMultiplier;
                userScienceFiction.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userScienceFiction.ReflectionRate += 0.1 * statMultiplier;
                userScienceFiction.IgnoreReflectionRate += 0.1 * statMultiplier;
                userScienceFiction.ReflectionDamageRate += 0.1 * statMultiplier;
                userScienceFiction.ReflectionResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userScienceFiction.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userScienceFiction.DamageToSameFactionRate += 0.1 * statMultiplier;
                userScienceFiction.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userScienceFiction.NormalDamageRate += 0.1 * statMultiplier;
                userScienceFiction.NormalResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.SkillDamageRate += 0.1 * statMultiplier;
                userScienceFiction.SkillResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.PercentAllHealth += 5 * statMultiplier;
                userScienceFiction.PercentAllPhysicalAttack += 5 * statMultiplier;
                userScienceFiction.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userScienceFiction.PercentAllMagicalAttack += 5 * statMultiplier;
                userScienceFiction.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userScienceFiction.PercentAllChemicalAttack += 5 * statMultiplier;
                userScienceFiction.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userScienceFiction.PercentAllAtomicAttack += 5 * statMultiplier;
                userScienceFiction.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userScienceFiction.PercentAllMentalAttack += 5 * statMultiplier;
                userScienceFiction.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userScienceFiction.PhysicalAttack += 15000000 * statMultiplier;
                userScienceFiction.MagicalAttack += 15000000 * statMultiplier;
                userScienceFiction.ChemicalAttack += 15000000 * statMultiplier;
                userScienceFiction.AtomicAttack += 15000000 * statMultiplier;
                userScienceFiction.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userScienceFiction.PhysicalDefense += 15000000 * statMultiplier;
                userScienceFiction.MagicalDefense += 15000000 * statMultiplier;
                userScienceFiction.ChemicalDefense += 15000000 * statMultiplier;
                userScienceFiction.AtomicDefense += 15000000 * statMultiplier;
                userScienceFiction.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userScienceFiction.Speed += 15000000 * statMultiplier;
                userScienceFiction.CriticalDamageRate += 0.1 * statMultiplier;
                userScienceFiction.CriticalRate += 0.1 * statMultiplier;
                userScienceFiction.PenetrationRate += 0.1 * statMultiplier;
                userScienceFiction.EvasionRate += 0.1 * statMultiplier;
                userScienceFiction.DamageAbsorptionRate += 0.1 * statMultiplier;
                userScienceFiction.VitalityRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.AccuracyRate += 0.1 * statMultiplier;
                userScienceFiction.LifestealRate += 0.1 * statMultiplier;
                userScienceFiction.VitalEnergy += 15000000 * statMultiplier;
                userScienceFiction.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.SpiritEnergy += 15000000 * statMultiplier;
                userScienceFiction.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.ArcaneEnergy += 15000000 * statMultiplier;
                userScienceFiction.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userScienceFiction.ShieldStrength += 15000000 * statMultiplier;
                userScienceFiction.Tenacity += 0.5 * statMultiplier;
                userScienceFiction.ResistanceRate += 0.1 * statMultiplier;
                userScienceFiction.ComboRate += 0.1 * statMultiplier;
                userScienceFiction.ReflectionRate += 0.1 * statMultiplier;
                userScienceFiction.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userScienceFiction.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userScienceFiction.DamageToSameFactionRate += 0.1 * statMultiplier;
                userScienceFiction.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userScienceFiction.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userScienceFiction;
    }
    public static UserArchives EnhanceArchives(UserArchives userArchive, int level, double multiplier = 1)
    {
        int startLevel = userArchive.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userArchive.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userArchive.PhysicalAttack += 15000000 * statMultiplier;
                userArchive.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userArchive.MagicalAttack += 15000000 * statMultiplier;
                userArchive.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userArchive.ChemicalAttack += 15000000 * statMultiplier;
                userArchive.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userArchive.AtomicAttack += 15000000 * statMultiplier;
                userArchive.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userArchive.MentalAttack += 15000000 * statMultiplier;
                userArchive.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userArchive.Speed += 15000000 * statMultiplier;
                userArchive.CriticalDamageRate += 0.1 * statMultiplier;
                userArchive.CriticalRate += 0.1 * statMultiplier;
                userArchive.CriticalResistanceRate += 0.1 * statMultiplier;
                userArchive.IgnoreCriticalRate += 0.1 * statMultiplier;
                userArchive.PenetrationRate += 0.1 * statMultiplier;
                userArchive.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userArchive.EvasionRate += 0.1 * statMultiplier;
                userArchive.DamageAbsorptionRate += 0.1 * statMultiplier;
                userArchive.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userArchive.AbsorbedDamageRate += 0.1 * statMultiplier;
                userArchive.VitalityRegenerationRate += 0.1 * statMultiplier;
                userArchive.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userArchive.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userArchive.LifestealRate += 0.1 * statMultiplier;
                userArchive.VitalEnergy += 15000000 * statMultiplier;
                userArchive.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.SpiritEnergy += 15000000 * statMultiplier;
                userArchive.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.ArcaneEnergy += 15000000 * statMultiplier;
                userArchive.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userArchive.Tenacity += 0.5 * statMultiplier;
                userArchive.ResistanceRate += 0.1 * statMultiplier;
                userArchive.ComboRate += 0.1 * statMultiplier;
                userArchive.IgnoreComboRate += 0.1 * statMultiplier;
                userArchive.ComboDamageRate += 0.1 * statMultiplier;
                userArchive.ComboResistanceRate += 0.1 * statMultiplier;
                userArchive.StunRate += 0.1 * statMultiplier;
                userArchive.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userArchive.ReflectionRate += 0.1 * statMultiplier;
                userArchive.IgnoreReflectionRate += 0.1 * statMultiplier;
                userArchive.ReflectionDamageRate += 0.1 * statMultiplier;
                userArchive.ReflectionResistanceRate += 0.1 * statMultiplier;
                userArchive.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userArchive.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userArchive.DamageToSameFactionRate += 0.1 * statMultiplier;
                userArchive.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userArchive.NormalDamageRate += 0.1 * statMultiplier;
                userArchive.NormalResistanceRate += 0.1 * statMultiplier;
                userArchive.SkillDamageRate += 0.1 * statMultiplier;
                userArchive.SkillResistanceRate += 0.1 * statMultiplier;
                userArchive.PercentAllHealth += 5 * statMultiplier;
                userArchive.PercentAllPhysicalAttack += 5 * statMultiplier;
                userArchive.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userArchive.PercentAllMagicalAttack += 5 * statMultiplier;
                userArchive.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userArchive.PercentAllChemicalAttack += 5 * statMultiplier;
                userArchive.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userArchive.PercentAllAtomicAttack += 5 * statMultiplier;
                userArchive.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userArchive.PercentAllMentalAttack += 5 * statMultiplier;
                userArchive.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userArchive.PhysicalAttack += 15000000 * statMultiplier;
                userArchive.MagicalAttack += 15000000 * statMultiplier;
                userArchive.ChemicalAttack += 15000000 * statMultiplier;
                userArchive.AtomicAttack += 15000000 * statMultiplier;
                userArchive.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userArchive.PhysicalDefense += 15000000 * statMultiplier;
                userArchive.MagicalDefense += 15000000 * statMultiplier;
                userArchive.ChemicalDefense += 15000000 * statMultiplier;
                userArchive.AtomicDefense += 15000000 * statMultiplier;
                userArchive.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userArchive.Speed += 15000000 * statMultiplier;
                userArchive.CriticalDamageRate += 0.1 * statMultiplier;
                userArchive.CriticalRate += 0.1 * statMultiplier;
                userArchive.PenetrationRate += 0.1 * statMultiplier;
                userArchive.EvasionRate += 0.1 * statMultiplier;
                userArchive.DamageAbsorptionRate += 0.1 * statMultiplier;
                userArchive.VitalityRegenerationRate += 0.1 * statMultiplier;
                userArchive.AccuracyRate += 0.1 * statMultiplier;
                userArchive.LifestealRate += 0.1 * statMultiplier;
                userArchive.VitalEnergy += 15000000 * statMultiplier;
                userArchive.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.SpiritEnergy += 15000000 * statMultiplier;
                userArchive.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.ArcaneEnergy += 15000000 * statMultiplier;
                userArchive.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userArchive.ShieldStrength += 15000000 * statMultiplier;
                userArchive.Tenacity += 0.5 * statMultiplier;
                userArchive.ResistanceRate += 0.1 * statMultiplier;
                userArchive.ComboRate += 0.1 * statMultiplier;
                userArchive.ReflectionRate += 0.1 * statMultiplier;
                userArchive.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userArchive.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userArchive.DamageToSameFactionRate += 0.1 * statMultiplier;
                userArchive.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userArchive.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userArchive;
    }
    public static UserResearchs EnhanceResearchs(UserResearchs userResearch, int level, double multiplier = 1)
    {
        int startLevel = userResearch.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userResearch.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userResearch.PhysicalAttack += 15000000 * statMultiplier;
                userResearch.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userResearch.MagicalAttack += 15000000 * statMultiplier;
                userResearch.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userResearch.ChemicalAttack += 15000000 * statMultiplier;
                userResearch.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userResearch.AtomicAttack += 15000000 * statMultiplier;
                userResearch.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userResearch.MentalAttack += 15000000 * statMultiplier;
                userResearch.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userResearch.Speed += 15000000 * statMultiplier;
                userResearch.CriticalDamageRate += 0.1 * statMultiplier;
                userResearch.CriticalRate += 0.1 * statMultiplier;
                userResearch.CriticalResistanceRate += 0.1 * statMultiplier;
                userResearch.IgnoreCriticalRate += 0.1 * statMultiplier;
                userResearch.PenetrationRate += 0.1 * statMultiplier;
                userResearch.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userResearch.EvasionRate += 0.1 * statMultiplier;
                userResearch.DamageAbsorptionRate += 0.1 * statMultiplier;
                userResearch.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userResearch.AbsorbedDamageRate += 0.1 * statMultiplier;
                userResearch.VitalityRegenerationRate += 0.1 * statMultiplier;
                userResearch.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userResearch.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userResearch.LifestealRate += 0.1 * statMultiplier;
                userResearch.VitalEnergy += 15000000 * statMultiplier;
                userResearch.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.SpiritEnergy += 15000000 * statMultiplier;
                userResearch.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.ArcaneEnergy += 15000000 * statMultiplier;
                userResearch.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userResearch.Tenacity += 0.5 * statMultiplier;
                userResearch.ResistanceRate += 0.1 * statMultiplier;
                userResearch.ComboRate += 0.1 * statMultiplier;
                userResearch.IgnoreComboRate += 0.1 * statMultiplier;
                userResearch.ComboDamageRate += 0.1 * statMultiplier;
                userResearch.ComboResistanceRate += 0.1 * statMultiplier;
                userResearch.StunRate += 0.1 * statMultiplier;
                userResearch.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userResearch.ReflectionRate += 0.1 * statMultiplier;
                userResearch.IgnoreReflectionRate += 0.1 * statMultiplier;
                userResearch.ReflectionDamageRate += 0.1 * statMultiplier;
                userResearch.ReflectionResistanceRate += 0.1 * statMultiplier;
                userResearch.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userResearch.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userResearch.DamageToSameFactionRate += 0.1 * statMultiplier;
                userResearch.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userResearch.NormalDamageRate += 0.1 * statMultiplier;
                userResearch.NormalResistanceRate += 0.1 * statMultiplier;
                userResearch.SkillDamageRate += 0.1 * statMultiplier;
                userResearch.SkillResistanceRate += 0.1 * statMultiplier;
                userResearch.PercentAllHealth += 5 * statMultiplier;
                userResearch.PercentAllPhysicalAttack += 5 * statMultiplier;
                userResearch.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userResearch.PercentAllMagicalAttack += 5 * statMultiplier;
                userResearch.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userResearch.PercentAllChemicalAttack += 5 * statMultiplier;
                userResearch.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userResearch.PercentAllAtomicAttack += 5 * statMultiplier;
                userResearch.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userResearch.PercentAllMentalAttack += 5 * statMultiplier;
                userResearch.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userResearch.PhysicalAttack += 15000000 * statMultiplier;
                userResearch.MagicalAttack += 15000000 * statMultiplier;
                userResearch.ChemicalAttack += 15000000 * statMultiplier;
                userResearch.AtomicAttack += 15000000 * statMultiplier;
                userResearch.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userResearch.PhysicalDefense += 15000000 * statMultiplier;
                userResearch.MagicalDefense += 15000000 * statMultiplier;
                userResearch.ChemicalDefense += 15000000 * statMultiplier;
                userResearch.AtomicDefense += 15000000 * statMultiplier;
                userResearch.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userResearch.Speed += 15000000 * statMultiplier;
                userResearch.CriticalDamageRate += 0.1 * statMultiplier;
                userResearch.CriticalRate += 0.1 * statMultiplier;
                userResearch.PenetrationRate += 0.1 * statMultiplier;
                userResearch.EvasionRate += 0.1 * statMultiplier;
                userResearch.DamageAbsorptionRate += 0.1 * statMultiplier;
                userResearch.VitalityRegenerationRate += 0.1 * statMultiplier;
                userResearch.AccuracyRate += 0.1 * statMultiplier;
                userResearch.LifestealRate += 0.1 * statMultiplier;
                userResearch.VitalEnergy += 15000000 * statMultiplier;
                userResearch.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.SpiritEnergy += 15000000 * statMultiplier;
                userResearch.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.ArcaneEnergy += 15000000 * statMultiplier;
                userResearch.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userResearch.ShieldStrength += 15000000 * statMultiplier;
                userResearch.Tenacity += 0.5 * statMultiplier;
                userResearch.ResistanceRate += 0.1 * statMultiplier;
                userResearch.ComboRate += 0.1 * statMultiplier;
                userResearch.ReflectionRate += 0.1 * statMultiplier;
                userResearch.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userResearch.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userResearch.DamageToSameFactionRate += 0.1 * statMultiplier;
                userResearch.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userResearch.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userResearch;
    }
    public static UserUniverses EnhanceUniverses(UserUniverses userUniverse, int level, double multiplier = 1)
    {
        int startLevel = userUniverse.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userUniverse.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userUniverse.PhysicalAttack += 15000000 * statMultiplier;
                userUniverse.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userUniverse.MagicalAttack += 15000000 * statMultiplier;
                userUniverse.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userUniverse.ChemicalAttack += 15000000 * statMultiplier;
                userUniverse.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userUniverse.AtomicAttack += 15000000 * statMultiplier;
                userUniverse.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userUniverse.MentalAttack += 15000000 * statMultiplier;
                userUniverse.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userUniverse.Speed += 15000000 * statMultiplier;
                userUniverse.CriticalDamageRate += 0.1 * statMultiplier;
                userUniverse.CriticalRate += 0.1 * statMultiplier;
                userUniverse.CriticalResistanceRate += 0.1 * statMultiplier;
                userUniverse.IgnoreCriticalRate += 0.1 * statMultiplier;
                userUniverse.PenetrationRate += 0.1 * statMultiplier;
                userUniverse.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userUniverse.EvasionRate += 0.1 * statMultiplier;
                userUniverse.DamageAbsorptionRate += 0.1 * statMultiplier;
                userUniverse.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userUniverse.AbsorbedDamageRate += 0.1 * statMultiplier;
                userUniverse.VitalityRegenerationRate += 0.1 * statMultiplier;
                userUniverse.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userUniverse.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userUniverse.LifestealRate += 0.1 * statMultiplier;
                userUniverse.VitalEnergy += 15000000 * statMultiplier;
                userUniverse.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.SpiritEnergy += 15000000 * statMultiplier;
                userUniverse.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.ArcaneEnergy += 15000000 * statMultiplier;
                userUniverse.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userUniverse.Tenacity += 0.5 * statMultiplier;
                userUniverse.ResistanceRate += 0.1 * statMultiplier;
                userUniverse.ComboRate += 0.1 * statMultiplier;
                userUniverse.IgnoreComboRate += 0.1 * statMultiplier;
                userUniverse.ComboDamageRate += 0.1 * statMultiplier;
                userUniverse.ComboResistanceRate += 0.1 * statMultiplier;
                userUniverse.StunRate += 0.1 * statMultiplier;
                userUniverse.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userUniverse.ReflectionRate += 0.1 * statMultiplier;
                userUniverse.IgnoreReflectionRate += 0.1 * statMultiplier;
                userUniverse.ReflectionDamageRate += 0.1 * statMultiplier;
                userUniverse.ReflectionResistanceRate += 0.1 * statMultiplier;
                userUniverse.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userUniverse.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userUniverse.DamageToSameFactionRate += 0.1 * statMultiplier;
                userUniverse.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userUniverse.NormalDamageRate += 0.1 * statMultiplier;
                userUniverse.NormalResistanceRate += 0.1 * statMultiplier;
                userUniverse.SkillDamageRate += 0.1 * statMultiplier;
                userUniverse.SkillResistanceRate += 0.1 * statMultiplier;
                userUniverse.PercentAllHealth += 5 * statMultiplier;
                userUniverse.PercentAllPhysicalAttack += 5 * statMultiplier;
                userUniverse.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userUniverse.PercentAllMagicalAttack += 5 * statMultiplier;
                userUniverse.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userUniverse.PercentAllChemicalAttack += 5 * statMultiplier;
                userUniverse.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userUniverse.PercentAllAtomicAttack += 5 * statMultiplier;
                userUniverse.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userUniverse.PercentAllMentalAttack += 5 * statMultiplier;
                userUniverse.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userUniverse.PhysicalAttack += 15000000 * statMultiplier;
                userUniverse.MagicalAttack += 15000000 * statMultiplier;
                userUniverse.ChemicalAttack += 15000000 * statMultiplier;
                userUniverse.AtomicAttack += 15000000 * statMultiplier;
                userUniverse.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userUniverse.PhysicalDefense += 15000000 * statMultiplier;
                userUniverse.MagicalDefense += 15000000 * statMultiplier;
                userUniverse.ChemicalDefense += 15000000 * statMultiplier;
                userUniverse.AtomicDefense += 15000000 * statMultiplier;
                userUniverse.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userUniverse.Speed += 15000000 * statMultiplier;
                userUniverse.CriticalDamageRate += 0.1 * statMultiplier;
                userUniverse.CriticalRate += 0.1 * statMultiplier;
                userUniverse.PenetrationRate += 0.1 * statMultiplier;
                userUniverse.EvasionRate += 0.1 * statMultiplier;
                userUniverse.DamageAbsorptionRate += 0.1 * statMultiplier;
                userUniverse.VitalityRegenerationRate += 0.1 * statMultiplier;
                userUniverse.AccuracyRate += 0.1 * statMultiplier;
                userUniverse.LifestealRate += 0.1 * statMultiplier;
                userUniverse.VitalEnergy += 15000000 * statMultiplier;
                userUniverse.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.SpiritEnergy += 15000000 * statMultiplier;
                userUniverse.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.ArcaneEnergy += 15000000 * statMultiplier;
                userUniverse.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userUniverse.ShieldStrength += 15000000 * statMultiplier;
                userUniverse.Tenacity += 0.5 * statMultiplier;
                userUniverse.ResistanceRate += 0.1 * statMultiplier;
                userUniverse.ComboRate += 0.1 * statMultiplier;
                userUniverse.ReflectionRate += 0.1 * statMultiplier;
                userUniverse.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userUniverse.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userUniverse.DamageToSameFactionRate += 0.1 * statMultiplier;
                userUniverse.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userUniverse.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userUniverse;
    }
    public static UserHICAs EnhanceHICAs(UserHICAs userHICA, int level, double multiplier = 1)
    {
        int startLevel = userHICA.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHICA.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHICA.PhysicalAttack += 15000000 * statMultiplier;
                userHICA.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHICA.MagicalAttack += 15000000 * statMultiplier;
                userHICA.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHICA.ChemicalAttack += 15000000 * statMultiplier;
                userHICA.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHICA.AtomicAttack += 15000000 * statMultiplier;
                userHICA.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHICA.MentalAttack += 15000000 * statMultiplier;
                userHICA.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHICA.Speed += 15000000 * statMultiplier;
                userHICA.CriticalDamageRate += 0.1 * statMultiplier;
                userHICA.CriticalRate += 0.1 * statMultiplier;
                userHICA.CriticalResistanceRate += 0.1 * statMultiplier;
                userHICA.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHICA.PenetrationRate += 0.1 * statMultiplier;
                userHICA.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHICA.EvasionRate += 0.1 * statMultiplier;
                userHICA.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHICA.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHICA.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHICA.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHICA.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHICA.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHICA.LifestealRate += 0.1 * statMultiplier;
                userHICA.VitalEnergy += 15000000 * statMultiplier;
                userHICA.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.SpiritEnergy += 15000000 * statMultiplier;
                userHICA.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.ArcaneEnergy += 15000000 * statMultiplier;
                userHICA.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHICA.Tenacity += 0.5 * statMultiplier;
                userHICA.ResistanceRate += 0.1 * statMultiplier;
                userHICA.ComboRate += 0.1 * statMultiplier;
                userHICA.IgnoreComboRate += 0.1 * statMultiplier;
                userHICA.ComboDamageRate += 0.1 * statMultiplier;
                userHICA.ComboResistanceRate += 0.1 * statMultiplier;
                userHICA.StunRate += 0.1 * statMultiplier;
                userHICA.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHICA.ReflectionRate += 0.1 * statMultiplier;
                userHICA.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHICA.ReflectionDamageRate += 0.1 * statMultiplier;
                userHICA.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHICA.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHICA.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHICA.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHICA.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHICA.NormalDamageRate += 0.1 * statMultiplier;
                userHICA.NormalResistanceRate += 0.1 * statMultiplier;
                userHICA.SkillDamageRate += 0.1 * statMultiplier;
                userHICA.SkillResistanceRate += 0.1 * statMultiplier;
                userHICA.PercentAllHealth += 5 * statMultiplier;
                userHICA.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHICA.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHICA.PercentAllMagicalAttack += 5 * statMultiplier;
                userHICA.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHICA.PercentAllChemicalAttack += 5 * statMultiplier;
                userHICA.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHICA.PercentAllAtomicAttack += 5 * statMultiplier;
                userHICA.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHICA.PercentAllMentalAttack += 5 * statMultiplier;
                userHICA.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHICA.PhysicalAttack += 15000000 * statMultiplier;
                userHICA.MagicalAttack += 15000000 * statMultiplier;
                userHICA.ChemicalAttack += 15000000 * statMultiplier;
                userHICA.AtomicAttack += 15000000 * statMultiplier;
                userHICA.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHICA.PhysicalDefense += 15000000 * statMultiplier;
                userHICA.MagicalDefense += 15000000 * statMultiplier;
                userHICA.ChemicalDefense += 15000000 * statMultiplier;
                userHICA.AtomicDefense += 15000000 * statMultiplier;
                userHICA.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHICA.Speed += 15000000 * statMultiplier;
                userHICA.CriticalDamageRate += 0.1 * statMultiplier;
                userHICA.CriticalRate += 0.1 * statMultiplier;
                userHICA.PenetrationRate += 0.1 * statMultiplier;
                userHICA.EvasionRate += 0.1 * statMultiplier;
                userHICA.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHICA.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHICA.AccuracyRate += 0.1 * statMultiplier;
                userHICA.LifestealRate += 0.1 * statMultiplier;
                userHICA.VitalEnergy += 15000000 * statMultiplier;
                userHICA.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.SpiritEnergy += 15000000 * statMultiplier;
                userHICA.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.ArcaneEnergy += 15000000 * statMultiplier;
                userHICA.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICA.ShieldStrength += 15000000 * statMultiplier;
                userHICA.Tenacity += 0.5 * statMultiplier;
                userHICA.ResistanceRate += 0.1 * statMultiplier;
                userHICA.ComboRate += 0.1 * statMultiplier;
                userHICA.ReflectionRate += 0.1 * statMultiplier;
                userHICA.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHICA.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHICA.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHICA.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHICA.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHICA;
    }
    public static UserHICBs EnhanceHICBs(UserHICBs userHICB, int level, double multiplier = 1)
    {
        int startLevel = userHICB.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHICB.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHICB.PhysicalAttack += 15000000 * statMultiplier;
                userHICB.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHICB.MagicalAttack += 15000000 * statMultiplier;
                userHICB.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHICB.ChemicalAttack += 15000000 * statMultiplier;
                userHICB.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHICB.AtomicAttack += 15000000 * statMultiplier;
                userHICB.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHICB.MentalAttack += 15000000 * statMultiplier;
                userHICB.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHICB.Speed += 15000000 * statMultiplier;
                userHICB.CriticalDamageRate += 0.1 * statMultiplier;
                userHICB.CriticalRate += 0.1 * statMultiplier;
                userHICB.CriticalResistanceRate += 0.1 * statMultiplier;
                userHICB.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHICB.PenetrationRate += 0.1 * statMultiplier;
                userHICB.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHICB.EvasionRate += 0.1 * statMultiplier;
                userHICB.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHICB.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHICB.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHICB.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHICB.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHICB.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHICB.LifestealRate += 0.1 * statMultiplier;
                userHICB.VitalEnergy += 15000000 * statMultiplier;
                userHICB.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.SpiritEnergy += 15000000 * statMultiplier;
                userHICB.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.ArcaneEnergy += 15000000 * statMultiplier;
                userHICB.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHICB.Tenacity += 0.5 * statMultiplier;
                userHICB.ResistanceRate += 0.1 * statMultiplier;
                userHICB.ComboRate += 0.1 * statMultiplier;
                userHICB.IgnoreComboRate += 0.1 * statMultiplier;
                userHICB.ComboDamageRate += 0.1 * statMultiplier;
                userHICB.ComboResistanceRate += 0.1 * statMultiplier;
                userHICB.StunRate += 0.1 * statMultiplier;
                userHICB.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHICB.ReflectionRate += 0.1 * statMultiplier;
                userHICB.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHICB.ReflectionDamageRate += 0.1 * statMultiplier;
                userHICB.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHICB.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHICB.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHICB.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHICB.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHICB.NormalDamageRate += 0.1 * statMultiplier;
                userHICB.NormalResistanceRate += 0.1 * statMultiplier;
                userHICB.SkillDamageRate += 0.1 * statMultiplier;
                userHICB.SkillResistanceRate += 0.1 * statMultiplier;
                userHICB.PercentAllHealth += 5 * statMultiplier;
                userHICB.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHICB.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHICB.PercentAllMagicalAttack += 5 * statMultiplier;
                userHICB.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHICB.PercentAllChemicalAttack += 5 * statMultiplier;
                userHICB.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHICB.PercentAllAtomicAttack += 5 * statMultiplier;
                userHICB.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHICB.PercentAllMentalAttack += 5 * statMultiplier;
                userHICB.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHICB.PhysicalAttack += 15000000 * statMultiplier;
                userHICB.MagicalAttack += 15000000 * statMultiplier;
                userHICB.ChemicalAttack += 15000000 * statMultiplier;
                userHICB.AtomicAttack += 15000000 * statMultiplier;
                userHICB.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHICB.PhysicalDefense += 15000000 * statMultiplier;
                userHICB.MagicalDefense += 15000000 * statMultiplier;
                userHICB.ChemicalDefense += 15000000 * statMultiplier;
                userHICB.AtomicDefense += 15000000 * statMultiplier;
                userHICB.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHICB.Speed += 15000000 * statMultiplier;
                userHICB.CriticalDamageRate += 0.1 * statMultiplier;
                userHICB.CriticalRate += 0.1 * statMultiplier;
                userHICB.PenetrationRate += 0.1 * statMultiplier;
                userHICB.EvasionRate += 0.1 * statMultiplier;
                userHICB.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHICB.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHICB.AccuracyRate += 0.1 * statMultiplier;
                userHICB.LifestealRate += 0.1 * statMultiplier;
                userHICB.VitalEnergy += 15000000 * statMultiplier;
                userHICB.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.SpiritEnergy += 15000000 * statMultiplier;
                userHICB.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.ArcaneEnergy += 15000000 * statMultiplier;
                userHICB.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHICB.ShieldStrength += 15000000 * statMultiplier;
                userHICB.Tenacity += 0.5 * statMultiplier;
                userHICB.ResistanceRate += 0.1 * statMultiplier;
                userHICB.ComboRate += 0.1 * statMultiplier;
                userHICB.ReflectionRate += 0.1 * statMultiplier;
                userHICB.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHICB.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHICB.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHICB.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHICB.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHICB;
    }
    public static UserHIDCs EnhanceHIDCs(UserHIDCs userHIDC, int level, double multiplier = 1)
    {
        int startLevel = userHIDC.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHIDC.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHIDC.PhysicalAttack += 15000000 * statMultiplier;
                userHIDC.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHIDC.MagicalAttack += 15000000 * statMultiplier;
                userHIDC.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHIDC.ChemicalAttack += 15000000 * statMultiplier;
                userHIDC.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHIDC.AtomicAttack += 15000000 * statMultiplier;
                userHIDC.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHIDC.MentalAttack += 15000000 * statMultiplier;
                userHIDC.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHIDC.Speed += 15000000 * statMultiplier;
                userHIDC.CriticalDamageRate += 0.1 * statMultiplier;
                userHIDC.CriticalRate += 0.1 * statMultiplier;
                userHIDC.CriticalResistanceRate += 0.1 * statMultiplier;
                userHIDC.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHIDC.PenetrationRate += 0.1 * statMultiplier;
                userHIDC.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHIDC.EvasionRate += 0.1 * statMultiplier;
                userHIDC.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIDC.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHIDC.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHIDC.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIDC.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHIDC.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHIDC.LifestealRate += 0.1 * statMultiplier;
                userHIDC.VitalEnergy += 15000000 * statMultiplier;
                userHIDC.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.SpiritEnergy += 15000000 * statMultiplier;
                userHIDC.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.ArcaneEnergy += 15000000 * statMultiplier;
                userHIDC.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHIDC.Tenacity += 0.5 * statMultiplier;
                userHIDC.ResistanceRate += 0.1 * statMultiplier;
                userHIDC.ComboRate += 0.1 * statMultiplier;
                userHIDC.IgnoreComboRate += 0.1 * statMultiplier;
                userHIDC.ComboDamageRate += 0.1 * statMultiplier;
                userHIDC.ComboResistanceRate += 0.1 * statMultiplier;
                userHIDC.StunRate += 0.1 * statMultiplier;
                userHIDC.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHIDC.ReflectionRate += 0.1 * statMultiplier;
                userHIDC.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHIDC.ReflectionDamageRate += 0.1 * statMultiplier;
                userHIDC.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHIDC.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIDC.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIDC.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIDC.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHIDC.NormalDamageRate += 0.1 * statMultiplier;
                userHIDC.NormalResistanceRate += 0.1 * statMultiplier;
                userHIDC.SkillDamageRate += 0.1 * statMultiplier;
                userHIDC.SkillResistanceRate += 0.1 * statMultiplier;
                userHIDC.PercentAllHealth += 5 * statMultiplier;
                userHIDC.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHIDC.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHIDC.PercentAllMagicalAttack += 5 * statMultiplier;
                userHIDC.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHIDC.PercentAllChemicalAttack += 5 * statMultiplier;
                userHIDC.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHIDC.PercentAllAtomicAttack += 5 * statMultiplier;
                userHIDC.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHIDC.PercentAllMentalAttack += 5 * statMultiplier;
                userHIDC.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHIDC.PhysicalAttack += 15000000 * statMultiplier;
                userHIDC.MagicalAttack += 15000000 * statMultiplier;
                userHIDC.ChemicalAttack += 15000000 * statMultiplier;
                userHIDC.AtomicAttack += 15000000 * statMultiplier;
                userHIDC.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHIDC.PhysicalDefense += 15000000 * statMultiplier;
                userHIDC.MagicalDefense += 15000000 * statMultiplier;
                userHIDC.ChemicalDefense += 15000000 * statMultiplier;
                userHIDC.AtomicDefense += 15000000 * statMultiplier;
                userHIDC.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHIDC.Speed += 15000000 * statMultiplier;
                userHIDC.CriticalDamageRate += 0.1 * statMultiplier;
                userHIDC.CriticalRate += 0.1 * statMultiplier;
                userHIDC.PenetrationRate += 0.1 * statMultiplier;
                userHIDC.EvasionRate += 0.1 * statMultiplier;
                userHIDC.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIDC.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIDC.AccuracyRate += 0.1 * statMultiplier;
                userHIDC.LifestealRate += 0.1 * statMultiplier;
                userHIDC.VitalEnergy += 15000000 * statMultiplier;
                userHIDC.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.SpiritEnergy += 15000000 * statMultiplier;
                userHIDC.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.ArcaneEnergy += 15000000 * statMultiplier;
                userHIDC.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIDC.ShieldStrength += 15000000 * statMultiplier;
                userHIDC.Tenacity += 0.5 * statMultiplier;
                userHIDC.ResistanceRate += 0.1 * statMultiplier;
                userHIDC.ComboRate += 0.1 * statMultiplier;
                userHIDC.ReflectionRate += 0.1 * statMultiplier;
                userHIDC.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIDC.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIDC.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIDC.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHIDC.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHIDC;
    }
    public static UserHIENs EnhanceHIENs(UserHIENs userHIEN, int level, double multiplier = 1)
    {
        int startLevel = userHIEN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHIEN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHIEN.PhysicalAttack += 15000000 * statMultiplier;
                userHIEN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHIEN.MagicalAttack += 15000000 * statMultiplier;
                userHIEN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHIEN.ChemicalAttack += 15000000 * statMultiplier;
                userHIEN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHIEN.AtomicAttack += 15000000 * statMultiplier;
                userHIEN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHIEN.MentalAttack += 15000000 * statMultiplier;
                userHIEN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHIEN.Speed += 15000000 * statMultiplier;
                userHIEN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIEN.CriticalRate += 0.1 * statMultiplier;
                userHIEN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHIEN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHIEN.PenetrationRate += 0.1 * statMultiplier;
                userHIEN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHIEN.EvasionRate += 0.1 * statMultiplier;
                userHIEN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIEN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHIEN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHIEN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIEN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHIEN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHIEN.LifestealRate += 0.1 * statMultiplier;
                userHIEN.VitalEnergy += 15000000 * statMultiplier;
                userHIEN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.SpiritEnergy += 15000000 * statMultiplier;
                userHIEN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIEN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHIEN.Tenacity += 0.5 * statMultiplier;
                userHIEN.ResistanceRate += 0.1 * statMultiplier;
                userHIEN.ComboRate += 0.1 * statMultiplier;
                userHIEN.IgnoreComboRate += 0.1 * statMultiplier;
                userHIEN.ComboDamageRate += 0.1 * statMultiplier;
                userHIEN.ComboResistanceRate += 0.1 * statMultiplier;
                userHIEN.StunRate += 0.1 * statMultiplier;
                userHIEN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHIEN.ReflectionRate += 0.1 * statMultiplier;
                userHIEN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHIEN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHIEN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHIEN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIEN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIEN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIEN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHIEN.NormalDamageRate += 0.1 * statMultiplier;
                userHIEN.NormalResistanceRate += 0.1 * statMultiplier;
                userHIEN.SkillDamageRate += 0.1 * statMultiplier;
                userHIEN.SkillResistanceRate += 0.1 * statMultiplier;
                userHIEN.PercentAllHealth += 5 * statMultiplier;
                userHIEN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHIEN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHIEN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHIEN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHIEN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHIEN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHIEN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHIEN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHIEN.PercentAllMentalAttack += 5 * statMultiplier;
                userHIEN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHIEN.PhysicalAttack += 15000000 * statMultiplier;
                userHIEN.MagicalAttack += 15000000 * statMultiplier;
                userHIEN.ChemicalAttack += 15000000 * statMultiplier;
                userHIEN.AtomicAttack += 15000000 * statMultiplier;
                userHIEN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHIEN.PhysicalDefense += 15000000 * statMultiplier;
                userHIEN.MagicalDefense += 15000000 * statMultiplier;
                userHIEN.ChemicalDefense += 15000000 * statMultiplier;
                userHIEN.AtomicDefense += 15000000 * statMultiplier;
                userHIEN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHIEN.Speed += 15000000 * statMultiplier;
                userHIEN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIEN.CriticalRate += 0.1 * statMultiplier;
                userHIEN.PenetrationRate += 0.1 * statMultiplier;
                userHIEN.EvasionRate += 0.1 * statMultiplier;
                userHIEN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIEN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIEN.AccuracyRate += 0.1 * statMultiplier;
                userHIEN.LifestealRate += 0.1 * statMultiplier;
                userHIEN.VitalEnergy += 15000000 * statMultiplier;
                userHIEN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.SpiritEnergy += 15000000 * statMultiplier;
                userHIEN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIEN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIEN.ShieldStrength += 15000000 * statMultiplier;
                userHIEN.Tenacity += 0.5 * statMultiplier;
                userHIEN.ResistanceRate += 0.1 * statMultiplier;
                userHIEN.ComboRate += 0.1 * statMultiplier;
                userHIEN.ReflectionRate += 0.1 * statMultiplier;
                userHIEN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIEN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIEN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIEN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHIEN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHIEN;
    }
    public static UserHIHNs EnhanceHIHNs(UserHIHNs userHIHN, int level, double multiplier = 1)
    {
        int startLevel = userHIHN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHIHN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHIHN.PhysicalAttack += 15000000 * statMultiplier;
                userHIHN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHIHN.MagicalAttack += 15000000 * statMultiplier;
                userHIHN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHIHN.ChemicalAttack += 15000000 * statMultiplier;
                userHIHN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHIHN.AtomicAttack += 15000000 * statMultiplier;
                userHIHN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHIHN.MentalAttack += 15000000 * statMultiplier;
                userHIHN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHIHN.Speed += 15000000 * statMultiplier;
                userHIHN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIHN.CriticalRate += 0.1 * statMultiplier;
                userHIHN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHIHN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHIHN.PenetrationRate += 0.1 * statMultiplier;
                userHIHN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHIHN.EvasionRate += 0.1 * statMultiplier;
                userHIHN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIHN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHIHN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHIHN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIHN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHIHN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHIHN.LifestealRate += 0.1 * statMultiplier;
                userHIHN.VitalEnergy += 15000000 * statMultiplier;
                userHIHN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.SpiritEnergy += 15000000 * statMultiplier;
                userHIHN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIHN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHIHN.Tenacity += 0.5 * statMultiplier;
                userHIHN.ResistanceRate += 0.1 * statMultiplier;
                userHIHN.ComboRate += 0.1 * statMultiplier;
                userHIHN.IgnoreComboRate += 0.1 * statMultiplier;
                userHIHN.ComboDamageRate += 0.1 * statMultiplier;
                userHIHN.ComboResistanceRate += 0.1 * statMultiplier;
                userHIHN.StunRate += 0.1 * statMultiplier;
                userHIHN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHIHN.ReflectionRate += 0.1 * statMultiplier;
                userHIHN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHIHN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHIHN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHIHN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIHN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIHN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIHN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHIHN.NormalDamageRate += 0.1 * statMultiplier;
                userHIHN.NormalResistanceRate += 0.1 * statMultiplier;
                userHIHN.SkillDamageRate += 0.1 * statMultiplier;
                userHIHN.SkillResistanceRate += 0.1 * statMultiplier;
                userHIHN.PercentAllHealth += 5 * statMultiplier;
                userHIHN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHIHN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHIHN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHIHN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHIHN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHIHN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHIHN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHIHN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHIHN.PercentAllMentalAttack += 5 * statMultiplier;
                userHIHN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHIHN.PhysicalAttack += 15000000 * statMultiplier;
                userHIHN.MagicalAttack += 15000000 * statMultiplier;
                userHIHN.ChemicalAttack += 15000000 * statMultiplier;
                userHIHN.AtomicAttack += 15000000 * statMultiplier;
                userHIHN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHIHN.PhysicalDefense += 15000000 * statMultiplier;
                userHIHN.MagicalDefense += 15000000 * statMultiplier;
                userHIHN.ChemicalDefense += 15000000 * statMultiplier;
                userHIHN.AtomicDefense += 15000000 * statMultiplier;
                userHIHN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHIHN.Speed += 15000000 * statMultiplier;
                userHIHN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIHN.CriticalRate += 0.1 * statMultiplier;
                userHIHN.PenetrationRate += 0.1 * statMultiplier;
                userHIHN.EvasionRate += 0.1 * statMultiplier;
                userHIHN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIHN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIHN.AccuracyRate += 0.1 * statMultiplier;
                userHIHN.LifestealRate += 0.1 * statMultiplier;
                userHIHN.VitalEnergy += 15000000 * statMultiplier;
                userHIHN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.SpiritEnergy += 15000000 * statMultiplier;
                userHIHN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIHN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIHN.ShieldStrength += 15000000 * statMultiplier;
                userHIHN.Tenacity += 0.5 * statMultiplier;
                userHIHN.ResistanceRate += 0.1 * statMultiplier;
                userHIHN.ComboRate += 0.1 * statMultiplier;
                userHIHN.ReflectionRate += 0.1 * statMultiplier;
                userHIHN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIHN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIHN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIHN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHIHN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHIHN;
    }
    public static UserHIINs EnhanceHIINs(UserHIINs userHIIN, int level, double multiplier = 1)
    {
        int startLevel = userHIIN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHIIN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHIIN.PhysicalAttack += 15000000 * statMultiplier;
                userHIIN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHIIN.MagicalAttack += 15000000 * statMultiplier;
                userHIIN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHIIN.ChemicalAttack += 15000000 * statMultiplier;
                userHIIN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHIIN.AtomicAttack += 15000000 * statMultiplier;
                userHIIN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHIIN.MentalAttack += 15000000 * statMultiplier;
                userHIIN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHIIN.Speed += 15000000 * statMultiplier;
                userHIIN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIIN.CriticalRate += 0.1 * statMultiplier;
                userHIIN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHIIN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHIIN.PenetrationRate += 0.1 * statMultiplier;
                userHIIN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHIIN.EvasionRate += 0.1 * statMultiplier;
                userHIIN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIIN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHIIN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHIIN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIIN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHIIN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHIIN.LifestealRate += 0.1 * statMultiplier;
                userHIIN.VitalEnergy += 15000000 * statMultiplier;
                userHIIN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.SpiritEnergy += 15000000 * statMultiplier;
                userHIIN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIIN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHIIN.Tenacity += 0.5 * statMultiplier;
                userHIIN.ResistanceRate += 0.1 * statMultiplier;
                userHIIN.ComboRate += 0.1 * statMultiplier;
                userHIIN.IgnoreComboRate += 0.1 * statMultiplier;
                userHIIN.ComboDamageRate += 0.1 * statMultiplier;
                userHIIN.ComboResistanceRate += 0.1 * statMultiplier;
                userHIIN.StunRate += 0.1 * statMultiplier;
                userHIIN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHIIN.ReflectionRate += 0.1 * statMultiplier;
                userHIIN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHIIN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHIIN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHIIN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIIN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIIN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIIN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHIIN.NormalDamageRate += 0.1 * statMultiplier;
                userHIIN.NormalResistanceRate += 0.1 * statMultiplier;
                userHIIN.SkillDamageRate += 0.1 * statMultiplier;
                userHIIN.SkillResistanceRate += 0.1 * statMultiplier;
                userHIIN.PercentAllHealth += 5 * statMultiplier;
                userHIIN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHIIN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHIIN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHIIN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHIIN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHIIN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHIIN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHIIN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHIIN.PercentAllMentalAttack += 5 * statMultiplier;
                userHIIN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHIIN.PhysicalAttack += 15000000 * statMultiplier;
                userHIIN.MagicalAttack += 15000000 * statMultiplier;
                userHIIN.ChemicalAttack += 15000000 * statMultiplier;
                userHIIN.AtomicAttack += 15000000 * statMultiplier;
                userHIIN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHIIN.PhysicalDefense += 15000000 * statMultiplier;
                userHIIN.MagicalDefense += 15000000 * statMultiplier;
                userHIIN.ChemicalDefense += 15000000 * statMultiplier;
                userHIIN.AtomicDefense += 15000000 * statMultiplier;
                userHIIN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHIIN.Speed += 15000000 * statMultiplier;
                userHIIN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIIN.CriticalRate += 0.1 * statMultiplier;
                userHIIN.PenetrationRate += 0.1 * statMultiplier;
                userHIIN.EvasionRate += 0.1 * statMultiplier;
                userHIIN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIIN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIIN.AccuracyRate += 0.1 * statMultiplier;
                userHIIN.LifestealRate += 0.1 * statMultiplier;
                userHIIN.VitalEnergy += 15000000 * statMultiplier;
                userHIIN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.SpiritEnergy += 15000000 * statMultiplier;
                userHIIN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIIN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIIN.ShieldStrength += 15000000 * statMultiplier;
                userHIIN.Tenacity += 0.5 * statMultiplier;
                userHIIN.ResistanceRate += 0.1 * statMultiplier;
                userHIIN.ComboRate += 0.1 * statMultiplier;
                userHIIN.ReflectionRate += 0.1 * statMultiplier;
                userHIIN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIIN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIIN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIIN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHIIN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHIIN;
    }
    public static UserHIRNs EnhanceHIRNs(UserHIRNs userHIRN, int level, double multiplier = 1)
    {
        int startLevel = userHIRN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHIRN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHIRN.PhysicalAttack += 15000000 * statMultiplier;
                userHIRN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHIRN.MagicalAttack += 15000000 * statMultiplier;
                userHIRN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHIRN.ChemicalAttack += 15000000 * statMultiplier;
                userHIRN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHIRN.AtomicAttack += 15000000 * statMultiplier;
                userHIRN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHIRN.MentalAttack += 15000000 * statMultiplier;
                userHIRN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHIRN.Speed += 15000000 * statMultiplier;
                userHIRN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIRN.CriticalRate += 0.1 * statMultiplier;
                userHIRN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHIRN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHIRN.PenetrationRate += 0.1 * statMultiplier;
                userHIRN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHIRN.EvasionRate += 0.1 * statMultiplier;
                userHIRN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIRN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHIRN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHIRN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIRN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHIRN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHIRN.LifestealRate += 0.1 * statMultiplier;
                userHIRN.VitalEnergy += 15000000 * statMultiplier;
                userHIRN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.SpiritEnergy += 15000000 * statMultiplier;
                userHIRN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIRN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHIRN.Tenacity += 0.5 * statMultiplier;
                userHIRN.ResistanceRate += 0.1 * statMultiplier;
                userHIRN.ComboRate += 0.1 * statMultiplier;
                userHIRN.IgnoreComboRate += 0.1 * statMultiplier;
                userHIRN.ComboDamageRate += 0.1 * statMultiplier;
                userHIRN.ComboResistanceRate += 0.1 * statMultiplier;
                userHIRN.StunRate += 0.1 * statMultiplier;
                userHIRN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHIRN.ReflectionRate += 0.1 * statMultiplier;
                userHIRN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHIRN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHIRN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHIRN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIRN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIRN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIRN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHIRN.NormalDamageRate += 0.1 * statMultiplier;
                userHIRN.NormalResistanceRate += 0.1 * statMultiplier;
                userHIRN.SkillDamageRate += 0.1 * statMultiplier;
                userHIRN.SkillResistanceRate += 0.1 * statMultiplier;
                userHIRN.PercentAllHealth += 5 * statMultiplier;
                userHIRN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHIRN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHIRN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHIRN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHIRN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHIRN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHIRN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHIRN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHIRN.PercentAllMentalAttack += 5 * statMultiplier;
                userHIRN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHIRN.PhysicalAttack += 15000000 * statMultiplier;
                userHIRN.MagicalAttack += 15000000 * statMultiplier;
                userHIRN.ChemicalAttack += 15000000 * statMultiplier;
                userHIRN.AtomicAttack += 15000000 * statMultiplier;
                userHIRN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHIRN.PhysicalDefense += 15000000 * statMultiplier;
                userHIRN.MagicalDefense += 15000000 * statMultiplier;
                userHIRN.ChemicalDefense += 15000000 * statMultiplier;
                userHIRN.AtomicDefense += 15000000 * statMultiplier;
                userHIRN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHIRN.Speed += 15000000 * statMultiplier;
                userHIRN.CriticalDamageRate += 0.1 * statMultiplier;
                userHIRN.CriticalRate += 0.1 * statMultiplier;
                userHIRN.PenetrationRate += 0.1 * statMultiplier;
                userHIRN.EvasionRate += 0.1 * statMultiplier;
                userHIRN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHIRN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHIRN.AccuracyRate += 0.1 * statMultiplier;
                userHIRN.LifestealRate += 0.1 * statMultiplier;
                userHIRN.VitalEnergy += 15000000 * statMultiplier;
                userHIRN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.SpiritEnergy += 15000000 * statMultiplier;
                userHIRN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.ArcaneEnergy += 15000000 * statMultiplier;
                userHIRN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHIRN.ShieldStrength += 15000000 * statMultiplier;
                userHIRN.Tenacity += 0.5 * statMultiplier;
                userHIRN.ResistanceRate += 0.1 * statMultiplier;
                userHIRN.ComboRate += 0.1 * statMultiplier;
                userHIRN.ReflectionRate += 0.1 * statMultiplier;
                userHIRN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHIRN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHIRN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHIRN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHIRN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHIRN;
    }
    public static UserHISNs EnhanceHISNs(UserHISNs userHISN, int level, double multiplier = 1)
    {
        int startLevel = userHISN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHISN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHISN.PhysicalAttack += 15000000 * statMultiplier;
                userHISN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHISN.MagicalAttack += 15000000 * statMultiplier;
                userHISN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHISN.ChemicalAttack += 15000000 * statMultiplier;
                userHISN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHISN.AtomicAttack += 15000000 * statMultiplier;
                userHISN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHISN.MentalAttack += 15000000 * statMultiplier;
                userHISN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHISN.Speed += 15000000 * statMultiplier;
                userHISN.CriticalDamageRate += 0.1 * statMultiplier;
                userHISN.CriticalRate += 0.1 * statMultiplier;
                userHISN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHISN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHISN.PenetrationRate += 0.1 * statMultiplier;
                userHISN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHISN.EvasionRate += 0.1 * statMultiplier;
                userHISN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHISN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHISN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHISN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHISN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHISN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHISN.LifestealRate += 0.1 * statMultiplier;
                userHISN.VitalEnergy += 15000000 * statMultiplier;
                userHISN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.SpiritEnergy += 15000000 * statMultiplier;
                userHISN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.ArcaneEnergy += 15000000 * statMultiplier;
                userHISN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHISN.Tenacity += 0.5 * statMultiplier;
                userHISN.ResistanceRate += 0.1 * statMultiplier;
                userHISN.ComboRate += 0.1 * statMultiplier;
                userHISN.IgnoreComboRate += 0.1 * statMultiplier;
                userHISN.ComboDamageRate += 0.1 * statMultiplier;
                userHISN.ComboResistanceRate += 0.1 * statMultiplier;
                userHISN.StunRate += 0.1 * statMultiplier;
                userHISN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHISN.ReflectionRate += 0.1 * statMultiplier;
                userHISN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHISN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHISN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHISN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHISN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHISN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHISN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHISN.NormalDamageRate += 0.1 * statMultiplier;
                userHISN.NormalResistanceRate += 0.1 * statMultiplier;
                userHISN.SkillDamageRate += 0.1 * statMultiplier;
                userHISN.SkillResistanceRate += 0.1 * statMultiplier;
                userHISN.PercentAllHealth += 5 * statMultiplier;
                userHISN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHISN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHISN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHISN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHISN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHISN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHISN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHISN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHISN.PercentAllMentalAttack += 5 * statMultiplier;
                userHISN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHISN.PhysicalAttack += 15000000 * statMultiplier;
                userHISN.MagicalAttack += 15000000 * statMultiplier;
                userHISN.ChemicalAttack += 15000000 * statMultiplier;
                userHISN.AtomicAttack += 15000000 * statMultiplier;
                userHISN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHISN.PhysicalDefense += 15000000 * statMultiplier;
                userHISN.MagicalDefense += 15000000 * statMultiplier;
                userHISN.ChemicalDefense += 15000000 * statMultiplier;
                userHISN.AtomicDefense += 15000000 * statMultiplier;
                userHISN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHISN.Speed += 15000000 * statMultiplier;
                userHISN.CriticalDamageRate += 0.1 * statMultiplier;
                userHISN.CriticalRate += 0.1 * statMultiplier;
                userHISN.PenetrationRate += 0.1 * statMultiplier;
                userHISN.EvasionRate += 0.1 * statMultiplier;
                userHISN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHISN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHISN.AccuracyRate += 0.1 * statMultiplier;
                userHISN.LifestealRate += 0.1 * statMultiplier;
                userHISN.VitalEnergy += 15000000 * statMultiplier;
                userHISN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.SpiritEnergy += 15000000 * statMultiplier;
                userHISN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.ArcaneEnergy += 15000000 * statMultiplier;
                userHISN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHISN.ShieldStrength += 15000000 * statMultiplier;
                userHISN.Tenacity += 0.5 * statMultiplier;
                userHISN.ResistanceRate += 0.1 * statMultiplier;
                userHISN.ComboRate += 0.1 * statMultiplier;
                userHISN.ReflectionRate += 0.1 * statMultiplier;
                userHISN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHISN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHISN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHISN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHISN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHISN;
    }
    public static UserHITNs EnhanceHITNs(UserHITNs userHITN, int level, double multiplier = 1)
    {
        int startLevel = userHITN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userHITN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userHITN.PhysicalAttack += 15000000 * statMultiplier;
                userHITN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userHITN.MagicalAttack += 15000000 * statMultiplier;
                userHITN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userHITN.ChemicalAttack += 15000000 * statMultiplier;
                userHITN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userHITN.AtomicAttack += 15000000 * statMultiplier;
                userHITN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userHITN.MentalAttack += 15000000 * statMultiplier;
                userHITN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userHITN.Speed += 15000000 * statMultiplier;
                userHITN.CriticalDamageRate += 0.1 * statMultiplier;
                userHITN.CriticalRate += 0.1 * statMultiplier;
                userHITN.CriticalResistanceRate += 0.1 * statMultiplier;
                userHITN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userHITN.PenetrationRate += 0.1 * statMultiplier;
                userHITN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userHITN.EvasionRate += 0.1 * statMultiplier;
                userHITN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHITN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userHITN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userHITN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHITN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userHITN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userHITN.LifestealRate += 0.1 * statMultiplier;
                userHITN.VitalEnergy += 15000000 * statMultiplier;
                userHITN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.SpiritEnergy += 15000000 * statMultiplier;
                userHITN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.ArcaneEnergy += 15000000 * statMultiplier;
                userHITN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userHITN.Tenacity += 0.5 * statMultiplier;
                userHITN.ResistanceRate += 0.1 * statMultiplier;
                userHITN.ComboRate += 0.1 * statMultiplier;
                userHITN.IgnoreComboRate += 0.1 * statMultiplier;
                userHITN.ComboDamageRate += 0.1 * statMultiplier;
                userHITN.ComboResistanceRate += 0.1 * statMultiplier;
                userHITN.StunRate += 0.1 * statMultiplier;
                userHITN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userHITN.ReflectionRate += 0.1 * statMultiplier;
                userHITN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userHITN.ReflectionDamageRate += 0.1 * statMultiplier;
                userHITN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userHITN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHITN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHITN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHITN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userHITN.NormalDamageRate += 0.1 * statMultiplier;
                userHITN.NormalResistanceRate += 0.1 * statMultiplier;
                userHITN.SkillDamageRate += 0.1 * statMultiplier;
                userHITN.SkillResistanceRate += 0.1 * statMultiplier;
                userHITN.PercentAllHealth += 5 * statMultiplier;
                userHITN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userHITN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userHITN.PercentAllMagicalAttack += 5 * statMultiplier;
                userHITN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userHITN.PercentAllChemicalAttack += 5 * statMultiplier;
                userHITN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userHITN.PercentAllAtomicAttack += 5 * statMultiplier;
                userHITN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userHITN.PercentAllMentalAttack += 5 * statMultiplier;
                userHITN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userHITN.PhysicalAttack += 15000000 * statMultiplier;
                userHITN.MagicalAttack += 15000000 * statMultiplier;
                userHITN.ChemicalAttack += 15000000 * statMultiplier;
                userHITN.AtomicAttack += 15000000 * statMultiplier;
                userHITN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userHITN.PhysicalDefense += 15000000 * statMultiplier;
                userHITN.MagicalDefense += 15000000 * statMultiplier;
                userHITN.ChemicalDefense += 15000000 * statMultiplier;
                userHITN.AtomicDefense += 15000000 * statMultiplier;
                userHITN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userHITN.Speed += 15000000 * statMultiplier;
                userHITN.CriticalDamageRate += 0.1 * statMultiplier;
                userHITN.CriticalRate += 0.1 * statMultiplier;
                userHITN.PenetrationRate += 0.1 * statMultiplier;
                userHITN.EvasionRate += 0.1 * statMultiplier;
                userHITN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userHITN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userHITN.AccuracyRate += 0.1 * statMultiplier;
                userHITN.LifestealRate += 0.1 * statMultiplier;
                userHITN.VitalEnergy += 15000000 * statMultiplier;
                userHITN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.SpiritEnergy += 15000000 * statMultiplier;
                userHITN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.ArcaneEnergy += 15000000 * statMultiplier;
                userHITN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userHITN.ShieldStrength += 15000000 * statMultiplier;
                userHITN.Tenacity += 0.5 * statMultiplier;
                userHITN.ResistanceRate += 0.1 * statMultiplier;
                userHITN.ComboRate += 0.1 * statMultiplier;
                userHITN.ReflectionRate += 0.1 * statMultiplier;
                userHITN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userHITN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userHITN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userHITN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userHITN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userHITN;
    }
    public static UserSSWNs EnhanceSSWNs(UserSSWNs userSSWN, int level, double multiplier = 1)
    {
        int startLevel = userSSWN.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userSSWN.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userSSWN.PhysicalAttack += 15000000 * statMultiplier;
                userSSWN.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userSSWN.MagicalAttack += 15000000 * statMultiplier;
                userSSWN.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userSSWN.ChemicalAttack += 15000000 * statMultiplier;
                userSSWN.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userSSWN.AtomicAttack += 15000000 * statMultiplier;
                userSSWN.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userSSWN.MentalAttack += 15000000 * statMultiplier;
                userSSWN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userSSWN.Speed += 15000000 * statMultiplier;
                userSSWN.CriticalDamageRate += 0.1 * statMultiplier;
                userSSWN.CriticalRate += 0.1 * statMultiplier;
                userSSWN.CriticalResistanceRate += 0.1 * statMultiplier;
                userSSWN.IgnoreCriticalRate += 0.1 * statMultiplier;
                userSSWN.PenetrationRate += 0.1 * statMultiplier;
                userSSWN.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userSSWN.EvasionRate += 0.1 * statMultiplier;
                userSSWN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userSSWN.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userSSWN.AbsorbedDamageRate += 0.1 * statMultiplier;
                userSSWN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userSSWN.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userSSWN.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userSSWN.LifestealRate += 0.1 * statMultiplier;
                userSSWN.VitalEnergy += 15000000 * statMultiplier;
                userSSWN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.SpiritEnergy += 15000000 * statMultiplier;
                userSSWN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.ArcaneEnergy += 15000000 * statMultiplier;
                userSSWN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userSSWN.Tenacity += 0.5 * statMultiplier;
                userSSWN.ResistanceRate += 0.1 * statMultiplier;
                userSSWN.ComboRate += 0.1 * statMultiplier;
                userSSWN.IgnoreComboRate += 0.1 * statMultiplier;
                userSSWN.ComboDamageRate += 0.1 * statMultiplier;
                userSSWN.ComboResistanceRate += 0.1 * statMultiplier;
                userSSWN.StunRate += 0.1 * statMultiplier;
                userSSWN.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userSSWN.ReflectionRate += 0.1 * statMultiplier;
                userSSWN.IgnoreReflectionRate += 0.1 * statMultiplier;
                userSSWN.ReflectionDamageRate += 0.1 * statMultiplier;
                userSSWN.ReflectionResistanceRate += 0.1 * statMultiplier;
                userSSWN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userSSWN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userSSWN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userSSWN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userSSWN.NormalDamageRate += 0.1 * statMultiplier;
                userSSWN.NormalResistanceRate += 0.1 * statMultiplier;
                userSSWN.SkillDamageRate += 0.1 * statMultiplier;
                userSSWN.SkillResistanceRate += 0.1 * statMultiplier;
                userSSWN.PercentAllHealth += 5 * statMultiplier;
                userSSWN.PercentAllPhysicalAttack += 5 * statMultiplier;
                userSSWN.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userSSWN.PercentAllMagicalAttack += 5 * statMultiplier;
                userSSWN.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userSSWN.PercentAllChemicalAttack += 5 * statMultiplier;
                userSSWN.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userSSWN.PercentAllAtomicAttack += 5 * statMultiplier;
                userSSWN.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userSSWN.PercentAllMentalAttack += 5 * statMultiplier;
                userSSWN.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userSSWN.PhysicalAttack += 15000000 * statMultiplier;
                userSSWN.MagicalAttack += 15000000 * statMultiplier;
                userSSWN.ChemicalAttack += 15000000 * statMultiplier;
                userSSWN.AtomicAttack += 15000000 * statMultiplier;
                userSSWN.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userSSWN.PhysicalDefense += 15000000 * statMultiplier;
                userSSWN.MagicalDefense += 15000000 * statMultiplier;
                userSSWN.ChemicalDefense += 15000000 * statMultiplier;
                userSSWN.AtomicDefense += 15000000 * statMultiplier;
                userSSWN.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userSSWN.Speed += 15000000 * statMultiplier;
                userSSWN.CriticalDamageRate += 0.1 * statMultiplier;
                userSSWN.CriticalRate += 0.1 * statMultiplier;
                userSSWN.PenetrationRate += 0.1 * statMultiplier;
                userSSWN.EvasionRate += 0.1 * statMultiplier;
                userSSWN.DamageAbsorptionRate += 0.1 * statMultiplier;
                userSSWN.VitalityRegenerationRate += 0.1 * statMultiplier;
                userSSWN.AccuracyRate += 0.1 * statMultiplier;
                userSSWN.LifestealRate += 0.1 * statMultiplier;
                userSSWN.VitalEnergy += 15000000 * statMultiplier;
                userSSWN.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.SpiritEnergy += 15000000 * statMultiplier;
                userSSWN.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.ArcaneEnergy += 15000000 * statMultiplier;
                userSSWN.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userSSWN.ShieldStrength += 15000000 * statMultiplier;
                userSSWN.Tenacity += 0.5 * statMultiplier;
                userSSWN.ResistanceRate += 0.1 * statMultiplier;
                userSSWN.ComboRate += 0.1 * statMultiplier;
                userSSWN.ReflectionRate += 0.1 * statMultiplier;
                userSSWN.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userSSWN.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userSSWN.DamageToSameFactionRate += 0.1 * statMultiplier;
                userSSWN.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userSSWN.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userSSWN;
    }
    public static UserModules EnhanceModules(UserModules userModule, int level, double multiplier = 1)
    {
        int startLevel = userModule.CurrentLevel;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 10)
            {
                userModule.CurrentMultiplier += 1 * statMultiplier;
            }
            else if (lvl > 11 && lvl <= 20)
            {
                userModule.CurrentMultiplier += 2 * statMultiplier;
            }
            else if (lvl > 21 && lvl <= 30)
            {
                userModule.CurrentMultiplier += 3 * statMultiplier;
            }
            else if (lvl > 31 && lvl <= 40)
            {
                userModule.CurrentMultiplier += 4 * statMultiplier;
            }
            else if (lvl > 41 && lvl <= 50)
            {
                userModule.CurrentMultiplier += 5 * statMultiplier;
            }
            else if (lvl > 51 && lvl <= 60)
            {
                userModule.CurrentMultiplier += 6 * statMultiplier;
            }
            else if (lvl > 61 && lvl <= 70)
            {
                userModule.CurrentMultiplier += 7 * statMultiplier;
            }
            else if (lvl > 71 && lvl <= 80)
            {
                userModule.CurrentMultiplier += 8 * statMultiplier;
            }
            else if (lvl > 81 && lvl <= 90)
            {
                userModule.CurrentMultiplier += 9 * statMultiplier;
            }
            else if (lvl > 91 && lvl <= 100)
            {
                userModule.CurrentMultiplier += 10 * statMultiplier;
            }
        }

        userModule.CurrentLevel = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userModule;
    }
    public static UserUpgrades EnhanceUpgrades(UserUpgrades userUpgrade, int level, double multiplier = 1)
    {
        int startLevel = userUpgrade.CurrentLevel;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 10)
            {
                userUpgrade.CurrentMultiplier += 1 * statMultiplier;
            }
            else if (lvl > 11 && lvl <= 20)
            {
                userUpgrade.CurrentMultiplier += 2 * statMultiplier;
            }
            else if (lvl > 21 && lvl <= 30)
            {
                userUpgrade.CurrentMultiplier += 3 * statMultiplier;
            }
            else if (lvl > 31 && lvl <= 40)
            {
                userUpgrade.CurrentMultiplier += 4 * statMultiplier;
            }
            else if (lvl > 41 && lvl <= 50)
            {
                userUpgrade.CurrentMultiplier += 5 * statMultiplier;
            }
            else if (lvl > 51 && lvl <= 60)
            {
                userUpgrade.CurrentMultiplier += 6 * statMultiplier;
            }
            else if (lvl > 61 && lvl <= 70)
            {
                userUpgrade.CurrentMultiplier += 7 * statMultiplier;
            }
            else if (lvl > 71 && lvl <= 80)
            {
                userUpgrade.CurrentMultiplier += 8 * statMultiplier;
            }
            else if (lvl > 81 && lvl <= 90)
            {
                userUpgrade.CurrentMultiplier += 9 * statMultiplier;
            }
            else if (lvl > 91 && lvl <= 100)
            {
                userUpgrade.CurrentMultiplier += 10 * statMultiplier;
            }
        }

        userUpgrade.CurrentLevel = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userUpgrade;
    }
    public static UserCosmicImprints EnhanceCosmicImprints(UserCosmicImprints userCosmicImprint, int level, double multiplier = 1)
    {
        int startLevel = userCosmicImprint.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userCosmicImprint.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userCosmicImprint.PhysicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userCosmicImprint.MagicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userCosmicImprint.ChemicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userCosmicImprint.AtomicAttack += 15000000 * statMultiplier;
                userCosmicImprint.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userCosmicImprint.MentalAttack += 15000000 * statMultiplier;
                userCosmicImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userCosmicImprint.Speed += 15000000 * statMultiplier;
                userCosmicImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.CriticalRate += 0.1 * statMultiplier;
                userCosmicImprint.CriticalResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.IgnoreCriticalRate += 0.1 * statMultiplier;
                userCosmicImprint.PenetrationRate += 0.1 * statMultiplier;
                userCosmicImprint.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userCosmicImprint.EvasionRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userCosmicImprint.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userCosmicImprint.AbsorbedDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userCosmicImprint.LifestealRate += 0.1 * statMultiplier;
                userCosmicImprint.VitalEnergy += 15000000 * statMultiplier;
                userCosmicImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.SpiritEnergy += 15000000 * statMultiplier;
                userCosmicImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userCosmicImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userCosmicImprint.Tenacity += 0.5 * statMultiplier;
                userCosmicImprint.ResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.ComboRate += 0.1 * statMultiplier;
                userCosmicImprint.IgnoreComboRate += 0.1 * statMultiplier;
                userCosmicImprint.ComboDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.ComboResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.StunRate += 0.1 * statMultiplier;
                userCosmicImprint.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userCosmicImprint.ReflectionRate += 0.1 * statMultiplier;
                userCosmicImprint.IgnoreReflectionRate += 0.1 * statMultiplier;
                userCosmicImprint.ReflectionDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.ReflectionResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userCosmicImprint.NormalDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.NormalResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.SkillDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.SkillResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.PercentAllHealth += 5 * statMultiplier;
                userCosmicImprint.PercentAllPhysicalAttack += 5 * statMultiplier;
                userCosmicImprint.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userCosmicImprint.PercentAllMagicalAttack += 5 * statMultiplier;
                userCosmicImprint.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userCosmicImprint.PercentAllChemicalAttack += 5 * statMultiplier;
                userCosmicImprint.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userCosmicImprint.PercentAllAtomicAttack += 5 * statMultiplier;
                userCosmicImprint.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userCosmicImprint.PercentAllMentalAttack += 5 * statMultiplier;
                userCosmicImprint.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userCosmicImprint.PhysicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.MagicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.ChemicalAttack += 15000000 * statMultiplier;
                userCosmicImprint.AtomicAttack += 15000000 * statMultiplier;
                userCosmicImprint.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userCosmicImprint.PhysicalDefense += 15000000 * statMultiplier;
                userCosmicImprint.MagicalDefense += 15000000 * statMultiplier;
                userCosmicImprint.ChemicalDefense += 15000000 * statMultiplier;
                userCosmicImprint.AtomicDefense += 15000000 * statMultiplier;
                userCosmicImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userCosmicImprint.Speed += 15000000 * statMultiplier;
                userCosmicImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userCosmicImprint.CriticalRate += 0.1 * statMultiplier;
                userCosmicImprint.PenetrationRate += 0.1 * statMultiplier;
                userCosmicImprint.EvasionRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userCosmicImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.AccuracyRate += 0.1 * statMultiplier;
                userCosmicImprint.LifestealRate += 0.1 * statMultiplier;
                userCosmicImprint.VitalEnergy += 15000000 * statMultiplier;
                userCosmicImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.SpiritEnergy += 15000000 * statMultiplier;
                userCosmicImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userCosmicImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userCosmicImprint.ShieldStrength += 15000000 * statMultiplier;
                userCosmicImprint.Tenacity += 0.5 * statMultiplier;
                userCosmicImprint.ResistanceRate += 0.1 * statMultiplier;
                userCosmicImprint.ComboRate += 0.1 * statMultiplier;
                userCosmicImprint.ReflectionRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userCosmicImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userCosmicImprint.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userCosmicImprint;
    }
    public static UserPrimordialImprints EnhancePrimordialImprints(UserPrimordialImprints userPrimordialImprint, int level, double multiplier = 1)
    {
        int startLevel = userPrimordialImprint.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userPrimordialImprint.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userPrimordialImprint.PhysicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userPrimordialImprint.MagicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userPrimordialImprint.ChemicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userPrimordialImprint.AtomicAttack += 15000000 * statMultiplier;
                userPrimordialImprint.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userPrimordialImprint.MentalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userPrimordialImprint.Speed += 15000000 * statMultiplier;
                userPrimordialImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.CriticalRate += 0.1 * statMultiplier;
                userPrimordialImprint.CriticalResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.IgnoreCriticalRate += 0.1 * statMultiplier;
                userPrimordialImprint.PenetrationRate += 0.1 * statMultiplier;
                userPrimordialImprint.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userPrimordialImprint.EvasionRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userPrimordialImprint.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userPrimordialImprint.AbsorbedDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userPrimordialImprint.LifestealRate += 0.1 * statMultiplier;
                userPrimordialImprint.VitalEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.SpiritEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userPrimordialImprint.Tenacity += 0.5 * statMultiplier;
                userPrimordialImprint.ResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.ComboRate += 0.1 * statMultiplier;
                userPrimordialImprint.IgnoreComboRate += 0.1 * statMultiplier;
                userPrimordialImprint.ComboDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.ComboResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.StunRate += 0.1 * statMultiplier;
                userPrimordialImprint.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userPrimordialImprint.ReflectionRate += 0.1 * statMultiplier;
                userPrimordialImprint.IgnoreReflectionRate += 0.1 * statMultiplier;
                userPrimordialImprint.ReflectionDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.ReflectionResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userPrimordialImprint.NormalDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.NormalResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.SkillDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.SkillResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.PercentAllHealth += 5 * statMultiplier;
                userPrimordialImprint.PercentAllPhysicalAttack += 5 * statMultiplier;
                userPrimordialImprint.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userPrimordialImprint.PercentAllMagicalAttack += 5 * statMultiplier;
                userPrimordialImprint.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userPrimordialImprint.PercentAllChemicalAttack += 5 * statMultiplier;
                userPrimordialImprint.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userPrimordialImprint.PercentAllAtomicAttack += 5 * statMultiplier;
                userPrimordialImprint.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userPrimordialImprint.PercentAllMentalAttack += 5 * statMultiplier;
                userPrimordialImprint.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userPrimordialImprint.PhysicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.MagicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.ChemicalAttack += 15000000 * statMultiplier;
                userPrimordialImprint.AtomicAttack += 15000000 * statMultiplier;
                userPrimordialImprint.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userPrimordialImprint.PhysicalDefense += 15000000 * statMultiplier;
                userPrimordialImprint.MagicalDefense += 15000000 * statMultiplier;
                userPrimordialImprint.ChemicalDefense += 15000000 * statMultiplier;
                userPrimordialImprint.AtomicDefense += 15000000 * statMultiplier;
                userPrimordialImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userPrimordialImprint.Speed += 15000000 * statMultiplier;
                userPrimordialImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userPrimordialImprint.CriticalRate += 0.1 * statMultiplier;
                userPrimordialImprint.PenetrationRate += 0.1 * statMultiplier;
                userPrimordialImprint.EvasionRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userPrimordialImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.AccuracyRate += 0.1 * statMultiplier;
                userPrimordialImprint.LifestealRate += 0.1 * statMultiplier;
                userPrimordialImprint.VitalEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.SpiritEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userPrimordialImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userPrimordialImprint.ShieldStrength += 15000000 * statMultiplier;
                userPrimordialImprint.Tenacity += 0.5 * statMultiplier;
                userPrimordialImprint.ResistanceRate += 0.1 * statMultiplier;
                userPrimordialImprint.ComboRate += 0.1 * statMultiplier;
                userPrimordialImprint.ReflectionRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userPrimordialImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userPrimordialImprint.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userPrimordialImprint;
    }
    public static UserPathOfLordImprints EnhancePathOfLordImprints(UserPathOfLordImprints userPathOfLordImprint, int level, double multiplier = 1)
    {
        int startLevel = userPathOfLordImprint.Level;
        int endLevel = startLevel + level;

        for (int lvl = startLevel; lvl < endLevel; lvl++)
        {
            double statMultiplier = multiplier;  // Hệ số nhân dựa trên cấp độ hiện tại

            if (lvl >= 0 && lvl <= 500)
            {
                userPathOfLordImprint.Health += 100000000 * statMultiplier;
            }
            else if (lvl > 500 && lvl <= 1000)
            {
                userPathOfLordImprint.PhysicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.PhysicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1000 && lvl <= 1500)
            {
                userPathOfLordImprint.MagicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.MagicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 1500 && lvl <= 2000)
            {
                userPathOfLordImprint.ChemicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.ChemicalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2000 && lvl <= 2500)
            {
                userPathOfLordImprint.AtomicAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.AtomicDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 2500 && lvl <= 3000)
            {
                userPathOfLordImprint.MentalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 3000 && lvl <= 3500)
            {
                userPathOfLordImprint.Speed += 15000000 * statMultiplier;
                userPathOfLordImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.CriticalRate += 0.1 * statMultiplier;
                userPathOfLordImprint.CriticalResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.IgnoreCriticalRate += 0.1 * statMultiplier;
                userPathOfLordImprint.PenetrationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.PenetrationResistanceRate += 0.1 * statMultiplier;
            }
            else if (lvl > 3500 && lvl <= 4000)
            {
                userPathOfLordImprint.EvasionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.IgnoreDamageAbsorptionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.AbsorbedDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.VitalityRegenerationResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.AccuracyRate += 0.1 * statMultiplier;
            }
            else if (lvl > 4000 && lvl <= 4500)
            {
                userPathOfLordImprint.LifestealRate += 0.1 * statMultiplier;
                userPathOfLordImprint.VitalEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.SpiritEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ShieldStrength += 15000000 * statMultiplier;
            }
            else if (lvl > 4500 && lvl <= 5000)
            {
                userPathOfLordImprint.Tenacity += 0.5 * statMultiplier;
                userPathOfLordImprint.ResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ComboRate += 0.1 * statMultiplier;
                userPathOfLordImprint.IgnoreComboRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ComboDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ComboResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.StunRate += 0.1 * statMultiplier;
                userPathOfLordImprint.IgnoreStunRate += 0.1 * statMultiplier;
            }
            else if (lvl > 5000 && lvl <= 5500)
            {
                userPathOfLordImprint.ReflectionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.IgnoreReflectionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ReflectionDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ReflectionResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
            else if (lvl > 6000 && lvl <= 6500)
            {
                userPathOfLordImprint.NormalDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.NormalResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.SkillDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.SkillResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.PercentAllHealth += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllPhysicalAttack += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllPhysicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 6500 && lvl <= 7000)
            {
                userPathOfLordImprint.PercentAllMagicalAttack += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllMagicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7000 && lvl <= 7500)
            {
                userPathOfLordImprint.PercentAllChemicalAttack += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllChemicalDefense += 5 * statMultiplier;
            }
            else if (lvl > 7500 && lvl <= 8000)
            {
                userPathOfLordImprint.PercentAllAtomicAttack += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllAtomicDefense += 5 * statMultiplier;
            }
            else if (lvl > 8000 && lvl <= 8500)
            {
                userPathOfLordImprint.PercentAllMentalAttack += 5 * statMultiplier;
                userPathOfLordImprint.PercentAllMentalDefense += 5 * statMultiplier;
            }
            else if (lvl > 8500 && lvl <= 9000)
            {
                userPathOfLordImprint.PhysicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.MagicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.ChemicalAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.AtomicAttack += 15000000 * statMultiplier;
                userPathOfLordImprint.MentalAttack += 15000000 * statMultiplier;
            }
            else if (lvl > 9000 && lvl <= 9500)
            {
                userPathOfLordImprint.PhysicalDefense += 15000000 * statMultiplier;
                userPathOfLordImprint.MagicalDefense += 15000000 * statMultiplier;
                userPathOfLordImprint.ChemicalDefense += 15000000 * statMultiplier;
                userPathOfLordImprint.AtomicDefense += 15000000 * statMultiplier;
                userPathOfLordImprint.MentalDefense += 15000000 * statMultiplier;
            }
            else if (lvl > 9500 && lvl <= 10000)
            {
                userPathOfLordImprint.Speed += 15000000 * statMultiplier;
                userPathOfLordImprint.CriticalDamageRate += 0.1 * statMultiplier;
                userPathOfLordImprint.CriticalRate += 0.1 * statMultiplier;
                userPathOfLordImprint.PenetrationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.EvasionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageAbsorptionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.VitalityRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.AccuracyRate += 0.1 * statMultiplier;
                userPathOfLordImprint.LifestealRate += 0.1 * statMultiplier;
                userPathOfLordImprint.VitalEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.VitalEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.SpiritEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.SpiritEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ArcaneEnergy += 15000000 * statMultiplier;
                userPathOfLordImprint.ArcaneEnergyRegenerationRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ShieldStrength += 15000000 * statMultiplier;
                userPathOfLordImprint.Tenacity += 0.5 * statMultiplier;
                userPathOfLordImprint.ResistanceRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ComboRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ReflectionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageToDifferentFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ResistanceToDifferentFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.DamageToSameFactionRate += 0.1 * statMultiplier;
                userPathOfLordImprint.ResistanceToSameFactionRate += 0.1 * statMultiplier;
            }
        }

        userPathOfLordImprint.Level = endLevel; // Cập nhật cấp độ cuối cùng sau khi nâng cấp
        return userPathOfLordImprint;
    }

    public static UserAnimes CalculateAnimeStats(UserAnimes userAnime, Stats stats)
    {
        userAnime.Health = stats.Health * userAnime.CurrentMultiplier;
        userAnime.PhysicalAttack = stats.PhysicalAttack * userAnime.CurrentMultiplier;
        userAnime.PhysicalDefense = stats.PhysicalDefense * userAnime.CurrentMultiplier;
        userAnime.MagicalAttack = stats.MagicalAttack * userAnime.CurrentMultiplier;
        userAnime.MagicalDefense = stats.MagicalDefense * userAnime.CurrentMultiplier;
        userAnime.ChemicalAttack = stats.ChemicalAttack * userAnime.CurrentMultiplier;
        userAnime.ChemicalDefense = stats.ChemicalDefense * userAnime.CurrentMultiplier;
        userAnime.AtomicAttack = stats.AtomicAttack * userAnime.CurrentMultiplier;
        userAnime.AtomicDefense = stats.AtomicDefense * userAnime.CurrentMultiplier;
        userAnime.MentalAttack = stats.MentalAttack * userAnime.CurrentMultiplier;
        userAnime.MentalDefense = stats.MentalDefense * userAnime.CurrentMultiplier;
        userAnime.Speed = stats.Speed * userAnime.CurrentMultiplier;
        userAnime.CriticalDamageRate = stats.CriticalDamageRate * userAnime.CurrentMultiplier;
        userAnime.CriticalRate = stats.CriticalRate * userAnime.CurrentMultiplier;
        userAnime.CriticalResistanceRate = stats.CriticalResistanceRate * userAnime.CurrentMultiplier;
        userAnime.IgnoreCriticalRate = stats.IgnoreCriticalRate * userAnime.CurrentMultiplier;
        userAnime.PenetrationRate = stats.PenetrationRate * userAnime.CurrentMultiplier;
        userAnime.PenetrationResistanceRate = stats.PenetrationResistanceRate * userAnime.CurrentMultiplier;
        userAnime.EvasionRate = stats.EvasionRate * userAnime.CurrentMultiplier;
        userAnime.DamageAbsorptionRate = stats.DamageAbsorptionRate * userAnime.CurrentMultiplier;
        userAnime.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userAnime.CurrentMultiplier;
        userAnime.AbsorbedDamageRate = stats.AbsorbedDamageRate * userAnime.CurrentMultiplier;
        userAnime.VitalityRegenerationRate = stats.VitalityRegenerationRate * userAnime.CurrentMultiplier;
        userAnime.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userAnime.CurrentMultiplier;
        userAnime.AccuracyRate = stats.AccuracyRate * userAnime.CurrentMultiplier;
        userAnime.LifestealRate = stats.LifestealRate * userAnime.CurrentMultiplier;
        userAnime.VitalEnergy = stats.VitalEnergy * userAnime.CurrentMultiplier;
        userAnime.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userAnime.CurrentMultiplier;
        userAnime.SpiritEnergy = stats.SpiritEnergy * userAnime.CurrentMultiplier;
        userAnime.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userAnime.CurrentMultiplier;
        userAnime.ArcaneEnergy = stats.ArcaneEnergy * userAnime.CurrentMultiplier;
        userAnime.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userAnime.CurrentMultiplier;
        userAnime.ShieldStrength = stats.ShieldStrength * userAnime.CurrentMultiplier;
        userAnime.Tenacity = stats.Tenacity * userAnime.CurrentMultiplier;
        userAnime.ResistanceRate = stats.ResistanceRate * userAnime.CurrentMultiplier;
        userAnime.ComboRate = stats.ComboRate * userAnime.CurrentMultiplier;
        userAnime.IgnoreComboRate = stats.IgnoreComboRate * userAnime.CurrentMultiplier;
        userAnime.ComboDamageRate = stats.ComboDamageRate * userAnime.CurrentMultiplier;
        userAnime.ComboResistanceRate = stats.ComboResistanceRate * userAnime.CurrentMultiplier;
        userAnime.StunRate = stats.StunRate * userAnime.CurrentMultiplier;
        userAnime.IgnoreStunRate = stats.IgnoreStunRate * userAnime.CurrentMultiplier;
        userAnime.ReflectionRate = stats.ReflectionRate * userAnime.CurrentMultiplier;
        userAnime.IgnoreReflectionRate = stats.IgnoreReflectionRate * userAnime.CurrentMultiplier;
        userAnime.ReflectionDamageRate = stats.ReflectionDamageRate * userAnime.CurrentMultiplier;
        userAnime.ReflectionResistanceRate = stats.ReflectionResistanceRate * userAnime.CurrentMultiplier;
        userAnime.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userAnime.CurrentMultiplier;
        userAnime.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userAnime.CurrentMultiplier;
        userAnime.DamageToSameFactionRate = stats.DamageToSameFactionRate * userAnime.CurrentMultiplier;
        userAnime.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userAnime.CurrentMultiplier;

        userAnime.PercentAllHealth = stats.PercentAllHealth * userAnime.CurrentMultiplier;
        userAnime.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userAnime.CurrentMultiplier;
        userAnime.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userAnime.CurrentMultiplier;
        userAnime.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userAnime.CurrentMultiplier;
        userAnime.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userAnime.CurrentMultiplier;
        userAnime.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userAnime.CurrentMultiplier;
        userAnime.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userAnime.CurrentMultiplier;
        userAnime.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userAnime.CurrentMultiplier;
        userAnime.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userAnime.CurrentMultiplier;
        userAnime.PercentAllMentalAttack = stats.PercentAllMentalAttack * userAnime.CurrentMultiplier;
        userAnime.PercentAllMentalDefense = stats.PercentAllMentalDefense * userAnime.CurrentMultiplier;
        return userAnime;
    }
    public static UserArchives CalculateArchiveStats(UserArchives userArchive, Stats stats)
    {
        userArchive.Health = stats.Health * userArchive.CurrentMultiplier;
        userArchive.PhysicalAttack = stats.PhysicalAttack * userArchive.CurrentMultiplier;
        userArchive.PhysicalDefense = stats.PhysicalDefense * userArchive.CurrentMultiplier;
        userArchive.MagicalAttack = stats.MagicalAttack * userArchive.CurrentMultiplier;
        userArchive.MagicalDefense = stats.MagicalDefense * userArchive.CurrentMultiplier;
        userArchive.ChemicalAttack = stats.ChemicalAttack * userArchive.CurrentMultiplier;
        userArchive.ChemicalDefense = stats.ChemicalDefense * userArchive.CurrentMultiplier;
        userArchive.AtomicAttack = stats.AtomicAttack * userArchive.CurrentMultiplier;
        userArchive.AtomicDefense = stats.AtomicDefense * userArchive.CurrentMultiplier;
        userArchive.MentalAttack = stats.MentalAttack * userArchive.CurrentMultiplier;
        userArchive.MentalDefense = stats.MentalDefense * userArchive.CurrentMultiplier;
        userArchive.Speed = stats.Speed * userArchive.CurrentMultiplier;
        userArchive.CriticalDamageRate = stats.CriticalDamageRate * userArchive.CurrentMultiplier;
        userArchive.CriticalRate = stats.CriticalRate * userArchive.CurrentMultiplier;
        userArchive.CriticalResistanceRate = stats.CriticalResistanceRate * userArchive.CurrentMultiplier;
        userArchive.IgnoreCriticalRate = stats.IgnoreCriticalRate * userArchive.CurrentMultiplier;
        userArchive.PenetrationRate = stats.PenetrationRate * userArchive.CurrentMultiplier;
        userArchive.PenetrationResistanceRate = stats.PenetrationResistanceRate * userArchive.CurrentMultiplier;
        userArchive.EvasionRate = stats.EvasionRate * userArchive.CurrentMultiplier;
        userArchive.DamageAbsorptionRate = stats.DamageAbsorptionRate * userArchive.CurrentMultiplier;
        userArchive.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userArchive.CurrentMultiplier;
        userArchive.AbsorbedDamageRate = stats.AbsorbedDamageRate * userArchive.CurrentMultiplier;
        userArchive.VitalityRegenerationRate = stats.VitalityRegenerationRate * userArchive.CurrentMultiplier;
        userArchive.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userArchive.CurrentMultiplier;
        userArchive.AccuracyRate = stats.AccuracyRate * userArchive.CurrentMultiplier;
        userArchive.LifestealRate = stats.LifestealRate * userArchive.CurrentMultiplier;
        userArchive.VitalEnergy = stats.VitalEnergy * userArchive.CurrentMultiplier;
        userArchive.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userArchive.CurrentMultiplier;
        userArchive.SpiritEnergy = stats.SpiritEnergy * userArchive.CurrentMultiplier;
        userArchive.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userArchive.CurrentMultiplier;
        userArchive.ArcaneEnergy = stats.ArcaneEnergy * userArchive.CurrentMultiplier;
        userArchive.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userArchive.CurrentMultiplier;
        userArchive.ShieldStrength = stats.ShieldStrength * userArchive.CurrentMultiplier;
        userArchive.Tenacity = stats.Tenacity * userArchive.CurrentMultiplier;
        userArchive.ResistanceRate = stats.ResistanceRate * userArchive.CurrentMultiplier;
        userArchive.ComboRate = stats.ComboRate * userArchive.CurrentMultiplier;
        userArchive.IgnoreComboRate = stats.IgnoreComboRate * userArchive.CurrentMultiplier;
        userArchive.ComboDamageRate = stats.ComboDamageRate * userArchive.CurrentMultiplier;
        userArchive.ComboResistanceRate = stats.ComboResistanceRate * userArchive.CurrentMultiplier;
        userArchive.StunRate = stats.StunRate * userArchive.CurrentMultiplier;
        userArchive.IgnoreStunRate = stats.IgnoreStunRate * userArchive.CurrentMultiplier;
        userArchive.ReflectionRate = stats.ReflectionRate * userArchive.CurrentMultiplier;
        userArchive.IgnoreReflectionRate = stats.IgnoreReflectionRate * userArchive.CurrentMultiplier;
        userArchive.ReflectionDamageRate = stats.ReflectionDamageRate * userArchive.CurrentMultiplier;
        userArchive.ReflectionResistanceRate = stats.ReflectionResistanceRate * userArchive.CurrentMultiplier;
        userArchive.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userArchive.CurrentMultiplier;
        userArchive.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userArchive.CurrentMultiplier;
        userArchive.DamageToSameFactionRate = stats.DamageToSameFactionRate * userArchive.CurrentMultiplier;
        userArchive.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userArchive.CurrentMultiplier;

        userArchive.PercentAllHealth = stats.PercentAllHealth * userArchive.CurrentMultiplier;
        userArchive.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userArchive.CurrentMultiplier;
        userArchive.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userArchive.CurrentMultiplier;
        userArchive.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userArchive.CurrentMultiplier;
        userArchive.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userArchive.CurrentMultiplier;
        userArchive.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userArchive.CurrentMultiplier;
        userArchive.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userArchive.CurrentMultiplier;
        userArchive.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userArchive.CurrentMultiplier;
        userArchive.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userArchive.CurrentMultiplier;
        userArchive.PercentAllMentalAttack = stats.PercentAllMentalAttack * userArchive.CurrentMultiplier;
        userArchive.PercentAllMentalDefense = stats.PercentAllMentalDefense * userArchive.CurrentMultiplier;
        return userArchive;
    }
    public static UserHICAs CalculateHICAStats(UserHICAs userHICA, Stats stats)
    {
        userHICA.Health = stats.Health * userHICA.CurrentMultiplier;
        userHICA.PhysicalAttack = stats.PhysicalAttack * userHICA.CurrentMultiplier;
        userHICA.PhysicalDefense = stats.PhysicalDefense * userHICA.CurrentMultiplier;
        userHICA.MagicalAttack = stats.MagicalAttack * userHICA.CurrentMultiplier;
        userHICA.MagicalDefense = stats.MagicalDefense * userHICA.CurrentMultiplier;
        userHICA.ChemicalAttack = stats.ChemicalAttack * userHICA.CurrentMultiplier;
        userHICA.ChemicalDefense = stats.ChemicalDefense * userHICA.CurrentMultiplier;
        userHICA.AtomicAttack = stats.AtomicAttack * userHICA.CurrentMultiplier;
        userHICA.AtomicDefense = stats.AtomicDefense * userHICA.CurrentMultiplier;
        userHICA.MentalAttack = stats.MentalAttack * userHICA.CurrentMultiplier;
        userHICA.MentalDefense = stats.MentalDefense * userHICA.CurrentMultiplier;
        userHICA.Speed = stats.Speed * userHICA.CurrentMultiplier;
        userHICA.CriticalDamageRate = stats.CriticalDamageRate * userHICA.CurrentMultiplier;
        userHICA.CriticalRate = stats.CriticalRate * userHICA.CurrentMultiplier;
        userHICA.CriticalResistanceRate = stats.CriticalResistanceRate * userHICA.CurrentMultiplier;
        userHICA.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHICA.CurrentMultiplier;
        userHICA.PenetrationRate = stats.PenetrationRate * userHICA.CurrentMultiplier;
        userHICA.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHICA.CurrentMultiplier;
        userHICA.EvasionRate = stats.EvasionRate * userHICA.CurrentMultiplier;
        userHICA.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHICA.CurrentMultiplier;
        userHICA.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHICA.CurrentMultiplier;
        userHICA.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHICA.CurrentMultiplier;
        userHICA.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHICA.CurrentMultiplier;
        userHICA.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHICA.CurrentMultiplier;
        userHICA.AccuracyRate = stats.AccuracyRate * userHICA.CurrentMultiplier;
        userHICA.LifestealRate = stats.LifestealRate * userHICA.CurrentMultiplier;
        userHICA.VitalEnergy = stats.VitalEnergy * userHICA.CurrentMultiplier;
        userHICA.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHICA.CurrentMultiplier;
        userHICA.SpiritEnergy = stats.SpiritEnergy * userHICA.CurrentMultiplier;
        userHICA.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHICA.CurrentMultiplier;
        userHICA.ArcaneEnergy = stats.ArcaneEnergy * userHICA.CurrentMultiplier;
        userHICA.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHICA.CurrentMultiplier;
        userHICA.ShieldStrength = stats.ShieldStrength * userHICA.CurrentMultiplier;
        userHICA.Tenacity = stats.Tenacity * userHICA.CurrentMultiplier;
        userHICA.ResistanceRate = stats.ResistanceRate * userHICA.CurrentMultiplier;
        userHICA.ComboRate = stats.ComboRate * userHICA.CurrentMultiplier;
        userHICA.IgnoreComboRate = stats.IgnoreComboRate * userHICA.CurrentMultiplier;
        userHICA.ComboDamageRate = stats.ComboDamageRate * userHICA.CurrentMultiplier;
        userHICA.ComboResistanceRate = stats.ComboResistanceRate * userHICA.CurrentMultiplier;
        userHICA.StunRate = stats.StunRate * userHICA.CurrentMultiplier;
        userHICA.IgnoreStunRate = stats.IgnoreStunRate * userHICA.CurrentMultiplier;
        userHICA.ReflectionRate = stats.ReflectionRate * userHICA.CurrentMultiplier;
        userHICA.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHICA.CurrentMultiplier;
        userHICA.ReflectionDamageRate = stats.ReflectionDamageRate * userHICA.CurrentMultiplier;
        userHICA.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHICA.CurrentMultiplier;
        userHICA.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHICA.CurrentMultiplier;
        userHICA.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHICA.CurrentMultiplier;
        userHICA.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHICA.CurrentMultiplier;
        userHICA.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHICA.CurrentMultiplier;

        userHICA.PercentAllHealth = stats.PercentAllHealth * userHICA.CurrentMultiplier;
        userHICA.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHICA.CurrentMultiplier;
        userHICA.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHICA.CurrentMultiplier;
        userHICA.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHICA.CurrentMultiplier;
        userHICA.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHICA.CurrentMultiplier;
        userHICA.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHICA.CurrentMultiplier;
        userHICA.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHICA.CurrentMultiplier;
        userHICA.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHICA.CurrentMultiplier;
        userHICA.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHICA.CurrentMultiplier;
        userHICA.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHICA.CurrentMultiplier;
        userHICA.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHICA.CurrentMultiplier;
        return userHICA;
    }
    public static UserHICBs CalculateHICBStats(UserHICBs userHICB, Stats stats)
    {
        userHICB.Health = stats.Health * userHICB.CurrentMultiplier;
        userHICB.PhysicalAttack = stats.PhysicalAttack * userHICB.CurrentMultiplier;
        userHICB.PhysicalDefense = stats.PhysicalDefense * userHICB.CurrentMultiplier;
        userHICB.MagicalAttack = stats.MagicalAttack * userHICB.CurrentMultiplier;
        userHICB.MagicalDefense = stats.MagicalDefense * userHICB.CurrentMultiplier;
        userHICB.ChemicalAttack = stats.ChemicalAttack * userHICB.CurrentMultiplier;
        userHICB.ChemicalDefense = stats.ChemicalDefense * userHICB.CurrentMultiplier;
        userHICB.AtomicAttack = stats.AtomicAttack * userHICB.CurrentMultiplier;
        userHICB.AtomicDefense = stats.AtomicDefense * userHICB.CurrentMultiplier;
        userHICB.MentalAttack = stats.MentalAttack * userHICB.CurrentMultiplier;
        userHICB.MentalDefense = stats.MentalDefense * userHICB.CurrentMultiplier;
        userHICB.Speed = stats.Speed * userHICB.CurrentMultiplier;
        userHICB.CriticalDamageRate = stats.CriticalDamageRate * userHICB.CurrentMultiplier;
        userHICB.CriticalRate = stats.CriticalRate * userHICB.CurrentMultiplier;
        userHICB.CriticalResistanceRate = stats.CriticalResistanceRate * userHICB.CurrentMultiplier;
        userHICB.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHICB.CurrentMultiplier;
        userHICB.PenetrationRate = stats.PenetrationRate * userHICB.CurrentMultiplier;
        userHICB.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHICB.CurrentMultiplier;
        userHICB.EvasionRate = stats.EvasionRate * userHICB.CurrentMultiplier;
        userHICB.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHICB.CurrentMultiplier;
        userHICB.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHICB.CurrentMultiplier;
        userHICB.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHICB.CurrentMultiplier;
        userHICB.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHICB.CurrentMultiplier;
        userHICB.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHICB.CurrentMultiplier;
        userHICB.AccuracyRate = stats.AccuracyRate * userHICB.CurrentMultiplier;
        userHICB.LifestealRate = stats.LifestealRate * userHICB.CurrentMultiplier;
        userHICB.VitalEnergy = stats.VitalEnergy * userHICB.CurrentMultiplier;
        userHICB.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHICB.CurrentMultiplier;
        userHICB.SpiritEnergy = stats.SpiritEnergy * userHICB.CurrentMultiplier;
        userHICB.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHICB.CurrentMultiplier;
        userHICB.ArcaneEnergy = stats.ArcaneEnergy * userHICB.CurrentMultiplier;
        userHICB.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHICB.CurrentMultiplier;
        userHICB.ShieldStrength = stats.ShieldStrength * userHICB.CurrentMultiplier;
        userHICB.Tenacity = stats.Tenacity * userHICB.CurrentMultiplier;
        userHICB.ResistanceRate = stats.ResistanceRate * userHICB.CurrentMultiplier;
        userHICB.ComboRate = stats.ComboRate * userHICB.CurrentMultiplier;
        userHICB.IgnoreComboRate = stats.IgnoreComboRate * userHICB.CurrentMultiplier;
        userHICB.ComboDamageRate = stats.ComboDamageRate * userHICB.CurrentMultiplier;
        userHICB.ComboResistanceRate = stats.ComboResistanceRate * userHICB.CurrentMultiplier;
        userHICB.StunRate = stats.StunRate * userHICB.CurrentMultiplier;
        userHICB.IgnoreStunRate = stats.IgnoreStunRate * userHICB.CurrentMultiplier;
        userHICB.ReflectionRate = stats.ReflectionRate * userHICB.CurrentMultiplier;
        userHICB.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHICB.CurrentMultiplier;
        userHICB.ReflectionDamageRate = stats.ReflectionDamageRate * userHICB.CurrentMultiplier;
        userHICB.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHICB.CurrentMultiplier;
        userHICB.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHICB.CurrentMultiplier;
        userHICB.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHICB.CurrentMultiplier;
        userHICB.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHICB.CurrentMultiplier;
        userHICB.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHICB.CurrentMultiplier;

        userHICB.PercentAllHealth = stats.PercentAllHealth * userHICB.CurrentMultiplier;
        userHICB.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHICB.CurrentMultiplier;
        userHICB.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHICB.CurrentMultiplier;
        userHICB.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHICB.CurrentMultiplier;
        userHICB.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHICB.CurrentMultiplier;
        userHICB.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHICB.CurrentMultiplier;
        userHICB.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHICB.CurrentMultiplier;
        userHICB.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHICB.CurrentMultiplier;
        userHICB.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHICB.CurrentMultiplier;
        userHICB.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHICB.CurrentMultiplier;
        userHICB.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHICB.CurrentMultiplier;
        return userHICB;
    }
    public static UserHIDCs CalculateHIDCStats(UserHIDCs userHIDC, Stats stats)
    {
        userHIDC.Health = stats.Health * userHIDC.CurrentMultiplier;
        userHIDC.PhysicalAttack = stats.PhysicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.PhysicalDefense = stats.PhysicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.MagicalAttack = stats.MagicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.MagicalDefense = stats.MagicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.ChemicalAttack = stats.ChemicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.ChemicalDefense = stats.ChemicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.AtomicAttack = stats.AtomicAttack * userHIDC.CurrentMultiplier;
        userHIDC.AtomicDefense = stats.AtomicDefense * userHIDC.CurrentMultiplier;
        userHIDC.MentalAttack = stats.MentalAttack * userHIDC.CurrentMultiplier;
        userHIDC.MentalDefense = stats.MentalDefense * userHIDC.CurrentMultiplier;
        userHIDC.Speed = stats.Speed * userHIDC.CurrentMultiplier;
        userHIDC.CriticalDamageRate = stats.CriticalDamageRate * userHIDC.CurrentMultiplier;
        userHIDC.CriticalRate = stats.CriticalRate * userHIDC.CurrentMultiplier;
        userHIDC.CriticalResistanceRate = stats.CriticalResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHIDC.CurrentMultiplier;
        userHIDC.PenetrationRate = stats.PenetrationRate * userHIDC.CurrentMultiplier;
        userHIDC.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.EvasionRate = stats.EvasionRate * userHIDC.CurrentMultiplier;
        userHIDC.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHIDC.CurrentMultiplier;
        userHIDC.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHIDC.CurrentMultiplier;
        userHIDC.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHIDC.CurrentMultiplier;
        userHIDC.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHIDC.CurrentMultiplier;
        userHIDC.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.AccuracyRate = stats.AccuracyRate * userHIDC.CurrentMultiplier;
        userHIDC.LifestealRate = stats.LifestealRate * userHIDC.CurrentMultiplier;
        userHIDC.VitalEnergy = stats.VitalEnergy * userHIDC.CurrentMultiplier;
        userHIDC.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHIDC.CurrentMultiplier;
        userHIDC.SpiritEnergy = stats.SpiritEnergy * userHIDC.CurrentMultiplier;
        userHIDC.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHIDC.CurrentMultiplier;
        userHIDC.ArcaneEnergy = stats.ArcaneEnergy * userHIDC.CurrentMultiplier;
        userHIDC.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHIDC.CurrentMultiplier;
        userHIDC.ShieldStrength = stats.ShieldStrength * userHIDC.CurrentMultiplier;
        userHIDC.Tenacity = stats.Tenacity * userHIDC.CurrentMultiplier;
        userHIDC.ResistanceRate = stats.ResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.ComboRate = stats.ComboRate * userHIDC.CurrentMultiplier;
        userHIDC.IgnoreComboRate = stats.IgnoreComboRate * userHIDC.CurrentMultiplier;
        userHIDC.ComboDamageRate = stats.ComboDamageRate * userHIDC.CurrentMultiplier;
        userHIDC.ComboResistanceRate = stats.ComboResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.StunRate = stats.StunRate * userHIDC.CurrentMultiplier;
        userHIDC.IgnoreStunRate = stats.IgnoreStunRate * userHIDC.CurrentMultiplier;
        userHIDC.ReflectionRate = stats.ReflectionRate * userHIDC.CurrentMultiplier;
        userHIDC.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHIDC.CurrentMultiplier;
        userHIDC.ReflectionDamageRate = stats.ReflectionDamageRate * userHIDC.CurrentMultiplier;
        userHIDC.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHIDC.CurrentMultiplier;
        userHIDC.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHIDC.CurrentMultiplier;
        userHIDC.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHIDC.CurrentMultiplier;
        userHIDC.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHIDC.CurrentMultiplier;
        userHIDC.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHIDC.CurrentMultiplier;

        userHIDC.PercentAllHealth = stats.PercentAllHealth * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHIDC.CurrentMultiplier;
        userHIDC.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHIDC.CurrentMultiplier;
        return userHIDC;
    }
    public static UserHIENs CalculateHIENStats(UserHIENs userHIEN, Stats stats)
    {
        userHIEN.Health = stats.Health * userHIEN.CurrentMultiplier;
        userHIEN.PhysicalAttack = stats.PhysicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.PhysicalDefense = stats.PhysicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.MagicalAttack = stats.MagicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.MagicalDefense = stats.MagicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.ChemicalAttack = stats.ChemicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.ChemicalDefense = stats.ChemicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.AtomicAttack = stats.AtomicAttack * userHIEN.CurrentMultiplier;
        userHIEN.AtomicDefense = stats.AtomicDefense * userHIEN.CurrentMultiplier;
        userHIEN.MentalAttack = stats.MentalAttack * userHIEN.CurrentMultiplier;
        userHIEN.MentalDefense = stats.MentalDefense * userHIEN.CurrentMultiplier;
        userHIEN.Speed = stats.Speed * userHIEN.CurrentMultiplier;
        userHIEN.CriticalDamageRate = stats.CriticalDamageRate * userHIEN.CurrentMultiplier;
        userHIEN.CriticalRate = stats.CriticalRate * userHIEN.CurrentMultiplier;
        userHIEN.CriticalResistanceRate = stats.CriticalResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHIEN.CurrentMultiplier;
        userHIEN.PenetrationRate = stats.PenetrationRate * userHIEN.CurrentMultiplier;
        userHIEN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.EvasionRate = stats.EvasionRate * userHIEN.CurrentMultiplier;
        userHIEN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHIEN.CurrentMultiplier;
        userHIEN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHIEN.CurrentMultiplier;
        userHIEN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHIEN.CurrentMultiplier;
        userHIEN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHIEN.CurrentMultiplier;
        userHIEN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.AccuracyRate = stats.AccuracyRate * userHIEN.CurrentMultiplier;
        userHIEN.LifestealRate = stats.LifestealRate * userHIEN.CurrentMultiplier;
        userHIEN.VitalEnergy = stats.VitalEnergy * userHIEN.CurrentMultiplier;
        userHIEN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHIEN.CurrentMultiplier;
        userHIEN.SpiritEnergy = stats.SpiritEnergy * userHIEN.CurrentMultiplier;
        userHIEN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHIEN.CurrentMultiplier;
        userHIEN.ArcaneEnergy = stats.ArcaneEnergy * userHIEN.CurrentMultiplier;
        userHIEN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHIEN.CurrentMultiplier;
        userHIEN.ShieldStrength = stats.ShieldStrength * userHIEN.CurrentMultiplier;
        userHIEN.Tenacity = stats.Tenacity * userHIEN.CurrentMultiplier;
        userHIEN.ResistanceRate = stats.ResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.ComboRate = stats.ComboRate * userHIEN.CurrentMultiplier;
        userHIEN.IgnoreComboRate = stats.IgnoreComboRate * userHIEN.CurrentMultiplier;
        userHIEN.ComboDamageRate = stats.ComboDamageRate * userHIEN.CurrentMultiplier;
        userHIEN.ComboResistanceRate = stats.ComboResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.StunRate = stats.StunRate * userHIEN.CurrentMultiplier;
        userHIEN.IgnoreStunRate = stats.IgnoreStunRate * userHIEN.CurrentMultiplier;
        userHIEN.ReflectionRate = stats.ReflectionRate * userHIEN.CurrentMultiplier;
        userHIEN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHIEN.CurrentMultiplier;
        userHIEN.ReflectionDamageRate = stats.ReflectionDamageRate * userHIEN.CurrentMultiplier;
        userHIEN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHIEN.CurrentMultiplier;
        userHIEN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHIEN.CurrentMultiplier;
        userHIEN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHIEN.CurrentMultiplier;
        userHIEN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHIEN.CurrentMultiplier;
        userHIEN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHIEN.CurrentMultiplier;

        userHIEN.PercentAllHealth = stats.PercentAllHealth * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHIEN.CurrentMultiplier;
        userHIEN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHIEN.CurrentMultiplier;
        return userHIEN;
    }
    public static UserHIHNs CalculateHIHNStats(UserHIHNs userHIHN, Stats stats)
    {
        userHIHN.Health = stats.Health * userHIHN.CurrentMultiplier;
        userHIHN.PhysicalAttack = stats.PhysicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.PhysicalDefense = stats.PhysicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.MagicalAttack = stats.MagicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.MagicalDefense = stats.MagicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.ChemicalAttack = stats.ChemicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.ChemicalDefense = stats.ChemicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.AtomicAttack = stats.AtomicAttack * userHIHN.CurrentMultiplier;
        userHIHN.AtomicDefense = stats.AtomicDefense * userHIHN.CurrentMultiplier;
        userHIHN.MentalAttack = stats.MentalAttack * userHIHN.CurrentMultiplier;
        userHIHN.MentalDefense = stats.MentalDefense * userHIHN.CurrentMultiplier;
        userHIHN.Speed = stats.Speed * userHIHN.CurrentMultiplier;
        userHIHN.CriticalDamageRate = stats.CriticalDamageRate * userHIHN.CurrentMultiplier;
        userHIHN.CriticalRate = stats.CriticalRate * userHIHN.CurrentMultiplier;
        userHIHN.CriticalResistanceRate = stats.CriticalResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHIHN.CurrentMultiplier;
        userHIHN.PenetrationRate = stats.PenetrationRate * userHIHN.CurrentMultiplier;
        userHIHN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.EvasionRate = stats.EvasionRate * userHIHN.CurrentMultiplier;
        userHIHN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHIHN.CurrentMultiplier;
        userHIHN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHIHN.CurrentMultiplier;
        userHIHN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHIHN.CurrentMultiplier;
        userHIHN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHIHN.CurrentMultiplier;
        userHIHN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.AccuracyRate = stats.AccuracyRate * userHIHN.CurrentMultiplier;
        userHIHN.LifestealRate = stats.LifestealRate * userHIHN.CurrentMultiplier;
        userHIHN.VitalEnergy = stats.VitalEnergy * userHIHN.CurrentMultiplier;
        userHIHN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHIHN.CurrentMultiplier;
        userHIHN.SpiritEnergy = stats.SpiritEnergy * userHIHN.CurrentMultiplier;
        userHIHN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHIHN.CurrentMultiplier;
        userHIHN.ArcaneEnergy = stats.ArcaneEnergy * userHIHN.CurrentMultiplier;
        userHIHN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHIHN.CurrentMultiplier;
        userHIHN.ShieldStrength = stats.ShieldStrength * userHIHN.CurrentMultiplier;
        userHIHN.Tenacity = stats.Tenacity * userHIHN.CurrentMultiplier;
        userHIHN.ResistanceRate = stats.ResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.ComboRate = stats.ComboRate * userHIHN.CurrentMultiplier;
        userHIHN.IgnoreComboRate = stats.IgnoreComboRate * userHIHN.CurrentMultiplier;
        userHIHN.ComboDamageRate = stats.ComboDamageRate * userHIHN.CurrentMultiplier;
        userHIHN.ComboResistanceRate = stats.ComboResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.StunRate = stats.StunRate * userHIHN.CurrentMultiplier;
        userHIHN.IgnoreStunRate = stats.IgnoreStunRate * userHIHN.CurrentMultiplier;
        userHIHN.ReflectionRate = stats.ReflectionRate * userHIHN.CurrentMultiplier;
        userHIHN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHIHN.CurrentMultiplier;
        userHIHN.ReflectionDamageRate = stats.ReflectionDamageRate * userHIHN.CurrentMultiplier;
        userHIHN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHIHN.CurrentMultiplier;
        userHIHN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHIHN.CurrentMultiplier;
        userHIHN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHIHN.CurrentMultiplier;
        userHIHN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHIHN.CurrentMultiplier;
        userHIHN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHIHN.CurrentMultiplier;

        userHIHN.PercentAllHealth = stats.PercentAllHealth * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHIHN.CurrentMultiplier;
        userHIHN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHIHN.CurrentMultiplier;
        return userHIHN;
    }
    public static UserHIINs CalculateHIINStats(UserHIINs userHIIN, Stats stats)
    {
        userHIIN.Health = stats.Health * userHIIN.CurrentMultiplier;
        userHIIN.PhysicalAttack = stats.PhysicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.PhysicalDefense = stats.PhysicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.MagicalAttack = stats.MagicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.MagicalDefense = stats.MagicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.ChemicalAttack = stats.ChemicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.ChemicalDefense = stats.ChemicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.AtomicAttack = stats.AtomicAttack * userHIIN.CurrentMultiplier;
        userHIIN.AtomicDefense = stats.AtomicDefense * userHIIN.CurrentMultiplier;
        userHIIN.MentalAttack = stats.MentalAttack * userHIIN.CurrentMultiplier;
        userHIIN.MentalDefense = stats.MentalDefense * userHIIN.CurrentMultiplier;
        userHIIN.Speed = stats.Speed * userHIIN.CurrentMultiplier;
        userHIIN.CriticalDamageRate = stats.CriticalDamageRate * userHIIN.CurrentMultiplier;
        userHIIN.CriticalRate = stats.CriticalRate * userHIIN.CurrentMultiplier;
        userHIIN.CriticalResistanceRate = stats.CriticalResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHIIN.CurrentMultiplier;
        userHIIN.PenetrationRate = stats.PenetrationRate * userHIIN.CurrentMultiplier;
        userHIIN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.EvasionRate = stats.EvasionRate * userHIIN.CurrentMultiplier;
        userHIIN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHIIN.CurrentMultiplier;
        userHIIN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHIIN.CurrentMultiplier;
        userHIIN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHIIN.CurrentMultiplier;
        userHIIN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHIIN.CurrentMultiplier;
        userHIIN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.AccuracyRate = stats.AccuracyRate * userHIIN.CurrentMultiplier;
        userHIIN.LifestealRate = stats.LifestealRate * userHIIN.CurrentMultiplier;
        userHIIN.VitalEnergy = stats.VitalEnergy * userHIIN.CurrentMultiplier;
        userHIIN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHIIN.CurrentMultiplier;
        userHIIN.SpiritEnergy = stats.SpiritEnergy * userHIIN.CurrentMultiplier;
        userHIIN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHIIN.CurrentMultiplier;
        userHIIN.ArcaneEnergy = stats.ArcaneEnergy * userHIIN.CurrentMultiplier;
        userHIIN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHIIN.CurrentMultiplier;
        userHIIN.ShieldStrength = stats.ShieldStrength * userHIIN.CurrentMultiplier;
        userHIIN.Tenacity = stats.Tenacity * userHIIN.CurrentMultiplier;
        userHIIN.ResistanceRate = stats.ResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.ComboRate = stats.ComboRate * userHIIN.CurrentMultiplier;
        userHIIN.IgnoreComboRate = stats.IgnoreComboRate * userHIIN.CurrentMultiplier;
        userHIIN.ComboDamageRate = stats.ComboDamageRate * userHIIN.CurrentMultiplier;
        userHIIN.ComboResistanceRate = stats.ComboResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.StunRate = stats.StunRate * userHIIN.CurrentMultiplier;
        userHIIN.IgnoreStunRate = stats.IgnoreStunRate * userHIIN.CurrentMultiplier;
        userHIIN.ReflectionRate = stats.ReflectionRate * userHIIN.CurrentMultiplier;
        userHIIN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHIIN.CurrentMultiplier;
        userHIIN.ReflectionDamageRate = stats.ReflectionDamageRate * userHIIN.CurrentMultiplier;
        userHIIN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHIIN.CurrentMultiplier;
        userHIIN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHIIN.CurrentMultiplier;
        userHIIN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHIIN.CurrentMultiplier;
        userHIIN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHIIN.CurrentMultiplier;
        userHIIN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHIIN.CurrentMultiplier;

        userHIIN.PercentAllHealth = stats.PercentAllHealth * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHIIN.CurrentMultiplier;
        userHIIN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHIIN.CurrentMultiplier;
        return userHIIN;
    }
    public static UserHIRNs CalculateHIRNStats(UserHIRNs userHIRN, Stats stats)
    {
        userHIRN.Health = stats.Health * userHIRN.CurrentMultiplier;
        userHIRN.PhysicalAttack = stats.PhysicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.PhysicalDefense = stats.PhysicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.MagicalAttack = stats.MagicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.MagicalDefense = stats.MagicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.ChemicalAttack = stats.ChemicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.ChemicalDefense = stats.ChemicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.AtomicAttack = stats.AtomicAttack * userHIRN.CurrentMultiplier;
        userHIRN.AtomicDefense = stats.AtomicDefense * userHIRN.CurrentMultiplier;
        userHIRN.MentalAttack = stats.MentalAttack * userHIRN.CurrentMultiplier;
        userHIRN.MentalDefense = stats.MentalDefense * userHIRN.CurrentMultiplier;
        userHIRN.Speed = stats.Speed * userHIRN.CurrentMultiplier;
        userHIRN.CriticalDamageRate = stats.CriticalDamageRate * userHIRN.CurrentMultiplier;
        userHIRN.CriticalRate = stats.CriticalRate * userHIRN.CurrentMultiplier;
        userHIRN.CriticalResistanceRate = stats.CriticalResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHIRN.CurrentMultiplier;
        userHIRN.PenetrationRate = stats.PenetrationRate * userHIRN.CurrentMultiplier;
        userHIRN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.EvasionRate = stats.EvasionRate * userHIRN.CurrentMultiplier;
        userHIRN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHIRN.CurrentMultiplier;
        userHIRN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHIRN.CurrentMultiplier;
        userHIRN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHIRN.CurrentMultiplier;
        userHIRN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHIRN.CurrentMultiplier;
        userHIRN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.AccuracyRate = stats.AccuracyRate * userHIRN.CurrentMultiplier;
        userHIRN.LifestealRate = stats.LifestealRate * userHIRN.CurrentMultiplier;
        userHIRN.VitalEnergy = stats.VitalEnergy * userHIRN.CurrentMultiplier;
        userHIRN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHIRN.CurrentMultiplier;
        userHIRN.SpiritEnergy = stats.SpiritEnergy * userHIRN.CurrentMultiplier;
        userHIRN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHIRN.CurrentMultiplier;
        userHIRN.ArcaneEnergy = stats.ArcaneEnergy * userHIRN.CurrentMultiplier;
        userHIRN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHIRN.CurrentMultiplier;
        userHIRN.ShieldStrength = stats.ShieldStrength * userHIRN.CurrentMultiplier;
        userHIRN.Tenacity = stats.Tenacity * userHIRN.CurrentMultiplier;
        userHIRN.ResistanceRate = stats.ResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.ComboRate = stats.ComboRate * userHIRN.CurrentMultiplier;
        userHIRN.IgnoreComboRate = stats.IgnoreComboRate * userHIRN.CurrentMultiplier;
        userHIRN.ComboDamageRate = stats.ComboDamageRate * userHIRN.CurrentMultiplier;
        userHIRN.ComboResistanceRate = stats.ComboResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.StunRate = stats.StunRate * userHIRN.CurrentMultiplier;
        userHIRN.IgnoreStunRate = stats.IgnoreStunRate * userHIRN.CurrentMultiplier;
        userHIRN.ReflectionRate = stats.ReflectionRate * userHIRN.CurrentMultiplier;
        userHIRN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHIRN.CurrentMultiplier;
        userHIRN.ReflectionDamageRate = stats.ReflectionDamageRate * userHIRN.CurrentMultiplier;
        userHIRN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHIRN.CurrentMultiplier;
        userHIRN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHIRN.CurrentMultiplier;
        userHIRN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHIRN.CurrentMultiplier;
        userHIRN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHIRN.CurrentMultiplier;
        userHIRN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHIRN.CurrentMultiplier;

        userHIRN.PercentAllHealth = stats.PercentAllHealth * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHIRN.CurrentMultiplier;
        userHIRN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHIRN.CurrentMultiplier;
        return userHIRN;
    }
    public static UserHISNs CalculateHISNStats(UserHISNs userHISN, Stats stats)
    {
        userHISN.Health = stats.Health * userHISN.CurrentMultiplier;
        userHISN.PhysicalAttack = stats.PhysicalAttack * userHISN.CurrentMultiplier;
        userHISN.PhysicalDefense = stats.PhysicalDefense * userHISN.CurrentMultiplier;
        userHISN.MagicalAttack = stats.MagicalAttack * userHISN.CurrentMultiplier;
        userHISN.MagicalDefense = stats.MagicalDefense * userHISN.CurrentMultiplier;
        userHISN.ChemicalAttack = stats.ChemicalAttack * userHISN.CurrentMultiplier;
        userHISN.ChemicalDefense = stats.ChemicalDefense * userHISN.CurrentMultiplier;
        userHISN.AtomicAttack = stats.AtomicAttack * userHISN.CurrentMultiplier;
        userHISN.AtomicDefense = stats.AtomicDefense * userHISN.CurrentMultiplier;
        userHISN.MentalAttack = stats.MentalAttack * userHISN.CurrentMultiplier;
        userHISN.MentalDefense = stats.MentalDefense * userHISN.CurrentMultiplier;
        userHISN.Speed = stats.Speed * userHISN.CurrentMultiplier;
        userHISN.CriticalDamageRate = stats.CriticalDamageRate * userHISN.CurrentMultiplier;
        userHISN.CriticalRate = stats.CriticalRate * userHISN.CurrentMultiplier;
        userHISN.CriticalResistanceRate = stats.CriticalResistanceRate * userHISN.CurrentMultiplier;
        userHISN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHISN.CurrentMultiplier;
        userHISN.PenetrationRate = stats.PenetrationRate * userHISN.CurrentMultiplier;
        userHISN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHISN.CurrentMultiplier;
        userHISN.EvasionRate = stats.EvasionRate * userHISN.CurrentMultiplier;
        userHISN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHISN.CurrentMultiplier;
        userHISN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHISN.CurrentMultiplier;
        userHISN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHISN.CurrentMultiplier;
        userHISN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHISN.CurrentMultiplier;
        userHISN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHISN.CurrentMultiplier;
        userHISN.AccuracyRate = stats.AccuracyRate * userHISN.CurrentMultiplier;
        userHISN.LifestealRate = stats.LifestealRate * userHISN.CurrentMultiplier;
        userHISN.VitalEnergy = stats.VitalEnergy * userHISN.CurrentMultiplier;
        userHISN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHISN.CurrentMultiplier;
        userHISN.SpiritEnergy = stats.SpiritEnergy * userHISN.CurrentMultiplier;
        userHISN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHISN.CurrentMultiplier;
        userHISN.ArcaneEnergy = stats.ArcaneEnergy * userHISN.CurrentMultiplier;
        userHISN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHISN.CurrentMultiplier;
        userHISN.ShieldStrength = stats.ShieldStrength * userHISN.CurrentMultiplier;
        userHISN.Tenacity = stats.Tenacity * userHISN.CurrentMultiplier;
        userHISN.ResistanceRate = stats.ResistanceRate * userHISN.CurrentMultiplier;
        userHISN.ComboRate = stats.ComboRate * userHISN.CurrentMultiplier;
        userHISN.IgnoreComboRate = stats.IgnoreComboRate * userHISN.CurrentMultiplier;
        userHISN.ComboDamageRate = stats.ComboDamageRate * userHISN.CurrentMultiplier;
        userHISN.ComboResistanceRate = stats.ComboResistanceRate * userHISN.CurrentMultiplier;
        userHISN.StunRate = stats.StunRate * userHISN.CurrentMultiplier;
        userHISN.IgnoreStunRate = stats.IgnoreStunRate * userHISN.CurrentMultiplier;
        userHISN.ReflectionRate = stats.ReflectionRate * userHISN.CurrentMultiplier;
        userHISN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHISN.CurrentMultiplier;
        userHISN.ReflectionDamageRate = stats.ReflectionDamageRate * userHISN.CurrentMultiplier;
        userHISN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHISN.CurrentMultiplier;
        userHISN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHISN.CurrentMultiplier;
        userHISN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHISN.CurrentMultiplier;
        userHISN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHISN.CurrentMultiplier;
        userHISN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHISN.CurrentMultiplier;

        userHISN.PercentAllHealth = stats.PercentAllHealth * userHISN.CurrentMultiplier;
        userHISN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHISN.CurrentMultiplier;
        userHISN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHISN.CurrentMultiplier;
        userHISN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHISN.CurrentMultiplier;
        userHISN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHISN.CurrentMultiplier;
        userHISN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHISN.CurrentMultiplier;
        userHISN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHISN.CurrentMultiplier;
        userHISN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHISN.CurrentMultiplier;
        userHISN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHISN.CurrentMultiplier;
        userHISN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHISN.CurrentMultiplier;
        userHISN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHISN.CurrentMultiplier;
        return userHISN;
    }
    public static UserHITNs CalculateHITNStats(UserHITNs userHITN, Stats stats)
    {
        userHITN.Health = stats.Health * userHITN.CurrentMultiplier;
        userHITN.PhysicalAttack = stats.PhysicalAttack * userHITN.CurrentMultiplier;
        userHITN.PhysicalDefense = stats.PhysicalDefense * userHITN.CurrentMultiplier;
        userHITN.MagicalAttack = stats.MagicalAttack * userHITN.CurrentMultiplier;
        userHITN.MagicalDefense = stats.MagicalDefense * userHITN.CurrentMultiplier;
        userHITN.ChemicalAttack = stats.ChemicalAttack * userHITN.CurrentMultiplier;
        userHITN.ChemicalDefense = stats.ChemicalDefense * userHITN.CurrentMultiplier;
        userHITN.AtomicAttack = stats.AtomicAttack * userHITN.CurrentMultiplier;
        userHITN.AtomicDefense = stats.AtomicDefense * userHITN.CurrentMultiplier;
        userHITN.MentalAttack = stats.MentalAttack * userHITN.CurrentMultiplier;
        userHITN.MentalDefense = stats.MentalDefense * userHITN.CurrentMultiplier;
        userHITN.Speed = stats.Speed * userHITN.CurrentMultiplier;
        userHITN.CriticalDamageRate = stats.CriticalDamageRate * userHITN.CurrentMultiplier;
        userHITN.CriticalRate = stats.CriticalRate * userHITN.CurrentMultiplier;
        userHITN.CriticalResistanceRate = stats.CriticalResistanceRate * userHITN.CurrentMultiplier;
        userHITN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userHITN.CurrentMultiplier;
        userHITN.PenetrationRate = stats.PenetrationRate * userHITN.CurrentMultiplier;
        userHITN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userHITN.CurrentMultiplier;
        userHITN.EvasionRate = stats.EvasionRate * userHITN.CurrentMultiplier;
        userHITN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userHITN.CurrentMultiplier;
        userHITN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userHITN.CurrentMultiplier;
        userHITN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userHITN.CurrentMultiplier;
        userHITN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userHITN.CurrentMultiplier;
        userHITN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userHITN.CurrentMultiplier;
        userHITN.AccuracyRate = stats.AccuracyRate * userHITN.CurrentMultiplier;
        userHITN.LifestealRate = stats.LifestealRate * userHITN.CurrentMultiplier;
        userHITN.VitalEnergy = stats.VitalEnergy * userHITN.CurrentMultiplier;
        userHITN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userHITN.CurrentMultiplier;
        userHITN.SpiritEnergy = stats.SpiritEnergy * userHITN.CurrentMultiplier;
        userHITN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userHITN.CurrentMultiplier;
        userHITN.ArcaneEnergy = stats.ArcaneEnergy * userHITN.CurrentMultiplier;
        userHITN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userHITN.CurrentMultiplier;
        userHITN.ShieldStrength = stats.ShieldStrength * userHITN.CurrentMultiplier;
        userHITN.Tenacity = stats.Tenacity * userHITN.CurrentMultiplier;
        userHITN.ResistanceRate = stats.ResistanceRate * userHITN.CurrentMultiplier;
        userHITN.ComboRate = stats.ComboRate * userHITN.CurrentMultiplier;
        userHITN.IgnoreComboRate = stats.IgnoreComboRate * userHITN.CurrentMultiplier;
        userHITN.ComboDamageRate = stats.ComboDamageRate * userHITN.CurrentMultiplier;
        userHITN.ComboResistanceRate = stats.ComboResistanceRate * userHITN.CurrentMultiplier;
        userHITN.StunRate = stats.StunRate * userHITN.CurrentMultiplier;
        userHITN.IgnoreStunRate = stats.IgnoreStunRate * userHITN.CurrentMultiplier;
        userHITN.ReflectionRate = stats.ReflectionRate * userHITN.CurrentMultiplier;
        userHITN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userHITN.CurrentMultiplier;
        userHITN.ReflectionDamageRate = stats.ReflectionDamageRate * userHITN.CurrentMultiplier;
        userHITN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userHITN.CurrentMultiplier;
        userHITN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userHITN.CurrentMultiplier;
        userHITN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userHITN.CurrentMultiplier;
        userHITN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userHITN.CurrentMultiplier;
        userHITN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userHITN.CurrentMultiplier;

        userHITN.PercentAllHealth = stats.PercentAllHealth * userHITN.CurrentMultiplier;
        userHITN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userHITN.CurrentMultiplier;
        userHITN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userHITN.CurrentMultiplier;
        userHITN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userHITN.CurrentMultiplier;
        userHITN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userHITN.CurrentMultiplier;
        userHITN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userHITN.CurrentMultiplier;
        userHITN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userHITN.CurrentMultiplier;
        userHITN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userHITN.CurrentMultiplier;
        userHITN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userHITN.CurrentMultiplier;
        userHITN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userHITN.CurrentMultiplier;
        userHITN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userHITN.CurrentMultiplier;
        return userHITN;
    }
    public static UserSSWNs CalculateSSWNStats(UserSSWNs userSSWN, Stats stats)
    {
        userSSWN.Health = stats.Health * userSSWN.CurrentMultiplier;
        userSSWN.PhysicalAttack = stats.PhysicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.PhysicalDefense = stats.PhysicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.MagicalAttack = stats.MagicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.MagicalDefense = stats.MagicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.ChemicalAttack = stats.ChemicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.ChemicalDefense = stats.ChemicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.AtomicAttack = stats.AtomicAttack * userSSWN.CurrentMultiplier;
        userSSWN.AtomicDefense = stats.AtomicDefense * userSSWN.CurrentMultiplier;
        userSSWN.MentalAttack = stats.MentalAttack * userSSWN.CurrentMultiplier;
        userSSWN.MentalDefense = stats.MentalDefense * userSSWN.CurrentMultiplier;
        userSSWN.Speed = stats.Speed * userSSWN.CurrentMultiplier;
        userSSWN.CriticalDamageRate = stats.CriticalDamageRate * userSSWN.CurrentMultiplier;
        userSSWN.CriticalRate = stats.CriticalRate * userSSWN.CurrentMultiplier;
        userSSWN.CriticalResistanceRate = stats.CriticalResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.IgnoreCriticalRate = stats.IgnoreCriticalRate * userSSWN.CurrentMultiplier;
        userSSWN.PenetrationRate = stats.PenetrationRate * userSSWN.CurrentMultiplier;
        userSSWN.PenetrationResistanceRate = stats.PenetrationResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.EvasionRate = stats.EvasionRate * userSSWN.CurrentMultiplier;
        userSSWN.DamageAbsorptionRate = stats.DamageAbsorptionRate * userSSWN.CurrentMultiplier;
        userSSWN.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userSSWN.CurrentMultiplier;
        userSSWN.AbsorbedDamageRate = stats.AbsorbedDamageRate * userSSWN.CurrentMultiplier;
        userSSWN.VitalityRegenerationRate = stats.VitalityRegenerationRate * userSSWN.CurrentMultiplier;
        userSSWN.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.AccuracyRate = stats.AccuracyRate * userSSWN.CurrentMultiplier;
        userSSWN.LifestealRate = stats.LifestealRate * userSSWN.CurrentMultiplier;
        userSSWN.VitalEnergy = stats.VitalEnergy * userSSWN.CurrentMultiplier;
        userSSWN.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userSSWN.CurrentMultiplier;
        userSSWN.SpiritEnergy = stats.SpiritEnergy * userSSWN.CurrentMultiplier;
        userSSWN.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userSSWN.CurrentMultiplier;
        userSSWN.ArcaneEnergy = stats.ArcaneEnergy * userSSWN.CurrentMultiplier;
        userSSWN.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userSSWN.CurrentMultiplier;
        userSSWN.ShieldStrength = stats.ShieldStrength * userSSWN.CurrentMultiplier;
        userSSWN.Tenacity = stats.Tenacity * userSSWN.CurrentMultiplier;
        userSSWN.ResistanceRate = stats.ResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.ComboRate = stats.ComboRate * userSSWN.CurrentMultiplier;
        userSSWN.IgnoreComboRate = stats.IgnoreComboRate * userSSWN.CurrentMultiplier;
        userSSWN.ComboDamageRate = stats.ComboDamageRate * userSSWN.CurrentMultiplier;
        userSSWN.ComboResistanceRate = stats.ComboResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.StunRate = stats.StunRate * userSSWN.CurrentMultiplier;
        userSSWN.IgnoreStunRate = stats.IgnoreStunRate * userSSWN.CurrentMultiplier;
        userSSWN.ReflectionRate = stats.ReflectionRate * userSSWN.CurrentMultiplier;
        userSSWN.IgnoreReflectionRate = stats.IgnoreReflectionRate * userSSWN.CurrentMultiplier;
        userSSWN.ReflectionDamageRate = stats.ReflectionDamageRate * userSSWN.CurrentMultiplier;
        userSSWN.ReflectionResistanceRate = stats.ReflectionResistanceRate * userSSWN.CurrentMultiplier;
        userSSWN.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userSSWN.CurrentMultiplier;
        userSSWN.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userSSWN.CurrentMultiplier;
        userSSWN.DamageToSameFactionRate = stats.DamageToSameFactionRate * userSSWN.CurrentMultiplier;
        userSSWN.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userSSWN.CurrentMultiplier;

        userSSWN.PercentAllHealth = stats.PercentAllHealth * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllMentalAttack = stats.PercentAllMentalAttack * userSSWN.CurrentMultiplier;
        userSSWN.PercentAllMentalDefense = stats.PercentAllMentalDefense * userSSWN.CurrentMultiplier;
        return userSSWN;
    }
    public static UserResearchs CalculateResearchStats(UserResearchs userResearch, Stats stats)
    {
        userResearch.Health = stats.Health * userResearch.CurrentMultiplier;
        userResearch.PhysicalAttack = stats.PhysicalAttack * userResearch.CurrentMultiplier;
        userResearch.PhysicalDefense = stats.PhysicalDefense * userResearch.CurrentMultiplier;
        userResearch.MagicalAttack = stats.MagicalAttack * userResearch.CurrentMultiplier;
        userResearch.MagicalDefense = stats.MagicalDefense * userResearch.CurrentMultiplier;
        userResearch.ChemicalAttack = stats.ChemicalAttack * userResearch.CurrentMultiplier;
        userResearch.ChemicalDefense = stats.ChemicalDefense * userResearch.CurrentMultiplier;
        userResearch.AtomicAttack = stats.AtomicAttack * userResearch.CurrentMultiplier;
        userResearch.AtomicDefense = stats.AtomicDefense * userResearch.CurrentMultiplier;
        userResearch.MentalAttack = stats.MentalAttack * userResearch.CurrentMultiplier;
        userResearch.MentalDefense = stats.MentalDefense * userResearch.CurrentMultiplier;
        userResearch.Speed = stats.Speed * userResearch.CurrentMultiplier;
        userResearch.CriticalDamageRate = stats.CriticalDamageRate * userResearch.CurrentMultiplier;
        userResearch.CriticalRate = stats.CriticalRate * userResearch.CurrentMultiplier;
        userResearch.CriticalResistanceRate = stats.CriticalResistanceRate * userResearch.CurrentMultiplier;
        userResearch.IgnoreCriticalRate = stats.IgnoreCriticalRate * userResearch.CurrentMultiplier;
        userResearch.PenetrationRate = stats.PenetrationRate * userResearch.CurrentMultiplier;
        userResearch.PenetrationResistanceRate = stats.PenetrationResistanceRate * userResearch.CurrentMultiplier;
        userResearch.EvasionRate = stats.EvasionRate * userResearch.CurrentMultiplier;
        userResearch.DamageAbsorptionRate = stats.DamageAbsorptionRate * userResearch.CurrentMultiplier;
        userResearch.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userResearch.CurrentMultiplier;
        userResearch.AbsorbedDamageRate = stats.AbsorbedDamageRate * userResearch.CurrentMultiplier;
        userResearch.VitalityRegenerationRate = stats.VitalityRegenerationRate * userResearch.CurrentMultiplier;
        userResearch.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userResearch.CurrentMultiplier;
        userResearch.AccuracyRate = stats.AccuracyRate * userResearch.CurrentMultiplier;
        userResearch.LifestealRate = stats.LifestealRate * userResearch.CurrentMultiplier;
        userResearch.VitalEnergy = stats.VitalEnergy * userResearch.CurrentMultiplier;
        userResearch.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userResearch.CurrentMultiplier;
        userResearch.SpiritEnergy = stats.SpiritEnergy * userResearch.CurrentMultiplier;
        userResearch.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userResearch.CurrentMultiplier;
        userResearch.ArcaneEnergy = stats.ArcaneEnergy * userResearch.CurrentMultiplier;
        userResearch.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userResearch.CurrentMultiplier;
        userResearch.ShieldStrength = stats.ShieldStrength * userResearch.CurrentMultiplier;
        userResearch.Tenacity = stats.Tenacity * userResearch.CurrentMultiplier;
        userResearch.ResistanceRate = stats.ResistanceRate * userResearch.CurrentMultiplier;
        userResearch.ComboRate = stats.ComboRate * userResearch.CurrentMultiplier;
        userResearch.IgnoreComboRate = stats.IgnoreComboRate * userResearch.CurrentMultiplier;
        userResearch.ComboDamageRate = stats.ComboDamageRate * userResearch.CurrentMultiplier;
        userResearch.ComboResistanceRate = stats.ComboResistanceRate * userResearch.CurrentMultiplier;
        userResearch.StunRate = stats.StunRate * userResearch.CurrentMultiplier;
        userResearch.IgnoreStunRate = stats.IgnoreStunRate * userResearch.CurrentMultiplier;
        userResearch.ReflectionRate = stats.ReflectionRate * userResearch.CurrentMultiplier;
        userResearch.IgnoreReflectionRate = stats.IgnoreReflectionRate * userResearch.CurrentMultiplier;
        userResearch.ReflectionDamageRate = stats.ReflectionDamageRate * userResearch.CurrentMultiplier;
        userResearch.ReflectionResistanceRate = stats.ReflectionResistanceRate * userResearch.CurrentMultiplier;
        userResearch.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userResearch.CurrentMultiplier;
        userResearch.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userResearch.CurrentMultiplier;
        userResearch.DamageToSameFactionRate = stats.DamageToSameFactionRate * userResearch.CurrentMultiplier;
        userResearch.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userResearch.CurrentMultiplier;

        userResearch.PercentAllHealth = stats.PercentAllHealth * userResearch.CurrentMultiplier;
        userResearch.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userResearch.CurrentMultiplier;
        userResearch.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userResearch.CurrentMultiplier;
        userResearch.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userResearch.CurrentMultiplier;
        userResearch.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userResearch.CurrentMultiplier;
        userResearch.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userResearch.CurrentMultiplier;
        userResearch.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userResearch.CurrentMultiplier;
        userResearch.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userResearch.CurrentMultiplier;
        userResearch.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userResearch.CurrentMultiplier;
        userResearch.PercentAllMentalAttack = stats.PercentAllMentalAttack * userResearch.CurrentMultiplier;
        userResearch.PercentAllMentalDefense = stats.PercentAllMentalDefense * userResearch.CurrentMultiplier;
        return userResearch;
    }
    public static UserScienceFictions CalculateScienceFictionStats(UserScienceFictions userScienceFiction, Stats stats)
    {
        userScienceFiction.Health = stats.Health * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PhysicalAttack = stats.PhysicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PhysicalDefense = stats.PhysicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.MagicalAttack = stats.MagicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.MagicalDefense = stats.MagicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ChemicalAttack = stats.ChemicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ChemicalDefense = stats.ChemicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.AtomicAttack = stats.AtomicAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.AtomicDefense = stats.AtomicDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.MentalAttack = stats.MentalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.MentalDefense = stats.MentalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.Speed = stats.Speed * userScienceFiction.CurrentMultiplier;
        userScienceFiction.CriticalDamageRate = stats.CriticalDamageRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.CriticalRate = stats.CriticalRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.CriticalResistanceRate = stats.CriticalResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.IgnoreCriticalRate = stats.IgnoreCriticalRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PenetrationRate = stats.PenetrationRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PenetrationResistanceRate = stats.PenetrationResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.EvasionRate = stats.EvasionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.DamageAbsorptionRate = stats.DamageAbsorptionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.AbsorbedDamageRate = stats.AbsorbedDamageRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.VitalityRegenerationRate = stats.VitalityRegenerationRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.AccuracyRate = stats.AccuracyRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.LifestealRate = stats.LifestealRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.VitalEnergy = stats.VitalEnergy * userScienceFiction.CurrentMultiplier;
        userScienceFiction.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.SpiritEnergy = stats.SpiritEnergy * userScienceFiction.CurrentMultiplier;
        userScienceFiction.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ArcaneEnergy = stats.ArcaneEnergy * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ShieldStrength = stats.ShieldStrength * userScienceFiction.CurrentMultiplier;
        userScienceFiction.Tenacity = stats.Tenacity * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ResistanceRate = stats.ResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ComboRate = stats.ComboRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.IgnoreComboRate = stats.IgnoreComboRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ComboDamageRate = stats.ComboDamageRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ComboResistanceRate = stats.ComboResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.StunRate = stats.StunRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.IgnoreStunRate = stats.IgnoreStunRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ReflectionRate = stats.ReflectionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.IgnoreReflectionRate = stats.IgnoreReflectionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ReflectionDamageRate = stats.ReflectionDamageRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ReflectionResistanceRate = stats.ReflectionResistanceRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.DamageToSameFactionRate = stats.DamageToSameFactionRate * userScienceFiction.CurrentMultiplier;
        userScienceFiction.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userScienceFiction.CurrentMultiplier;

        userScienceFiction.PercentAllHealth = stats.PercentAllHealth * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllMentalAttack = stats.PercentAllMentalAttack * userScienceFiction.CurrentMultiplier;
        userScienceFiction.PercentAllMentalDefense = stats.PercentAllMentalDefense * userScienceFiction.CurrentMultiplier;
        return userScienceFiction;
    }
    public static UserUniverses CalculateUniverseStats(UserUniverses userUniverse, Stats stats)
    {
        userUniverse.Health = stats.Health * userUniverse.CurrentMultiplier;
        userUniverse.PhysicalAttack = stats.PhysicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.PhysicalDefense = stats.PhysicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.MagicalAttack = stats.MagicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.MagicalDefense = stats.MagicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.ChemicalAttack = stats.ChemicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.ChemicalDefense = stats.ChemicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.AtomicAttack = stats.AtomicAttack * userUniverse.CurrentMultiplier;
        userUniverse.AtomicDefense = stats.AtomicDefense * userUniverse.CurrentMultiplier;
        userUniverse.MentalAttack = stats.MentalAttack * userUniverse.CurrentMultiplier;
        userUniverse.MentalDefense = stats.MentalDefense * userUniverse.CurrentMultiplier;
        userUniverse.Speed = stats.Speed * userUniverse.CurrentMultiplier;
        userUniverse.CriticalDamageRate = stats.CriticalDamageRate * userUniverse.CurrentMultiplier;
        userUniverse.CriticalRate = stats.CriticalRate * userUniverse.CurrentMultiplier;
        userUniverse.CriticalResistanceRate = stats.CriticalResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.IgnoreCriticalRate = stats.IgnoreCriticalRate * userUniverse.CurrentMultiplier;
        userUniverse.PenetrationRate = stats.PenetrationRate * userUniverse.CurrentMultiplier;
        userUniverse.PenetrationResistanceRate = stats.PenetrationResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.EvasionRate = stats.EvasionRate * userUniverse.CurrentMultiplier;
        userUniverse.DamageAbsorptionRate = stats.DamageAbsorptionRate * userUniverse.CurrentMultiplier;
        userUniverse.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userUniverse.CurrentMultiplier;
        userUniverse.AbsorbedDamageRate = stats.AbsorbedDamageRate * userUniverse.CurrentMultiplier;
        userUniverse.VitalityRegenerationRate = stats.VitalityRegenerationRate * userUniverse.CurrentMultiplier;
        userUniverse.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.AccuracyRate = stats.AccuracyRate * userUniverse.CurrentMultiplier;
        userUniverse.LifestealRate = stats.LifestealRate * userUniverse.CurrentMultiplier;
        userUniverse.VitalEnergy = stats.VitalEnergy * userUniverse.CurrentMultiplier;
        userUniverse.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userUniverse.CurrentMultiplier;
        userUniverse.SpiritEnergy = stats.SpiritEnergy * userUniverse.CurrentMultiplier;
        userUniverse.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userUniverse.CurrentMultiplier;
        userUniverse.ArcaneEnergy = stats.ArcaneEnergy * userUniverse.CurrentMultiplier;
        userUniverse.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userUniverse.CurrentMultiplier;
        userUniverse.ShieldStrength = stats.ShieldStrength * userUniverse.CurrentMultiplier;
        userUniverse.Tenacity = stats.Tenacity * userUniverse.CurrentMultiplier;
        userUniverse.ResistanceRate = stats.ResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.ComboRate = stats.ComboRate * userUniverse.CurrentMultiplier;
        userUniverse.IgnoreComboRate = stats.IgnoreComboRate * userUniverse.CurrentMultiplier;
        userUniverse.ComboDamageRate = stats.ComboDamageRate * userUniverse.CurrentMultiplier;
        userUniverse.ComboResistanceRate = stats.ComboResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.StunRate = stats.StunRate * userUniverse.CurrentMultiplier;
        userUniverse.IgnoreStunRate = stats.IgnoreStunRate * userUniverse.CurrentMultiplier;
        userUniverse.ReflectionRate = stats.ReflectionRate * userUniverse.CurrentMultiplier;
        userUniverse.IgnoreReflectionRate = stats.IgnoreReflectionRate * userUniverse.CurrentMultiplier;
        userUniverse.ReflectionDamageRate = stats.ReflectionDamageRate * userUniverse.CurrentMultiplier;
        userUniverse.ReflectionResistanceRate = stats.ReflectionResistanceRate * userUniverse.CurrentMultiplier;
        userUniverse.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userUniverse.CurrentMultiplier;
        userUniverse.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userUniverse.CurrentMultiplier;
        userUniverse.DamageToSameFactionRate = stats.DamageToSameFactionRate * userUniverse.CurrentMultiplier;
        userUniverse.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userUniverse.CurrentMultiplier;

        userUniverse.PercentAllHealth = stats.PercentAllHealth * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllMentalAttack = stats.PercentAllMentalAttack * userUniverse.CurrentMultiplier;
        userUniverse.PercentAllMentalDefense = stats.PercentAllMentalDefense * userUniverse.CurrentMultiplier;
        return userUniverse;
    }
    public static UserCosmicImprints CalculateCosmicImprintStats(UserCosmicImprints userCosmicImprint, Stats stats)
    {
        userCosmicImprint.Health = stats.Health * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PhysicalAttack = stats.PhysicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PhysicalDefense = stats.PhysicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.MagicalAttack = stats.MagicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.MagicalDefense = stats.MagicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ChemicalAttack = stats.ChemicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ChemicalDefense = stats.ChemicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.AtomicAttack = stats.AtomicAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.AtomicDefense = stats.AtomicDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.MentalAttack = stats.MentalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.MentalDefense = stats.MentalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.Speed = stats.Speed * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.CriticalDamageRate = stats.CriticalDamageRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.CriticalRate = stats.CriticalRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.CriticalResistanceRate = stats.CriticalResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.IgnoreCriticalRate = stats.IgnoreCriticalRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PenetrationRate = stats.PenetrationRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PenetrationResistanceRate = stats.PenetrationResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.EvasionRate = stats.EvasionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.DamageAbsorptionRate = stats.DamageAbsorptionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.AbsorbedDamageRate = stats.AbsorbedDamageRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.VitalityRegenerationRate = stats.VitalityRegenerationRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.AccuracyRate = stats.AccuracyRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.LifestealRate = stats.LifestealRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.VitalEnergy = stats.VitalEnergy * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.SpiritEnergy = stats.SpiritEnergy * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ArcaneEnergy = stats.ArcaneEnergy * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ShieldStrength = stats.ShieldStrength * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.Tenacity = stats.Tenacity * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ResistanceRate = stats.ResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ComboRate = stats.ComboRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.IgnoreComboRate = stats.IgnoreComboRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ComboDamageRate = stats.ComboDamageRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ComboResistanceRate = stats.ComboResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.StunRate = stats.StunRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.IgnoreStunRate = stats.IgnoreStunRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ReflectionRate = stats.ReflectionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.IgnoreReflectionRate = stats.IgnoreReflectionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ReflectionDamageRate = stats.ReflectionDamageRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ReflectionResistanceRate = stats.ReflectionResistanceRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.DamageToSameFactionRate = stats.DamageToSameFactionRate * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userCosmicImprint.CurrentMultiplier;

        userCosmicImprint.PercentAllHealth = stats.PercentAllHealth * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllMentalAttack = stats.PercentAllMentalAttack * userCosmicImprint.CurrentMultiplier;
        userCosmicImprint.PercentAllMentalDefense = stats.PercentAllMentalDefense * userCosmicImprint.CurrentMultiplier;
        return userCosmicImprint;
    }
    public static UserPrimordialImprints CalculatePrimordialImprintStats(UserPrimordialImprints userPrimordialImprint, Stats stats)
    {
        userPrimordialImprint.Health = stats.Health * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PhysicalAttack = stats.PhysicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PhysicalDefense = stats.PhysicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.MagicalAttack = stats.MagicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.MagicalDefense = stats.MagicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ChemicalAttack = stats.ChemicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ChemicalDefense = stats.ChemicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.AtomicAttack = stats.AtomicAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.AtomicDefense = stats.AtomicDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.MentalAttack = stats.MentalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.MentalDefense = stats.MentalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.Speed = stats.Speed * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.CriticalDamageRate = stats.CriticalDamageRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.CriticalRate = stats.CriticalRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.CriticalResistanceRate = stats.CriticalResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.IgnoreCriticalRate = stats.IgnoreCriticalRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PenetrationRate = stats.PenetrationRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PenetrationResistanceRate = stats.PenetrationResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.EvasionRate = stats.EvasionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.DamageAbsorptionRate = stats.DamageAbsorptionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.AbsorbedDamageRate = stats.AbsorbedDamageRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.VitalityRegenerationRate = stats.VitalityRegenerationRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.AccuracyRate = stats.AccuracyRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.LifestealRate = stats.LifestealRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.VitalEnergy = stats.VitalEnergy * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.SpiritEnergy = stats.SpiritEnergy * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ArcaneEnergy = stats.ArcaneEnergy * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ShieldStrength = stats.ShieldStrength * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.Tenacity = stats.Tenacity * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ResistanceRate = stats.ResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ComboRate = stats.ComboRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.IgnoreComboRate = stats.IgnoreComboRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ComboDamageRate = stats.ComboDamageRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ComboResistanceRate = stats.ComboResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.StunRate = stats.StunRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.IgnoreStunRate = stats.IgnoreStunRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ReflectionRate = stats.ReflectionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.IgnoreReflectionRate = stats.IgnoreReflectionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ReflectionDamageRate = stats.ReflectionDamageRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ReflectionResistanceRate = stats.ReflectionResistanceRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.DamageToSameFactionRate = stats.DamageToSameFactionRate * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userPrimordialImprint.CurrentMultiplier;

        userPrimordialImprint.PercentAllHealth = stats.PercentAllHealth * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllMentalAttack = stats.PercentAllMentalAttack * userPrimordialImprint.CurrentMultiplier;
        userPrimordialImprint.PercentAllMentalDefense = stats.PercentAllMentalDefense * userPrimordialImprint.CurrentMultiplier;
        return userPrimordialImprint;
    }
    public static UserPathOfLordImprints CalculatePathOfLordImprintStats(UserPathOfLordImprints userPathOfLordImprint, Stats stats)
    {
        userPathOfLordImprint.Health = stats.Health * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PhysicalAttack = stats.PhysicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PhysicalDefense = stats.PhysicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.MagicalAttack = stats.MagicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.MagicalDefense = stats.MagicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ChemicalAttack = stats.ChemicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ChemicalDefense = stats.ChemicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.AtomicAttack = stats.AtomicAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.AtomicDefense = stats.AtomicDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.MentalAttack = stats.MentalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.MentalDefense = stats.MentalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.Speed = stats.Speed * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.CriticalDamageRate = stats.CriticalDamageRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.CriticalRate = stats.CriticalRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.CriticalResistanceRate = stats.CriticalResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.IgnoreCriticalRate = stats.IgnoreCriticalRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PenetrationRate = stats.PenetrationRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PenetrationResistanceRate = stats.PenetrationResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.EvasionRate = stats.EvasionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.DamageAbsorptionRate = stats.DamageAbsorptionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.IgnoreDamageAbsorptionRate = stats.IgnoreDamageAbsorptionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.AbsorbedDamageRate = stats.AbsorbedDamageRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.VitalityRegenerationRate = stats.VitalityRegenerationRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.VitalityRegenerationResistanceRate = stats.VitalityRegenerationResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.AccuracyRate = stats.AccuracyRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.LifestealRate = stats.LifestealRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.VitalEnergy = stats.VitalEnergy * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.VitalEnergyRegenerationRate = stats.VitalEnergyRegenerationRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.SpiritEnergy = stats.SpiritEnergy * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.SpiritEnergyRegenerationRate = stats.SpiritEnergyRegenerationRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ArcaneEnergy = stats.ArcaneEnergy * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ArcaneEnergyRegenerationRate = stats.ArcaneEnergyRegenerationRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ShieldStrength = stats.ShieldStrength * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.Tenacity = stats.Tenacity * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ResistanceRate = stats.ResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ComboRate = stats.ComboRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.IgnoreComboRate = stats.IgnoreComboRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ComboDamageRate = stats.ComboDamageRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ComboResistanceRate = stats.ComboResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.StunRate = stats.StunRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.IgnoreStunRate = stats.IgnoreStunRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ReflectionRate = stats.ReflectionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.IgnoreReflectionRate = stats.IgnoreReflectionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ReflectionDamageRate = stats.ReflectionDamageRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ReflectionResistanceRate = stats.ReflectionResistanceRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.DamageToDifferentFactionRate = stats.DamageToDifferentFactionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ResistanceToDifferentFactionRate = stats.ResistanceToDifferentFactionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.DamageToSameFactionRate = stats.DamageToSameFactionRate * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.ResistanceToSameFactionRate = stats.ResistanceToSameFactionRate * userPathOfLordImprint.CurrentMultiplier;

        userPathOfLordImprint.PercentAllHealth = stats.PercentAllHealth * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllPhysicalAttack = stats.PercentAllPhysicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllPhysicalDefense = stats.PercentAllPhysicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllMagicalAttack = stats.PercentAllMagicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllMagicalDefense = stats.PercentAllMagicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllChemicalAttack = stats.PercentAllChemicalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllChemicalDefense = stats.PercentAllChemicalDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllAtomicAttack = stats.PercentAllAtomicAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllAtomicDefense = stats.PercentAllAtomicDefense * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllMentalAttack = stats.PercentAllMentalAttack * userPathOfLordImprint.CurrentMultiplier;
        userPathOfLordImprint.PercentAllMentalDefense = stats.PercentAllMentalDefense * userPathOfLordImprint.CurrentMultiplier;
        return userPathOfLordImprint;
    }
}