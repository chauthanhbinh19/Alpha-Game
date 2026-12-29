using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public static partial class PowerHelper
{
    /// <summary>
    /// 4. Nhóm Extra Power: Gọi các task lấy vật phẩm trực tiếp của user, lưu vào Dictionary cache
    /// </summary>
    public static async Task CalculateUserExtraPowerAsync(string userId)
    {
        var userObjectTasks = new Dictionary<string, Task<UserPowers>>
        {
            { AppConstants.Power.ANIME, GetSumUserAnimePowersAsync(userId) },
            { AppConstants.Power.ARCHIVE, GetSumUserArchivePowersAsync(userId) },
            { AppConstants.Power.HICA, GetSumUserHICAPowersAsync(userId) },
            { AppConstants.Power.HICB, GetSumUserHICBPowersAsync(userId) },
            { AppConstants.Power.HIDC, GetSumUserHIDCPowersAsync(userId) },
            { AppConstants.Power.HIEN, GetSumUserHIENPowersAsync(userId) },
            { AppConstants.Power.HIHN, GetSumUserHIHNPowersAsync(userId) },
            { AppConstants.Power.HIIN, GetSumUserHIINPowersAsync(userId) },
            { AppConstants.Power.HIRN, GetSumUserHIRNPowersAsync(userId) },
            { AppConstants.Power.HISN, GetSumUserHISNPowersAsync(userId) },
            { AppConstants.Power.HITN, GetSumUserHITNPowersAsync(userId) },
            { AppConstants.Power.SSWN, GetSumUserSSWNPowersAsync(userId) },
            { AppConstants.Power.RESEARCH, GetSumUserResearchPowersAsync(userId) },
            { AppConstants.Power.SCIENCE_FICTION, GetSumUserScienceFictionPowersAsync(userId) },
            { AppConstants.Power.UNIVERSE, GetSumUserUniversePowersAsync(userId) },
            { AppConstants.Power.COSMIC_IMPRINT, GetSumUserCosmicImprintPowersAsync(userId) },
            { AppConstants.Power.PRIMORDIAL_IMPRINT, GetSumUserPrimordialImprintPowersAsync(userId) },
            { AppConstants.Power.PATH_OF_LORD_IMPRINT, GetSumUserPathOfLordImprintPowersAsync(userId) }
        };

        foreach (var kvp in userObjectTasks)
        {
            var result = await kvp.Value;
            if (result != null)
            {
                _powerCache[kvp.Key] = result;
            }
        }
    }

    public static async Task<UserPowers> GetSumUserPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserPowers result = await UserPowersService.Create().GetSumUserPowersAsync(userId);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserAnimePowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserAnimes result = await UserAnimesService.Create().GetSumUserAnimesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_ANIME, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateAnimeStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserArchivePowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserArchives result = await UserArchivesService.Create().GetSumUserArchivesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_ARCHIVE, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateArchiveStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHICAPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHICAs result = await UserHICAsService.Create().GetSumUserHICAsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HICA, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHICAStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHICBPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHICBs result = await UserHICBsService.Create().GetSumUserHICBsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HICB, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHICBStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHIDCPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHIDCs result = await UserHIDCsService.Create().GetSumUserHIDCsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HIDC, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHIDCStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHIENPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHIENs result = await UserHIENsService.Create().GetSumUserHIENsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HIEN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHIENStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHIHNPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHIHNs result = await UserHIHNsService.Create().GetSumUserHIHNsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HIHN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHIHNStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHIINPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHIINs result = await UserHIINsService.Create().GetSumUserHIINsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HIIN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHIINStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHIRNPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHIRNs result = await UserHIRNsService.Create().GetSumUserHIRNsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HIRN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHIRNStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHISNPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHISNs result = await UserHISNsService.Create().GetSumUserHISNsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HISN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHISNStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserHITNPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserHITNs result = await UserHITNsService.Create().GetSumUserHITNsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_HITN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateHITNStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserSSWNPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserSSWNs result = await UserSSWNsService.Create().GetSumUserSSWNsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_SSWN, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateSSWNStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserResearchPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserResearchs result = await UserResearchsService.Create().GetSumUserResearchsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_RESEARCH, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateResearchStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserScienceFictionPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserScienceFictions result = await UserScienceFictionsService.Create().GetSumUserScienceFictionsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_SCIENCE_FICTION, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateScienceFictionStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserUniversePowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserUniverses result = await UserUniversesService.Create().GetSumUserUniversesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_UNIVERSE, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateUniverseStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserCosmicImprintPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserCosmicImprints result = await UserCosmicImprintsService.Create().GetSumUserCosmicImprintsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_COSMIC_IMPRINT, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculateCosmicImprintStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserPrimordialImprintPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserPrimordialImprints result = await UserPrimordialImprintsService.Create().GetSumUserPrimordialImprintsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_PRIMORDIAL_IMPRINT, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculatePrimordialImprintStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetSumUserPathOfLordImprintPowersAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserPathOfLordImprints result = await UserPathOfLordImprintsService.Create().GetSumUserPathOfLordImprintsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_PATH_OF_LORD_IMPRINT, StringComparison.OrdinalIgnoreCase));
        result = EnhanceHelper.CalculatePathOfLordImprintStats(result, stat);

        tempUserPower.Power += result.Power;
        tempUserPower.Health += result.Health;
        tempUserPower.PhysicalAttack += result.PhysicalAttack;
        tempUserPower.PhysicalDefense += result.PhysicalDefense;
        tempUserPower.MagicalAttack += result.MagicalAttack;
        tempUserPower.MagicalDefense += result.MagicalDefense;
        tempUserPower.ChemicalAttack += result.ChemicalAttack;
        tempUserPower.ChemicalDefense += result.ChemicalDefense;
        tempUserPower.AtomicAttack += result.AtomicAttack;
        tempUserPower.AtomicDefense += result.AtomicDefense;
        tempUserPower.MentalAttack += result.MentalAttack;
        tempUserPower.MentalDefense += result.MentalDefense;
        tempUserPower.Speed += result.Speed;
        tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
        tempUserPower.CriticalRate += result.CriticalRate;
        tempUserPower.PenetrationRate += result.PenetrationRate;
        tempUserPower.EvasionRate += result.EvasionRate;
        tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
        tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
        tempUserPower.AccuracyRate += result.AccuracyRate;
        tempUserPower.LifestealRate += result.LifestealRate;
        tempUserPower.ShieldStrength += result.ShieldStrength;
        tempUserPower.Tenacity += result.Tenacity;
        tempUserPower.ResistanceRate += result.ResistanceRate;
        tempUserPower.ComboRate += result.ComboRate;
        tempUserPower.ReflectionRate += result.ReflectionRate;
        tempUserPower.VitalEnergy += result.VitalEnergy;
        tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
        tempUserPower.SpiritEnergy += result.SpiritEnergy;
        tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
        tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
        tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;

        tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
        tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
        tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
        tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

        return tempUserPower;
    }
}
