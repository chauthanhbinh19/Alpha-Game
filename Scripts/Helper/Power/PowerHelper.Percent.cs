using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static partial class PowerHelper
{
    /// <summary>
    /// 1. Nhóm Percent: Gọi các task lấy chỉ số %, sau đó lưu kết quả vào Dictionary cache
    /// </summary>
    public static async Task CalculatePercentPowerAsync(string userId)
    {
        var percentTasks = new Dictionary<string, Task<UserPowers>>
        {
            { AppConstants.Power.PERCENT_ACHIEVEMENTS, GetPercentAchievementsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_ALCHEMIES, GetPercentAlchemiesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_ARCHITECTURES, GetPercentArchitecturesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_ARTIFACTS, GetPercentArtifactsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_ARTWORKS, GetPercentArtworksPowerAsync(userId) },
            { AppConstants.Power.PERCENT_AVATARS, GetPercentAvatarsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_BADGES, GetPercentBadgesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_BEVERAGES, GetPercentBeveragesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_BOOKS, GetPercentBooksPowerAsync(userId) },
            { AppConstants.Power.PERCENT_BORDERS, GetPercentBordersPowerAsync(userId) },
            { AppConstants.Power.PERCENT_BUILDINGS, GetPercentBuildingsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_CARD_LIVES, GetPercentCardLivesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_COLLABORATION_EQUIPMENTS, GetPercentCollaborationEquipmentsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_COLLABORATIONS, GetPercentCollaborationsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_CORES, GetPercentCoresPowerAsync(userId) },
            { AppConstants.Power.PERCENT_EMOJIS, GetPercentEmojisPowerAsync(userId) },
            { AppConstants.Power.PERCENT_FASHIONS, GetPercentFashionsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_FOODS, GetPercentFoodsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_FORGES, GetPercentForgesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_FURNITURES, GetPercentFurnituresPowerAsync(userId) },
            { AppConstants.Power.PERCENT_MAGIC_FORMATION_CIRCLES, GetPercentMagicFormationCirclesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_MECHA_BEASTS, GetPercentMechaBeastsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_MEDALS, GetPercentMedalsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_OUTFITS, GetPercentOutfitsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_PETS, GetPercentPetsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_PLANTS, GetPercentPlantsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_PUPPETS, GetPercentPuppetsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_RELICS, GetPercentRelicsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_ROBOTS, GetPercentRobotsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_RUNES, GetPercentRunesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_SKILLS, GetPercentSkillsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_SPIRIT_BEASTS, GetPercentSpiritBeastsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_SPIRIT_CARDS, GetPercentSpiritCardsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_SYMBOLS, GetPercentSymbolsPowerAsync(userId) },
            { AppConstants.Power.PERCENT_TALISMANS, GetPercentTalismansPowerAsync(userId) },
            { AppConstants.Power.PERCENT_TECHNOLOGIES, GetPercentTechnologiesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_TITLES, GetPercentTitlesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_VEHICLES, GetPercentVehiclesPowerAsync(userId) },
            { AppConstants.Power.PERCENT_WEAPONS, GetPercentWeaponsPowerAsync(userId) }
        };

        foreach (var kvp in percentTasks)
        {
            var result = await kvp.Value;
            if (result != null)
            {
                // Lưu kết quả vào Dictionary
                _powerCache[kvp.Key] = result;
            }
        }
    }

    public static async Task<UserPowers> GetPercentAchievementsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentAlchemiesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Alchemies percentAlchemies = await AlchemiesService.Create().SumPowerAlchemiesPercentAsync(userId);

        tempUserPower.PercentAllHealth += percentAlchemies.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += percentAlchemies.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += percentAlchemies.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += percentAlchemies.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += percentAlchemies.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += percentAlchemies.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += percentAlchemies.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += percentAlchemies.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += percentAlchemies.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += percentAlchemies.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += percentAlchemies.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentArchitecturesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Architectures result = await ArchitecturesService.Create().SumPowerArchitecturesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentArtifactsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artifacts result = await ArtifactsService.Create().SumPowerArtifactsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentArtworksPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artworks result = await ArtworksService.Create().SumPowerArtworksPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentAvatarsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Avatars result = await AvatarsService.Create().SumPowerAvatarsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentBadgesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Badges result = await BadgesService.Create().SumPowerBadgesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentBeveragesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Beverages result = await BeveragesService.Create().SumPowerBeveragesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentBooksPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Books result = await BooksService.Create().SumPowerBooksPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentBordersPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Borders result = await BordersService.Create().SumPowerBordersPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentBuildingsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Buildings result = await BuildingsService.Create().SumPowerBuildingsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    // public static async Task<UserPowers> GetUserCardHeroesPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await UserAchievementsService.Create().SumPowerUserAchievementsAsync(userId);

    //     tempUserPower.Power += result.Power;
    //     tempUserPower.Health += result.Health;
    //     tempUserPower.PhysicalAttack += result.PhysicalAttack;
    //     tempUserPower.PhysicalDefense += result.PhysicalDefense;
    //     tempUserPower.MagicalAttack += result.MagicalAttack;
    //     tempUserPower.MagicalDefense += result.MagicalDefense;
    //     tempUserPower.ChemicalAttack += result.ChemicalAttack;
    //     tempUserPower.ChemicalDefense += result.ChemicalDefense;
    //     tempUserPower.AtomicAttack += result.AtomicAttack;
    //     tempUserPower.AtomicDefense += result.AtomicDefense;
    //     tempUserPower.MentalAttack += result.MentalAttack;
    //     tempUserPower.MentalDefense += result.MentalDefense;
    //     tempUserPower.Speed += result.Speed;
    //     tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
    //     tempUserPower.CriticalRate += result.CriticalRate;
    //     tempUserPower.PenetrationRate += result.PenetrationRate;
    //     tempUserPower.EvasionRate += result.EvasionRate;
    //     tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
    //     tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
    //     tempUserPower.AccuracyRate += result.AccuracyRate;
    //     tempUserPower.LifestealRate += result.LifestealRate;
    //     tempUserPower.ShieldStrength += result.ShieldStrength;
    //     tempUserPower.Tenacity += result.Tenacity;
    //     tempUserPower.ResistanceRate += result.ResistanceRate;
    //     tempUserPower.ComboRate += result.ComboRate;
    //     tempUserPower.ReflectionRate += result.ReflectionRate;
    //     tempUserPower.VitalEnergy += result.VitalEnergy;
    // tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
    // tempUserPower.SpiritEnergy += result.SpiritEnergy;
    // tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
    // tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
    // tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
    //     
    //     tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
    //     tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
    //     tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
    //     tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetPercentCardLivesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardLives result = await CardLivesService.Create().SumPowerCardLivesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    // public static async Task<UserPowers> GetUserCardSpellsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await UserAchievementsService.Create().SumPowerUserAchievementsAsync(userId);

    //     tempUserPower.Power += result.Power;
    //     tempUserPower.Health += result.Health;
    //     tempUserPower.PhysicalAttack += result.PhysicalAttack;
    //     tempUserPower.PhysicalDefense += result.PhysicalDefense;
    //     tempUserPower.MagicalAttack += result.MagicalAttack;
    //     tempUserPower.MagicalDefense += result.MagicalDefense;
    //     tempUserPower.ChemicalAttack += result.ChemicalAttack;
    //     tempUserPower.ChemicalDefense += result.ChemicalDefense;
    //     tempUserPower.AtomicAttack += result.AtomicAttack;
    //     tempUserPower.AtomicDefense += result.AtomicDefense;
    //     tempUserPower.MentalAttack += result.MentalAttack;
    //     tempUserPower.MentalDefense += result.MentalDefense;
    //     tempUserPower.Speed += result.Speed;
    //     tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
    //     tempUserPower.CriticalRate += result.CriticalRate;
    //     tempUserPower.PenetrationRate += result.PenetrationRate;
    //     tempUserPower.EvasionRate += result.EvasionRate;
    //     tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
    //     tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
    //     tempUserPower.AccuracyRate += result.AccuracyRate;
    //     tempUserPower.LifestealRate += result.LifestealRate;
    //     tempUserPower.ShieldStrength += result.ShieldStrength;
    //     tempUserPower.Tenacity += result.Tenacity;
    //     tempUserPower.ResistanceRate += result.ResistanceRate;
    //     tempUserPower.ComboRate += result.ComboRate;
    //     tempUserPower.ReflectionRate += result.ReflectionRate;
    //     tempUserPower.VitalEnergy += result.VitalEnergy;
    // tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
    // tempUserPower.SpiritEnergy += result.SpiritEnergy;
    // tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
    // tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
    // tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
    //     
    //     tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
    //     tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
    //     tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
    //     tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetPercentCollaborationEquipmentsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CollaborationEquipments result = await CollaborationEquipmentsService.Create().SumPowerCollaborationEquipmentsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentCollaborationsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Collaborations result = await CollaborationsService.Create().SumPowerCollaborationsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentCoresPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Cores result = await CoresService.Create().SumPowerCoresPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentEmojisPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Emojis result = await EmojisService.Create().SumPowerEmojisPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    // public static async Task<UserPowers> GetUserEquipmentsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Equipments result = await UserEquipmentsService.Create().SumPowerUserEquipmentsAsync(userId);

    //     tempUserPower.Power += result.Power;
    //     tempUserPower.Health += result.Health;
    //     tempUserPower.PhysicalAttack += result.PhysicalAttack;
    //     tempUserPower.PhysicalDefense += result.PhysicalDefense;
    //     tempUserPower.MagicalAttack += result.MagicalAttack;
    //     tempUserPower.MagicalDefense += result.MagicalDefense;
    //     tempUserPower.ChemicalAttack += result.ChemicalAttack;
    //     tempUserPower.ChemicalDefense += result.ChemicalDefense;
    //     tempUserPower.AtomicAttack += result.AtomicAttack;
    //     tempUserPower.AtomicDefense += result.AtomicDefense;
    //     tempUserPower.MentalAttack += result.MentalAttack;
    //     tempUserPower.MentalDefense += result.MentalDefense;
    //     tempUserPower.Speed += result.Speed;
    //     tempUserPower.CriticalDamageRate += result.CriticalDamageRate;
    //     tempUserPower.CriticalRate += result.CriticalRate;
    //     tempUserPower.PenetrationRate += result.PenetrationRate;
    //     tempUserPower.EvasionRate += result.EvasionRate;
    //     tempUserPower.DamageAbsorptionRate += result.DamageAbsorptionRate;
    //     tempUserPower.VitalityRegenerationRate += result.VitalityRegenerationRate;
    //     tempUserPower.AccuracyRate += result.AccuracyRate;
    //     tempUserPower.LifestealRate += result.LifestealRate;
    //     tempUserPower.ShieldStrength += result.ShieldStrength;
    //     tempUserPower.Tenacity += result.Tenacity;
    //     tempUserPower.ResistanceRate += result.ResistanceRate;
    //     tempUserPower.ComboRate += result.ComboRate;
    //     tempUserPower.ReflectionRate += result.ReflectionRate;
    //     tempUserPower.VitalEnergy += result.VitalEnergy;
    // tempUserPower.VitalEnergyRegenerationRate += result.VitalEnergyRegenerationRate;
    // tempUserPower.SpiritEnergy += result.SpiritEnergy;
    // tempUserPower.SpiritEnergyRegenerationRate += result.SpiritEnergyRegenerationRate;
    // tempUserPower.ArcaneEnergy += result.ArcaneEnergy;
    // tempUserPower.ArcaneEnergyRegenerationRate += result.ArcaneEnergyRegenerationRate;
    //     
    //     tempUserPower.DamageToDifferentFactionRate += result.DamageToDifferentFactionRate;
    //     tempUserPower.ResistanceToDifferentFactionRate += result.ResistanceToDifferentFactionRate;
    //     tempUserPower.DamageToSameFactionRate += result.DamageToSameFactionRate;
    //     tempUserPower.ResistanceToSameFactionRate += result.ResistanceToSameFactionRate;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetPercentFashionsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Fashions result = await FashionsService.Create().SumPowerFashionsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentFoodsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Foods result = await FoodsService.Create().SumPowerFoodsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentForgesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Forges result = await ForgesService.Create().SumPowerForgesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentFurnituresPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Furnitures result = await FurnituresService.Create().SumPowerFurnituresPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentMagicFormationCirclesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MagicFormationCircles result = await MagicFormationCirclesService.Create().SumPowerMagicFormationCirclesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentMechaBeastsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MechaBeasts result = await MechaBeastsService.Create().SumPowerMechaBeastsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentMedalsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Medals result = await MedalsService.Create().SumPowerMedalsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentOutfitsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Outfits result = await OutfitsService.Create().SumPowerOutfitsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentPetsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Pets result = await PetsService.Create().SumPowerPetsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentPlantsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Plants result = await PlantsService.Create().SumPowerPlantsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentPuppetsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Puppets result = await PuppetsService.Create().SumPowerPuppetsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentRelicsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Relics result = await RelicsService.Create().SumPowerRelicsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentRobotsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Robots result = await RobotsService.Create().SumPowerRobotsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentRunesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Runes result = await RunesService.Create().SumPowerRunesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentSkillsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Skills result = await SkillsService.Create().SumPowerSkillsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentSpiritBeastsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritBeasts result = await SpiritBeastsService.Create().SumPowerSpiritBeastsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentSpiritCardsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritCards result = await SpiritCardsService.Create().SumPowerSpiritCardsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentSymbolsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Symbols result = await SymbolsService.Create().SumPowerSymbolsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentTalismansPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Talismans result = await TalismansService.Create().SumPowerTalismansPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentTechnologiesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Technologies result = await TechnologiesService.Create().SumPowerTechnologiesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentTitlesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Titles result = await TitlesService.Create().SumPowerTitlesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentVehiclesPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Vehicles result = await VehiclesService.Create().SumPowerVehiclesPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }

    public static async Task<UserPowers> GetPercentWeaponsPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Weapons result = await WeaponsService.Create().SumPowerWeaponsPercentAsync(userId);

        tempUserPower.PercentAllHealth += result.PercentAllHealth;
        tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
        tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
        tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
        tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
        tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
        tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
        tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
        tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
        tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
        tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

        return tempUserPower;
    }
}
