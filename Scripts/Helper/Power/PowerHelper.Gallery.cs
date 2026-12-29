using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public static partial class PowerHelper
{
    /// <summary>
    /// 2. Nhóm Gallery: Gọi các task lấy chỉ số bộ sưu tập, lưu kết quả vào Dictionary cache
    /// </summary>
    public static async Task CalculateGalleryPowerAsync(string userId)
    {
        var galleryTasks = new Dictionary<string, Task<UserPowers>>
        {
            { AppConstants.Power.GALLERY_ACHIEVEMENTS, GetAchievementsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_ALCHEMIES, GetAlchemiesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_ARCHITECTURES, GetArchitecturesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_ARTIFACTS, GetArtifactsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_ARTWORKS, GetArtworksGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_AVATARS, GetAvatarsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_BADGES, GetBadgesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_BEVERAGES, GetBeveragesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_BOOKS, GetBooksGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_BORDERS, GetBordersGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_BUILDINGS, GetBuildingsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_ADMIRALS, GetCardAdmiralsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_CAPTAINS, GetCardCaptainsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_COLONELS, GetCardColonelsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_GENERALS, GetCardGeneralsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_HEROES, GetCardHeroesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_LIVES, GetCardLivesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_MONSTERS, GetCardMonstersGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_MILITARIES, GetCardMilitariesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_SOLDIERS, GetCardSoldiersGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CARD_SPELLS, GetCardSpellsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_COLLABORATION_EQUIPMENTS, GetCollaborationEquipmentsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_COLLABORATIONS, GetCollaborationsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_CORES, GetCoresGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_EMOJIS, GetEmojisGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_EQUIPMENTS, GetEquipmentsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_FASHIONS, GetFashionsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_FOODS, GetFoodsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_FORGES, GetForgesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_FURNITURES, GetFurnituresGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_MAGIC_FORMATION_CIRCLES, GetMagicFormationCirclesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_MECHA_BEASTS, GetMechaBeastsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_MEDALS, GetMedalsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_OUTFITS, GetOutfitsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_PETS, GetPetsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_PLANTS, GetPlantsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_PUPPETS, GetPuppetsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_RELICS, GetRelicsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_ROBOTS, GetRobotsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_RUNES, GetRunesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_SKILLS, GetSkillsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_SPIRIT_BEASTS, GetSpiritBeastsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_SPIRIT_CARDS, GetSpiritCardsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_SYMBOLS, GetSymbolsGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_TALISMANS, GetTalismansGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_TECHNOLOGIES, GetTechnologiesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_TITLES, GetTitlesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_VEHICLES, GetVehiclesGalleryPowerAsync(userId) },
            { AppConstants.Power.GALLERY_WEAPONS, GetWeaponsGalleryPowerAsync(userId) }
        };

        foreach (var kvp in galleryTasks)
        {
            var result = await kvp.Value;
            if (result != null)
            {
                _powerCache[kvp.Key] = result;
            }
        }
    }

    public static async Task<UserPowers> GetAchievementsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Achievements result = await AchievementsGalleryService.Create().SumPowerAchievementsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetAlchemiesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Alchemies result = await AlchemiesGalleryService.Create().SumPowerAlchemiesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetArchitecturesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Architectures result = await ArchitecturesGalleryService.Create().SumPowerArchitecturesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetArtifactsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artifacts result = await ArtifactsGalleryService.Create().SumPowerArtifactsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetArtworksGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Artworks result = await ArtworksGalleryService.Create().SumPowerArtworksGalleryAsync(userId);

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

    public static async Task<UserPowers> GetAvatarsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Avatars result = await AvatarsGalleryService.Create().SumPowerAvatarsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetBadgesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Badges result = await BadgesGalleryService.Create().SumPowerBadgesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetBeveragesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Beverages result = await BeveragesGalleryService.Create().SumPowerBeveragesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetBooksGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Books result = await BooksGalleryService.Create().SumPowerBooksGalleryAsync(userId);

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

    public static async Task<UserPowers> GetBordersGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Borders result = await BordersGalleryService.Create().SumPowerBordersGalleryAsync(userId);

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

    public static async Task<UserPowers> GetBuildingsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Buildings result = await BuildingsGalleryService.Create().SumPowerBuildingsGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetPercentCardAdmiralsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     CardAdmirals result = await CardAdmiralsService.Create().SumPowerCardAdmiralsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardAdmiralsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardAdmirals result = await CardAdmiralsGalleryService.Create().SumPowerCardAdmiralsGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardAdmiralsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     CardAdmirals result = await UserCardAdmiralsService.Create().SumPowerUserCardAdmiralsAsync(userId);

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
    // public static async Task<UserPowers> GetPercentCardCaptainsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     CardCaptains result = await CardCaptainsService.Create().SumPowerCardCaptainsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardCaptainsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardCaptains result = await CardCaptainsGalleryService.Create().SumPowerCardCaptainsGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardCaptainsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     CardCaptains result = await UserCardCaptainsService.Create().SumPowerUserCardCaptainsAsync(userId);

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
    // public static async Task<UserPowers> GetPercentCardColonelsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardColonelsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardColonels result = await CardColonelsGalleryService.Create().SumPowerCardColonelsGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardColonelsPowerAsync(string userId)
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
    // public static async Task<UserPowers> GetPercentCardGeneralsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardGeneralsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardGenerals result = await CardGeneralsGalleryService.Create().SumPowerCardGeneralsGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardGeneralsPowerAsync(string userId)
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
    // public static async Task<UserPowers> GetPercentCardHeroesPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardHeroesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardHeroes result = await CardHeroesGalleryService.Create().SumPowerCardHeroesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetCardLivesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardLives result = await CardLivesGalleryService.Create().SumPowerCardLivesGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetPercentCardMonstersPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardMonstersGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardMonsters result = await CardMonstersGalleryService.Create().SumPowerCardMonstersGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardMonstersPowerAsync(string userId)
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
    // public static async Task<UserPowers> GetPercentCardMilitariesPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardMilitariesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardMilitaries result = await CardMilitariesGalleryService.Create().SumPowerCardMilitariesGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardMilitariesPowerAsync(string userId)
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
    // public static async Task<UserPowers> GetPercentCardSoldiersPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardSoldiersGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardSoldiers result = await CardSoldiersGalleryService.Create().SumPowerCardSoldiersGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetUserCardSoldiersPowerAsync(string userId)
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
    // public static async Task<UserPowers> GetPercentCardSpellsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Achievements result = await AchievementsService.Create().SumPowerAchievementsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetCardSpellsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CardSpells result = await CardSpellsGalleryService.Create().SumPowerCardSpellsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetCollaborationEquipmentsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        CollaborationEquipments result = await CollaborationEquipmentsGalleryService.Create().SumPowerCollaborationEquipmentsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetCollaborationsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Collaborations result = await CollaborationsGalleryService.Create().SumPowerCollaborationsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetCoresGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Cores result = await CoresGalleryService.Create().SumPowerCoresGalleryAsync(userId);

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

    public static async Task<UserPowers> GetEmojisGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Emojis result = await EmojisGalleryService.Create().SumPowerEmojisGalleryAsync(userId);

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

    // public static async Task<UserPowers> GetPercentEquipmentsPowerAsync(string userId)
    // {
    //     UserPowers tempUserPower = new UserPowers();
    //     Equipments result = await EquipmentsService.Create().SumPowerEquipmentsPercentAsync(userId);

    //     tempUserPower.PercentAllHealth += result.PercentAllHealth;
    //     tempUserPower.PercentAllPhysicalAttack += result.PercentAllPhysicalAttack;
    //     tempUserPower.PercentAllPhysicalDefense += result.PercentAllPhysicalDefense;
    //     tempUserPower.PercentAllMagicalAttack += result.PercentAllMagicalAttack;
    //     tempUserPower.PercentAllMagicalDefense += result.PercentAllMagicalDefense;
    //     tempUserPower.PercentAllChemicalAttack += result.PercentAllChemicalAttack;
    //     tempUserPower.PercentAllChemicalDefense += result.PercentAllChemicalDefense;
    //     tempUserPower.PercentAllAtomicAttack += result.PercentAllAtomicAttack;
    //     tempUserPower.PercentAllAtomicDefense += result.PercentAllAtomicDefense;
    //     tempUserPower.PercentAllMentalAttack += result.PercentAllMentalAttack;
    //     tempUserPower.PercentAllMentalDefense += result.PercentAllMentalDefense;

    //     return tempUserPower;
    // }
    public static async Task<UserPowers> GetEquipmentsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Equipments result = await EquipmentsGalleryService.Create().SumPowerEquipmentsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetFashionsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Fashions result = await FashionsGalleryService.Create().SumPowerFashionsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetFoodsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Foods result = await FoodsGalleryService.Create().SumPowerFoodsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetForgesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Forges result = await ForgesGalleryService.Create().SumPowerForgesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetFurnituresGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Furnitures result = await FurnituresGalleryService.Create().SumPowerFurnituresGalleryAsync(userId);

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

    public static async Task<UserPowers> GetMagicFormationCirclesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MagicFormationCircles result = await MagicFormationCirclesGalleryService.Create().SumPowerMagicFormationCirclesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetMechaBeastsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        MechaBeasts result = await MechaBeastsGalleryService.Create().SumPowerMechaBeastsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetMedalsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Medals result = await MedalsGalleryService.Create().SumPowerMedalsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetOutfitsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Outfits result = await OutfitsGalleryService.Create().SumPowerOutfitsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetPetsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Pets result = await PetsGalleryService.Create().SumPowerPetsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetPlantsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Plants result = await PlantsGalleryService.Create().SumPowerPlantsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetPuppetsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Puppets result = await PuppetsGalleryService.Create().SumPowerPuppetsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetRelicsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Relics result = await RelicsGalleryService.Create().SumPowerRelicsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetRobotsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Robots result = await RobotsGalleryService.Create().SumPowerRobotsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetRunesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Runes result = await RunesGalleryService.Create().SumPowerRunesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetSkillsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Skills result = await SkillsGalleryService.Create().SumPowerSkillsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetSpiritBeastsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritBeasts result = await SpiritBeastsGalleryService.Create().SumPowerSpiritBeastsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetSpiritCardsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        SpiritCards result = await SpiritCardsGalleryService.Create().SumPowerSpiritCardsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetSymbolsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Symbols result = await SymbolsGalleryService.Create().SumPowerSymbolsGalleryAsync(userId);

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

    public static async Task<UserPowers> GetTalismansGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Talismans result = await TalismansGalleryService.Create().SumPowerTalismansGalleryAsync(userId);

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

    public static async Task<UserPowers> GetTechnologiesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Technologies result = await TechnologiesGalleryService.Create().SumPowerTechnologiesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetTitlesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Titles result = await TitlesGalleryService.Create().SumPowerTitlesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetVehiclesGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Vehicles result = await VehiclesGalleryService.Create().SumPowerVehiclesGalleryAsync(userId);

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

    public static async Task<UserPowers> GetWeaponsGalleryPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        Weapons result = await WeaponsGalleryService.Create().SumPowerWeaponsGalleryAsync(userId);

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
