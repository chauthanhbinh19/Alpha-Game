using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public static partial class PowerHelper
{
    /// <summary>
    /// 3. Nhóm User Realm: Gọi các task lấy vật phẩm trực tiếp của user, lưu vào Dictionary cache
    /// </summary>
    public static async Task CalculateUserRealmPowerAsync(string userId)
    {
        var userRealmTasks = new Dictionary<string, Task<UserPowers>>
        {
            { AppConstants.Power.USER_ACHIEVEMENTS_REALM, GetUserAchievementsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_ALCHEMIES_REALM, GetUserAlchemiesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_ARCHITECTURES_REALM, GetUserArchitecturesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_ARTIFACTS_REALM, GetUserArtifactsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_ARTWORKS_REALM, GetUserArtworksRealmPowerAsync(userId) },
            { AppConstants.Power.USER_AVATARS_REALM, GetUserAvatarsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_BADGES_REALM, GetUserBadgesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_BEVERAGES_REALM, GetUserBeveragesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_BOOKS_REALM, GetUserBooksRealmPowerAsync(userId) },
            { AppConstants.Power.USER_BORDERS_REALM, GetUserBordersRealmPowerAsync(userId) },
            { AppConstants.Power.USER_BUILDINGS_REALM, GetUserBuildingsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_CARD_LIVES_REALM, GetUserCardLivesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_COLLABORATION_EQUIPMENTS_REALM, GetUserCollaborationEquipmentsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_COLLABORATIONS_REALM, GetUserCollaborationsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_CORES_REALM, GetUserCoresRealmPowerAsync(userId) },
            { AppConstants.Power.USER_EMOJIS_REALM, GetUserEmojisRealmPowerAsync(userId) },
            { AppConstants.Power.USER_FASHIONS_REALM, GetUserFashionsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_FOODS_REALM, GetUserFoodsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_FORGES_REALM, GetUserForgesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_FURNITURES_REALM, GetUserFurnituresRealmPowerAsync(userId) },
            { AppConstants.Power.USER_MAGIC_FORMATION_CIRCLES_REALM, GetUserMagicFormationCirclesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_MECHA_BEASTS_REALM, GetUserMechaBeastsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_MEDALS_REALM, GetUserMedalsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_OUTFITS_REALM, GetUserOutfitsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_PETS_REALM, GetUserPetsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_PLANTS_REALM, GetUserPlantsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_PUPPETS_REALM, GetUserPuppetsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_RELICS_REALM, GetUserRelicsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_ROBOTS_REALM, GetUserRobotsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_RUNES_REALM, GetUserRunesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_SKILLS_REALM, GetUserSkillsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_SPIRIT_BEASTS_REALM, GetUserSpiritBeastsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_SPIRIT_CARDS_REALM, GetUserSpiritCardsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_SYMBOLS_REALM, GetUserSymbolsRealmPowerAsync(userId) },
            { AppConstants.Power.USER_TALISMANS_REALM, GetUserTalismansRealmPowerAsync(userId) },
            { AppConstants.Power.USER_TECHNOLOGIES_REALM, GetUserTechnologiesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_TITLES_REALM, GetUserTitlesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_VEHICLES_REALM, GetUserVehiclesRealmPowerAsync(userId) },
            { AppConstants.Power.USER_WEAPONS_REALM, GetUserWeaponsRealmPowerAsync(userId) }
        };

        foreach (var kvp in userRealmTasks)
        {
            var result = await kvp.Value;
            if (result != null)
            {
                _powerCache[kvp.Key] = result;
            }
        }
    }

    public static async Task<UserPowers> GetUserAchievementsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumAchievementsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserAlchemiesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumAlchemiesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserArchitecturesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumArchitecturesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserArtifactsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumArtifactsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserArtworksRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumArtworksAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserAvatarsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumAvatarsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserBadgesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumBadgesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserBeveragesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumBeveragesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserBooksRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumBooksAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserBordersRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumBordersAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserBuildingsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumBuildingsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserCardLivesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumCardLivesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserCollaborationEquipmentsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumCollaborationEquipmentsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserCollaborationsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumCollaborationsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserCoresRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumCoresAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserEmojisRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumEmojisAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserFashionsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumFashionsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserFoodsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumFoodsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserForgesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumForgesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserFurnituresRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumFurnituresAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserMagicFormationCirclesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumMagicFormationCirclesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserMechaBeastsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumMechaBeastsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserMedalsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumMedalsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserOutfitsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumOutfitsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserPetsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumPetsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserPlantsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumPlantsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserPuppetsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumPuppetsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserRelicsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumRelicsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserRobotsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumRobotsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserRunesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumRunesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserSkillsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumSkillsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserSpiritBeastsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumSpiritBeastsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserSpiritCardsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumSpiritCardsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserSymbolsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumSymbolsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserTalismansRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumTalismansAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserTechnologiesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumTechnologiesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserTitlesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumTitlesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserVehiclesRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumVehiclesAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }

    public static async Task<UserPowers> GetUserWeaponsRealmPowerAsync(string userId)
    {
        UserPowers tempUserPower = new UserPowers();
        UserRealmsDTO result = await UserRealmsService.Create().SumWeaponsAsync(userId);
        var baseStats = UserGameDataCache.AllStats;

        var stat = baseStats?.FirstOrDefault(
            x => string.Equals(x.CodeName, AppConstants.Stats.CodeName.BASE_REALM, StringComparison.OrdinalIgnoreCase));

        tempUserPower.Power += stat.Power * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Health += stat.Health * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalAttack += stat.PhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PhysicalDefense += stat.PhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalAttack += stat.MagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MagicalDefense += stat.MagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalAttack += stat.ChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ChemicalDefense += stat.ChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicAttack += stat.AtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AtomicDefense += stat.AtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalAttack += stat.MentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.MentalDefense += stat.MentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Speed += stat.Speed * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalDamageRate += stat.CriticalDamageRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.CriticalRate += stat.CriticalRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PenetrationRate += stat.PenetrationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.EvasionRate += stat.EvasionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageAbsorptionRate += stat.DamageAbsorptionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalityRegenerationRate += stat.VitalityRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.AccuracyRate += stat.AccuracyRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.LifestealRate += stat.LifestealRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ShieldStrength += stat.ShieldStrength * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.Tenacity += stat.Tenacity * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceRate += stat.ResistanceRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ComboRate += stat.ComboRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ReflectionRate += stat.ReflectionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergy += stat.VitalEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.VitalEnergyRegenerationRate += stat.VitalEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergy += stat.SpiritEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.SpiritEnergyRegenerationRate += stat.SpiritEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergy += stat.ArcaneEnergy * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ArcaneEnergyRegenerationRate += stat.ArcaneEnergyRegenerationRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.DamageToDifferentFactionRate += stat.DamageToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToDifferentFactionRate += stat.ResistanceToDifferentFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.DamageToSameFactionRate += stat.DamageToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.ResistanceToSameFactionRate += stat.ResistanceToSameFactionRate * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        tempUserPower.PercentAllHealth += stat.PercentAllHealth * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalAttack += stat.PercentAllPhysicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllPhysicalDefense += stat.PercentAllPhysicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalAttack += stat.PercentAllMagicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMagicalDefense += stat.PercentAllMagicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalAttack += stat.PercentAllChemicalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllChemicalDefense += stat.PercentAllChemicalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicAttack += stat.PercentAllAtomicAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllAtomicDefense += stat.PercentAllAtomicDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalAttack += stat.PercentAllMentalAttack * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);
        tempUserPower.PercentAllMentalDefense += stat.PercentAllMentalDefense * (result.SumAStatMultiplier + result.SumSStatMultiplier + result.SumVStatMultiplier);

        return tempUserPower;
    }
}
