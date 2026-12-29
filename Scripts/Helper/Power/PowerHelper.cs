using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Unity.VisualScripting;
public static partial class PowerHelper
{
    // DICTIONARY CACHE: Lưu kết quả của từng nguồn/loại vật phẩm (Key: Tên nguồn, Value: UserPowers)
    public static Dictionary<string, UserPowers> _powerCache = new Dictionary<string, UserPowers>();

    // Thêm cờ đánh dấu trạng thái đã khởi tạo hay chưa
    private static bool _isInitialized = false;

    private static Task _initializingTask = null; // Chống gọi trùng lặp nếu nhiều nơi gọi cùng lúc

    public static void RecalculatePower(this UserPowers userPower)
    {
        userPower.Power = CalculatePower(
            userPower.Health,
            userPower.PhysicalAttack, userPower.PhysicalDefense,
            userPower.MagicalAttack, userPower.MagicalDefense,
            userPower.ChemicalAttack, userPower.ChemicalDefense,
            userPower.AtomicAttack, userPower.AtomicDefense,
            userPower.MentalAttack, userPower.MentalDefense,
            userPower.Speed,
            userPower.CriticalDamageRate, userPower.CriticalRate, userPower.CriticalResistanceRate, userPower.IgnoreCriticalRate,
            userPower.PenetrationRate, userPower.PenetrationResistanceRate, userPower.EvasionRate,
            userPower.DamageAbsorptionRate, userPower.IgnoreDamageAbsorptionRate, userPower.AbsorbedDamageRate,
            userPower.VitalityRegenerationRate, userPower.VitalityRegenerationResistanceRate,
            userPower.AccuracyRate, userPower.LifestealRate,
            userPower.ShieldStrength, userPower.Tenacity, userPower.ResistanceRate,
            userPower.ComboRate, userPower.IgnoreComboRate, userPower.ComboDamageRate, userPower.ComboResistanceRate,
            userPower.StunRate, userPower.IgnoreStunRate,
            userPower.ReflectionRate, userPower.IgnoreReflectionRate, userPower.ReflectionDamageRate, userPower.ReflectionResistanceRate,
            userPower.VitalEnergy, userPower.VitalEnergyRegenerationRate,
            userPower.SpiritEnergy, userPower.SpiritEnergyRegenerationRate,
            userPower.ArcaneEnergy, userPower.ArcaneEnergyRegenerationRate,
            userPower.DamageToDifferentFactionRate, userPower.ResistanceToDifferentFactionRate,
            userPower.DamageToSameFactionRate, userPower.ResistanceToSameFactionRate,
            userPower.NormalDamageRate, userPower.NormalResistanceRate,
            userPower.SkillDamageRate, userPower.SkillResistanceRate
        );
    }

    public static double CalculatePower(
        double health, double physicalAttack, double physicalDefense, double magicalAttack, double magicalDefense,
        double chemicalAttack, double chemicalDefense, double atomicAttack, double atomicDefense, double mentalAttack, double mentalDefense,
        double speed, double criticalDamageRate, double criticalRate, double criticalResistanceRate, double ignoreCriticalRate,
        double penetrationRate, double penetrationResistanceRate, double evasionRate,
        double damageAbsorptionRate, double ignoreDamageAbsorptionRate, double absorbedDamageRate,
        double vitalityRegenerationRate, double vitalityRegenerationResistanceRate, double accuracyRate, double lifestealRate,
        double shieldStrength, double tenacity, double resistanceRate, double comboRate, double ignoreComboRate, double comboDamageRate, double comboResistanceRate,
        double stunRate, double ignoreStunRate, double reflectionRate, double ignoreReflectionRate, double reflectionDamageRate, double reflectionResistanceRate,
        double vitalEnergy, double vitalEnergyRegenerationRate,
        double spiritEnergy, double spiritEnergyRegenerationRate,
        double arcaneEnergy, double arcaneEnergyRegenerationRate,
        double damageToDifferentFactionRate, double resistanceToDifferentFactionRate,
        double damageToSameFactionRate, double resistanceToSameFactionRate,
        double normalDamageRate, double normalResistanceRate,
        double skillDamageRate, double skillResistanceRate
    )
    {
        double weight = 0.5;

        double totalAttack = (physicalAttack + magicalAttack + chemicalAttack + atomicAttack + mentalAttack) * weight;
        double totalDefense = (physicalDefense + magicalDefense + chemicalDefense + atomicDefense + mentalDefense) * weight + shieldStrength * weight;

        // Điều chỉnh các chỉ số tỷ lệ
        double adjustedCriticalRate = (criticalRate / 100) * totalAttack / 100;
        double adjustedCriticalDamageRate = (criticalDamageRate / 100) * totalAttack / 100;
        double adjustedCriticalResistanceRate = (criticalResistanceRate / 100) * totalDefense / 100;
        double adjustedIgnoreCriticalRate = (ignoreCriticalRate / 100) * totalAttack / 100;
        double adjustedPenetrationRate = (penetrationRate / 100) * totalAttack / 100;
        double adjustedPenetrationResistanceRate = (penetrationResistanceRate / 100) * totalDefense / 100;
        double adjustedEvasionRate = (evasionRate / 100) * totalDefense / 100;
        double adjustedAbsorptionRate = (damageAbsorptionRate / 100) * totalDefense / 100;
        double adjusteIgnoreDamageAbsorptionRate = (ignoreDamageAbsorptionRate / 100) * totalDefense / 100;
        double adjustedAbsorbedDamageRate = (absorbedDamageRate / 100) * totalDefense / 100;
        double adjustedRegenerationRate = (vitalityRegenerationRate / 100) * health / 100;
        double adjustedVitalityRegenerationResistanceRate = (vitalityRegenerationResistanceRate / 100) * health / 100;
        double adjustedAccuracy = (accuracyRate / 100) * totalAttack / 100;
        double adjustedLifesteal = (lifestealRate / 100) * totalAttack / 100;
        double adjustedTenacity = (tenacity / 100) * totalDefense / 100;
        double adjustedResistanceRate = (resistanceRate / 100) * (totalDefense + health * 0.5) / 100;
        double adjustedComboRate = (comboRate / 100) * totalAttack / 100;
        double adjustedIgnoreComboRate = (ignoreComboRate / 100) * totalAttack / 100;
        double adjustedComboDamageRate = (comboDamageRate / 100) * totalAttack / 100;
        double adjustedComboResistanceRate = (comboResistanceRate / 100) * totalDefense / 100;
        double adjustedStunRate = (stunRate / 100) * totalAttack / 100;
        double adjustedIgnoreStunRate = (ignoreStunRate / 100) * totalAttack / 100;
        double adjustedReflectionRate = (reflectionRate / 100) * (totalDefense + health * 0.5) / 100;
        double adjustedIgnoreReflectionRate = (ignoreReflectionRate / 100) * totalAttack / 100;
        double adjustedReflectionDamageRate = (reflectionDamageRate / 100) * totalAttack / 100;
        double adjustedReflectionResistanceRate = (reflectionResistanceRate / 100) * totalDefense / 100;

        // Điều chỉnh thuộc tính faction
        double adjustedDamageToDifferentFactionRate = (damageToDifferentFactionRate / 100) * totalAttack / 100;
        double adjustedResistanceToDifferentFactionRate = (resistanceToDifferentFactionRate / 100) * totalDefense / 100;
        double adjustedDamageToSameFactionRate = (damageToSameFactionRate / 100) * totalAttack / 100;
        double adjustedResistanceToSameFactionRate = (resistanceToSameFactionRate / 100) * totalDefense / 100;

        double adjustedNormalDamageRate = (normalDamageRate / 100) * totalAttack / 100;
        double adjustedNormalResistanceRate = (normalResistanceRate / 100) * totalDefense / 100;
        double adjustedSkillDamageRate = (skillDamageRate / 100) * totalAttack / 100;
        double adjustedSkillResistanceRate = (skillResistanceRate / 100) * totalDefense / 100;

        // Điều chỉnh năng lượng
        double adjustedVitalEnergy = vitalEnergy * 0.5;
        double adjustedVitalEnergyRegeneration = (vitalEnergyRegenerationRate / 100) * vitalEnergy;
        double adjustedSpiritEnergy = spiritEnergy * 0.5;
        double adjustedSpiritEnergyRegeneration = (spiritEnergyRegenerationRate / 100) * spiritEnergy;
        double adjustedArcaneEnergy = arcaneEnergy * 0.5;
        double adjustedArcaneEnergyRegeneration = (arcaneEnergyRegenerationRate / 100) * arcaneEnergy;

        // Tổng sức mạnh
        return (health * weight + totalAttack + totalDefense + speed * weight +
        adjustedCriticalRate + adjustedCriticalDamageRate + adjustedCriticalResistanceRate + adjustedIgnoreCriticalRate +
        adjustedPenetrationRate + adjustedPenetrationResistanceRate +
        adjustedEvasionRate + adjustedAbsorptionRate + adjusteIgnoreDamageAbsorptionRate + adjustedAbsorbedDamageRate +
        adjustedRegenerationRate + adjustedVitalityRegenerationResistanceRate + adjustedAccuracy +
        adjustedLifesteal + adjustedTenacity + adjustedResistanceRate +
        adjustedComboRate + adjustedIgnoreComboRate + adjustedComboDamageRate + adjustedComboResistanceRate +
        adjustedStunRate + adjustedIgnoreStunRate +
        adjustedReflectionRate + adjustedIgnoreReflectionRate + adjustedReflectionDamageRate + adjustedReflectionResistanceRate +
        adjustedDamageToDifferentFactionRate + adjustedResistanceToDifferentFactionRate +
        adjustedDamageToSameFactionRate + adjustedResistanceToSameFactionRate +
        adjustedVitalEnergy + adjustedVitalEnergyRegeneration +
        adjustedSpiritEnergy + adjustedSpiritEnergyRegeneration +
        adjustedArcaneEnergy + adjustedArcaneEnergyRegeneration +
        adjustedNormalDamageRate + adjustedNormalResistanceRate +
        adjustedSkillDamageRate + adjustedSkillResistanceRate) / 10;
    }

    private static readonly Dictionary<string, (string PowerKey, Func<string, Task<UserPowers>> Calculator)[]> _objectTypeSources =
    new Dictionary<string, (string PowerKey, Func<string, Task<UserPowers>> Calculator)[]>
    {
        {
            AppConstants.ObjectType.ACHIEVEMENTS,
            new[]
            {
                (AppConstants.Power.PERCENT_ACHIEVEMENTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentAchievementsPowerAsync),
                (AppConstants.Power.USER_ACHIEVEMENTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserAchievementsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.ALCHEMIES,
            new[]
            {
                (AppConstants.Power.PERCENT_ALCHEMIES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentAlchemiesPowerAsync),
                (AppConstants.Power.USER_ALCHEMIES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserAlchemiesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.ARCHITECTURES,
            new[]
            {
                (AppConstants.Power.PERCENT_ARCHITECTURES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentArchitecturesPowerAsync),
                (AppConstants.Power.USER_ARCHITECTURES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserArchitecturesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.ARTIFACTS,
            new[]
            {
                (AppConstants.Power.PERCENT_ARTIFACTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentArtifactsPowerAsync),
                (AppConstants.Power.USER_ARTIFACTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserArtifactsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.ARTWORKS,
            new[]
            {
                (AppConstants.Power.PERCENT_ARTWORKS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentArtworksPowerAsync),
                (AppConstants.Power.USER_ARTWORKS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserArtworksPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.AVATARS,
            new[]
            {
                (AppConstants.Power.PERCENT_AVATARS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentAvatarsPowerAsync),
                (AppConstants.Power.USER_AVATARS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserAvatarsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.BADGES,
            new[]
            {
                (AppConstants.Power.PERCENT_BADGES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentBadgesPowerAsync),
                (AppConstants.Power.USER_BADGES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserBadgesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.BEVERAGES,
            new[]
            {
                (AppConstants.Power.PERCENT_BEVERAGES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentBeveragesPowerAsync),
                (AppConstants.Power.USER_BEVERAGES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserBeveragesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.BOOKS,
            new[]
            {
                (AppConstants.Power.PERCENT_BOOKS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentBooksPowerAsync),
                (AppConstants.Power.USER_BOOKS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserBooksPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.BORDERS,
            new[]
            {
                (AppConstants.Power.PERCENT_BORDERS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentBordersPowerAsync),
                (AppConstants.Power.USER_BORDERS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserBordersPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.BUILDINGS,
            new[]
            {
                (AppConstants.Power.PERCENT_BUILDINGS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentBuildingsPowerAsync),
                (AppConstants.Power.USER_BUILDINGS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserBuildingsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.CARD_LIVES,
            new[]
            {
                (AppConstants.Power.PERCENT_CARD_LIVES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentCardLivesPowerAsync),
                (AppConstants.Power.USER_CARD_LIVES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserCardLivesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.COLLABORATION_EQUIPMENTS,
            new[]
            {
                (AppConstants.Power.PERCENT_COLLABORATION_EQUIPMENTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentCollaborationEquipmentsPowerAsync),
                (AppConstants.Power.USER_COLLABORATION_EQUIPMENTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserCollaborationEquipmentsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.COLLABORATIONS,
            new[]
            {
                (AppConstants.Power.PERCENT_COLLABORATIONS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentCollaborationsPowerAsync),
                (AppConstants.Power.USER_COLLABORATIONS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserCollaborationsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.CORES,
            new[]
            {
                (AppConstants.Power.PERCENT_CORES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentCoresPowerAsync),
                (AppConstants.Power.USER_CORES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserCoresPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.EMOJIS,
            new[]
            {
                (AppConstants.Power.PERCENT_EMOJIS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentEmojisPowerAsync),
                (AppConstants.Power.USER_EMOJIS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserEmojisPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.FASHIONS,
            new[]
            {
                (AppConstants.Power.PERCENT_FASHIONS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentFashionsPowerAsync),
                (AppConstants.Power.USER_FASHIONS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserFashionsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.FOODS,
            new[]
            {
                (AppConstants.Power.PERCENT_FOODS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentFoodsPowerAsync),
                (AppConstants.Power.USER_FOODS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserFoodsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.FORGES,
            new[]
            {
                (AppConstants.Power.PERCENT_FORGES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentForgesPowerAsync),
                (AppConstants.Power.USER_FORGES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserForgesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.FURNITURES,
            new[]
            {
                (AppConstants.Power.PERCENT_FURNITURES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentFurnituresPowerAsync),
                (AppConstants.Power.USER_FURNITURES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserFurnituresPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES,
            new[]
            {
                (AppConstants.Power.PERCENT_MAGIC_FORMATION_CIRCLES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentMagicFormationCirclesPowerAsync),
                (AppConstants.Power.USER_MAGIC_FORMATION_CIRCLES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserMagicFormationCirclesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.MECHA_BEASTS,
            new[]
            {
                (AppConstants.Power.PERCENT_MECHA_BEASTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentMechaBeastsPowerAsync),
                (AppConstants.Power.USER_MECHA_BEASTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserMechaBeastsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.MEDALS,
            new[]
            {
                (AppConstants.Power.PERCENT_MEDALS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentMedalsPowerAsync),
                (AppConstants.Power.USER_MEDALS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserMedalsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.OUTFITS,
            new[]
            {
                (AppConstants.Power.PERCENT_OUTFITS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentOutfitsPowerAsync),
                (AppConstants.Power.USER_OUTFITS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserOutfitsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.PETS,
            new[]
            {
                (AppConstants.Power.PERCENT_PETS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentPetsPowerAsync),
                (AppConstants.Power.USER_PETS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserPetsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.PLANTS,
            new[]
            {
                (AppConstants.Power.PERCENT_PLANTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentPlantsPowerAsync),
                (AppConstants.Power.USER_PLANTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserPlantsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.PUPPETS,
            new[]
            {
                (AppConstants.Power.PERCENT_PUPPETS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentPuppetsPowerAsync),
                (AppConstants.Power.USER_PUPPETS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserPuppetsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.RELICS,
            new[]
            {
                (AppConstants.Power.PERCENT_RELICS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentRelicsPowerAsync),
                (AppConstants.Power.USER_RELICS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserRelicsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.ROBOTS,
            new[]
            {
                (AppConstants.Power.PERCENT_ROBOTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentRobotsPowerAsync),
                (AppConstants.Power.USER_ROBOTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserRobotsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.RUNES,
            new[]
            {
                (AppConstants.Power.PERCENT_RUNES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentRunesPowerAsync),
                (AppConstants.Power.USER_RUNES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserRunesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.SKILLS,
            new[]
            {
                (AppConstants.Power.PERCENT_SKILLS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentSkillsPowerAsync),
                (AppConstants.Power.USER_SKILLS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserSkillsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.SPIRIT_BEASTS,
            new[]
            {
                (AppConstants.Power.PERCENT_SPIRIT_BEASTS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentSpiritBeastsPowerAsync),
                (AppConstants.Power.USER_SPIRIT_BEASTS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserSpiritBeastsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.SPIRIT_CARDS,
            new[]
            {
                (AppConstants.Power.PERCENT_SPIRIT_CARDS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentSpiritCardsPowerAsync),
                (AppConstants.Power.USER_SPIRIT_CARDS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserSpiritCardsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.SYMBOLS,
            new[]
            {
                (AppConstants.Power.PERCENT_SYMBOLS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentSymbolsPowerAsync),
                (AppConstants.Power.USER_SYMBOLS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserSymbolsPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.TALISMANS,
            new[]
            {
                (AppConstants.Power.PERCENT_TALISMANS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentTalismansPowerAsync),
                (AppConstants.Power.USER_TALISMANS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserTalismansPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.TECHNOLOGIES,
            new[]
            {
                (AppConstants.Power.PERCENT_TECHNOLOGIES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentTechnologiesPowerAsync),
                (AppConstants.Power.USER_TECHNOLOGIES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserTechnologiesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.TITLES,
            new[]
            {
                (AppConstants.Power.PERCENT_TITLES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentTitlesPowerAsync),
                (AppConstants.Power.USER_TITLES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserTitlesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.VEHICLES,
            new[]
            {
                (AppConstants.Power.PERCENT_VEHICLES, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentVehiclesPowerAsync),
                (AppConstants.Power.USER_VEHICLES,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserVehiclesPowerAsync)
            }
        },
        {
            AppConstants.ObjectType.WEAPONS,
            new[]
            {
                (AppConstants.Power.PERCENT_WEAPONS, (Func<string, Task<UserPowers>>)PowerHelper.GetPercentWeaponsPowerAsync),
                (AppConstants.Power.USER_WEAPONS,    (Func<string, Task<UserPowers>>)PowerHelper.GetUserWeaponsPowerAsync)
            }
        }
    };

    private static List<string> FilterValidObjectTypes(List<string> objectTypes)
    {
        if (objectTypes == null || objectTypes.Count == 0)
            return new List<string>();

        return objectTypes
            .Where(type => !string.IsNullOrEmpty(type) && _objectTypeSources.ContainsKey(type))
            .Distinct()
            .ToList();
    }

    public static (string PowerKey, Func<string, Task<UserPowers>> Calculator)[] GetPowerSources(List<string> objectTypes)
    {
        var validTypes = FilterValidObjectTypes(objectTypes);
        if (validTypes.Count == 0)
            return Array.Empty<(string, Func<string, Task<UserPowers>>)>();

        return validTypes
            .SelectMany(type => _objectTypeSources[type])
            .GroupBy(x => x.PowerKey)
            .Select(g => g.First())
            .ToArray();
    }

    public static Task<PowerResultDTO> RefreshPowerByObjectTypesAsync(List<string> objectTypes)
    {
        var validTypes = FilterValidObjectTypes(objectTypes);
        if (validTypes.Count == 0)
            return Task.FromResult<PowerResultDTO>(null); // hoặc trả về PowerResultDTO mặc định nếu bạn không muốn null

        var sources = GetPowerSources(validTypes);
        return RefreshAndSyncTotalPowerAsync(sources);
    }

    public static async Task CalculateUserObjectPowerAsync(string userId, List<string> objectTypes)
    {
        if (string.IsNullOrEmpty(userId))
            return;

        var validTypes = FilterValidObjectTypes(objectTypes);
        if (validTypes.Count == 0)
            return;

        var sources = GetPowerSources(validTypes);
        if (sources.Length == 0)
            return;

        var runningTasks = new Dictionary<string, Task<UserPowers>>();
        foreach (var (powerKey, calculator) in sources)
        {
            runningTasks[powerKey] = calculator(userId);
        }

        foreach (var kvp in runningTasks)
        {
            var result = await kvp.Value;
            if (result != null)
            {
                _powerCache[kvp.Key] = result;
            }
        }
    }

    /// <summary>
    /// Hàm khởi tạo gọi 1 LẦN DUY NHẤT khi vào game:
    /// Gọi 3 hàm phân loại (lưu vào dictionary), sau đó sum lại thành tổng lực chiến.
    /// </summary>
    public static async Task InitializeGamePowersAsync(string userId)
    {
        // Nếu đang có một tiến trình khởi tạo chạy rồi thì chờ nó chạy xong, không chạy đè
        if (_initializingTask != null && !_initializingTask.IsCompleted)
        {
            await _initializingTask;
            return;
        }

        _initializingTask = InternalInitializeAsync(userId);
        await _initializingTask;
    }

    private static async Task InternalInitializeAsync(string userId)
    {
        _powerCache.Clear();

        // QUAN TRỌNG: Phải reset UserGameDataCache.UserPower về object trắng trước khi Sum để tránh cộng dồn đè lên dữ liệu cũ
        UserGameDataCache.UserPower = new UserPowers();

        await Task.WhenAll(
            CalculatePercentPowerAsync(userId),
            CalculateGalleryPowerAsync(userId),
            CalculateUserObjectPowerAsync(userId),
            CalculateUserExtraPowerAsync(userId),
            CalculateUserRealmPowerAsync(userId)
        );

        SumPowersFromCache();
        UserGameDataCache.UserPower.RecalculatePower();

        _isInitialized = true;
    }

    /// <summary>
    /// 1. Hàm CLEAR: Dọn dẹp toàn bộ Dictionary cache và reset tổng lực chiến về 0.
    /// (Thường gọi khi người chơi đăng xuất hoặc đổi nhân vật).
    /// </summary>
    public static void Clear()
    {
        _powerCache.Clear();
        _isInitialized = false; // Reset lại cờ khi Clear (đăng xuất / đổi nhân vật)
        _initializingTask = null;
        UserGameDataCache.UserPower = new UserPowers();
    }

    /// <summary>
    /// Overload cũ cho 1 nguồn (Giữ nguyên tương thích ngược)
    /// </summary>
    public static Task<PowerResultDTO> RefreshAndSyncTotalPowerAsync(
        string cacheKey,
        Func<string, Task<UserPowers>> fetchFunc)
    {
        return RefreshAndSyncTotalPowerAsync((cacheKey, fetchFunc));
    }

    /// <summary>
    /// Hàm mới: Refresh đồng thời nhiều nguồn chỉ số, gom lại tính RAM 1 lần và lưu DB 1 lần
    /// </summary>
    public static async Task<PowerResultDTO> RefreshAndSyncTotalPowerAsync(
        params (string cacheKey, Func<string, Task<UserPowers>> fetchFunc)[] sources)
    {
        if (sources == null || sources.Length == 0)
        {
            return new PowerResultDTO
            {
                HasChanged = false,
                CurrentPower = UserSession.CurrentUserPower,
                NewPower = UserSession.CurrentUserPower
            };
        }

        string userId = UserSession.CurrentUserId;
        double oldPower = UserSession.CurrentUserPower;

        // 1. Nếu chưa khởi tạo cache lần nào thì khởi tạo toàn bộ (đã bao gồm tất cả nguồn)
        if (!_isInitialized)
        {
            await InitializeGamePowersAsync(userId);
        }
        else
        {
            // Chạy song song tất cả các query lấy chỉ số mới của các nguồn bị ảnh hưởng
            var fetchTasks = new Task<UserPowers>[sources.Length];
            for (int i = 0; i < sources.Length; i++)
            {
                fetchTasks[i] = sources[i].fetchFunc(userId);
            }

            UserPowers[] results = await Task.WhenAll(fetchTasks);

            // Cập nhật Delta cho từng nguồn vào UserGameDataCache.UserPower
            bool anySourceChanged = false;
            for (int i = 0; i < sources.Length; i++)
            {
                string key = sources[i].cacheKey;
                UserPowers updatedPower = results[i];
                if (updatedPower == null) continue;

                bool hasChanged = true;
                if (_powerCache.TryGetValue(key, out UserPowers oldSourcePower))
                {
                    UserPowers delta = CalculateDelta(oldSourcePower, updatedPower);
                    hasChanged = !IsDeltaZero(delta);
                }

                if (hasChanged)
                {
                    UpdateAndApplyDelta(key, updatedPower);
                    anySourceChanged = true;
                }
            }

            // Nếu không có nguồn nào thay đổi chỉ số -> Thoát sớm, không tính lại thẻ hay ghi DB
            if (!anySourceChanged)
            {
                return new PowerResultDTO
                {
                    HasChanged = false,
                    CurrentPower = oldPower,
                    NewPower = oldPower
                };
            }
        }

        // 2. Tính lại chỉ số & lực chiến đội hình trên RAM đúng 1 lần duy nhất
        var teamsService = TeamsService.Create();
        teamsService.RecalculateTeamStats();

        // 3. Sum tổng lực chiến Team & lưu DB đúng 1 lần duy nhất
        double newPower = await teamsService.GetTeamsPowerAsync(userId);

        return new PowerResultDTO
        {
            HasChanged = Math.Abs(newPower - oldPower) > 0.0001,
            CurrentPower = oldPower,
            NewPower = newPower
        };
    }

    private static async Task<bool> RefreshPowerSourceAsync(
        string cacheKey,
        Func<string, Task<UserPowers>> fetchFunc,
        string userId)
    {
        if (!_isInitialized)
        {
            await InitializeGamePowersAsync(userId);
            return true;
        }

        UserPowers updatedPower = await fetchFunc(userId);

        bool hasChanged = true;
        if (_powerCache.TryGetValue(cacheKey, out UserPowers oldPower))
        {
            UserPowers delta = CalculateDelta(oldPower, updatedPower);
            hasChanged = !IsDeltaZero(delta);
        }

        if (hasChanged)
        {
            UpdateAndApplyDelta(cacheKey, updatedPower);
        }

        return hasChanged;
    }

    private static bool IsDeltaZero(UserPowers delta)
    {
        return Math.Abs(delta.Power) < 0.0001 &&
               Math.Abs(delta.Health) < 0.0001 &&
               Math.Abs(delta.PhysicalAttack) < 0.0001 &&
               Math.Abs(delta.MagicalAttack) < 0.0001 &&
               Math.Abs(delta.PercentAllHealth) < 0.0001 &&
               Math.Abs(delta.PercentAllPhysicalAttack) < 0.0001;
    }

    /// <summary>
    /// 2. Hàm tính DELTA và cập nhật lại power khi có sự thay đổi/chênh lệch dữ liệu của một nguồn.
    /// </summary>
    /// <param name="cacheKey">Khóa trong Dictionary (VD: "User_Books", "Percent_Achievements")</param>
    /// <param name="newPower">Đối tượng UserPowers mới sau khi thay đổi/nâng cấp</param>
    /// <summary>
    /// Cập nhật cache, cộng dồn chênh lệch vào UserGameDataCache.UserPower và trả về lượng Lực Chiến (Power) tăng/giảm.
    /// </summary>
    public static double UpdateAndApplyDelta(string cacheKey, UserPowers newPower)
    {
        if (newPower == null) return 0;

        // 1. Lưu lại tổng lực chiến TRƯỚC khi cập nhật
        UserGameDataCache.UserPower.RecalculatePower();
        double oldTotalPower = UserGameDataCache.UserPower.Power;

        UserPowers deltaPower;

        // 2. So sánh với cache cũ và tính Delta
        if (_powerCache.TryGetValue(cacheKey, out UserPowers oldPower))
        {
            // Tính chênh lệch từng thuộc tính (Mới - Cũ)
            deltaPower = CalculateDelta(oldPower, newPower);

            // Thay thế hoàn toàn object mới vào cache
            _powerCache[cacheKey] = newPower;
        }
        else
        {
            // Chưa có trong cache -> thêm mới
            deltaPower = newPower;
            _powerCache[cacheKey] = newPower;
        }

        // 3. Cộng dồn Delta vào UserGameDataCache.UserPower tổng
        AddPower(deltaPower);

        // 4. Tính lại tổng lực chiến SAU khi đã cộng dồn đầy đủ chỉ số (cả chỉ số thường lẫn %)
        UserGameDataCache.UserPower.RecalculatePower();
        double newTotalPower = UserGameDataCache.UserPower.Power;

        // 5. Trả về chính xác mức tăng (+) hoặc giảm (-) lực chiến để hiển thị UI
        return newTotalPower - oldTotalPower;
    }

    /// <summary>
    /// Hàm phụ trợ tính toán độ lệch (Delta) giữa chỉ số cũ và chỉ số mới
    /// </summary>
    private static UserPowers CalculateDelta(UserPowers oldP, UserPowers newP)
    {
        return new UserPowers
        {
            Power = newP.Power - oldP.Power,
            Health = newP.Health - oldP.Health,
            PhysicalAttack = newP.PhysicalAttack - oldP.PhysicalAttack,
            PhysicalDefense = newP.PhysicalDefense - oldP.PhysicalDefense,
            MagicalAttack = newP.MagicalAttack - oldP.MagicalAttack,
            MagicalDefense = newP.MagicalDefense - oldP.MagicalDefense,
            ChemicalAttack = newP.ChemicalAttack - oldP.ChemicalAttack,
            ChemicalDefense = newP.ChemicalDefense - oldP.ChemicalDefense,
            AtomicAttack = newP.AtomicAttack - oldP.AtomicAttack,
            AtomicDefense = newP.AtomicDefense - oldP.AtomicDefense,
            MentalAttack = newP.MentalAttack - oldP.MentalAttack,
            MentalDefense = newP.MentalDefense - oldP.MentalDefense,
            Speed = newP.Speed - oldP.Speed,
            CriticalDamageRate = newP.CriticalDamageRate - oldP.CriticalDamageRate,
            CriticalRate = newP.CriticalRate - oldP.CriticalRate,
            CriticalResistanceRate = newP.CriticalResistanceRate - oldP.CriticalResistanceRate,
            IgnoreCriticalRate = newP.IgnoreCriticalRate - oldP.IgnoreCriticalRate,
            PenetrationRate = newP.PenetrationRate - oldP.PenetrationRate,
            PenetrationResistanceRate = newP.PenetrationResistanceRate - oldP.PenetrationResistanceRate,
            EvasionRate = newP.EvasionRate - oldP.EvasionRate,
            DamageAbsorptionRate = newP.DamageAbsorptionRate - oldP.DamageAbsorptionRate,
            IgnoreDamageAbsorptionRate = newP.IgnoreDamageAbsorptionRate - oldP.IgnoreDamageAbsorptionRate,
            AbsorbedDamageRate = newP.AbsorbedDamageRate - oldP.AbsorbedDamageRate,
            VitalityRegenerationRate = newP.VitalityRegenerationRate - oldP.VitalityRegenerationRate,
            VitalityRegenerationResistanceRate = newP.VitalityRegenerationResistanceRate - oldP.VitalityRegenerationResistanceRate,
            AccuracyRate = newP.AccuracyRate - oldP.AccuracyRate,
            LifestealRate = newP.LifestealRate - oldP.LifestealRate,
            ShieldStrength = newP.ShieldStrength - oldP.ShieldStrength,
            Tenacity = newP.Tenacity - oldP.Tenacity,
            ResistanceRate = newP.ResistanceRate - oldP.ResistanceRate,
            ComboRate = newP.ComboRate - oldP.ComboRate,
            IgnoreComboRate = newP.IgnoreComboRate - oldP.IgnoreComboRate,
            ComboDamageRate = newP.ComboDamageRate - oldP.ComboDamageRate,
            ComboResistanceRate = newP.ComboResistanceRate - oldP.ComboResistanceRate,
            StunRate = newP.StunRate - oldP.StunRate,
            IgnoreStunRate = newP.IgnoreStunRate - oldP.IgnoreStunRate,
            ReflectionRate = newP.ReflectionRate - oldP.ReflectionRate,
            IgnoreReflectionRate = newP.IgnoreReflectionRate - oldP.IgnoreReflectionRate,
            ReflectionDamageRate = newP.ReflectionDamageRate - oldP.ReflectionDamageRate,
            ReflectionResistanceRate = newP.ReflectionResistanceRate - oldP.ReflectionResistanceRate,
            VitalEnergy = newP.VitalEnergy - oldP.VitalEnergy,
            VitalEnergyRegenerationRate = newP.VitalEnergyRegenerationRate - oldP.VitalEnergyRegenerationRate,
            SpiritEnergy = newP.SpiritEnergy - oldP.SpiritEnergy,
            SpiritEnergyRegenerationRate = newP.SpiritEnergyRegenerationRate - oldP.SpiritEnergyRegenerationRate,
            ArcaneEnergy = newP.ArcaneEnergy - oldP.ArcaneEnergy,
            ArcaneEnergyRegenerationRate = newP.ArcaneEnergyRegenerationRate - oldP.ArcaneEnergyRegenerationRate,
            DamageToDifferentFactionRate = newP.DamageToDifferentFactionRate - oldP.DamageToDifferentFactionRate,
            ResistanceToDifferentFactionRate = newP.ResistanceToDifferentFactionRate - oldP.ResistanceToDifferentFactionRate,
            DamageToSameFactionRate = newP.DamageToSameFactionRate - oldP.DamageToSameFactionRate,
            ResistanceToSameFactionRate = newP.ResistanceToSameFactionRate - oldP.ResistanceToSameFactionRate,
            NormalDamageRate = newP.NormalDamageRate - oldP.NormalDamageRate,
            NormalResistanceRate = newP.NormalResistanceRate - oldP.NormalResistanceRate,
            SkillDamageRate = newP.SkillDamageRate - oldP.SkillDamageRate,
            SkillResistanceRate = newP.SkillResistanceRate - oldP.SkillResistanceRate,

            PercentAllHealth = newP.PercentAllHealth - oldP.PercentAllHealth,
            PercentAllPhysicalAttack = newP.PercentAllPhysicalAttack - oldP.PercentAllPhysicalAttack,
            PercentAllPhysicalDefense = newP.PercentAllPhysicalDefense - oldP.PercentAllPhysicalDefense,
            PercentAllMagicalAttack = newP.PercentAllMagicalAttack - oldP.PercentAllMagicalAttack,
            PercentAllMagicalDefense = newP.PercentAllMagicalDefense - oldP.PercentAllMagicalDefense,
            PercentAllChemicalAttack = newP.PercentAllChemicalAttack - oldP.PercentAllChemicalAttack,
            PercentAllChemicalDefense = newP.PercentAllChemicalDefense - oldP.PercentAllChemicalDefense,
            PercentAllAtomicAttack = newP.PercentAllAtomicAttack - oldP.PercentAllAtomicAttack,
            PercentAllAtomicDefense = newP.PercentAllAtomicDefense - oldP.PercentAllAtomicDefense,
            PercentAllMentalAttack = newP.PercentAllMentalAttack - oldP.PercentAllMentalAttack,
            PercentAllMentalDefense = newP.PercentAllMentalDefense - oldP.PercentAllMentalDefense
        };
    }

    /// <summary>
    /// Sum lại tất cả các giá trị từ Dictionary vào biến `userPower` tổng
    /// </summary>
    private static void SumPowersFromCache()
    {
        foreach (var kvp in _powerCache)
        {
            AddPower(kvp.Value);
        }
    }

    /// <summary>
    /// Hàm cộng dồn chỉ số (giữ nguyên logic của bạn)
    /// </summary>
    public static void AddPower(UserPowers source)
    {
        if (source == null) return;

        UserGameDataCache.UserPower.Power += source.Power;
        UserGameDataCache.UserPower.Health += source.Health;
        UserGameDataCache.UserPower.PhysicalAttack += source.PhysicalAttack;
        UserGameDataCache.UserPower.PhysicalDefense += source.PhysicalDefense;
        UserGameDataCache.UserPower.MagicalAttack += source.MagicalAttack;
        UserGameDataCache.UserPower.MagicalDefense += source.MagicalDefense;
        UserGameDataCache.UserPower.ChemicalAttack += source.ChemicalAttack;
        UserGameDataCache.UserPower.ChemicalDefense += source.ChemicalDefense;
        UserGameDataCache.UserPower.AtomicAttack += source.AtomicAttack;
        UserGameDataCache.UserPower.AtomicDefense += source.AtomicDefense;
        UserGameDataCache.UserPower.MentalAttack += source.MentalAttack;
        UserGameDataCache.UserPower.MentalDefense += source.MentalDefense;
        UserGameDataCache.UserPower.Speed += source.Speed;
        UserGameDataCache.UserPower.CriticalDamageRate += source.CriticalDamageRate;
        UserGameDataCache.UserPower.CriticalRate += source.CriticalRate;
        UserGameDataCache.UserPower.CriticalResistanceRate += source.CriticalResistanceRate;
        UserGameDataCache.UserPower.IgnoreCriticalRate += source.IgnoreCriticalRate;
        UserGameDataCache.UserPower.PenetrationRate += source.PenetrationRate;
        UserGameDataCache.UserPower.PenetrationResistanceRate += source.PenetrationResistanceRate;
        UserGameDataCache.UserPower.EvasionRate += source.EvasionRate;
        UserGameDataCache.UserPower.DamageAbsorptionRate += source.DamageAbsorptionRate;
        UserGameDataCache.UserPower.IgnoreDamageAbsorptionRate += source.IgnoreDamageAbsorptionRate;
        UserGameDataCache.UserPower.AbsorbedDamageRate += source.AbsorbedDamageRate;
        UserGameDataCache.UserPower.VitalityRegenerationRate += source.VitalityRegenerationRate;
        UserGameDataCache.UserPower.VitalityRegenerationResistanceRate += source.VitalityRegenerationResistanceRate;
        UserGameDataCache.UserPower.AccuracyRate += source.AccuracyRate;
        UserGameDataCache.UserPower.LifestealRate += source.LifestealRate;
        UserGameDataCache.UserPower.ShieldStrength += source.ShieldStrength;
        UserGameDataCache.UserPower.Tenacity += source.Tenacity;
        UserGameDataCache.UserPower.ResistanceRate += source.ResistanceRate;
        UserGameDataCache.UserPower.ComboRate += source.ComboRate;
        UserGameDataCache.UserPower.IgnoreComboRate += source.IgnoreComboRate;
        UserGameDataCache.UserPower.ComboDamageRate += source.ComboDamageRate;
        UserGameDataCache.UserPower.ComboResistanceRate += source.ComboResistanceRate;
        UserGameDataCache.UserPower.StunRate += source.StunRate;
        UserGameDataCache.UserPower.IgnoreStunRate += source.IgnoreStunRate;
        UserGameDataCache.UserPower.ReflectionRate += source.ReflectionRate;
        UserGameDataCache.UserPower.IgnoreReflectionRate += source.IgnoreReflectionRate;
        UserGameDataCache.UserPower.ReflectionDamageRate += source.ReflectionDamageRate;
        UserGameDataCache.UserPower.ReflectionResistanceRate += source.ReflectionResistanceRate;
        UserGameDataCache.UserPower.VitalEnergy += source.VitalEnergy;
        UserGameDataCache.UserPower.VitalEnergyRegenerationRate += source.VitalEnergyRegenerationRate;
        UserGameDataCache.UserPower.SpiritEnergy += source.SpiritEnergy;
        UserGameDataCache.UserPower.SpiritEnergyRegenerationRate += source.SpiritEnergyRegenerationRate;
        UserGameDataCache.UserPower.ArcaneEnergy += source.ArcaneEnergy;
        UserGameDataCache.UserPower.ArcaneEnergyRegenerationRate += source.ArcaneEnergyRegenerationRate;
        UserGameDataCache.UserPower.DamageToDifferentFactionRate += source.DamageToDifferentFactionRate;
        UserGameDataCache.UserPower.ResistanceToDifferentFactionRate += source.ResistanceToDifferentFactionRate;
        UserGameDataCache.UserPower.DamageToSameFactionRate += source.DamageToSameFactionRate;
        UserGameDataCache.UserPower.ResistanceToSameFactionRate += source.ResistanceToSameFactionRate;
        UserGameDataCache.UserPower.NormalDamageRate += source.NormalDamageRate;
        UserGameDataCache.UserPower.NormalResistanceRate += source.NormalResistanceRate;
        UserGameDataCache.UserPower.SkillDamageRate += source.SkillDamageRate;
        UserGameDataCache.UserPower.SkillResistanceRate += source.SkillResistanceRate;

        UserGameDataCache.UserPower.PercentAllHealth += source.PercentAllHealth;
        UserGameDataCache.UserPower.PercentAllPhysicalAttack += source.PercentAllPhysicalAttack;
        UserGameDataCache.UserPower.PercentAllPhysicalDefense += source.PercentAllPhysicalDefense;
        UserGameDataCache.UserPower.PercentAllMagicalAttack += source.PercentAllMagicalAttack;
        UserGameDataCache.UserPower.PercentAllMagicalDefense += source.PercentAllMagicalDefense;
        UserGameDataCache.UserPower.PercentAllChemicalAttack += source.PercentAllChemicalAttack;
        UserGameDataCache.UserPower.PercentAllChemicalDefense += source.PercentAllChemicalDefense;
        UserGameDataCache.UserPower.PercentAllAtomicAttack += source.PercentAllAtomicAttack;
        UserGameDataCache.UserPower.PercentAllAtomicDefense += source.PercentAllAtomicDefense;
        UserGameDataCache.UserPower.PercentAllMentalAttack += source.PercentAllMentalAttack;
        UserGameDataCache.UserPower.PercentAllMentalDefense += source.PercentAllMentalDefense;
    }
}
