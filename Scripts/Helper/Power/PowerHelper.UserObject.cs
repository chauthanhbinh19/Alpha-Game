using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static partial class PowerHelper
{
    /// <summary>
    /// 3. Nhóm User Object: Gọi các task lấy vật phẩm trực tiếp của user, lưu vào Dictionary cache
    /// </summary>
    public static async Task CalculateUserObjectPowerAsync(string userId)
    {
        var userObjectTasks = new Dictionary<string, Task<UserPowers>>
        {
            { AppConstants.Power.USER_ACHIEVEMENTS, GetUserAchievementsPowerAsync(userId) },
            { AppConstants.Power.USER_ALCHEMIES, GetUserAlchemiesPowerAsync(userId) },
            { AppConstants.Power.USER_ARCHITECTURES, GetUserArchitecturesPowerAsync(userId) },
            { AppConstants.Power.USER_ARTIFACTS, GetUserArtifactsPowerAsync(userId) },
            { AppConstants.Power.USER_ARTWORKS, GetUserArtworksPowerAsync(userId) },
            { AppConstants.Power.USER_AVATARS, GetUserAvatarsPowerAsync(userId) },
            { AppConstants.Power.USER_BADGES, GetUserBadgesPowerAsync(userId) },
            { AppConstants.Power.USER_BEVERAGES, GetUserBeveragesPowerAsync(userId) },
            { AppConstants.Power.USER_BOOKS, GetUserBooksPowerAsync(userId) },
            { AppConstants.Power.USER_BORDERS, GetUserBordersPowerAsync(userId) },
            { AppConstants.Power.USER_BUILDINGS, GetUserBuildingsPowerAsync(userId) },
            { AppConstants.Power.USER_CARD_LIVES, GetUserCardLivesPowerAsync(userId) },
            { AppConstants.Power.USER_COLLABORATION_EQUIPMENTS, GetUserCollaborationEquipmentsPowerAsync(userId) },
            { AppConstants.Power.USER_COLLABORATIONS, GetUserCollaborationsPowerAsync(userId) },
            { AppConstants.Power.USER_CORES, GetUserCoresPowerAsync(userId) },
            { AppConstants.Power.USER_EMOJIS, GetUserEmojisPowerAsync(userId) },
            { AppConstants.Power.USER_FASHIONS, GetUserFashionsPowerAsync(userId) },
            { AppConstants.Power.USER_FOODS, GetUserFoodsPowerAsync(userId) },
            { AppConstants.Power.USER_FORGES, GetUserForgesPowerAsync(userId) },
            { AppConstants.Power.USER_FURNITURES, GetUserFurnituresPowerAsync(userId) },
            { AppConstants.Power.USER_MAGIC_FORMATION_CIRCLES, GetUserMagicFormationCirclesPowerAsync(userId) },
            { AppConstants.Power.USER_MECHA_BEASTS, GetUserMechaBeastsPowerAsync(userId) },
            { AppConstants.Power.USER_MEDALS, GetUserMedalsPowerAsync(userId) },
            { AppConstants.Power.USER_OUTFITS, GetUserOutfitsPowerAsync(userId) },
            { AppConstants.Power.USER_PETS, GetUserPetsPowerAsync(userId) },
            { AppConstants.Power.USER_PLANTS, GetUserPlantsPowerAsync(userId) },
            { AppConstants.Power.USER_PUPPETS, GetUserPuppetsPowerAsync(userId) },
            { AppConstants.Power.USER_RELICS, GetUserRelicsPowerAsync(userId) },
            { AppConstants.Power.USER_ROBOTS, GetUserRobotsPowerAsync(userId) },
            { AppConstants.Power.USER_RUNES, GetUserRunesPowerAsync(userId) },
            { AppConstants.Power.USER_SKILLS, GetUserSkillsPowerAsync(userId) },
            { AppConstants.Power.USER_SPIRIT_BEASTS, GetUserSpiritBeastsPowerAsync(userId) },
            { AppConstants.Power.USER_SPIRIT_CARDS, GetUserSpiritCardsPowerAsync(userId) },
            { AppConstants.Power.USER_SYMBOLS, GetUserSymbolsPowerAsync(userId) },
            { AppConstants.Power.USER_TALISMANS, GetUserTalismansPowerAsync(userId) },
            { AppConstants.Power.USER_TECHNOLOGIES, GetUserTechnologiesPowerAsync(userId) },
            { AppConstants.Power.USER_TITLES, GetUserTitlesPowerAsync(userId) },
            { AppConstants.Power.USER_VEHICLES, GetUserVehiclesPowerAsync(userId) },
            { AppConstants.Power.USER_WEAPONS, GetUserWeaponsPowerAsync(userId) }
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

    public static async Task<UserPowers> GetUserAchievementsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Achievements result = await UserAchievementsService.Create().SumPowerUserAchievementsAsync(userId);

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

    public static async Task<UserPowers> GetUserAlchemiesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Alchemies result = await UserAlchemiesService.Create().SumPowerUserAlchemiesAsync(userId);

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

    public static async Task<UserPowers> GetUserArchitecturesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Architectures result = await UserArchitecturesService.Create().SumPowerUserArchitecturesAsync(userId);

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

    public static async Task<UserPowers> GetUserArtifactsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artifacts result = await UserArtifactsService.Create().SumPowerUserArtifactsAsync(userId);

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

    public static async Task<UserPowers> GetUserArtworksPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artworks result = await UserArtworksService.Create().SumPowerUserArtworksAsync(userId);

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

    public static async Task<UserPowers> GetUserAvatarsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Avatars result = await UserAvatarsService.Create().SumPowerUserAvatarsAsync(userId);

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

    public static async Task<UserPowers> GetUserBadgesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Badges result = await UserBadgesService.Create().SumPowerUserBadgesAsync(userId);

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

    public static async Task<UserPowers> GetUserBeveragesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Beverages result = await UserBeveragesService.Create().SumPowerUserBeveragesAsync(userId);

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

    public static async Task<UserPowers> GetUserBooksPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Books result = await UserBooksService.Create().SumPowerUserBooksAsync(userId);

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

    public static async Task<UserPowers> GetUserBordersPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Borders result = await UserBordersService.Create().SumPowerUserBordersAsync(userId);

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

    public static async Task<UserPowers> GetUserBuildingsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Buildings result = await UserBuildingsService.Create().SumPowerUserBuildingsAsync(userId);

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

    public static async Task<UserPowers> GetUserCardLivesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardLives result = await UserCardLivesService.Create().SumPowerUserCardLivesAsync(userId);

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

    public static async Task<UserPowers> GetUserCollaborationEquipmentsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CollaborationEquipments result = await UserCollaborationEquipmentsService.Create().SumPowerUserCollaborationEquipmentsAsync(userId);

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

    public static async Task<UserPowers> GetUserCollaborationsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Collaborations result = await UserCollaborationsService.Create().SumPowerUserCollaborationsAsync(userId);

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

    public static async Task<UserPowers> GetUserCoresPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Cores result = await UserCoresService.Create().SumPowerUserCoresAsync(userId);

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

    public static async Task<UserPowers> GetUserEmojisPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Emojis result = await UserEmojisService.Create().SumPowerUserEmojisAsync(userId);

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

    public static async Task<UserPowers> GetUserFashionsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Fashions result = await UserFashionsService.Create().SumPowerUserFashionsAsync(userId);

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

    public static async Task<UserPowers> GetUserFoodsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Foods result = await UserFoodsService.Create().SumPowerUserFoodsAsync(userId);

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

    public static async Task<UserPowers> GetUserForgesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Forges result = await UserForgesService.Create().SumPowerUserForgesAsync(userId);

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

    public static async Task<UserPowers> GetUserFurnituresPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Furnitures result = await UserFurnituresService.Create().SumPowerUserFurnituresAsync(userId);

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

    public static async Task<UserPowers> GetUserMagicFormationCirclesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MagicFormationCircles result = await UserMagicFormationCirclesService.Create().SumPowerUserMagicFormationCirclesAsync(userId);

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

    public static async Task<UserPowers> GetUserMechaBeastsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MechaBeasts result = await UserMechaBeastsService.Create().SumPowerUserMechaBeastsAsync(userId);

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

    public static async Task<UserPowers> GetUserMedalsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Medals result = await UserMedalsService.Create().SumPowerUserMedalsAsync(userId);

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

    public static async Task<UserPowers> GetUserOutfitsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Outfits result = await UserOutfitsService.Create().SumPowerUserOutfitsAsync(userId);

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

    public static async Task<UserPowers> GetUserPetsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Pets result = await UserPetsService.Create().SumPowerUserPetsAsync(userId);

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

    public static async Task<UserPowers> GetUserPlantsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Plants result = await UserPlantsService.Create().SumPowerUserPlantsAsync(userId);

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

    public static async Task<UserPowers> GetUserPuppetsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Puppets result = await UserPuppetsService.Create().SumPowerUserPuppetsAsync(userId);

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

    public static async Task<UserPowers> GetUserRelicsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Relics result = await UserRelicsService.Create().SumPowerUserRelicsAsync(userId);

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

    public static async Task<UserPowers> GetUserRobotsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Robots result = await UserRobotsService.Create().SumPowerUserRobotsAsync(userId);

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

    public static async Task<UserPowers> GetUserRunesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Runes result = await UserRunesService.Create().SumPowerUserRunesAsync(userId);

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

    public static async Task<UserPowers> GetUserSkillsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Skills result = await UserSkillsService.Create().SumPowerUserSkillsAsync(userId);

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

    public static async Task<UserPowers> GetUserSpiritBeastsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritBeasts result = await UserSpiritBeastsService.Create().SumPowerUserSpiritBeastsAsync(userId);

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

    public static async Task<UserPowers> GetUserSpiritCardsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritCards result = await UserSpiritCardsService.Create().SumPowerUserSpiritCardsAsync(userId);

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

    public static async Task<UserPowers> GetUserSymbolsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Symbols result = await UserSymbolsService.Create().SumPowerUserSymbolsAsync(userId);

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

    public static async Task<UserPowers> GetUserTalismansPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Talismans result = await UserTalismansService.Create().SumPowerUserTalismansAsync(userId);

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

    public static async Task<UserPowers> GetUserTechnologiesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Technologies result = await UserTechnologiesService.Create().SumPowerUserTechnologiesAsync(userId);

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

    public static async Task<UserPowers> GetUserTitlesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Titles result = await UserTitlesService.Create().SumPowerUserTitlesAsync(userId);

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

    public static async Task<UserPowers> GetUserVehiclesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Vehicles result = await UserVehiclesService.Create().SumPowerUserVehiclesAsync(userId);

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

    public static async Task<UserPowers> GetUserWeaponsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Weapons result = await UserWeaponsService.Create().SumPowerUserWeaponsAsync(userId);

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
