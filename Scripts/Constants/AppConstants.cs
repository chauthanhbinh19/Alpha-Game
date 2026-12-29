using System.Collections.Generic;
using System.Collections.ObjectModel;
using OpenCover.Framework.Model;
using UnityEditor.PackageManager;
public static class AppConstants
{
    public static class Auth
    {
        public const int USERNAME_MIN_LENGTH = 3;
        public const int USERNAME_MAX_LENGTH = 20;
        public const int PASSWORD_MIN_LENGTH = 8;
        public const int PASSWORD_MAX_LENGTH = 32;
    }
    public static class Setting
    {
        public const string RESOLUTION = "Graphic.Resolution";
        public const string TEXTURE = "Graphic.Texture";
        public const string DAMAGE_FLYTEXT = "Graphic.DamageFlytext";
        public const string IN_GAME_CINEMATIC = "Graphic.InGameCinematic";
        public const string MUSIC = "Sound.Music";
        public const string SFX = "Sound.SFX";
        public const string VOICE = "Sound.Voice";
        public const string LANGUAGE = "Language";
    }
    public static class StatFields
    {
        public const string ID = "Id";
        public const string NAME = "Name";
        public const string RARE = "Rare";
        public const string TYPE = "Type";
        public const string STAR = "Star";
        public const string LEVEL = "Level";
        public const string IMAGE = "Image";
        public const string QUANTITY = "Quantity";
        public const string BLOCK = "Block";
        public const string STATUS = "Status";
        public const string EXPERIMENT = "Experiment";
        public const string MULTIPLIER = "Multiplier";
        public const string POWER = "Power";
        public const string HEALTH = "Health";
        public const string PHYSICAL_ATTACK = "PhysicalAttack";
        public const string PHYSICAL_DEFENSE = "PhysicalDefense";
        public const string MAGICAL_ATTACK = "MagicalAttack";
        public const string MAGICAL_DEFENSE = "MagicalDefense";
        public const string CHEMICAL_ATTACK = "ChemicalAttack";
        public const string CHEMICAL_DEFENSE = "ChemicalDefense";
        public const string ATOMIC_ATTACK = "AtomicAttack";
        public const string ATOMIC_DEFENSE = "AtomicDefense";
        public const string MENTAL_ATTACK = "MentalAttack";
        public const string MENTAL_DEFENSE = "MentalDefense";
        public const string SPEED = "Speed";
        public const string CRITICAL_DAMAGE_RATE = "CriticalDamageRate";
        public const string CRITICAL_RATE = "CriticalRate";
        public const string CRITICAL_RESISTANCE_RATE = "CriticalResistanceRate";
        public const string IGNORE_CRITICAL_RATE = "IgnoreCriticalRate";
        public const string PENETRATION_RATE = "PenetrationRate";
        public const string PENETRATION_RESISTANCE_RATE = "PenetrationResistanceRate";
        public const string EVASION_RATE = "EvasionRate";
        public const string DAMAGE_ABSORPTION_RATE = "DamageAbsorptionRate";
        public const string IGNORE_DAMAGE_ABSORPTION_RATE = "IgnoreDamageAbsorptionRate";
        public const string ABSORBED_DAMAGE_RATE = "AbsorbedDamageRate";
        public const string VITALITY_REGENERATION_RATE = "VitalityRegenerationRate";
        public const string VITALITY_REGENERATION_RESISTANCE_RATE = "VitalityRegenerationResistanceRate";
        public const string ACCURACY_RATE = "AccuracyRate";
        public const string LIFE_STEAL_RATE = "LifestealRate";
        public const string SPIRIT_ENERGY = "SpiritEnergy";
        public const string SPIRIT_ENERGY_REGENERATION_RATE = "SpiritEnergyRegenerationRate";
        public const string VITAL_ENERGY = "VitalEnergy";
        public const string VITAL_ENERGY_REGENERATION_RATE = "VitalEnergyRegenerationRate";
        public const string ARCANE_ENERGY = "ArcaneEnergy";
        public const string ARCANE_ENERGY_REGENERATION_RATE = "ArcaneEnergyRegenerationRate";
        public const string SHIELD_STRENGTH = "ShieldStrength";
        public const string TENACITY = "Tenacity";
        public const string RESISTANCE_RATE = "ResistanceRate";
        public const string COMBO_RATE = "ComboRate";
        public const string IGNORE_COMBO_RATE = "IgnoreComboRate";
        public const string COMBO_DAMAGE_RATE = "ComboDamageRate";
        public const string COMBO_RESISTANCE_RATE = "ComboResistanceRate";
        public const string STUN_RATE = "StunRate";
        public const string IGNORE_STUN_RATE = "IgnoreStunRate";
        public const string REFLECTION_RATE = "ReflectionRate";
        public const string IGNORE_REFLECTION_RATE = "IgnoreReflectionRate";
        public const string REFLECTION_DAMAGE_RATE = "ReflectionDamageRate";
        public const string REFLECTION_RESISTANCE_RATE = "ReflectionResistanceRate";
        public const string DAMAGE_TO_DIFFERENT_FACTION_RATE = "DamageToDifferentFactionRate";
        public const string RESISTANCE_TO_DIFFERENT_FACTION_RATE = "ResistanceToDifferentFactionRate";
        public const string DAMAGE_TO_SAME_FACTION_RATE = "DamageToSameFactionRate";
        public const string RESISTANCE_TO_SAME_FACTION_RATE = "ResistanceToSameFactionRate";
        public const string NORMAL_DAMAGE_RATE = "NormalDamageRate";
        public const string NORMAL_RESISTANCE_RATE = "NormalResistanceRate";
        public const string SKILL_DAMAGE_RATE = "SkillDamageRate";
        public const string SKILL_RESISTANCE_RATE = "SkillResistanceRate";
        public const string PERCENT_ALL_HEALTH = "PercentAllHealth";
        public const string PERCENT_ALL_PHYSICAL_ATTACK = "PercentAllPhysicalAttack";
        public const string PERCENT_ALL_PHYSICAL_DEFENSE = "PercentAllPhysicalDefense";
        public const string PERCENT_ALL_MAGICAL_ATTACK = "PercentAllMagicalAttack";
        public const string PERCENT_ALL_MAGICAL_DEFENSE = "PercentAllMagicalDefense";
        public const string PERCENT_ALL_CHEMICAL_ATTACK = "PercentAllChemicalAttack";
        public const string PERCENT_ALL_CHEMICAL_DEFENSE = "PercentAllChemicalDefense";
        public const string PERCENT_ALL_ATOMIC_ATTACK = "PercentAllAtomicAttack";
        public const string PERCENT_ALL_ATOMIC_DEFENSE = "PercentAllAtomicDefense";
        public const string PERCENT_ALL_MENTAL_ATTACK = "PercentAllMentalAttack";
        public const string PERCENT_ALL_MENTAL_DEFENSE = "PercentAllMentalDefense";
        public const string DESCRIPTION = "Description";
    }
    public static class Stats
    {
        public class CodeName
        {
            public const string BASE_ANIME = "base_anime";
            public const string BASE_ARCHIVE = "base_archive";
            public const string BASE_HICA = "base_hica";
            public const string BASE_HICB = "base_hicb";
            public const string BASE_HIDC = "base_hidc";
            public const string BASE_HIEN = "base_hien";
            public const string BASE_HIHN = "base_hihn";
            public const string BASE_HIIN = "base_hiin";
            public const string BASE_HIRN = "base_hirn";
            public const string BASE_HISN = "base_hisn";
            public const string BASE_HITN = "base_hitn";
            public const string BASE_SSWN = "base_sswn";
            public const string BASE_RESEARCH = "base_research";
            public const string BASE_SCIENCE_FICTION = "base_science_fiction";
            public const string BASE_UNIVERSE = "base_universe";
            public const string BASE_COSMIC_IMPRINT = "base_cosmic_imprint";
            public const string BASE_PRIMORDIAL_IMPRINT = "base_primordial_imprint";
            public const string BASE_PATH_OF_LORD_IMPRINT = "base_path_of_lord_imprint";
            public const string BASE_REALM = "base_realm";
        }
    }
    public static class Target
    {
        public const string SELF = "SELF";
        public const string ENEMY = "ENEMY";
        public const string ALLY = "ALLY";
        public const string CASTER = "CASTER";
        public const string PATTERN_MAIN = "PATTERN_MAIN";
        public const string PATTERN_ALL = "PATTERN_ALL";
        public const string PATTERN_SPLASH = "PATTERN_SPLASH";
    }
    public static class SkillType
    {
        public const string DAMAGE = "DAMAGE";
        public const string HEAL = "HEAL";
        public const string BUFF = "BUFF";
        public const string DEBUFF = "DEBUFF";
        public const string SUMMON = "SUMMON";
        public const string CONTROL = "CONTROL";
        public const string CLEANSE = "CLEANSE";
    }
    public static class EffectProperty
    {
        public const string HEALTH = "HEALTH"; // Lượng máu hiện tại hoặc tối đa của nhân vật
        public const string PHYSICAL_ATTACK = "PHYSICAL_ATTACK"; // Sức tấn công vật lý
        public const string PHYSICAL_DEFENSE = "PHYSICAL_DEFENSE"; // Khả năng phòng thủ vật lý
        public const string MAGICAL_ATTACK = "MAGICAL_ATTACK"; // Sức tấn công phép thuật
        public const string MAGICAL_DEFENSE = "MAGICAL_DEFENSE"; // Khả năng phòng thủ phép thuật
        public const string CHEMICAL_ATTACK = "CHEMICAL_ATTACK"; // Sức tấn công hóa học
        public const string CHEMICAL_DEFENSE = "CHEMICAL_DEFENSE"; // Khả năng phòng thủ hóa học
        public const string ATOMIC_ATTACK = "ATOMIC_ATTACK"; // Sức tấn công nguyên tử
        public const string ATOMIC_DEFENSE = "ATOMIC_DEFENSE"; // Khả năng phòng thủ nguyên tử
        public const string MENTAL_ATTACK = "MENTAL_ATTACK"; // Sức tấn công tinh thần
        public const string MENTAL_DEFENSE = "MENTAL_DEFENSE"; // Khả năng phòng thủ tinh thần
        public const string SPEED = "SPEED"; // Tốc độ hành động hoặc di chuyển
        public const string CRITICAL_DAMAGE_RATE = "CRITICAL_DAMAGE_RATE"; // Tỷ lệ sát thương bạo kích
        public const string CRITICAL_RATE = "CRITICAL_RATE"; // Tỷ lệ ra đòn bạo kích
        public const string CRITICAL_RESISTANCE_RATE = "CRITICAL_RESISTANCE_RATE"; // Tỷ lệ kháng bạo kích
        public const string IGNORE_CRITICAL_RATE = "IGNORE_CRITICAL_RATE"; // Tỷ lệ bỏ qua kháng bạo kích
        public const string PENETRATION_RATE = "PENETRATION_RATE"; // Tỷ lệ xuyên giáp hoặc xuyên kháng
        public const string PENETRATION_RESISTANCE_RATE = "PENETRATION_RESISTANCE_RATE"; // Tỷ lệ kháng xuyên giáp hoặc xuyên kháng
        public const string EVASION_RATE = "EVASION_RATE"; // Tỷ lệ né tránh
        public const string DAMAGE_ABSORPTION_RATE = "DAMAGE_ABSORPTION_RATE"; // Tỷ lệ hấp thụ sát thương
        public const string IGNORE_DAMAGE_ABSORPTION_RATE = "IGNORE_DAMAGE_ABSORPTION_RATE"; // Tỷ lệ bỏ qua hấp thụ sát thương
        public const string ABSORBED_DAMAGE_RATE = "ABSORBED_DAMAGE_RATE"; // Tỷ lệ sát thương đã hấp thụ
        public const string VITALITY_REGENERATION_RATE = "VITALITY_REGENERATION_RATE"; // Tỷ lệ hồi phục sinh lực
        public const string VITALITY_REGENERATION_RESISTANCE_RATE = "VITALITY_REGENERATION_RESISTANCE_RATE"; // Tỷ lệ kháng hồi phục sinh lực
        public const string ACCURACY_RATE = "ACCURACY_RATE"; // Tỷ lệ chính xác
        public const string LIFESTEAL_RATE = "LIFESTEAL_RATE"; // Tỷ lệ hút máu
        public const string VITAL_ENERGY = "VITAL_ENERGY"; // Năng lượng sinh lực
        public const string VITAL_ENERGY_REGENERATION_RATE = "VITAL_ENERGY_REGENERATION_RATE"; // Tỷ lệ hồi năng lượng sinh lực
        public const string SPIRIT_ENERGY = "SPIRIT_ENERGY"; // Năng lượng tinh thần
        public const string SPIRIT_ENERGY_REGENERATION_RATE = "SPIRIT_ENERGY_REGENERATION_RATE"; // Tỷ lệ hồi năng lượng tinh thần
        public const string ARCANE_ENERGY = "ARCANE_ENERGY"; // Năng lượng phép thuật
        public const string ARCANE_ENERGY_REGENERATION_RATE = "ARCANE_ENERGY_REGENERATION_RATE"; // Tỷ lệ hồi năng lượng phép thuật
        public const string SHIELD_STRENGTH = "SHIELD_STRENGTH"; // Sức mạnh lá chắn
        public const string TENACITY = "TENACITY"; // Chỉ số kiên cường hoặc giảm thời gian hiệu ứng bất lợi
        public const string RESISTANCE_RATE = "RESISTANCE_RATE"; // Tỷ lệ kháng tất cả loại sát thương hoặc hiệu ứng
        public const string COMBO_RATE = "COMBO_RATE"; // Tỷ lệ kích hoạt đòn liên hoàn
        public const string IGNORE_COMBO_RATE = "IGNORE_COMBO_RATE"; // Tỷ lệ bỏ qua khả năng combo của đối thủ
        public const string COMBO_DAMAGE_RATE = "COMBO_DAMAGE_RATE"; // Tỷ lệ sát thương từ đòn combo
        public const string COMBO_RESISTANCE_RATE = "COMBO_RESISTANCE_RATE"; // Tỷ lệ kháng sát thương combo
        public const string STUN_RATE = "STUN_RATE"; // Tỷ lệ gây choáng
        public const string IGNORE_STUN_RATE = "IGNORE_STUN_RATE"; // Tỷ lệ bỏ qua kháng choáng
        public const string REFLECTION_RATE = "REFLECTION_RATE"; // Tỷ lệ phản đòn hoặc phản sát thương
        public const string IGNORE_REFLECTION_RATE = "IGNORE_REFLECTION_RATE"; // Tỷ lệ bỏ qua khả năng phản đòn của đối thủ
        public const string REFLECTION_DAMAGE_RATE = "REFLECTION_DAMAGE_RATE"; // Tỷ lệ sát thương phản lại
        public const string REFLECTION_RESISTANCE_RATE = "REFLECTION_RESISTANCE_RATE"; // Tỷ lệ kháng sát thương phản lại
        public const string DAMAGE_TO_DIFFERENT_FACTION_RATE = "DAMAGE_TO_DIFFERENT_FACTION_RATE"; // Tỷ lệ sát thương gây lên phe khác
        public const string RESISTANCE_TO_DIFFERENT_FACTION_RATE = "RESISTANCE_TO_DIFFERENT_FACTION_RATE"; // Tỷ lệ kháng sát thương từ phe khác
        public const string DAMAGE_TO_SAME_FACTION_RATE = "DAMAGE_TO_SAME_FACTION_RATE"; // Tỷ lệ sát thương gây lên cùng phe
        public const string RESISTANCE_TO_SAME_FACTION_RATE = "RESISTANCE_TO_SAME_FACTION_RATE"; // Tỷ lệ kháng sát thương từ cùng phe
        public const string NORMAL_DAMAGE_RATE = "NORMAL_DAMAGE_RATE"; // Tỷ lệ sát thương từ đòn đánh thường
        public const string NORMAL_RESISTANCE_RATE = "NORMAL_RESISTANCE_RATE"; // Tỷ lệ kháng sát thương từ đòn đánh thường
        public const string SKILL_DAMAGE_RATE = "SKILL_DAMAGE_RATE"; // Tỷ lệ sát thương từ kỹ năng
        public const string SKILL_RESISTANCE_RATE = "SKILL_RESISTANCE_RATE"; // Tỷ lệ kháng sát thương từ kỹ năng
        public const string CONTROL_STATE = "CONTROL_STATE"; // Trạng thái khống chế hành động của nhân vật
        public const string PHYSICAL = "PHYSICAL";
        public const string MAGICAL = "MAGICAL";
        public const string CHEMICAL = "CHEMICAL";
        public const string ATOMIC = "ATOMIC";
        public const string MENTAL = "MENTAL";
        public static readonly List<string> AllProperties = new List<string>
        {
            HEALTH, PHYSICAL_ATTACK, PHYSICAL_DEFENSE, MAGICAL_ATTACK, MAGICAL_DEFENSE,
            CHEMICAL_ATTACK, CHEMICAL_DEFENSE, ATOMIC_ATTACK, ATOMIC_DEFENSE,
            MENTAL_ATTACK, MENTAL_DEFENSE, SPEED, CRITICAL_DAMAGE_RATE, CRITICAL_RATE,
            CRITICAL_RESISTANCE_RATE, IGNORE_CRITICAL_RATE, PENETRATION_RATE,
            PENETRATION_RESISTANCE_RATE, EVASION_RATE, DAMAGE_ABSORPTION_RATE,
            IGNORE_DAMAGE_ABSORPTION_RATE, ABSORBED_DAMAGE_RATE, VITALITY_REGENERATION_RATE,
            VITALITY_REGENERATION_RESISTANCE_RATE, ACCURACY_RATE, LIFESTEAL_RATE, VITAL_ENERGY,
            VITAL_ENERGY_REGENERATION_RATE, SPIRIT_ENERGY, SPIRIT_ENERGY_REGENERATION_RATE, ARCANE_ENERGY,
            ARCANE_ENERGY_REGENERATION_RATE, SHIELD_STRENGTH, TENACITY, RESISTANCE_RATE,
            COMBO_RATE, IGNORE_COMBO_RATE, COMBO_DAMAGE_RATE, COMBO_RESISTANCE_RATE,
            STUN_RATE, IGNORE_STUN_RATE, REFLECTION_RATE, IGNORE_REFLECTION_RATE,
            REFLECTION_DAMAGE_RATE, REFLECTION_RESISTANCE_RATE, DAMAGE_TO_DIFFERENT_FACTION_RATE,
            RESISTANCE_TO_DIFFERENT_FACTION_RATE, DAMAGE_TO_SAME_FACTION_RATE,
            RESISTANCE_TO_SAME_FACTION_RATE, NORMAL_DAMAGE_RATE, NORMAL_RESISTANCE_RATE,
            SKILL_DAMAGE_RATE, SKILL_RESISTANCE_RATE,
            PHYSICAL, MAGICAL, CHEMICAL, ATOMIC, MENTAL, CONTROL_STATE
        };
    }
    public static class EffectType
    {
        public const string DAMAGE_OVER_TIME = "DAMAGE_OVER_TIME";
    }
    public static class EffectAction
    {
        public const string INCREASE = "INCREASE";
        public const string DECREASE = "DECREASE";
        public const string RESTORE = "RESTORE";
        public const string LOCK = "LOCK";
        public const string BREAK = "BREAK";
        public const string CONVERT = "CONVERT";
        public const string PREVENT = "PREVENT";
        public const string SET = "SET";
        public const string IMMUNITY = "IMMUNITY";
        public const string STEAL = "STEAL";
        public const string COPY = "COPY";
        public const string TRANSFER = "TRANSFER";
        public const string REVERSE = "REVERSE";
        public const string REFLECT = "REFLECT";
        public const string APPLY = "APPLY";
        public const string REMOVE = "REMOVE";
        public const string EXTEND = "EXTEND";
        public const string SHORTEN = "SHORTEN";
        public const string LIMIT_ACTION = "LIMIT_ACTION";
        public const string DAMAGE = "DAMAGE";
        public const string HEAL = "HEAL";
    }
    public static class EffectPropertyAction
    {
        public const string PERCENTAGE = "Percentage";
        public const string FLAT = "FLAT";
    }
    public static class TriggerCondition
    {
        public const string ON_BATTLE_START = "ON_BATTLE_START";
        public const string ON_TURN_START = "ON_TURN_START";
        public const string ON_ATTACK = "ON_ATTACK";
        public const string ON_HIT = "ON_HIT";
        public const string ON_CRIT = "ON_CRIT";
        public const string ON_MISS = "ON_MISS";
        public const string ON_BE_ATTACKED = "ON_BE_ATTACKED";
        public const string ON_BE_HIT = "ON_BE_HIT";
        public const string ON_DODGE = "ON_DODGE";
        public const string ON_BLOCK = "ON_BLOCK";
        public const string ON_BE_CRIT = "ON_BE_CRIT";
        public const string ON_KILL = "ON_KILL";
        public const string ON_DEATH = "ON_DEATH";
        public const string ON_REVIVE = "ON_REVIVE";
        public const string ON_HEAL = "ON_HEAL";
        public const string ON_BE_HEALED = "ON_BE_HEALED";
        public const string ON_BUFF_GAIN = "ON_BUFF_GAIN";
        public const string ON_BUFF_REMOVE = "ON_BUFF_REMOVE";
        public const string ON_DEBUFF_GAIN = "ON_DEBUFF_GAIN";
        public const string ON_DEBUFF_REMOVE = "ON_DEBUFF_REMOVE";
    }
    public static class Trading
    {
        public const string SPECIFIC_TO_SPECIFIC = "SPECIFIC_TO_SPECIFIC";
        public const string SPECIFIC_TO_GENERAL = "SPECIFIC_TO_GENERAL";
        public const string GENERAL_TO_SPECIFIC = "SPECIFIC_TO_SPECIFIC";
        public const string GENERAL_TO_GENERAL = "GENERAL_TO_GENERAL";
        public static class CodeName
        {

        }
    }
    public static class Rare
    {
        public const string NONE = "None";
        public const string ALL = "All";
        public const string SR = "SR";
        public const string SSR = "SSR";
        public const string UR = "UR";
        public const string UR_PLUS = "UR_Plus";
        public const string LG = "LG";
        public const string LG_PLUS = "LG_Plus";
        public const string MR = "MR";
        public const string MR_PLUS = "MR_Plus";
        public const string SP = "SP";
        public const string SP_PLUS = "SP_Plus";
        public const string SSP = "SSP";
        public const string SSP_PLUS = "SSP_Plus";
        public const string SRP = "SRP";
        public const string SRP_PLUS = "SRP_Plus";
        public const string SUP = "SUP";
        public const string SUP_PLUS = "SUP_Plus";
        public const string SLG = "SLG";
        public const string SLG_PLUS = "SLG_Plus";
    }
    public static class Type
    {
        public const string ALL = "All";
        public static class CardHeroes
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardHeroTypes = new()
        {
            CardHeroes.ADAMAS,
            CardHeroes.AVIAN,
            CardHeroes.BARBARIAN,
            CardHeroes.CYLLORAN,
            CardHeroes.DREIZEN,
            CardHeroes.ETRIGON,
            CardHeroes.FIRIMIR,
            CardHeroes.GENNESIS,
            CardHeroes.HECARUS,
            CardHeroes.ILLONIMA,
            CardHeroes.JAGUAR,
            CardHeroes.KRYPTONIAN,
            CardHeroes.LAMANIA,
            CardHeroes.MARVERICK,
            CardHeroes.NEMESIS,
            CardHeroes.ONYX,
            CardHeroes.PALLADIAN,
            CardHeroes.QUASAR,
            CardHeroes.RIVERVEN,
            CardHeroes.STARROIAN,
            CardHeroes.TERAC,
            CardHeroes.URIUS,
            CardHeroes.VRIL,
            CardHeroes.WYVERN,
            CardHeroes.XANTHERA,
            CardHeroes.YORNATH,
            CardHeroes.ZERATH
        };
        public static class CardCaptains
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardCaptainTypes = new()
        {
            CardCaptains.ADAMAS,
            CardCaptains.AVIAN,
            CardCaptains.BARBARIAN,
            CardCaptains.CYLLORAN,
            CardCaptains.DREIZEN,
            CardCaptains.ETRIGON,
            CardCaptains.FIRIMIR,
            CardCaptains.GENNESIS,
            CardCaptains.HECARUS,
            CardCaptains.ILLONIMA,
            CardCaptains.JAGUAR,
            CardCaptains.KRYPTONIAN,
            CardCaptains.LAMANIA,
            CardCaptains.MARVERICK,
            CardCaptains.NEMESIS,
            CardCaptains.ONYX,
            CardCaptains.PALLADIAN,
            CardCaptains.QUASAR,
            CardCaptains.RIVERVEN,
            CardCaptains.STARROIAN,
            CardCaptains.TERAC,
            CardCaptains.URIUS,
            CardCaptains.VRIL,
            CardCaptains.WYVERN,
            CardCaptains.XANTHERA,
            CardCaptains.YORNATH,
            CardCaptains.ZERATH
        };
        public static class CardColonels
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardColonelTypes = new()
        {
            CardColonels.ADAMAS,
            CardColonels.AVIAN,
            CardColonels.BARBARIAN,
            CardColonels.CYLLORAN,
            CardColonels.DREIZEN,
            CardColonels.ETRIGON,
            CardColonels.FIRIMIR,
            CardColonels.GENNESIS,
            CardColonels.HECARUS,
            CardColonels.ILLONIMA,
            CardColonels.JAGUAR,
            CardColonels.KRYPTONIAN,
            CardColonels.LAMANIA,
            CardColonels.MARVERICK,
            CardColonels.NEMESIS,
            CardColonels.ONYX,
            CardColonels.PALLADIAN,
            CardColonels.QUASAR,
            CardColonels.RIVERVEN,
            CardColonels.STARROIAN,
            CardColonels.TERAC,
            CardColonels.URIUS,
            CardColonels.VRIL,
            CardColonels.WYVERN,
            CardColonels.XANTHERA,
            CardColonels.YORNATH,
            CardColonels.ZERATH
        };
        public static class CardGenerals
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardGeneralTypes = new()
        {
            CardGenerals.ADAMAS,
            CardGenerals.AVIAN,
            CardGenerals.BARBARIAN,
            CardGenerals.CYLLORAN,
            CardGenerals.DREIZEN,
            CardGenerals.ETRIGON,
            CardGenerals.FIRIMIR,
            CardGenerals.GENNESIS,
            CardGenerals.HECARUS,
            CardGenerals.ILLONIMA,
            CardGenerals.JAGUAR,
            CardGenerals.KRYPTONIAN,
            CardGenerals.LAMANIA,
            CardGenerals.MARVERICK,
            CardGenerals.NEMESIS,
            CardGenerals.ONYX,
            CardGenerals.PALLADIAN,
            CardGenerals.QUASAR,
            CardGenerals.RIVERVEN,
            CardGenerals.STARROIAN,
            CardGenerals.TERAC,
            CardGenerals.URIUS,
            CardGenerals.VRIL,
            CardGenerals.WYVERN,
            CardGenerals.XANTHERA,
            CardGenerals.YORNATH,
            CardGenerals.ZERATH
        };
        public static class CardAdmirals
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardAdmiralTypes = new()
        {
            CardAdmirals.ADAMAS,
            CardAdmirals.AVIAN,
            CardAdmirals.BARBARIAN,
            CardAdmirals.CYLLORAN,
            CardAdmirals.DREIZEN,
            CardAdmirals.ETRIGON,
            CardAdmirals.FIRIMIR,
            CardAdmirals.GENNESIS,
            CardAdmirals.HECARUS,
            CardAdmirals.ILLONIMA,
            CardAdmirals.JAGUAR,
            CardAdmirals.KRYPTONIAN,
            CardAdmirals.LAMANIA,
            CardAdmirals.MARVERICK,
            CardAdmirals.NEMESIS,
            CardAdmirals.ONYX,
            CardAdmirals.PALLADIAN,
            CardAdmirals.QUASAR,
            CardAdmirals.RIVERVEN,
            CardAdmirals.STARROIAN,
            CardAdmirals.TERAC,
            CardAdmirals.URIUS,
            CardAdmirals.VRIL,
            CardAdmirals.WYVERN,
            CardAdmirals.XANTHERA,
            CardAdmirals.YORNATH,
            CardAdmirals.ZERATH
        };
        public static class CardMilitaries
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardMilitaryTypes = new()
        {
            CardMilitaries.ADAMAS,
            CardMilitaries.AVIAN,
            CardMilitaries.BARBARIAN,
            CardMilitaries.CYLLORAN,
            CardMilitaries.DREIZEN,
            CardMilitaries.ETRIGON,
            CardMilitaries.FIRIMIR,
            CardMilitaries.GENNESIS,
            CardMilitaries.HECARUS,
            CardMilitaries.ILLONIMA,
            CardMilitaries.JAGUAR,
            CardMilitaries.KRYPTONIAN,
            CardMilitaries.LAMANIA,
            CardMilitaries.MARVERICK,
            CardMilitaries.NEMESIS,
            CardMilitaries.ONYX,
            CardMilitaries.PALLADIAN,
            CardMilitaries.QUASAR,
            CardMilitaries.RIVERVEN,
            CardMilitaries.STARROIAN,
            CardMilitaries.TERAC,
            CardMilitaries.URIUS,
            CardMilitaries.VRIL,
            CardMilitaries.WYVERN,
            CardMilitaries.XANTHERA,
            CardMilitaries.YORNATH,
            CardMilitaries.ZERATH
        };
        public static class CardMonsters
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardMonsterTypes = new()
        {
            CardMonsters.ADAMAS,
            CardMonsters.AVIAN,
            CardMonsters.BARBARIAN,
            CardMonsters.CYLLORAN,
            CardMonsters.DREIZEN,
            CardMonsters.ETRIGON,
            CardMonsters.FIRIMIR,
            CardMonsters.GENNESIS,
            CardMonsters.HECARUS,
            CardMonsters.ILLONIMA,
            CardMonsters.JAGUAR,
            CardMonsters.KRYPTONIAN,
            CardMonsters.LAMANIA,
            CardMonsters.MARVERICK,
            CardMonsters.NEMESIS,
            CardMonsters.ONYX,
            CardMonsters.PALLADIAN,
            CardMonsters.QUASAR,
            CardMonsters.RIVERVEN,
            CardMonsters.STARROIAN,
            CardMonsters.TERAC,
            CardMonsters.URIUS,
            CardMonsters.VRIL,
            CardMonsters.WYVERN,
            CardMonsters.XANTHERA,
            CardMonsters.YORNATH,
            CardMonsters.ZERATH
        };
        public static class CardSpells
        {
            public const string ATTACK = "Attack";
            public const string COMBAT = "Combat";
            public const string DECREASE = "Decrease";
            public const string DEFENCE = "Defence";
            public const string ENVIRONMENT = "Environment";
            public const string EQUIPMENT = "Equipment";
            public const string FUSION = "Fusion";
            public const string INCREASE = "Increase";
            public const string REBORN = "Reborn";
            public const string SUMMON = "Summon";
            public const string TEAM = "Team";
            public const string ULTIMATE_DECREASE = "Ultimate_Decrease";
            public const string ULTIMATE_ENVIRONMENT = "Ultimate_Environment";
            public const string ULTIMATE_INCREASE = "Ultimate_Increase";
        }
        public static readonly List<string> AllCardSpellTypes = new()
        {
            CardHeroes.ADAMAS,
            CardHeroes.AVIAN,
            CardHeroes.BARBARIAN,
            CardHeroes.CYLLORAN,
            CardHeroes.DREIZEN,
            CardHeroes.ETRIGON,
            CardHeroes.FIRIMIR,
            CardHeroes.GENNESIS,
            CardHeroes.HECARUS,
            CardHeroes.ILLONIMA,
            CardHeroes.JAGUAR,
            CardHeroes.KRYPTONIAN,
            CardHeroes.LAMANIA,
            CardHeroes.MARVERICK,
            CardHeroes.NEMESIS,
            CardHeroes.ONYX,
            CardHeroes.PALLADIAN,
            CardHeroes.QUASAR,
            CardHeroes.RIVERVEN,
            CardHeroes.STARROIAN,
            CardHeroes.TERAC,
            CardHeroes.URIUS,
            CardHeroes.VRIL,
            CardHeroes.WYVERN,
            CardHeroes.XANTHERA,
            CardHeroes.YORNATH,
            CardHeroes.ZERATH
        };
        public static class CardSoldiers
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCardSoldierTypes = new()
        {
            CardSoldiers.ADAMAS,
            CardSoldiers.AVIAN,
            CardSoldiers.BARBARIAN,
            CardSoldiers.CYLLORAN,
            CardSoldiers.DREIZEN,
            CardSoldiers.ETRIGON,
            CardSoldiers.FIRIMIR,
            CardSoldiers.GENNESIS,
            CardSoldiers.HECARUS,
            CardSoldiers.ILLONIMA,
            CardSoldiers.JAGUAR,
            CardSoldiers.KRYPTONIAN,
            CardSoldiers.LAMANIA,
            CardSoldiers.MARVERICK,
            CardSoldiers.NEMESIS,
            CardSoldiers.ONYX,
            CardSoldiers.PALLADIAN,
            CardSoldiers.QUASAR,
            CardSoldiers.RIVERVEN,
            CardSoldiers.STARROIAN,
            CardSoldiers.TERAC,
            CardSoldiers.URIUS,
            CardSoldiers.VRIL,
            CardSoldiers.WYVERN,
            CardSoldiers.XANTHERA,
            CardSoldiers.YORNATH,
            CardSoldiers.ZERATH
        };
        public static class Books
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllBookTypes = new()
        {
            Books.ADAMAS,
            Books.AVIAN,
            Books.BARBARIAN,
            Books.CYLLORAN,
            Books.DREIZEN,
            Books.ETRIGON,
            Books.FIRIMIR,
            Books.GENNESIS,
            Books.HECARUS,
            Books.ILLONIMA,
            Books.JAGUAR,
            Books.KRYPTONIAN,
            Books.LAMANIA,
            Books.MARVERICK,
            Books.NEMESIS,
            Books.ONYX,
            Books.PALLADIAN,
            Books.QUASAR,
            Books.RIVERVEN,
            Books.STARROIAN,
            Books.TERAC,
            Books.URIUS,
            Books.VRIL,
            Books.WYVERN,
            Books.XANTHERA,
            Books.YORNATH,
            Books.ZERATH
        };
        public static class CollaborationEquipments
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllCollaborationEquipmentTypes = new()
        {
            CollaborationEquipments.ADAMAS,
            CollaborationEquipments.AVIAN,
            CollaborationEquipments.BARBARIAN,
            CollaborationEquipments.CYLLORAN,
            CollaborationEquipments.DREIZEN,
            CollaborationEquipments.ETRIGON,
            CollaborationEquipments.FIRIMIR,
            CollaborationEquipments.GENNESIS,
            CollaborationEquipments.HECARUS,
            CollaborationEquipments.ILLONIMA,
            CollaborationEquipments.JAGUAR,
            CollaborationEquipments.KRYPTONIAN,
            CollaborationEquipments.LAMANIA,
            CollaborationEquipments.MARVERICK,
            CollaborationEquipments.NEMESIS,
            CollaborationEquipments.ONYX,
            CollaborationEquipments.PALLADIAN,
            CollaborationEquipments.QUASAR,
            CollaborationEquipments.RIVERVEN,
            CollaborationEquipments.STARROIAN,
            CollaborationEquipments.TERAC,
            CollaborationEquipments.URIUS,
            CollaborationEquipments.VRIL,
            // CollaborationEquipments.WYVERN,
            // CollaborationEquipments.XANTHERA,
            // CollaborationEquipments.YORNATH,
            // CollaborationEquipments.ZERATH
        };
        public static class Equipments
        {
            public const string AMNITUS = "Amnitus_Equipment";
            public const string ANGELIS = "Angelis_Equipment";
            public const string BELLION = "Bellion_Equipment";
            public const string BENZAMIN = "Benzamin_Equipment";
            public const string CELESTIAL = "Celestial_Equipment";
            public const string CEVERUS = "Ceverus_Equipment";
            public const string DELIUS = "Delius_Equipment";
            public const string DOMITIUS = "Domitius_Equipment";
            public const string EVERLYN = "Everlyn_Equipment";
            public const string EXTRA = "Extra_Equipment";
            public const string FAILTUS = "Faltus_Equipment";
            public const string FEALAN = "Fealan_Equipment";
            public const string GAMMA = "Gamma_Equipment";
            public const string GEM = "Gem_Equipment";
            public const string HAGORO = "Hagoro_Equipment";
            public const string HAKALITE = "Hakalite_Equipment";
            public const string IGNIS = "Ignis_Equipment";
            public const string IVITUS = "Ivitus_Equipment";
            public const string JORVAN = "Jorvan_Equipment";
            public const string JULLIAN = "Jullian_Equipment";
            public const string KARIS = "Karis_Equipment";
            public const string KARMUS = "Karmus_Equipment";
            public const string LOTUS = "Lotus_Equipment";
            public const string LUMINIUS = "Luminius_Equipment";
            public const string MACUS = "Macus_Equipment";
            public const string MORGANIS = "Morganis_Equipment";
            public const string NIMIGAZIN = "Nimigazin_Equipment";
            public const string NOVA = "Nova_Equipment";
            public const string OMONITUS = "Omonitus_Equipment";
            public const string OMEGA = "Omega_Equipment";
            public const string PARIUS = "Parius_Equipment";
            public const string PYROS = "Pyros_Equipment";
            public const string QIYANTUS = "Qiyantus_Equipment";
            public const string QUASAR = "Quasar_Equipment";
            public const string RAINBOW = "Rainbow_Equipment";
            public const string REDVENGER = "Redvenger_Equipment";
            public const string SOULS = "Souls_Equipment";
            public const string SYNCROHARON = "Syncroharon_Equipment";
            public const string TARIAN = "Tarian_Equipment";
            public const string TEYRIC = "Teyric_Equipment";
            public const string UNI = "Uni_Equipment";
            public const string ULTRION = "Ultrion_Equipment";
            public const string VARETHION = "Varethion_Equipment";
            public const string VELMIRA = "Velmira_Equipment";
            public const string WENLITHAR = "Wenlithar_Equipment";
            public const string WYRMORA = "Wyrmora_Equipment";
            public const string XALTHEON = "Xaltheon_Equipment";
            public const string XYRALIS = "Xyralis_Equipment";
            public const string YLORAN = "Yloran_Equipment";
            public const string YVARION = "Yvarion_Equipment";
            public const string ZODIAC = "Zodiac_Equipment";
            public const string ZEROX = "Zerox_Equipment";
        }
        public static readonly List<string> AllEquipmentTypes = new()
        {
            Equipments.AMNITUS,
            Equipments.ANGELIS,
            Equipments.BELLION,
            Equipments.BENZAMIN,
            Equipments.CELESTIAL,
            Equipments.CEVERUS,
            Equipments.DELIUS,
            Equipments.DOMITIUS,
            Equipments.EVERLYN,
            Equipments.EXTRA,
            Equipments.FAILTUS,
            Equipments.FEALAN,
            Equipments.GAMMA,
            Equipments.GEM,
            Equipments.HAGORO,
            Equipments.HAKALITE,
            Equipments.IGNIS,
            Equipments.IVITUS,
            Equipments.JORVAN,
            Equipments.JULLIAN,
            Equipments.KARIS,
            Equipments.KARMUS,
            Equipments.LOTUS,
            Equipments.LUMINIUS,
            Equipments.MACUS,
            Equipments.MORGANIS,
            Equipments.NIMIGAZIN,
            Equipments.NOVA,
            Equipments.OMONITUS,
            Equipments.OMEGA,
            Equipments.PARIUS,
            Equipments.PYROS,
            Equipments.QIYANTUS,
            Equipments.QUASAR,
            Equipments.RAINBOW,
            Equipments.REDVENGER,
            Equipments.SOULS,
            Equipments.SYNCROHARON,
            Equipments.TARIAN,
            Equipments.TEYRIC,
            Equipments.UNI,
            Equipments.ULTRION,
            Equipments.VARETHION,
            Equipments.VELMIRA,
            Equipments.WENLITHAR,
            Equipments.WYRMORA,
            Equipments.XALTHEON,
            Equipments.XYRALIS,
            Equipments.YLORAN,
            Equipments.YVARION,
            Equipments.ZODIAC,
            Equipments.ZEROX
        };
        public static class Pets
        {
            public const string EPIC_PET = "Epic_Pet";
            public const string LEGENDARY_DRAGON = "Legendary_Dragon";
            public const string MECHA_ROBOT = "Mecha_Robot";
            public const string NARUTO_BIJUU = "Naruto_Bijuu";
            public const string NARUTO_SUSANOO = "Naruto_Susanoo";
            public const string ONE_PIECE_SHIP = "One_Piece_Ship";
            public const string PRIME_MONSTER = "Prime_Monster";
        }
        public static readonly List<string> AllPetTypes = new()
        {
            Pets.EPIC_PET,
            Pets.LEGENDARY_DRAGON,
            Pets.MECHA_ROBOT,
            Pets.NARUTO_BIJUU,
            Pets.NARUTO_SUSANOO,
            Pets.ONE_PIECE_SHIP,
            Pets.PRIME_MONSTER
        };
        public static class Skills
        {
            public const string ALTERNATIVE = "Alternative";
            public const string CELESTIAL = "Celestial";
            public const string DIVINE = "Divine";
            public const string FORCES = "Forces";
            public const string MAIN = "Main";
            public const string NORMAL = "Normal";
            public const string TEAMWORK = "Teamwork";
            public const string TRANSCENDENCE = "Transcendence";
        }
        public static readonly List<string> AllSkillTypes = new()
        {
            Skills.ALTERNATIVE,
            Skills.CELESTIAL,
            Skills.DIVINE,
            Skills.FORCES,
            Skills.MAIN,
            Skills.NORMAL,
            Skills.TEAMWORK,
            Skills.TRANSCENDENCE
        };
        public static class Symbols
        {
            public const string ANCIENT = "Ancient";
            public const string CYBER = "Cyber";
            public const string ELEMENTAL = "Elemental";
            public const string FUTURISTIC = "Futuristic";
            public const string LEGENDARY = "Legendary";
            public const string MIRACLE = "Miracle";
            public const string MYTHIC = "Mythic";
            public const string PRIME = "Prime";
            public const string ULTIMATE = "Ultimate";
            public const string WORLD = "World";
        }
        public static readonly List<string> AllSymbolTypes = new()
        {
            Symbols.ANCIENT,
            Symbols.CYBER,
            Symbols.ELEMENTAL,
            Symbols.FUTURISTIC,
            Symbols.LEGENDARY,
            Symbols.MIRACLE,
            Symbols.MYTHIC,
            Symbols.PRIME,
            Symbols.ULTIMATE,
            Symbols.WORLD
        };
        public static class MagicFormationCircles
        {
            public const string ATTACK = "Attack";
            public const string DEFENSE = "Defence";
            public const string SUPPORT = "Support";
        }
        public static readonly List<string> AllMagicFormationCircleTypes = new()
        {
            MagicFormationCircles.ATTACK,
            MagicFormationCircles.DEFENSE,
            MagicFormationCircles.SUPPORT
        };
        public static class Relics
        {
            public const string ARM = "Arm";
            public const string BLOOD = "Blood";
            public const string BONE = "Bone";
            public const string BRAIN = "Brain";
            public const string EYES = "Eyes";
            public const string HEART = "Heart";
            public const string LEG = "Leg";
            public const string LUNG = "Lung";
            public const string NAIL = "Nail";
            public const string STOMACH = "Stomach";
            public const string TORSO = "Torso";
        }
        public static readonly List<string> AllRelicTypes = new()
        {
            Relics.ARM,
            Relics.BLOOD,
            Relics.BONE,
            Relics.BRAIN,
            Relics.EYES,
            Relics.HEART,
            Relics.LEG,
            Relics.LUNG,
            Relics.NAIL,
            Relics.STOMACH,
            Relics.TORSO
        };
        public static class Talismans
        {
            public const string ATTACK = "Attack";
            public const string DEFENSE = "Defence";
            public const string SUPPORT = "Support";
        }
        public static readonly List<string> AllTalismanTypes = new()
        {
            Talismans.ATTACK,
            Talismans.DEFENSE,
            Talismans.SUPPORT
        };
        public static class Puppets
        {
            public const string ATTACK = "Attack";
            public const string DEFENSE = "Defence";
            public const string SUPPORT = "Support";
        }
        public static readonly List<string> AllPuppetTypes = new()
        {
            Puppets.ATTACK,
            Puppets.DEFENSE,
            Puppets.SUPPORT
        };
        public static class Alchemies
        {
            public const string ATTACK = "Attack";
            public const string DEFENSE = "Defence";
            public const string SUPPORT = "Support";
        }
        public static readonly List<string> AllAlchemyTypes = new()
        {
            Alchemies.ATTACK,
            Alchemies.DEFENSE,
            Alchemies.SUPPORT
        };
        public static class Forges
        {
            public const string ATTACK = "Attack";
            public const string DEFENSE = "Defence";
            public const string SUPPORT = "Support";
        }
        public static readonly List<string> AllForgeTypes = new()
        {
            Forges.ATTACK,
            Forges.DEFENSE,
            Forges.SUPPORT
        };
        public static class CardLives
        {
            public const string DRINK = "Drink";
            public const string EQUIPMENTS = "Equipments";
            public const string FOOD = "Food";
            public const string SCENERY = "Scenery";
        }
        public static readonly List<string> AllCardLifeTypes = new()
        {
            CardLives.DRINK,
            CardLives.EQUIPMENTS,
            CardLives.FOOD,
            CardLives.SCENERY
        };
        public static class Artworks
        {
            public const string ADAMAS = "Adamas";
            public const string AVIAN = "Avian";
            public const string BARBARIAN = "Barbarian";
            public const string CYLLORAN = "Cylloran";
            public const string DREIZEN = "Dreizen";
            public const string ETRIGON = "Etrigon";
            public const string FIRIMIR = "Firimir";
            public const string GENNESIS = "Gennesis";
            public const string HECARUS = "Hecarus";
            public const string ILLONIMA = "Illonima";
            public const string JAGUAR = "Jaguar";
            public const string KRYPTONIAN = "Kryptonian";
            public const string LAMANIA = "Lamania";
            public const string MARVERICK = "Marverick";
            public const string NEMESIS = "Nemesis";
            public const string ONYX = "Onyx";
            public const string PALLADIAN = "Palladian";
            public const string QUASAR = "Quasar";
            public const string RIVERVEN = "Riverven";
            public const string STARROIAN = "Starroian";
            public const string TERAC = "Terac";
            public const string URIUS = "Urius";
            public const string VRIL = "Vril";
            public const string WYVERN = "Wyvern";
            public const string XANTHERA = "Xanthera";
            public const string YORNATH = "Yornath";
            public const string ZERATH = "Zerath";
        }
        public static readonly List<string> AllArtworkTypes = new()
        {
            Artworks.ADAMAS,
            Artworks.AVIAN,
            Artworks.BARBARIAN,
            Artworks.CYLLORAN,
            Artworks.DREIZEN,
            Artworks.ETRIGON,
            Artworks.FIRIMIR,
            Artworks.GENNESIS,
            Artworks.HECARUS,
            Artworks.ILLONIMA,
            Artworks.JAGUAR,
            Artworks.KRYPTONIAN,
            Artworks.LAMANIA,
            Artworks.MARVERICK,
            Artworks.NEMESIS,
            Artworks.ONYX,
            Artworks.PALLADIAN,
            Artworks.QUASAR,
            Artworks.RIVERVEN,
            Artworks.STARROIAN,
            Artworks.TERAC,
            Artworks.URIUS,
            Artworks.VRIL,
            Artworks.WYVERN,
            Artworks.XANTHERA,
            Artworks.YORNATH,
            Artworks.ZERATH
        };
        public static class SpiritCards
        {
            public const string ANCIENT = "Ancient";
            public const string ARCANUM = "Arcanum";
            public const string DESTINY = "Destiny";
            public const string HERATIC = "Heratic";
            public const string LEGENDARY = "Legendary";
            public const string MYSTIC = "Mystic";
            public const string TRANSCENDENCE = "Transcendence";
        }
        public static readonly List<string> AllSpiritCardTypes = new()
        {
            SpiritCards.ANCIENT,
            SpiritCards.ARCANUM,
            SpiritCards.DESTINY,
            SpiritCards.HERATIC,
            SpiritCards.LEGENDARY,
            SpiritCards.MYSTIC,
            SpiritCards.TRANSCENDENCE
        };
        public static class Vehicles
        {
            public const string GENERATION_1 = "Generation 1";
            public const string GENERATION_2 = "Generation 2";
            public const string GENERATION_3 = "Generation 3";
            public const string GENERATION_4 = "Generation 4";
            public const string GENERATION_5 = "Generation 5";
            public const string GENERATION_6 = "Generation 6";
            public const string GENERATION_7 = "Generation 7";
            public const string GENERATION_8 = "Generation 8";
        }
        public static readonly List<string> AllVehicleTypes = new()
        {
            Vehicles.GENERATION_1,
            Vehicles.GENERATION_2,
            Vehicles.GENERATION_3,
            Vehicles.GENERATION_4,
            Vehicles.GENERATION_5,
            Vehicles.GENERATION_6,
            Vehicles.GENERATION_7,
            Vehicles.GENERATION_8
        };
        // public static class SpiritCards
        // {
        //     public const string ANCIENT = "Ancient";
        //     public const string ARCANUM = "Arcanum";
        //     public const string DESTINY = "Destiny";
        //     public const string HERATIC = "Heratic";
        //     public const string LEGENDARY = "Legendary";
        //     public const string MYSTIC = "Mystic";
        //     public const string TRANSCENDENCE = "Transcendence";
        // }
        // public static readonly List<string> AllSpiritCardTypes = new()
        // {
        //     SpiritCards.ANCIENT,
        //     SpiritCards.ARCANUM,
        //     SpiritCards.DESTINY,
        //     SpiritCards.HERATIC,
        //     SpiritCards.LEGENDARY,
        //     SpiritCards.MYSTIC,
        //     SpiritCards.TRANSCENDENCE
        // };
        // public static class Buildings
        // {
        //     public const string ANCIENT = "Assembly";
        //     public const string ARCANUM = "Combat & Support";
        //     public const string DESTINY = "Cultural_Buildings";
        //     public const string HERATIC = "Goods_Buildings";
        //     public const string LEGENDARY = "Great_Buildings";
        //     public const string MYSTIC = "Logistics";
        //     public const string TRANSCENDENCE = "Military_Buildings";
        //     public const string TRANSCENDENCE = "Miscellaneous";
        //     public const string TRANSCENDENCE = "Planting";
        //     public const string TRANSCENDENCE = "Power";
        //     public const string TRANSCENDENCE = "Transcendence";
        //     public const string TRANSCENDENCE = "Transcendence";
        //     public const string TRANSCENDENCE = "Transcendence";
        //     public const string TRANSCENDENCE = "Transcendence";
        // }
        // public static readonly List<string> AllSpiritCardTypes = new()
        // {
        //     SpiritCards.ANCIENT,
        //     SpiritCards.ARCANUM,
        //     SpiritCards.DESTINY,
        //     SpiritCards.HERATIC,
        //     SpiritCards.LEGENDARY,
        //     SpiritCards.MYSTIC,
        //     SpiritCards.TRANSCENDENCE
        // };
        // public static class SpiritCards
        // {
        //     public const string ANCIENT = "Ancient";
        //     public const string ARCANUM = "Arcanum";
        //     public const string DESTINY = "Destiny";
        //     public const string HERATIC = "Heratic";
        //     public const string LEGENDARY = "Legendary";
        //     public const string MYSTIC = "Mystic";
        //     public const string TRANSCENDENCE = "Transcendence";
        // }
        // public static readonly List<string> AllSpiritCardTypes = new()
        // {
        //     SpiritCards.ANCIENT,
        //     SpiritCards.ARCANUM,
        //     SpiritCards.DESTINY,
        //     SpiritCards.HERATIC,
        //     SpiritCards.LEGENDARY,
        //     SpiritCards.MYSTIC,
        //     SpiritCards.TRANSCENDENCE
        // };
        public static class Items
        {
            public const string ARCHIVE = "Archive";
            public const string CARD = "Card";
            public const string CHEST = "Chest";
            public const string COUPON = "Coupon";
            public const string DISC = "Disc";
            public const string EVENT = "Event";
            public const string EXCHANGE = "Exchange";
            public const string FISH = "Fish";
            public const string HICA = "HICA";
            public const string HICB = "HICB";
            public const string HIDC = "HIDC";
            public const string HIEN = "HIEN";
            public const string HIHN = "HIHN";
            public const string HIIN = "HIIN";
            public const string HIRN = "HIRN";
            public const string HISN = "HISN";
            public const string HITN = "HITN";
            public const string IMBUEMENT = "Imbuement";
            public const string INGREDIENTS = "Ingredients";
            public const string MATERIAL_LG = "Material-LG";
            public const string MATERIAL_MR = "Material-MR";
            public const string MATERIAL_R = "Material-R";
            public const string MATERIAL_SR = "Material-SR";
            public const string MATERIAL_SSR = "Material-SSR";
            public const string MATERIAL_UR = "Material-UR";
            public const string MINERAL = "Mineral";
            public const string PAINTING = "Painting";
            public const string PRODUCT = "Product";
            public const string SEED = "Seed";
            public const string SHARD = "Shard";
            public const string SSWN = "SSWN";
            public const string TICKET = "Ticket";
            public const string TOKEN = "Token";
            public const string UNIVERSE = "Universe";
            public const string VOUCHER = "Voucher";
        }
        public static readonly List<string> GachaItemTypes = new()
        {
            Items.ARCHIVE,
            Items.HICA,
            Items.HICB,
            Items.HIDC,
            Items.HIEN,
            Items.HIHN,
            Items.HIIN,
            Items.HIRN,
            Items.HISN,
            Items.HITN,
            Items.SSWN,
            Items.UNIVERSE,
            Items.CARD,
            Items.MATERIAL_R,
            Items.MATERIAL_SR,
            Items.MATERIAL_SSR,
            Items.MATERIAL_UR,
            Items.MATERIAL_LG,
            Items.MATERIAL_MR,
            Items.DISC,
            Items.SHARD,
            Items.PAINTING,
            Items.IMBUEMENT
        };
    }
    public static class Mail
    {
        public const string SYSTEM = "System";
        public const string REWARD = "Reward";
        public const string RANKING = "Ranking";
        public const string SOCIAL = "Social";
        public const string GUILD = "System";
        public const string TRANSACTION = "Transaction";
    }
    public static class ObjectType
    {
        public const string ACHIEVEMENTS = "ACHIEVEMENTS";
        public const string CARD_HEROES = "CARD_HEROES";
        public const string BOOKS = "BOOKS";
        public const string PETS = "PETS";
        public const string CARD_CAPTAINS = "CARD_CAPTAINS";
        public const string COLLABORATION_EQUIPMENTS = "COLLABORATION_EQUIPMENTS";
        public const string CARD_MILITARIES = "CARD_MILITARIES";
        public const string CARD_SPELLS = "CARD_SPELLS";
        public const string COLLABORATIONS = "COLLABORATIONS";
        public const string CARD_MONSTERS = "CARD_MONSTERS";
        public const string EQUIPMENTS = "EQUIPMENTS";
        public const string MEDALS = "MEDALS";
        public const string SKILLS = "SKILLS";
        public const string SYMBOLS = "SYMBOLS";
        public const string TITLES = "TITLES";
        public const string MAGIC_FORMATION_CIRCLES = "MAGIC_FORMATION_CIRCLES";
        public const string RELICS = "RELICS";
        public const string CARD_COLONELS = "CARD_COLONELS";
        public const string CARD_GENERALS = "CARD_GENERALS";
        public const string CARD_ADMIRALS = "CARD_ADMIRALS";
        public const string CARD_SOLDIERS = "CARD_SOLDIERS";
        public const string BORDERS = "BORDERS";
        public const string TALISMANS = "TALISMANS";
        public const string PUPPETS = "PUPPETS";
        public const string ALCHEMIES = "ALCHEMIES";
        public const string FORGES = "FORGES";
        public const string CARD_LIVES = "CARD_LIVES";
        public const string ARTWORKS = "ARTWORKS";
        public const string SPIRIT_BEASTS = "SPIRIT_BEASTS";
        public const string AVATARS = "AVATARS";
        public const string SPIRIT_CARDS = "SPIRIT_CARDS";
        public const string ARTIFACTS = "ARTIFACTS";
        public const string ARCHITECTURES = "ARCHITECTURES";
        public const string TECHNOLOGIES = "TECHNOLOGIES";
        public const string VEHICLES = "VEHICLES";
        public const string CORES = "CORES";
        public const string WEAPONS = "WEAPONS";
        public const string ROBOTS = "ROBOTS";
        public const string BADGES = "BADGES";
        public const string MECHA_BEASTS = "MECHA_BEASTS";
        public const string RUNES = "RUNES";
        public const string FURNITURES = "FURNITURES";
        public const string FOODS = "FOODS";
        public const string BEVERAGES = "BEVERAGES";
        public const string BUILDINGS = "BUILDINGS";
        public const string PLANTS = "PLANTS";
        public const string FASHIONS = "FASHIONS";
        public const string EMOJIS = "EMOJIS";
        public const string OUTFITS = "OUTFITS";

        public const string ITEMS = "ITEMS";
        public const string CURRENCIES = "CURRENCIES";
    }
    public static class Power
    {
        // ==========================================
        // 1. Nhóm Percent
        // ==========================================
        public const string PERCENT_ACHIEVEMENTS = "Percent_Achievements";
        public const string PERCENT_ALCHEMIES = "Percent_Alchemies";
        public const string PERCENT_ARCHITECTURES = "Percent_Architectures";
        public const string PERCENT_ARTIFACTS = "Percent_Artifacts";
        public const string PERCENT_ARTWORKS = "Percent_Artworks";
        public const string PERCENT_AVATARS = "Percent_Avatars";
        public const string PERCENT_BADGES = "Percent_Badges";
        public const string PERCENT_BEVERAGES = "Percent_Beverages";
        public const string PERCENT_BOOKS = "Percent_Books";
        public const string PERCENT_BORDERS = "Percent_Borders";
        public const string PERCENT_BUILDINGS = "Percent_Buildings";
        public const string PERCENT_CARD_LIVES = "Percent_Card_Lives";
        public const string PERCENT_COLLABORATION_EQUIPMENTS = "Percent_Collaboration_Equipments";
        public const string PERCENT_COLLABORATIONS = "Percent_Collaborations";
        public const string PERCENT_CORES = "Percent_Cores";
        public const string PERCENT_EMOJIS = "Percent_Emojis";
        public const string PERCENT_FASHIONS = "Percent_Fashions";
        public const string PERCENT_FOODS = "Percent_Foods";
        public const string PERCENT_FORGES = "Percent_Forges";
        public const string PERCENT_FURNITURES = "Percent_Furnitures";
        public const string PERCENT_MAGIC_FORMATION_CIRCLES = "Percent_Magic_Formation_Circles";
        public const string PERCENT_MECHA_BEASTS = "Percent_Mecha_Beasts";
        public const string PERCENT_MEDALS = "Percent_Medals";
        public const string PERCENT_OUTFITS = "Percent_Outfits";
        public const string PERCENT_PETS = "Percent_Pets";
        public const string PERCENT_PLANTS = "Percent_Plants";
        public const string PERCENT_PUPPETS = "Percent_Puppets";
        public const string PERCENT_RELICS = "Percent_Relics";
        public const string PERCENT_ROBOTS = "Percent_Robots";
        public const string PERCENT_RUNES = "Percent_Runes";
        public const string PERCENT_SKILLS = "Percent_Skills";
        public const string PERCENT_SPIRIT_BEASTS = "Percent_Spirit_Beasts";
        public const string PERCENT_SPIRIT_CARDS = "Percent_Spirit_Cards";
        public const string PERCENT_SYMBOLS = "Percent_Symbols";
        public const string PERCENT_TALISMANS = "Percent_Talismans";
        public const string PERCENT_TECHNOLOGIES = "Percent_Technologies";
        public const string PERCENT_TITLES = "Percent_Titles";
        public const string PERCENT_VEHICLES = "Percent_Vehicles";
        public const string PERCENT_WEAPONS = "Percent_Weapons";

        // ==========================================
        // 2. Nhóm Gallery
        // ==========================================
        public const string GALLERY_ACHIEVEMENTS = "Gallery_Achievements";
        public const string GALLERY_ALCHEMIES = "Gallery_Alchemies";
        public const string GALLERY_ARCHITECTURES = "Gallery_Architectures";
        public const string GALLERY_ARTIFACTS = "Gallery_Artifacts";
        public const string GALLERY_ARTWORKS = "Gallery_Artworks";
        public const string GALLERY_AVATARS = "Gallery_Avatars";
        public const string GALLERY_BADGES = "Gallery_Badges";
        public const string GALLERY_BEVERAGES = "Gallery_Beverages";
        public const string GALLERY_BOOKS = "Gallery_Books";
        public const string GALLERY_BORDERS = "Gallery_Borders";
        public const string GALLERY_BUILDINGS = "Gallery_Buildings";
        public const string GALLERY_CARD_ADMIRALS = "Gallery_Card_Admirals";
        public const string GALLERY_CARD_CAPTAINS = "Gallery_Card_Captains";
        public const string GALLERY_CARD_COLONELS = "Gallery_Card_Colonels";
        public const string GALLERY_CARD_GENERALS = "Gallery_Card_Generals";
        public const string GALLERY_CARD_HEROES = "Gallery_Card_Heroes";
        public const string GALLERY_CARD_LIVES = "Gallery_Card_Lives";
        public const string GALLERY_CARD_MONSTERS = "Gallery_Card_Monsters";
        public const string GALLERY_CARD_MILITARIES = "Gallery_Card_Militaries";
        public const string GALLERY_CARD_SOLDIERS = "Gallery_Card_Soldiers";
        public const string GALLERY_CARD_SPELLS = "Gallery_Card_Spells";
        public const string GALLERY_COLLABORATION_EQUIPMENTS = "Gallery_Collaboration_Equipments";
        public const string GALLERY_COLLABORATIONS = "Gallery_Collaborations";
        public const string GALLERY_CORES = "Gallery_Cores";
        public const string GALLERY_EMOJIS = "Gallery_Emojis";
        public const string GALLERY_EQUIPMENTS = "Gallery_Equipments";
        public const string GALLERY_FASHIONS = "Gallery_Fashions";
        public const string GALLERY_FOODS = "Gallery_Foods";
        public const string GALLERY_FORGES = "Gallery_Forges";
        public const string GALLERY_FURNITURES = "Gallery_Furnitures";
        public const string GALLERY_MAGIC_FORMATION_CIRCLES = "Gallery_Magic_Formation_Circles";
        public const string GALLERY_MECHA_BEASTS = "Gallery_Mecha_Beasts";
        public const string GALLERY_MEDALS = "Gallery_Medals";
        public const string GALLERY_OUTFITS = "Gallery_Outfits";
        public const string GALLERY_PETS = "Gallery_Pets";
        public const string GALLERY_PLANTS = "Gallery_Plants";
        public const string GALLERY_PUPPETS = "Gallery_Puppets";
        public const string GALLERY_RELICS = "Gallery_Relics";
        public const string GALLERY_ROBOTS = "Gallery_Robots";
        public const string GALLERY_RUNES = "Gallery_Runes";
        public const string GALLERY_SKILLS = "Gallery_Skills";
        public const string GALLERY_SPIRIT_BEASTS = "Gallery_Spirit_Beasts";
        public const string GALLERY_SPIRIT_CARDS = "Gallery_Spirit_Cards";
        public const string GALLERY_SYMBOLS = "Gallery_Symbols";
        public const string GALLERY_TALISMANS = "Gallery_Talismans";
        public const string GALLERY_TECHNOLOGIES = "Gallery_Technologies";
        public const string GALLERY_TITLES = "Gallery_Titles";
        public const string GALLERY_VEHICLES = "Gallery_Vehicles";
        public const string GALLERY_WEAPONS = "Gallery_Weapons";

        // ==========================================
        // 3. Nhóm User Object
        // ==========================================
        public const string USER_ACHIEVEMENTS = "User_Achievements";
        public const string USER_ALCHEMIES = "User_Alchemies";
        public const string USER_ARCHITECTURES = "User_Architectures";
        public const string USER_ARTIFACTS = "User_Artifacts";
        public const string USER_ARTWORKS = "User_Artworks";
        public const string USER_AVATARS = "User_Avatars";
        public const string USER_BADGES = "User_Badges";
        public const string USER_BEVERAGES = "User_Beverages";
        public const string USER_BOOKS = "User_Books";
        public const string USER_BORDERS = "User_Borders";
        public const string USER_BUILDINGS = "User_Buildings";
        public const string USER_CARD_LIVES = "User_Card_Lives";
        public const string USER_COLLABORATION_EQUIPMENTS = "User_Collaboration_Equipments";
        public const string USER_COLLABORATIONS = "User_Collaborations";
        public const string USER_CORES = "User_Cores";
        public const string USER_EMOJIS = "User_Emojis";
        public const string USER_FASHIONS = "User_Fashions";
        public const string USER_FOODS = "User_Foods";
        public const string USER_FORGES = "User_Forges";
        public const string USER_FURNITURES = "User_Furnitures";
        public const string USER_MAGIC_FORMATION_CIRCLES = "User_Magic_Formation_Circles";
        public const string USER_MECHA_BEASTS = "User_Mecha_Beasts";
        public const string USER_MEDALS = "User_Medals";
        public const string USER_OUTFITS = "User_Outfits";
        public const string USER_PETS = "User_Pets";
        public const string USER_PLANTS = "User_Plants";
        public const string USER_PUPPETS = "User_Puppets";
        public const string USER_RELICS = "User_Relics";
        public const string USER_ROBOTS = "User_Robots";
        public const string USER_RUNES = "User_Runes";
        public const string USER_SKILLS = "User_Skills";
        public const string USER_SPIRIT_BEASTS = "User_Spirit_Beasts";
        public const string USER_SPIRIT_CARDS = "User_Spirit_Cards";
        public const string USER_SYMBOLS = "User_Symbols";
        public const string USER_TALISMANS = "User_Talismans";
        public const string USER_TECHNOLOGIES = "User_Technologies";
        public const string USER_TITLES = "User_Titles";
        public const string USER_VEHICLES = "User_Vehicles";
        public const string USER_WEAPONS = "User_Weapons";

        // ==========================================
        // 4. Nhóm User Realm
        // ==========================================
        public const string USER_ACHIEVEMENTS_REALM = "User_Achievements_Realm";
        public const string USER_ALCHEMIES_REALM = "User_Alchemies_Realm";
        public const string USER_ARCHITECTURES_REALM = "User_Architectures_Realm";
        public const string USER_ARTIFACTS_REALM = "User_Artifacts_Realm";
        public const string USER_ARTWORKS_REALM = "User_Artworks_Realm";
        public const string USER_AVATARS_REALM = "User_Avatars_Realm";
        public const string USER_BADGES_REALM = "User_Badges_Realm";
        public const string USER_BEVERAGES_REALM = "User_Beverages_Realm";
        public const string USER_BOOKS_REALM = "User_Books_Realm";
        public const string USER_BORDERS_REALM = "User_Borders_Realm";
        public const string USER_BUILDINGS_REALM = "User_Buildings_Realm";
        public const string USER_CARD_LIVES_REALM = "User_Card_Lives_Realm";
        public const string USER_COLLABORATION_EQUIPMENTS_REALM = "User_Collaboration_Equipments_Realm";
        public const string USER_COLLABORATIONS_REALM = "User_Collaborations_Realm";
        public const string USER_CORES_REALM = "User_Cores_Realm";
        public const string USER_EMOJIS_REALM = "User_Emojis_Realm";
        public const string USER_FASHIONS_REALM = "User_Fashions_Realm";
        public const string USER_FOODS_REALM = "User_Foods_Realm";
        public const string USER_FORGES_REALM = "User_Forges_Realm";
        public const string USER_FURNITURES_REALM = "User_Furnitures_Realm";
        public const string USER_MAGIC_FORMATION_CIRCLES_REALM = "User_Magic_Formation_Circles_Realm";
        public const string USER_MECHA_BEASTS_REALM = "User_Mecha_Beasts_Realm";
        public const string USER_MEDALS_REALM = "User_Medals_Realm";
        public const string USER_OUTFITS_REALM = "User_Outfits_Realm";
        public const string USER_PETS_REALM = "User_Pets_Realm";
        public const string USER_PLANTS_REALM = "User_Plants_Realm";
        public const string USER_PUPPETS_REALM = "User_Puppets_Realm";
        public const string USER_RELICS_REALM = "User_Relics_Realm";
        public const string USER_ROBOTS_REALM = "User_Robots_Realm";
        public const string USER_RUNES_REALM = "User_Runes_Realm";
        public const string USER_SKILLS_REALM = "User_Skills_Realm";
        public const string USER_SPIRIT_BEASTS_REALM = "User_Spirit_Beasts_Realm";
        public const string USER_SPIRIT_CARDS_REALM = "User_Spirit_Cards_Realm";
        public const string USER_SYMBOLS_REALM = "User_Symbols_Realm";
        public const string USER_TALISMANS_REALM = "User_Talismans_Realm";
        public const string USER_TECHNOLOGIES_REALM = "User_Technologies_Realm";
        public const string USER_TITLES_REALM = "User_Titles_Realm";
        public const string USER_VEHICLES_REALM = "User_Vehicles_Realm";
        public const string USER_WEAPONS_REALM = "User_Weapons_Realm";

        // ==========================================
        // 5. Nhóm User Extra
        // ==========================================
        public const string USER_EXTRA = "User_Extra";
        public const string ANIME = "Anime";
        public const string ARCHIVE = "Archive";
        public const string HICA = "HICA";
        public const string HICB = "HICB";
        public const string HIDC = "HIDC";
        public const string HIEN = "HIEN";
        public const string HIHN = "HIHN";
        public const string HIIN = "HIIN";
        public const string HIRN = "HIRN";
        public const string HISN = "HISN";
        public const string HITN = "HITN";
        public const string SSWN = "SSWN";
        public const string RESEARCH = "Research";
        public const string SCIENCE_FICTION = "Science_Fiction";
        public const string UNIVERSE = "Universe";
        public const string COSMIC_IMPRINT = "Cosmic_Imprint";
        public const string PRIMORDIAL_IMPRINT = "Primordial_Imprint";
        public const string PATH_OF_LORD_IMPRINT = "Path_Of_Lord_Imprint";
    }
    public static class Shop
    {
        public static class ShopCodeName
        {
            public const string CARD_HEROES_SHOP = "card_heroes_shop";
            public const string BOOKS_SHOP = "books_shop";
            public const string PETS_SHOP = "pets_shop";
            public const string CARD_CAPTAINS_SHOP = "card_captains_shop";
            public const string COLLABORATION_EQUIPMENTS_SHOP = "collaboration_equipments_shop";
            public const string CARD_MILITARIES_SHOP = "card_militaries_shop";
            public const string CARD_SPELLS_SHOP = "card_spells_shop";
            public const string COLLABORATIONS_SHOP = "collaborations_shop";
            public const string CARD_MONSTERS_SHOP = "card_monsters_shop";
            public const string EQUIPMENTS_SHOP = "equipments_shop";
            public const string MEDALS_SHOP = "medals_shop";
            public const string SKILLS_SHOP = "skills_shop";
            public const string SYMBOLS_SHOP = "symbols_shop";
            public const string TITLES_SHOP = "titles_shop";
            public const string MAGIC_FORMATION_CIRCLES_SHOP = "magic_formation_circles_shop";
            public const string RELICS_SHOP = "relics_shop";
            public const string CARD_COLONELS_SHOP = "card_colonels_shop";
            public const string CARD_GENERALS_SHOP = "card_generals_shop";
            public const string CARD_ADMIRALS_SHOP = "card_admirals_shop";
            public const string CARD_SOLDIERS_SHOP = "card_soldiers_shop";
            public const string BORDERS_SHOP = "borders_shop";
            public const string TALISMANS_SHOP = "talismans_shop";
            public const string PUPPETS_SHOP = "puppets_shop";
            public const string ALCHEMIES_SHOP = "alchemies_shop";
            public const string FORGES_SHOP = "forges_shop";
            public const string CARD_LIVES_SHOP = "card_lives_shop";
            public const string ARTWORKS_SHOP = "artworks_shop";
            public const string SPIRIT_BEASTS_SHOP = "spirit_beasts_shop";
            public const string AVATARS_SHOP = "avatars_shop";
            public const string SPIRIT_CARDS_SHOP = "spirit_cards_shop";
            public const string ARTIFACTS_SHOP = "artifacts_shop";
            public const string ARCHITECTURES_SHOP = "architectures_shop";
            public const string TECHNOLOGIES_SHOP = "technologies_shop";
            public const string VEHICLES_SHOP = "vehicles_shop";
            public const string CORES_SHOP = "cores_shop";
            public const string WEAPONS_SHOP = "weapons_shop";
            public const string ROBOTS_SHOP = "robots_shop";
            public const string BADGES_SHOP = "badges_shop";
            public const string MECHA_BEASTS_SHOP = "mecha_beasts_shop";
            public const string RUNES_SHOP = "runes_shop";
            public const string FURNITURES_SHOP = "furnitures_shop";
            public const string FOODS_SHOP = "foods_shop";
            public const string BEVERAGES_SHOP = "beverages_shop";
            public const string BUILDINGS_SHOP = "buildings_shop";
            public const string PLANTS_SHOP = "plants_shop";
            public const string FASHIONS_SHOP = "fashions_shop";
            public const string EMOJIS_SHOP = "emojis_shop";
            public const string OUTFITS_SHOP = "outfits_shop";
            public const string ACHIEVEMENTS_SHOP = "achievements_shop";

            public const string ALLITERIA_CAMPAIGN_WORLD_A_SHOP = "alliteria_campaign_world_a_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_B_SHOP = "alliteria_campaign_world_b_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_C_SHOP = "alliteria_campaign_world_c_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_D_SHOP = "alliteria_campaign_world_d_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_E_SHOP = "alliteria_campaign_world_e_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_F_SHOP = "alliteria_campaign_world_f_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_G_SHOP = "alliteria_campaign_world_g_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_H_SHOP = "alliteria_campaign_world_h_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_I_SHOP = "alliteria_campaign_world_i_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_J_SHOP = "alliteria_campaign_world_j_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_K_SHOP = "alliteria_campaign_world_k_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_L_SHOP = "alliteria_campaign_world_l_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_M_SHOP = "alliteria_campaign_world_m_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_N_SHOP = "alliteria_campaign_world_n_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_O_SHOP = "alliteria_campaign_world_o_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_P_SHOP = "alliteria_campaign_world_p_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Q_SHOP = "alliteria_campaign_world_q_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_R_SHOP = "alliteria_campaign_world_r_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_S_SHOP = "alliteria_campaign_world_s_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_T_SHOP = "alliteria_campaign_world_t_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_U_SHOP = "alliteria_campaign_world_u_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_V_SHOP = "alliteria_campaign_world_v_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_W_SHOP = "alliteria_campaign_world_w_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_X_SHOP = "alliteria_campaign_world_x_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Y_SHOP = "alliteria_campaign_world_y_shop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Z_SHOP = "alliteria_campaign_world_z_shop";

            public const string ALLITERIA_DARK_WORLD_BRONZE_MYTHIC_SHOP = "alliteria_dark_world_bronze_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_SILVER_MYTHIC_SHOP = "alliteria_dark_world_silver_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_EMERALD_MYTHIC_SHOP = "alliteria_dark_world_emerald_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_AMETHYST_MYTHIC_SHOP = "alliteria_dark_world_amethyst_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_GOLD_MYTHIC_SHOP = "alliteria_dark_world_gold_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_DIAMOND_MYTHIC_SHOP = "alliteria_dark_world_diamond_mythic_shop";
            public const string ALLITERIA_DARK_WORLD_SOLAR_MYTHIC_SHOP = "alliteria_dark_world_solar_mythic_shop";

            public const string ALLITERIA_LIGHT_WORLD_BRONZE_MYTHIC_SHOP = "alliteria_light_world_bronze_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_SILVER_MYTHIC_SHOP = "alliteria_light_world_silver_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_EMERALD_MYTHIC_SHOP = "alliteria_light_world_emerald_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_AMETHYST_MYTHIC_SHOP = "alliteria_light_world_amethyst_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_GOLD_MYTHIC_SHOP = "alliteria_light_world_gold_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_DIAMOND_MYTHIC_SHOP = "alliteria_light_world_diamond_mythic_shop";
            public const string ALLITERIA_LIGHT_WORLD_SOLAR_MYTHIC_SHOP = "alliteria_light_world_solar_mythic_shop";

            public const string ALLITERIA_PATH_NUMBER_1_WORLD_RARE_SHOP = "alliteria_path_number_1_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_1_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_1_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_LEGENDARY_SHOP = "alliteria_path_number_1_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_2_WORLD_RARE_SHOP = "alliteria_path_number_2_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_2_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_2_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_LEGENDARY_SHOP = "alliteria_path_number_2_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_3_WORLD_RARE_SHOP = "alliteria_path_number_3_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_3_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_3_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_LEGENDARY_SHOP = "alliteria_path_number_3_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_4_WORLD_RARE_SHOP = "alliteria_path_number_4_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_4_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_4_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_LEGENDARY_SHOP = "alliteria_path_number_4_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_5_WORLD_RARE_SHOP = "alliteria_path_number_5_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_5_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_5_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_LEGENDARY_SHOP = "alliteria_path_number_5_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_6_WORLD_RARE_SHOP = "alliteria_path_number_6_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_6_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_6_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_LEGENDARY_SHOP = "alliteria_path_number_6_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_7_WORLD_RARE_SHOP = "alliteria_path_number_7_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_7_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_7_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_LEGENDARY_SHOP = "alliteria_path_number_7_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_8_WORLD_RARE_SHOP = "alliteria_path_number_8_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_8_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_8_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_LEGENDARY_SHOP = "alliteria_path_number_8_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_9_WORLD_RARE_SHOP = "alliteria_path_number_9_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_9_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_9_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_LEGENDARY_SHOP = "alliteria_path_number_9_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_10_WORLD_RARE_SHOP = "alliteria_path_number_10_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_10_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_10_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_LEGENDARY_SHOP = "alliteria_path_number_10_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_11_WORLD_RARE_SHOP = "alliteria_path_number_11_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_11_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_11_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_LEGENDARY_SHOP = "alliteria_path_number_11_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_12_WORLD_RARE_SHOP = "alliteria_path_number_12_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_12_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_12_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_LEGENDARY_SHOP = "alliteria_path_number_12_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_13_WORLD_RARE_SHOP = "alliteria_path_number_13_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_13_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_13_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_LEGENDARY_SHOP = "alliteria_path_number_13_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_14_WORLD_RARE_SHOP = "alliteria_path_number_14_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_14_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_14_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_LEGENDARY_SHOP = "alliteria_path_number_14_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_15_WORLD_RARE_SHOP = "alliteria_path_number_15_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_15_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_15_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_LEGENDARY_SHOP = "alliteria_path_number_15_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_16_WORLD_RARE_SHOP = "alliteria_path_number_16_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_16_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_16_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_LEGENDARY_SHOP = "alliteria_path_number_16_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_17_WORLD_RARE_SHOP = "alliteria_path_number_17_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_17_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_17_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_LEGENDARY_SHOP = "alliteria_path_number_17_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_18_WORLD_RARE_SHOP = "alliteria_path_number_18_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_18_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_18_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_LEGENDARY_SHOP = "alliteria_path_number_18_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_19_WORLD_RARE_SHOP = "alliteria_path_number_19_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_19_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_19_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_LEGENDARY_SHOP = "alliteria_path_number_19_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_20_WORLD_RARE_SHOP = "alliteria_path_number_20_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_20_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_20_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_LEGENDARY_SHOP = "alliteria_path_number_20_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_21_WORLD_RARE_SHOP = "alliteria_path_number_21_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_21_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_21_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_LEGENDARY_SHOP = "alliteria_path_number_21_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_22_WORLD_RARE_SHOP = "alliteria_path_number_22_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_22_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_22_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_LEGENDARY_SHOP = "alliteria_path_number_22_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_23_WORLD_RARE_SHOP = "alliteria_path_number_23_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_23_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_23_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_LEGENDARY_SHOP = "alliteria_path_number_23_world_legendary_shop";

            public const string ALLITERIA_PATH_NUMBER_24_WORLD_RARE_SHOP = "alliteria_path_number_24_world_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_SUPER_RARE_SHOP = "alliteria_path_number_24_world_super_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_ULTRA_RARE_SHOP = "alliteria_path_number_24_world_ultra_rare_shop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_LEGENDARY_SHOP = "alliteria_path_number_24_world_legendary_shop";
        }
        public static class ShopType
        {
            public const string GENERAL = "GENERAL";
        }
    }
    public static class MainType
    {
        public const string USERNAME = "username";
        public const string PASSWORD = "password";


        public const string ACHIEVEMENT = "Achievement";
        public const string ACHIEVEMENTS = "Achievements";

        public const string CARD_HERO = "Card Hero";
        public const string CARD_HEROES = "Card Heroes";

        public const string ALCHEMY = "Alchemy";
        public const string ALCHEMIES = "Alchemies";

        public const string AVATAR = "Avatar";
        public const string AVATARS = "Avatars";

        public const string BORDER = "Border";
        public const string BORDERS = "Borders";

        public const string BOOK = "Book";
        public const string BOOKS = "Books";

        public const string CARD_ADMIRAL = "Card Admiral";
        public const string CARD_ADMIRALS = "Card Admirals";

        public const string CARD_CAPTAIN = "Card Captain";
        public const string CARD_CAPTAINS = "Card Captains";

        public const string CARD_COLONEL = "Card Colonel";
        public const string CARD_COLONELS = "Card Colonels";

        public const string CARD_GENERAL = "Card General";
        public const string CARD_GENERALS = "Card Generals";

        public const string CARD_LIFE = "Card Life";
        public const string CARD_LIVES = "Card Lives";

        public const string CARD_MILITARY = "Card Military";
        public const string CARD_MILITARIES = "Card Militaries";

        public const string CARD_MONSTER = "Card Monster";
        public const string CARD_MONSTERS = "Card Monsters";

        public const string CARD_SPELL = "Card Spell";
        public const string CARD_SPELLS = "Card Spells";

        public const string CARD_SOLDIER = "Card Soldier";
        public const string CARD_SOLDIERS = "Card Soldiers";

        public const string COLLABORATION_EQUIPMENT = "Collaboration Equipment";
        public const string COLLABORATION_EQUIPMENTS = "Collaboration Equipments";

        public const string COLLABORATION = "Collaboration";
        public const string COLLABORATIONS = "Collaborations";

        public const string EQUIPMENT = "Equipment";
        public const string EQUIPMENTS = "Equipments";

        public const string FORGE = "Forge";
        public const string FORGES = "Forges";

        public const string MAGIC_FORMATION_CIRCLE = "Magic Formation Circle";
        public const string MAGIC_FORMATION_CIRCLES = "Magic Formation Circles";

        public const string MEDAL = "Medal";
        public const string MEDALS = "Medals";

        public const string PET = "Pet";
        public const string PETS = "Pets";

        public const string PUPPET = "Puppet";
        public const string PUPPETS = "Puppets";

        public const string RELIC = "Relic";
        public const string RELICS = "Relics";

        public const string SKILL = "Skill";
        public const string SKILLS = "Skills";

        public const string SYMBOL = "Symbol";
        public const string SYMBOLS = "Symbols";

        public const string TALISMAN = "Talisman";
        public const string TALISMANS = "Talismans";

        public const string TITLE = "Title";
        public const string TITLES = "Titles";

        public const string ITEM = "Item";
        public const string ITEMS = "Items";

        public const string ARTWORK = "Artwork";
        public const string ARTWORKS = "Artworks";

        public const string SPIRIT_BEAST = "Spirit Beast";
        public const string SPIRIT_BEASTS = "Spirit Beasts";

        public const string SPIRIT_CARD = "Spirit Card";
        public const string SPIRIT_CARDS = "Spirit Cards";

        public const string ARCHITECTURE = "Architecture";
        public const string ARCHITECTURES = "Architectures";

        public const string TECHNOLOGY = "Technology";
        public const string TECHONOLOGIES = "Technologies";

        public const string VEHICLE = "Vehicle";
        public const string VEHICLES = "Vehicles";

        public const string ARTIFACT = "Artifact";
        public const string ARTIFACTS = "Artifacts";

        public const string CORE = "Core";
        public const string CORES = "Cores";

        public const string WEAPON = "Weapon";
        public const string WEAPONS = "Weapons";

        public const string ROBOT = "Robot";
        public const string ROBOTS = "Robots";

        public const string BADGE = "Badge";
        public const string BADGES = "Badges";

        public const string MECHA_BEAST = "Mecha Beast";
        public const string MECHA_BEASTS = "Mecha Beasts";

        public const string RUNE = "Rune";
        public const string RUNES = "Runes";

        public const string FURNITURE = "Furniture";
        public const string FURNITURES = "Furnitures";

        public const string FOOD = "Food";
        public const string FOODS = "Foods";

        public const string BEVERAGE = "Beverage";
        public const string BEVERAGES = "Beverages";

        public const string BUILDING = "Building";
        public const string BUILDINGS = "Buildings";

        public const string PLANT = "Plant";
        public const string PLANTS = "Plants";

        public const string FASHION = "Fashion";
        public const string FASHIONS = "Fashions";

        public const string EMOJI = "Emoji";
        public const string EMOJIS = "Emojis";

        public const string OUTFIT = "Outfit";
        public const string OUTFITS = "Outfits";

        public const string SCIENCE_FICTION = "Science Fiction";
        public const string SUMMON_CARD_HERO = "Summon Card Hero";
        public const string SUMMON_BOOK = "Summon Book";
        public const string SUMMON_CARD_CAPTAIN = "Summon Card Captain";
        public const string SUMMON_CARD_MONSTER = "Summon Card Monster";
        public const string SUMMON_CARD_MILITARY = "Summon Card Military";
        public const string SUMMON_CARD_SPELL = "Summon Card Spell";
        public const string SUMMON_CARD_COLONEL = "Summon Card Colonel";
        public const string SUMMON_CARD_GENERAL = "Summon Card General";
        public const string SUMMON_CARD_ADMIRAL = "Summon Card Admiral";

        public const string CAMPAIGN = "Campaign";
        public const string CAMPAIGNS = "Campaigns";
        public const string BAG = "Bag";
        public const string TEAMS = "Teams";
        public const string MORE = "More";
        public const string SHOP = "Shop";
        public const string GALLERY = "Gallery";
        public const string COLLECTION = "Collection";
        public const string ANIME = "Anime";
        public const string ARENA = "Arena";
        public const string GUILD = "Guild";
        public const string TOWER = "Tower";
        public const string EVENT = "Event";
        public const string MASTER_BOARD = "Master Board";
        public const string DAILY_CHECKIN = "Daily Checkin";
        public const string EMAIL = "Email";
        public const string CHAT = "Chat";
        public const string CHIP = "Chip";

        public const string BUY = "Buy";
        public const string PACKAGE = "Package";
        public const string CURRENCY = "Currency";
        public const string FEATURE = "Feature";
    }
    public static class Feature
    {
        public const string BASE = "Base";
        public const string TRAIN = "Train";
        public const string RESEARCH = "Research";
        public const string EMPLOYEE = "Employee";
        public const string WORLD = "World";
        public const string CITY = "City";
    }
    public static class Skill
    {
        public const string ALTERNATIVE = "Alternative";
        public const string CELESTIAL = "Celestial";
        public const string DIVINE = "Divine";
        public const string FORCES = "Forces";
        public const string MAIN = "Main";
        public const string NORMAL = "Normal";
        public const string TEAMWORK = "Teamwork";
        public const string TRANSCENDENCE = "Transcendence";
        public static class TargetType
        {
            public const string SELF_POSITION = "SELF_POSITION";
            public const string ENEMY_POSITION = "ENEMY_POSITION";
            public const string ALLY_POSITION = "ALLY_POSITION";
            public const string EMPTY_POSITION = "EMPTY_POSITION";
        }
    }
    public static class Status
    {
        public const string SUCCESS = "SUCCESS";
        public const string MAX_LEVEL = "MAX_LEVEL";
        public const string NOT_ENOUGH_RESOURCE = "NOT_ENOUGH_RESOURCE";
        public const string ACTIVE = "Active";
        public const string PASSIVE = "Passive";
        public const string AVAILABLE = "available";
        public const string PENDING = "pending";
        public const string BLOCK = "block";
    }
    public static class Currency
    {
        public const string SILVER = "Silver";
        public const string GOLD = "Gold";
        public const string DIAMOND = "Diamond";
    }
    public static class Gallery
    {
        public const string CARD_HEROES_GALLERY = "Card Heroes Gallery";
        public const string BOOKS_GALLERY = "Books Gallery";
        public const string PETS_GALLERY = "Pets Gallery";
        public const string CARD_CAPTAINS_GALLERY = "Card Captains Gallery";
        public const string COLLABORATION_EQUIPMENTS_GALLERY = "Collaboration Equipments Gallery";
        public const string CARD_MILITARIES_GALLERY = "Card Militaries Gallery";
        public const string CARD_SPELLS_GALLERY = "Card Spells Gallery";
        public const string COLLABORATIONS_GALLERY = "Collaborations Gallery";
        public const string CARD_MONSTERS_GALLERY = "Card Monsters Gallery";
        public const string EQUIPMENTS_GALLERY = "Equipments Gallery";
        public const string MEDALS_GALLERY = "Medals Gallery";
        public const string SKILLS_GALLERY = "Skills Gallery";
        public const string SYMBOLS_GALLERY = "Symbols Gallery";
        public const string TITLES_GALLERY = "Titles Gallery";
        public const string MAGIC_FORMATION_CIRCLES_GALLERY = "Magic Formation Circles Gallery";
        public const string RELICS_GALLERY = "Relics Gallery";
        public const string CARD_COLONELS_GALLERY = "Card Colonels Gallery";
        public const string CARD_GENERALS_GALLERY = "Card Generals Gallery";
        public const string CARD_ADMIRALS_GALLERY = "Card Admirals Gallery";
        public const string CARD_SOLDIERS_GALLERY = "Card Soldiers Gallery";
        public const string BORDERS_GALLERY = "Borders Gallery";
        public const string TALISMANS_GALLERY = "Talismans Gallery";
        public const string PUPPETS_GALLERY = "Puppets Gallery";
        public const string ALCHEMIES_GALLERY = "Alchemies Gallery";
        public const string FORGES_GALLERY = "Forges Gallery";
        public const string LIVES_GALLERY = "Lives Gallery";
        public const string ARTWORKS_GALLERY = "Artworks Gallery";
        public const string SPIRIT_BEASTS_GALLERY = "Spirit Beasts Gallery";
        public const string AVATARS_GALLERY = "Avatars Gallery";
        public const string SPIRIT_CARDS_GALLERY = "Spirit Cards Gallery";
        public const string ARTIFACTS_GALLERY = "Artifact Gallery";
        public const string ARCHITECTURES_GALLERY = "Architectures Gallery";
        public const string TECHNOLOGIES_GALLERY = "Technologies Gallery";
        public const string VEHICLES_GALLERY = "Vehicles Gallery";
        public const string CORES_GALLERY = "Cores Gallery";
        public const string WEAPONS_GALLERY = "Weapons Gallery";
        public const string ROBOTS_GALLERY = "Robots Gallery";
        public const string BADGES_GALLERY = "Bages Gallery";
        public const string MECHA_BEASTS_GALLERY = "Mecha Beasts Gallery";
        public const string RUNES_GALLERY = "Runes Gallery";
        public const string FURNITURES_GALLERY = "Furnitures Gallery";
        public const string FOODS_GALLERY = "Foods Gallery";
        public const string BEVERAGES_GALLERY = "Beverages Gallery";
        public const string BUILDINGS_GALLERY = "Buildings Gallery";
        public const string PLANTS_GALLERY = "Plants Gallery";
        public const string FASHIONS_GALLERY = "Fashions Gallery";
        public const string EMOJIS_GALLERY = "Emojis Gallery";
        public const string OUTFITS_GALLERY = "Outfits Gallery";
    }
    public static class Collection
    {
        public const string CARD_HEROES_COLLECTION = "Card Heroes Collection";
        public const string BOOKS_COLLECTION = "Books Collection";
        public const string PETS_COLLECTION = "Pets Collection";
        public const string CARD_CAPTAINS_COLLECTION = "Card Captains Collection";
        public const string COLLABORATION_EQUIPMENTS_COLLECTION = "Collaboration Equipments Collection";
        public const string CARD_MILITARIES_COLLECTION = "Card Militaries Collection";
        public const string CARD_SPELLS_COLLECTION = "Card Spells Collection";
        public const string COLLABORATIONS_COLLECTION = "Collaborations Collection";
        public const string CARD_MONSTERS_COLLECTION = "Card Monsters Collection";
        public const string EQUIPMENTS_COLLECTION = "Equipments Collection";
        public const string MEDALS_COLLECTION = "Medals Collection";
        public const string SKILLS_COLLECTION = "Skills Collection";
        public const string SYMBOLS_COLLECTION = "Symbols Collection";
        public const string TITLES_COLLECTION = "Titles Collection";
        public const string MAGIC_FORMATION_CIRCLES_COLLECTION = "Magic Formation Circles Collection";
        public const string RELICS_COLLECTION = "Relics Collection";
        public const string CARD_COLONELS_COLLECTION = "Card Colonels Collection";
        public const string CARD_GENERALS_COLLECTION = "Card Generals Collection";
        public const string CARD_ADMIRALS_COLLECTION = "Card Admirals Collection";
        public const string CARD_SOLDIERS_COLLECTION = "Card Soldiers Collection";
        public const string BORDERS_COLLECTION = "Borders Collection";
        public const string TALISMANS_COLLECTION = "Talismans Collection";
        public const string PUPPETS_COLLECTION = "Puppets Collection";
        public const string ALCHEMIES_COLLECTION = "Alchemies Collection";
        public const string FORGES_COLLECTION = "Forges Collection";
        public const string LIVES_COLLECTION = "Lives Collection";
        public const string ARTWORKS_COLLECTION = "Artworks Collection";
        public const string SPIRIT_BEASTS_COLLECTION = "Spirit Beasts Collection";
        public const string AVATARS_COLLECTION = "Avatars Collection";
        public const string SPIRIT_CARDS_COLLECTION = "Spirit Cards Collection";
        public const string ARTIFACTS_COLLECTION = "Artifacts Collection";
        public const string ARCHITECTURES_COLLECTION = "Architectures Collection";
        public const string TECHNOLOGIES_COLLECTION = "Technologies Collection";
        public const string VEHICLES_COLLECTION = "Vehicles Collection";
        public const string CORES_COLLECTION = "Cores Collection";
        public const string WEAPONS_COLLECTION = "Weapons Collection";
        public const string ROBOTS_COLLECTION = "Robots Collection";
        public const string BADGES_COLLECTION = "Badges Collection";
        public const string MECHA_BEASTS_COLLECTION = "Mecha Beasts Collection";
        public const string RUNES_COLLECTION = "Runes Collection";
        public const string FURNITURES_COLLECTION = "Furnitures Collection";
        public const string FOODS_COLLECTION = "Foods Collection";
        public const string BEVERAGES_COLLECTION = "Beverages Collection";
        public const string BUILDINGS_COLLECTION = "Buildings Collection";
        public const string PLANTS_COLLECTION = "Plants Collection";
        public const string FASHIONS_COLLECTION = "Fashions Collection";
        public const string EMOJIS_COLLECTION = "Emojis Collection";
        public const string OUTFITS_COLLECTION = "Outfits Collection";
    }
    public static class Level
    {
        public static class CodeName
        {
            // ========================================================
            // UPGRADE LEVEL FEATURES (UPGLF1 -> UPGLF50)
            // ========================================================
            public const string UPGRADE_USERS_LEVEL = "upgrade_users_level_feature";
            public const string UPGRADE_ACHIEVEMENTS_LEVEL = "upgrade_achievements_level_feature";
            public const string UPGRADE_CARD_HEROES_LEVEL = "upgrade_card_heroes_level_feature";
            public const string UPGRADE_BOOKS_LEVEL = "upgrade_books_level_feature";
            public const string UPGRADE_PETS_LEVEL = "upgrade_pets_level_feature";
            public const string UPGRADE_CARD_CAPTAINS_LEVEL = "upgrade_card_captains_level_feature";
            public const string UPGRADE_COLLABORATION_EQUIPMENTS_LEVEL = "upgrade_collaboration_equipments_level_feature";
            public const string UPGRADE_CARD_MILITARIES_LEVEL = "upgrade_card_militaries_level_feature";
            public const string UPGRADE_CARD_SPELLS_LEVEL = "upgrade_card_spells_level_feature";
            public const string UPGRADE_COLLABORATIONS_LEVEL = "upgrade_collaborations_level_feature";
            public const string UPGRADE_CARD_MONSTERS_LEVEL = "upgrade_card_monsters_level_feature";
            public const string UPGRADE_EQUIPMENTS_LEVEL = "upgrade_equipments_level_feature";
            public const string UPGRADE_MEDALS_LEVEL = "upgrade_medals_level_feature";
            public const string UPGRADE_SKILLS_LEVEL = "upgrade_skills_level_feature";
            public const string UPGRADE_SYMBOLS_LEVEL = "upgrade_symbols_level_feature";
            public const string UPGRADE_TITLES_LEVEL = "upgrade_titles_level_feature";
            public const string UPGRADE_MAGIC_FORMATION_CIRCLES_LEVEL = "upgrade_magic_formation_circles_level_feature";
            public const string UPGRADE_RELICS_LEVEL = "upgrade_relics_level_feature";
            public const string UPGRADE_CARD_COLONELS_LEVEL = "upgrade_card_colonels_level_feature";
            public const string UPGRADE_CARD_GENERALS_LEVEL = "upgrade_card_generals_level_feature";
            public const string UPGRADE_CARD_ADMIRALS_LEVEL = "upgrade_card_admirals_level_feature";
            public const string UPGRADE_CARD_SOLDIERS_LEVEL = "upgrade_card_soldiers_level_feature";
            public const string UPGRADE_BORDERS_LEVEL = "upgrade_borders_level_feature";
            public const string UPGRADE_TALISMANS_LEVEL = "upgrade_talismans_level_feature";
            public const string UPGRADE_PUPPETS_LEVEL = "upgrade_puppets_level_feature";
            public const string UPGRADE_ALCHEMIES_LEVEL = "upgrade_alchemies_level_feature";
            public const string UPGRADE_FORGES_LEVEL = "upgrade_forges_level_feature";
            public const string UPGRADE_CARD_LIVES_LEVEL = "upgrade_card_lives_level_feature";
            public const string UPGRADE_ARTWORKS_LEVEL = "upgrade_artworks_level_feature";
            public const string UPGRADE_SPIRIT_BEASTS_LEVEL = "upgrade_spirit_beasts_level_feature";
            public const string UPGRADE_AVATARS_LEVEL = "upgrade_avatars_level_feature";
            public const string UPGRADE_SPIRIT_CARDS_LEVEL = "upgrade_spirit_cards_level_feature";
            public const string UPGRADE_ARTIFACTS_LEVEL = "upgrade_artifacts_level_feature";
            public const string UPGRADE_ARCHITECTURES_LEVEL = "upgrade_architectures_level_feature";
            public const string UPGRADE_TECHNOLOGIES_LEVEL = "upgrade_technologies_level_feature";
            public const string UPGRADE_VEHICLES_LEVEL = "upgrade_vehicles_level_feature";
            public const string UPGRADE_CORES_LEVEL = "upgrade_cores_level_feature";
            public const string UPGRADE_WEAPONS_LEVEL = "upgrade_weapons_level_feature";
            public const string UPGRADE_ROBOTS_LEVEL = "upgrade_robots_level_feature";
            public const string UPGRADE_BADGES_LEVEL = "upgrade_badges_level_feature";
            public const string UPGRADE_MECHA_BEASTS_LEVEL = "upgrade_mecha_beasts_level_feature";
            public const string UPGRADE_RUNES_LEVEL = "upgrade_runes_level_feature";
            public const string UPGRADE_FURNITURES_LEVEL = "upgrade_furnitures_level_feature";
            public const string UPGRADE_FOODS_LEVEL = "upgrade_foods_level_feature";
            public const string UPGRADE_BEVERAGES_LEVEL = "upgrade_beverages_level_feature";
            public const string UPGRADE_BUILDINGS_LEVEL = "upgrade_buildings_level_feature";
            public const string UPGRADE_PLANTS_LEVEL = "upgrade_plants_level_feature";
            public const string UPGRADE_FASHIONS_LEVEL = "upgrade_fashions_level_feature";
            public const string UPGRADE_EMOJIS_LEVEL = "upgrade_emojis_level_feature";
            public const string UPGRADE_OUTFITS_LEVEL = "upgrade_outfits_level_feature";
        }
    }
    public static class Star
    {
        public static class CodeName
        {
            // ========================================================
            // UPGRADE STAR FEATURES (UPGSF1 -> UPGSF50)
            // ========================================================
            public const string UPGRADE_USERS_STAR = "upgrade_users_star_feature";
            public const string UPGRADE_ACHIEVEMENTS_STAR = "upgrade_achievements_star_feature";
            public const string UPGRADE_CARD_HEROES_STAR = "upgrade_card_heroes_star_feature";
            public const string UPGRADE_BOOKS_STAR = "upgrade_books_star_feature";
            public const string UPGRADE_PETS_STAR = "upgrade_pets_star_feature";
            public const string UPGRADE_CARD_CAPTAINS_STAR = "upgrade_card_captains_star_feature";
            public const string UPGRADE_COLLABORATION_EQUIPMENTS_STAR = "upgrade_collaboration_equipments_star_feature";
            public const string UPGRADE_CARD_MILITARIES_STAR = "upgrade_card_militaries_star_feature";
            public const string UPGRADE_CARD_SPELLS_STAR = "upgrade_card_spells_star_feature";
            public const string UPGRADE_COLLABORATIONS_STAR = "upgrade_collaborations_star_feature";
            public const string UPGRADE_CARD_MONSTERS_STAR = "upgrade_card_monsters_star_feature";
            public const string UPGRADE_EQUIPMENTS_STAR = "upgrade_equipments_star_feature";
            public const string UPGRADE_MEDALS_STAR = "upgrade_medals_star_feature";
            public const string UPGRADE_SKILLS_STAR = "upgrade_skills_star_feature";
            public const string UPGRADE_SYMBOLS_STAR = "upgrade_symbols_star_feature";
            public const string UPGRADE_TITLES_STAR = "upgrade_titles_star_feature";
            public const string UPGRADE_MAGIC_FORMATION_CIRCLES_STAR = "upgrade_magic_formation_circles_star_feature";
            public const string UPGRADE_RELICS_STAR = "upgrade_relics_star_feature";
            public const string UPGRADE_CARD_COLONELS_STAR = "upgrade_card_colonels_star_feature";
            public const string UPGRADE_CARD_GENERALS_STAR = "upgrade_card_generals_star_feature";
            public const string UPGRADE_CARD_ADMIRALS_STAR = "upgrade_card_admirals_star_feature";
            public const string UPGRADE_CARD_SOLDIERS_STAR = "upgrade_card_soldiers_star_feature";
            public const string UPGRADE_BORDERS_STAR = "upgrade_borders_star_feature";
            public const string UPGRADE_TALISMANS_STAR = "upgrade_talismans_star_feature";
            public const string UPGRADE_PUPPETS_STAR = "upgrade_puppets_star_feature";
            public const string UPGRADE_ALCHEMIES_STAR = "upgrade_alchemies_star_feature";
            public const string UPGRADE_FORGES_STAR = "upgrade_forges_star_feature";
            public const string UPGRADE_CARD_LIVES_STAR = "upgrade_card_lives_star_feature";
            public const string UPGRADE_ARTWORKS_STAR = "upgrade_artworks_star_feature";
            public const string UPGRADE_SPIRIT_BEASTS_STAR = "upgrade_spirit_beasts_star_feature";
            public const string UPGRADE_AVATARS_STAR = "upgrade_avatars_star_feature";
            public const string UPGRADE_SPIRIT_CARDS_STAR = "upgrade_spirit_cards_star_feature";
            public const string UPGRADE_ARTIFACTS_STAR = "upgrade_artifacts_star_feature";
            public const string UPGRADE_ARCHITECTURES_STAR = "upgrade_architectures_star_feature";
            public const string UPGRADE_TECHNOLOGIES_STAR = "upgrade_technologies_star_feature";
            public const string UPGRADE_VEHICLES_STAR = "upgrade_vehicles_star_feature";
            public const string UPGRADE_CORES_STAR = "upgrade_cores_star_feature";
            public const string UPGRADE_WEAPONS_STAR = "upgrade_weapons_star_feature";
            public const string UPGRADE_ROBOTS_STAR = "upgrade_robots_star_feature";
            public const string UPGRADE_BADGES_STAR = "upgrade_badges_star_feature";
            public const string UPGRADE_MECHA_BEASTS_STAR = "upgrade_mecha_beasts_star_feature";
            public const string UPGRADE_RUNES_STAR = "upgrade_runes_star_feature";
            public const string UPGRADE_FURNITURES_STAR = "upgrade_furnitures_star_feature";
            public const string UPGRADE_FOODS_STAR = "upgrade_foods_star_feature";
            public const string UPGRADE_BEVERAGES_STAR = "upgrade_beverages_star_feature";
            public const string UPGRADE_BUILDINGS_STAR = "upgrade_buildings_star_feature";
            public const string UPGRADE_PLANTS_STAR = "upgrade_plants_star_feature";
            public const string UPGRADE_FASHIONS_STAR = "upgrade_fashions_star_feature";
            public const string UPGRADE_EMOJIS_STAR = "upgrade_emojis_star_feature";
            public const string UPGRADE_OUTFITS_STAR = "upgrade_outfits_star_feature";
        }
    }
    public static class Affinity
    {
        public static class CodeName
        {
            // ========================================================
            // UPGRADE STAR FEATURES (UPGSF1 -> UPGSF50)
            // ========================================================
            public const string UPGRADE_USERS_AFFINITY = "upgrade_users_affinity_feature";
            public const string UPGRADE_ACHIEVEMENTS_AFFINITY = "upgrade_achievements_affinity_feature";
            public const string UPGRADE_CARD_HEROES_AFFINITY = "upgrade_card_heroes_affinity_feature";
            public const string UPGRADE_BOOKS_AFFINITY = "upgrade_books_affinity_feature";
            public const string UPGRADE_PETS_AFFINITY = "upgrade_pets_affinity_feature";
            public const string UPGRADE_CARD_CAPTAINS_AFFINITY = "upgrade_card_captains_affinity_feature";
            public const string UPGRADE_COLLABORATION_EQUIPMENTS_AFFINITY = "upgrade_collaboration_equipments_affinity_feature";
            public const string UPGRADE_CARD_MILITARIES_AFFINITY = "upgrade_card_militaries_affinity_feature";
            public const string UPGRADE_CARD_SPELLS_AFFINITY = "upgrade_card_spells_affinity_feature";
            public const string UPGRADE_COLLABORATIONS_AFFINITY = "upgrade_collaborations_affinity_feature";
            public const string UPGRADE_CARD_MONSTERS_AFFINITY = "upgrade_card_monsters_affinity_feature";
            public const string UPGRADE_EQUIPMENTS_AFFINITY = "upgrade_equipments_affinity_feature";
            public const string UPGRADE_MEDALS_AFFINITY = "upgrade_medals_affinity_feature";
            public const string UPGRADE_SKILLS_AFFINITY = "upgrade_skills_affinity_feature";
            public const string UPGRADE_SYMBOLS_AFFINITY = "upgrade_symbols_affinity_feature";
            public const string UPGRADE_TITLES_AFFINITY = "upgrade_titles_affinity_feature";
            public const string UPGRADE_MAGIC_FORMATION_CIRCLES_AFFINITY = "upgrade_magic_formation_circles_affinity_feature";
            public const string UPGRADE_RELICS_AFFINITY = "upgrade_relics_affinity_feature";
            public const string UPGRADE_CARD_COLONELS_AFFINITY = "upgrade_card_colonels_affinity_feature";
            public const string UPGRADE_CARD_GENERALS_AFFINITY = "upgrade_card_generals_affinity_feature";
            public const string UPGRADE_CARD_ADMIRALS_AFFINITY = "upgrade_card_admirals_affinity_feature";
            public const string UPGRADE_CARD_SOLDIERS_AFFINITY = "upgrade_card_soldiers_affinity_feature";
            public const string UPGRADE_BORDERS_AFFINITY = "upgrade_borders_affinity_feature";
            public const string UPGRADE_TALISMANS_AFFINITY = "upgrade_talismans_affinity_feature";
            public const string UPGRADE_PUPPETS_AFFINITY = "upgrade_puppets_affinity_feature";
            public const string UPGRADE_ALCHEMIES_AFFINITY = "upgrade_alchemies_affinity_feature";
            public const string UPGRADE_FORGES_AFFINITY = "upgrade_forges_affinity_feature";
            public const string UPGRADE_CARD_LIVES_AFFINITY = "upgrade_card_lives_affinity_feature";
            public const string UPGRADE_ARTWORKS_AFFINITY = "upgrade_artworks_affinity_feature";
            public const string UPGRADE_SPIRIT_BEASTS_AFFINITY = "upgrade_spirit_beasts_affinity_feature";
            public const string UPGRADE_AVATARS_AFFINITY = "upgrade_avatars_affinity_feature";
            public const string UPGRADE_SPIRIT_CARDS_AFFINITY = "upgrade_spirit_cards_affinity_feature";
            public const string UPGRADE_ARTIFACTS_AFFINITY = "upgrade_artifacts_affinity_feature";
            public const string UPGRADE_ARCHITECTURES_AFFINITY = "upgrade_architectures_affinity_feature";
            public const string UPGRADE_TECHNOLOGIES_AFFINITY = "upgrade_technologies_affinity_feature";
            public const string UPGRADE_VEHICLES_AFFINITY = "upgrade_vehicles_affinity_feature";
            public const string UPGRADE_CORES_AFFINITY = "upgrade_cores_affinity_feature";
            public const string UPGRADE_WEAPONS_AFFINITY = "upgrade_weapons_affinity_feature";
            public const string UPGRADE_ROBOTS_AFFINITY = "upgrade_robots_affinity_feature";
            public const string UPGRADE_BADGES_AFFINITY = "upgrade_badges_affinity_feature";
            public const string UPGRADE_MECHA_BEASTS_AFFINITY = "upgrade_mecha_beasts_affinity_feature";
            public const string UPGRADE_RUNES_AFFINITY = "upgrade_runes_affinity_feature";
            public const string UPGRADE_FURNITURES_AFFINITY = "upgrade_furnitures_affinity_feature";
            public const string UPGRADE_FOODS_AFFINITY = "upgrade_foods_affinity_feature";
            public const string UPGRADE_BEVERAGES_AFFINITY = "upgrade_beverages_affinity_feature";
            public const string UPGRADE_BUILDINGS_AFFINITY = "upgrade_buildings_affinity_feature";
            public const string UPGRADE_PLANTS_AFFINITY = "upgrade_plants_affinity_feature";
            public const string UPGRADE_FASHIONS_AFFINITY = "upgrade_fashions_affinity_feature";
            public const string UPGRADE_EMOJIS_AFFINITY = "upgrade_emojis_affinity_feature";
            public const string UPGRADE_OUTFITS_AFFINITY = "upgrade_outfits_affinity_feature";
        }
    }
    public static class Anime
    {
        public const string ONE_PIECE = "One Piece";
        public const string NARUTO = "Naruto";
        public const string DRAGON_BALL = "Dragon Ball";
        public const string FAIRY_TAIL = "Fairy Tail";
        public const string SWORD_ART_ONLINE = "Sword Art Online";
        public const string DEMON_SLAYER = "Demon Slayer";
        public const string BLEACH = "Bleach";
        public const string JUJUTSU_KAISEN = "Jujutsu Kaisen";
        public const string BLACK_CLOVER = "Black Clover";
        public const string HUNTER_X_HUNTER = "Hunter X Hunter";
        public const string ONE_PUNCH_MAN = "One Punch Man";
    }
    public static class Emblem
    {
        public const string FACTION_A = "Faction_A";
        public const string FACTION_B = "Faction_B";
        public const string FACTION_C = "Faction_C";
        public const string FACTION_D = "Faction_D";
        public const string FACTION_E = "Faction_E";
    }
    public static class Class
    {
        public const string CASTER = "Caster";
        public const string DEFENDER = "Defender";
        public const string GUARD = "Guard";
        public const string MEDIC = "Medic";
        public const string SNIPER = "Sniper";
        public const string SPECIALIST = "Specialist";
        public const string SUPPORTER = "Supporter";
        public const string VANGUARD = "Vanguard";
        public static class Caster
        {
            public const string BLAST_CASTER = "Blast_Caster";
            public const string CHAIN_CASTER = "Chain_Caster";
            public const string CORE_CASTER = "Core_Caster";
            public const string MECH_ACCORD_CASTER = "Mech-Accord_Caster";
            public const string MYSTIC_CASTER = "Mystic_Caster";
            public const string PHALANX_CASTER = "Phalanx_Caster";
            public const string PRIMAL_CASTER = "Primal_Caster";
            public const string SHAPER_CASTER = "Shaper_Caster";
            public const string SPLASH_CASTER = "Splash_Caster";
        }
        public static class Defender
        {
            public const string ARTS_PROTECTOR_DEFENDER = "Arts_Protector_Defender";
            public const string DUELIST_DEFENDER = "Duelist_Defender";
            public const string FORTRESS_DEFENDER = "Fortress_Defender";
            public const string GUARDIAN_DEFENDER = "Guardian_Defender";
            public const string JUGGERNAUT_DEFENDER = "Juggernaut_Defender";
            public const string PROTECTOR_DEFENDER = "Protector_Defender";
            public const string SENTINEL_PROTECTOR_DEFENDER = "Sentinel_Protector_Defender";
        }
        public static class Guard
        {
            public const string ARTS_FIGHTER_GUARD = "Arts_Fighter_Guard";
            public const string CENTURION_GUARD = "Centurion_Guard";
            public const string CRUSHER_GUARD = "Crusher_Guard";
            public const string DREADNOUGHT_GUARD = "Dreadnought_Guard";
            public const string FIGHTER_GUARD = "Fighter_Guard";
            public const string INSTRUCOR_GUARD = "Instructor_Guard";
            public const string LIBERATOR_GUARD = "Liberator_Guard";
            public const string LORD_GUARD = "Lord_Guard";
            public const string MESHA_GUARD = "Musha_Guard";
            public const string REAPER_GUARD = "Reaper_Guard";
            public const string SWORDMASTER_GUARD = "Swordmaster_Guard";
        }
        public static class Medic
        {
            public const string CHAIN_MEDIC = "Chain_Medic";
            public const string INCANTATION_MEDIC = "Incantation_Medic";
            public const string MEDIC_MEDIC = "Medic_Medic";
            public const string MULTI_TARGET_MEDIC = "Multi-target_Medic";
            public const string THERAPIST_MEDIC = "Therapist_Medic";
            public const string WANDERING_MEDIC = "Wandering_Medic";
        }
        public static class Sniper
        {
            public const string ARTILLERYMAN_SNIPER = "Artilleryman_Sniper";
            public const string BESIEGER_SNIPER = "Besieger_Sniper";
            public const string DEADEYE_SNIPER = "Deadeye_Sniper";
            public const string FLINGER_SNIPER = "Flinger_Sniper";
            public const string HEAVYSHOOTER_SNIPER = "Heavyshooter_Sniper";
            public const string HUNTER_SNIPER = "Hunter_Sniper";
            public const string MARKSMAN_SNIPER = "Marksman_Sniper";
            public const string SPREADSHOOTER_SNIPER = "Spreadshooter_Sniper";
        }
        public static class Specialist
        {
            public const string AMBUSHER_SPECIALIST = "Ambusher_Specialist";
            public const string DOLLKEEPER_SPECIALIST = "Dollkeeper_Specialist";
            public const string EXECUTOR_SPECIALIST = "Executor_Specialist";
            public const string GEEK_SPECIALIST = "Geek_Specialist";
            public const string HOOKMASTER_SPECIALIST = "Hookmaster_Specialist";
            public const string MERCHANT_SPECIALIST = "Merchant_Specialist";
            public const string PUSH_STROKER_SPECIALIST = "Push_Stroker_Specialist";
            public const string TRAPMASTER_SPECIALIST = "Trapmaster_Specialist";
        }
        public static class Supporter
        {
            public const string ABJURER_SUPPORTER = "Abjurer_Supporter";
            public const string ARTIFICER_SUPPORTER = "Artificer_Supporter";
            public const string BARD_SUPPORTER = "Bard_Supporter";
            public const string DECEL_BINDER_SUPPORTER = "Decel_Binder_Supporter";
            public const string HEXER_SUPPORTER = "Hexer_Supporter";
            public const string RITUALIST_SUPPORTER = "Ritualist_Supporter";
            public const string SUMMONER_SUPPORTER = "Summoner_Supporter";
        }
        public static class Vanguard
        {
            public const string AGENT_VANGUARD = "Agent_Vanguard";
            public const string CHARGER_VANGUARD = "Charger_Vanguard";
            public const string PIONEER_VANGUARD = "Pioneer_Vanguard";
            public const string STANDARD_BEARER_VANGUARD = "Standard_Bearer_Vanguard";
            public const string TACTICIAN_VANGUARD = "Tactician_Vanguard";
        }
    }
    public static class Market
    {
        public const string RARE_MARKET = "Rare Market";
        public const string ULTRA_RARE_MARKET = "Ultra Rare Market";
        public const string LEGENDARY_MARKET = "Legendary Market";
        public const string MYSTIC_MARKET = "Mystic Market";
        public const string RARE_MATERIAL_ITEM = "Material–R";
        public const string ULTRA_RARE_MATERIAL_ITEM = "Material–UR";
        public const string LEGENDARY_MATERIAL_ITEM = "Material–LG";
        public const string MYSTIC_MATERIAL_ITEM = "Material–MR";
    }
    public static class Research
    {
        public const string HOUSING = "Housing";
        public const string INFRASTRUCTURE = "Infrastructure";
        public const string LOGISTICS = "Logistics";
        public const string SANITATION = "Sanitation";
        public const string TRANSPORTATION = "Transportation";
        public const string URBANIZATION = "Urbanization";
        public const string UTILITIES = "Utilities";
        public const string WASTE = "Waste";
        public const string WATER = "Water";
        public const string FACILITIES = "Facilities";

        public const string CONSTRUCTION = "Construction";
        public const string ENERGY = "Energy";
        public const string ENGINEERING = "Engineering";
        public const string INDUSTRY = "Industry";
        public const string MANUFACTURING = "Manufacturing";
        public const string MATERIALS = "Materials";
        public const string POWER = "Power";
        public const string RESOURCE = "Resource";
        public const string SYSTEM = "System";
        public const string MECHANICS = "Mechanics";

        public const string ARMOR = "Armor";
        public const string DEFENSE = "Defense";
        public const string DISASTER = "Disaster";
        public const string EMERGENCY = "Emergency";
        public const string MILITARY = "Military";
        public const string SAFETY = "Safety";
        public const string SHIELDING = "Shielding";
        public const string WEAPONS = "Weapons";
        public const string FORTIFICATION = "Fortification";
        public const string TACTICS = "Tactics";

        public const string COMMERCE = "Commerce";
        public const string ECONOMY = "Economy";
        public const string FINANCE = "Finance";
        public const string INVESTMENT = "Investment";
        public const string PRODUCTIVITY = "Productivity";
        public const string TRADE = "Trade";
        public const string MARKET = "Market";
        public const string ENTERPRISE = "Enterprise";
        public const string SUPPLY = "Supply";
        public const string DISTRIBUTION = "Distribution";

        public const string CLIMATE = "Climate";
        public const string CONSERVATION = "Conservation";
        public const string ECOLOGY = "Ecology";
        public const string ENVIRONMENT = "Environment";
        public const string POLLUTION = "Pollution";
        public const string RECYCLING = "Recycling";
        public const string SUSTAINABILITY = "Sustainability";
        public const string RESTORATION = "Restoration";
        public const string RENEWABLES = "Renewables";
        public const string PRESERVATION = "Preservation";

        public const string ASCENSION = "Ascension";
        public const string COLONIZATION = "Colonization";
        public const string DIMENSIONAL = "Dimensional";
        public const string EXPANSION = "Expansion";
        public const string EXPLORATION = "Exploration";
        public const string MEGASTRUCTURE = "Megastructure";
        public const string SINGULARITY = "Singularity";
        public const string TERRAFORMING = "Terraforming";
        public const string TIME = "Time";
        public const string COSMOLOGY = "Cosmology";

        public const string EPIDEMIOLOGY = "Epidemiology";
        public const string GENETICS = "Genetics";
        public const string HEALTH = "Health";
        public const string LONGEVITY = "Longevity";
        public const string MEDICINE = "Medicine";
        public const string IMMUNOLOGY = "Immunology";
        public const string BIOTECH = "Biotech";
        public const string PHARMACEUTICALS = "Pharmaceuticals";
        public const string NUTRITION = "Nutrition";
        public const string REGENERATION = "Regeneration";

        public const string AI = "AI";
        public const string COMMUNICATION = "Communication";
        public const string CYBERSECURITY = "Cybersecurity";
        public const string DATA = "Data";
        public const string INFORMATION = "Information";
        public const string NETWORKING = "Networking";
        public const string SECURITY = "Security";
        public const string SURVEILLANCE = "Surveillance";
        public const string ANALYTICS = "Analytics";
        public const string CONTROL = "Control";

        public const string AUTOMATION = "Automation";
        public const string BIOLOGY = "Biology";
        public const string CHEMISTRY = "Chemistry";
        public const string COMPUTING = "Computing";
        public const string NANOTECHNOLOGY = "Nanotechnology";
        public const string PHYSICS = "Physics";
        public const string QUANTUM = "Quantum";
        public const string ROBOTICS = "Robotics";
        public const string SCIENCE = "Science";
        public const string INNOVATION = "Innovation";

        public const string CULTURE = "Culture";
        public const string DEMOGRAPHY = "Demography";
        public const string EDUCATION = "Education";
        public const string GOVERNANCE = "Governance";
        public const string HAPPINESS = "Happiness";
        public const string LAW = "Law";
        public const string POLICY = "Policy";
        public const string POPULATION = "Population";
        public const string SOCIETY = "Society";
        public const string CIVICS = "Civics";
    }
    public static class Archive
    {
        public const string ARCHIVE_I = "Archive I";
        public const string ARCHIVE_II = "Archive II";
        public const string ARCHIVE_III = "Archive III";
        public const string ARCHIVE_IV = "Archive IV";
        public const string ARCHIVE_V = "Archive V";
        public const string ARCHIVE_VI = "Archive VI";
        public const string ARCHIVE_VII = "Archive VII";
        public const string ARCHIVE_VIII = "Archive VIII";
        public const string ARCHIVE_IX = "Archive IX";
        public const string ARCHIVE_X = "Archive X";
        public const string ARCHIVE_XI = "Archive XI";
        public const string ARCHIVE_XII = "Archive XII";
        public const string ARCHIVE_XIII = "Archive XIII";
        public const string ARCHIVE_XIV = "Archive XIV";
        public const string ARCHIVE_XV = "Archive XV";
        public const string ARCHIVE_XVI = "Archive XVI";
        public const string ARCHIVE_XVII = "Archive XVII";
        public const string ARCHIVE_XVIII = "Archive XVIII";
        public const string ARCHIVE_XIX = "Archive XIX";
        public const string ARCHIVE_XX = "Archive XX";
        public const string ARCHIVE_XXI = "Archive XXI";
        public const string ARCHIVE_XXII = "Archive XXII";
        public const string ARCHIVE_XXIII = "Archive XXIII";
        public const string ARCHIVE_XXIV = "Archive XXIV";
        public const string ARCHIVE_XXV = "Archive XXV";
        public const string ARCHIVE_XXVI = "Archive XXVI";
        public const string ARCHIVE_XXVII = "Archive XXVII";
        public const string ARCHIVE_XXVIII = "Archive XXVIII";
        public const string ARCHIVE_XXIX = "Archive XXIX";
        public const string ARCHIVE_XXX = "Archive XXX";
        public const string ARCHIVE_XXXI = "Archive XXXI";
        public const string ARCHIVE_XXXII = "Archive XXXII";
        public const string ARCHIVE_XXXIII = "Archive XXXIII";
        public const string ARCHIVE_XXXIV = "Archive XXXIV";
        public const string ARCHIVE_XXXV = "Archive XXXV";
        public const string ARCHIVE_XXXVI = "Archive XXXVI";
        public const string ARCHIVE_XXXVII = "Archive XXXVII";
        public const string ARCHIVE_XXXVIII = "Archive XXXVIII";
        public const string ARCHIVE_XXXIX = "Archive XXXIX";
    }
    public static class Universe
    {
        public const string UNIVERSE_I = "Universe I";
        public const string UNIVERSE_II = "Universe II";
        public const string UNIVERSE_III = "Universe III";
        public const string UNIVERSE_IV = "Universe IV";
        public const string UNIVERSE_V = "Universe V";
        public const string UNIVERSE_VI = "Universe VI";
        public const string UNIVERSE_VII = "Universe VII";
        public const string UNIVERSE_VIII = "Universe VIII";
        public const string UNIVERSE_IX = "Universe IX";
        public const string UNIVERSE_X = "Universe X";
    }
    public static class HIIN
    {
        public const string HIIN_I = "HIIN I";
        public const string HIIN_II = "HIIN II";
        public const string HIIN_III = "HIIN III";
        public const string HIIN_IV = "HIIN IV";
        public const string HIIN_V = "HIIN V";
        public const string HIIN_VI = "HIIN VI";
        public const string HIIN_VII = "HIIN VII";
        public const string HIIN_VIII = "HIIN VIII";
        public const string HIIN_IX = "HIIN IX";
        public const string HIIN_X = "HIIN X";
    }
    public static class SSWN
    {
        public const string SSWN_I = "SSWN I";
        public const string SSWN_II = "SSWN II";
        public const string SSWN_III = "SSWN III";
        public const string SSWN_IV = "SSWN IV";
        public const string SSWN_V = "SSWN V";
        public const string SSWN_VI = "SSWN VI";
        public const string SSWN_VII = "SSWN VII";
        public const string SSWN_VIII = "SSWN VIII";
        public const string SSWN_IX = "SSWN IX";
        public const string SSWN_X = "SSWN X";
    }
    public static class HITN
    {
        public const string HITN_I = "HITN I";
        public const string HITN_II = "HITN II";
        public const string HITN_III = "HITN III";
        public const string HITN_IV = "HITN IV";
        public const string HITN_V = "HITN V";
        public const string HITN_VI = "HITN VI";
        public const string HITN_VII = "HITN VII";
        public const string HITN_VIII = "HITN VIII";
        public const string HITN_IX = "HITN IX";
        public const string HITN_X = "HITN X";
    }
    public static class HIHN
    {
        public const string HIHN_I = "HIHN I";
        public const string HIHN_II = "HIHN II";
        public const string HIHN_III = "HIHN III";
        public const string HIHN_IV = "HIHN IV";
        public const string HIHN_V = "HIHN V";
        public const string HIHN_VI = "HIHN VI";
        public const string HIHN_VII = "HIHN VII";
        public const string HIHN_VIII = "HIHN VIII";
        public const string HIHN_IX = "HIHN IX";
        public const string HIHN_X = "HIHN X";
    }
    public static class HIEN
    {
        public const string HIEN_I = "HIEN I";
        public const string HIEN_II = "HIEN II";
        public const string HIEN_III = "HIEN III";
        public const string HIEN_IV = "HIEN IV";
        public const string HIEN_V = "HIEN V";
        public const string HIEN_VI = "HIEN VI";
        public const string HIEN_VII = "HIEN VII";
        public const string HIEN_VIII = "HIEN VIII";
        public const string HIEN_IX = "HIEN IX";
        public const string HIEN_X = "HIEN X";
    }
    public static class HICA
    {
        public const string HICA_I = "HICA I";
        public const string HICA_II = "HICA II";
        public const string HICA_III = "HICA III";
        public const string HICA_IV = "HICA IV";
        public const string HICA_V = "HICA V";
        public const string HICA_VI = "HICA VI";
        public const string HICA_VII = "HICA VII";
        public const string HICA_VIII = "HICA VIII";
        public const string HICA_IX = "HICA IX";
        public const string HICA_X = "HICA X";
    }
    public static class HIRN
    {
        public const string HIRN_I = "HIRN I";
        public const string HIRN_II = "HIRN II";
        public const string HIRN_III = "HIRN III";
        public const string HIRN_IV = "HIRN IV";
        public const string HIRN_V = "HIRN V";
        public const string HIRN_VI = "HIRN VI";
        public const string HIRN_VII = "HIRN VII";
        public const string HIRN_VIII = "HIRN VIII";
        public const string HIRN_IX = "HIRN IX";
        public const string HIRN_X = "HIRN X";
    }
    public static class HIDC
    {
        public const string HIDC_I = "HIDC I";
        public const string HIDC_II = "HIDC II";
        public const string HIDC_III = "HIDC III";
        public const string HIDC_IV = "HIDC IV";
        public const string HIDC_V = "HIDC V";
        public const string HIDC_VI = "HIDC VI";
        public const string HIDC_VII = "HIDC VII";
        public const string HIDC_VIII = "HIDC VIII";
        public const string HIDC_IX = "HIDC IX";
        public const string HIDC_X = "HIDC X";
    }
    public static class HICB
    {
        public const string HICB_I = "HICB I";
        public const string HICB_II = "HICB II";
        public const string HICB_III = "HICB III";
        public const string HICB_IV = "HICB IV";
        public const string HICB_V = "HICB V";
        public const string HICB_VI = "HICB VI";
        public const string HICB_VII = "HICB VII";
        public const string HICB_VIII = "HICB VIII";
        public const string HICB_IX = "HICB IX";
        public const string HICB_X = "HICB X";
    }
    public static class HISN
    {
        public const string HISN_I = "HISN I";
        public const string HISN_II = "HISN II";
        public const string HISN_III = "HISN III";
        public const string HISN_IV = "HISN IV";
        public const string HISN_V = "HISN V";
        public const string HISN_VI = "HISN VI";
        public const string HISN_VII = "HISN VII";
        public const string HISN_VIII = "HISN VIII";
        public const string HISN_IX = "HISN IX";
        public const string HISN_X = "HISN X";
    }
    public static class CosmicImprint
    {
        public const string COSMIC_IMPRINT_I = "Cosmic Imprint I";
        public const string COSMIC_IMPRINT_II = "Cosmic Imprint II";
        public const string COSMIC_IMPRINT_III = "Cosmic Imprint III";
        public const string COSMIC_IMPRINT_IV = "Cosmic Imprint IV";
        public const string COSMIC_IMPRINT_V = "Cosmic Imprint V";
        public const string COSMIC_IMPRINT_VI = "Cosmic Imprint VI";
        public const string COSMIC_IMPRINT_VII = "Cosmic Imprint VII";
        public const string COSMIC_IMPRINT_VIII = "Cosmic Imprint VIII";
        public const string COSMIC_IMPRINT_IX = "Cosmic Imprint IX";
        public const string COSMIC_IMPRINT_X = "Cosmic Imprint X";
    }
    public static class PrimordialImprint
    {
        public const string PRIMORDIAL_IMPRINT_I = "Primordial Imprint I";
        public const string PRIMORDIAL_IMPRINT_II = "Primordial Imprint II";
        public const string PRIMORDIAL_IMPRINT_III = "Primordial Imprint III";
        public const string PRIMORDIAL_IMPRINT_IV = "Primordial Imprint IV";
        public const string PRIMORDIAL_IMPRINT_V = "Primordial Imprint V";
        public const string PRIMORDIAL_IMPRINT_VI = "Primordial Imprint VI";
        public const string PRIMORDIAL_IMPRINT_VII = "Primordial Imprint VII";
        public const string PRIMORDIAL_IMPRINT_VIII = "Primordial Imprint VIII";
        public const string PRIMORDIAL_IMPRINT_IX = "Primordial Imprint IX";
        public const string PRIMORDIAL_IMPRINT_X = "Primordial Imprint X";
    }
    public static class PathOfLordImprint
    {
        public const string PATH_OF_LORD_IMPRINT_I = "Path Of Lord Imprint I";
        public const string PATH_OF_LORD_IMPRINT_II = "Path Of Lord Imprint II";
        public const string PATH_OF_LORD_IMPRINT_III = "Path Of Lord Imprint III";
        public const string PATH_OF_LORD_IMPRINT_IV = "Path Of Lord Imprint IV";
        public const string PATH_OF_LORD_IMPRINT_V = "Path Of Lord Imprint V";
        public const string PATH_OF_LORD_IMPRINT_VI = "Path Of Lord Imprint VI";
        public const string PATH_OF_LORD_IMPRINT_VII = "Path Of Lord Imprint VII";
        public const string PATH_OF_LORD_IMPRINT_VIII = "Path Of Lord Imprint VIII";
        public const string PATH_OF_LORD_IMPRINT_IX = "Path Of Lord Imprint IX";
        public const string PATH_OF_LORD_IMPRINT_X = "Path Of Lord Imprint X";
        public const string PATH_OF_LORD_IMPRINT_XI = "Path Of Lord Imprint XI";
        public const string PATH_OF_LORD_IMPRINT_XII = "Path Of Lord Imprint XII";
        public const string PATH_OF_LORD_IMPRINT_XIII = "Path Of Lord Imprint XIII";
        public const string PATH_OF_LORD_IMPRINT_XIV = "Path Of Lord Imprint XIV";
        public const string PATH_OF_LORD_IMPRINT_XV = "Path Of Lord Imprint XV";
        public const string PATH_OF_LORD_IMPRINT_XVI = "Path Of Lord Imprint XVI";
        public const string PATH_OF_LORD_IMPRINT_XVII = "Path Of Lord Imprint XVII";
        public const string PATH_OF_LORD_IMPRINT_XVIII = "Path Of Lord Imprint XVIII";
        public const string PATH_OF_LORD_IMPRINT_XIX = "Path Of Lord Imprint XIX";
        public const string PATH_OF_LORD_IMPRINT_XX = "Path Of Lord Imprint XX";
        public const string PATH_OF_LORD_IMPRINT_XXI = "Path Of Lord Imprint XXI";
        public const string PATH_OF_LORD_IMPRINT_XXII = "Path Of Lord Imprint XXII";
        public const string PATH_OF_LORD_IMPRINT_XXIII = "Path Of Lord Imprint XXIII";
        public const string PATH_OF_LORD_IMPRINT_XXIV = "Path Of Lord Imprint XXIV";
    }
    public static class Module
    {
        public const string MODULE_BREAKTHROUGH = "Module Breakthrough";
        public const string MODULE_AWAKENING = "Module Awakening";
        public const string MODULE_ASCENSION = "Module Ascension";
        public const string MODULE_RESONANCE = "Module Resonance";
        public const string MODULE_ENHANCEMENT = "Module Enhancement";
        public const string MODULE_REFINEMENT = "Module Refinement";
        public const string MODULE_EVOLUTION = "Module Evolution";
        public const string MODULE_APOTHEOSIS = "Module Apotheosis";
        public const string MODULE_ENGRAVING = "Module Engraving";
        public const string MODULE_SANCTIFICATION = "Module Sanctification";
        public const string MODULE_SYNCHRONIZATION = "Module Synchronization";
        public const string MODULE_INTEGRATION = "Module Integration";
    }
    public static class Upgrade
    {
        public const string UPGRADE_BREAKTHROUGH = "Upgrade Breakthrough";
        public const string UPGRADE_AWAKENING = "Upgrade Awakening";
        public const string UPGRADE_ASCENSION = "Upgrade Ascension";
        public const string UPGRADE_RESONANCE = "Upgrade Resonance";
        public const string UPGRADE_ENHANCEMENT = "Upgrade Enhancement";
        public const string UPGRADE_REFINEMENT = "Upgrade Refinement";
        public const string UPGRADE_EVOLUTION = "Upgrade Evolution";
        public const string UPGRADE_APOTHEOSIS = "Upgrade Apotheosis";
        public const string UPGRADE_ENGRAVING = "Upgrade Engraving";
        public const string UPGRADE_SANCTIFICATION = "Upgrade Sanctification";
        public const string UPGRADE_SYNCHRONIZATION = "Upgrade Synchronization";
        public const string UPGRADE_INTEGRATION = "Upgrade Integration";
    }
    public static class MainMenuSet1
    {
        public const string EQUIPMENTS = "Equipments";
        public const string REALM = "Realm";
        public const string UPGRADE = "Upgrade";
        public const string APTITUDE = "Aptitude";
        public const string AFFINITY = "Affinity";
        public const string BLESSING = "Blessing";
        public const string CORE = "Core";
        public const string PHYSIQUE = "Physique";
        public const string BLOODLINE = "Bloodline";

        public const string OMNIVISION = "Omnivision";
        public const string OMNIPOTENCE = "Omnipotence";
        public const string OMNIPRESENCE = "Omnipresence";
        public const string OMNISCIENCE = "Omniscience";
        public const string OMNIVORY = "Omnivory";
        public const string ANGEL = "Angel";
        public const string DEMON = "Demon";

        public const string SWORD = "Sword";
        public const string SPEAR = "Spear";
        public const string SHIELD = "Shield";
        public const string BOW = "Bow";
        public const string GUN = "Gun";
        public const string CYBER = "Cyber";
        public const string FAIRY = "Fairy";
    }
    public static class MainMenuSet2
    {
        public const string DARK_POWER = "Dark Power";
        public const string LIGHT_POWER = "Light Power";
        public const string FIRE_POWER = "Fire Power";
        public const string ICE_POWER = "Ice Power";
        public const string EARTH_POWER = "Earth Power";
        public const string THUNDER_POWER = "Thunder Power";
        public const string LIFE_POWER = "Life Power";
        public const string SPACE_POWER = "Space Power";
        public const string TIME_POWER = "Time Power";

        public const string NANOTECH = "Nanotech";
        public const string QUANTUM_POWER = "Quantum Power";
        public const string HOLOGRAPHY = "Holography";
        public const string PLASMA = "Plasma";
        public const string BIOMECH = "Biomech";
        public const string CRYOTECH = "Cryotech";
        public const string PSIONICS = "Psionics";

        public const string NEUROTECH = "Neurotech";
        public const string ANTIMATTER = "Antimatter";
        public const string PHANTOMWARE = "Phantomware";
        public const string GRAVITECH = "Gravitech";
        public const string AETHERNET = "Aethernet";
        public const string STARFORGE = "Starforge";
        public const string ORBITALIS = "Orbitalis";
    }
    public static class MainMenuSet3
    {
        //Set 3
        public const string AZATHOTH = "Azathoth";
        public const string YOG_SOTHOTH = "Yog-Sothoth";
        public const string NYARLATHOTEP = "Nyarlathotep";
        public const string SHUB_NIGGURATH = "Shub-Niggurath";
        public const string NIHORATH = "Nihorath";
        public const string AEONAX = "Aeonax";
        public const string SERAPHIROS = "Seraphiros";
        public const string THORINDAR = "Thorindar";
        public const string ZILTHROS = "Zilthros";

        public const string KHORAZAL = "Khorazal";
        public const string IXITHRA = "Ixithra";
        public const string OMNITHEUS = "Omnitheus";
        public const string PHYRIXA = "Phyrixa";
        public const string ATHERION = "Atherion";
        public const string VORATHOS = "Vorathos";
        public const string TENEBRIS = "Tenebris";

        public const string XYLKOR = "Xylkor";
        public const string VELTHARION = "Veltharion";
        public const string ARCANOS = "Arcanos";
        public const string DOLOMATH = "Dolomath";
        public const string ARATHOR = "Arathor";
        public const string XYPHOS = "Xyphos";
        public const string VAELITH = "Vaelith";
    }
    public static class MainMenuSet4
    {
        //Set 4
        public const string ZARX = "Zarx";
        public const string RAIK = "Raik";
        public const string DRAX = "Drax";
        public const string KRON = "Kron";
        public const string ZOLT = "Zolt";
        public const string GORR = "Gorr";
        public const string RYZE = "Ryze";
        public const string JAXX = "Jaxx";
        public const string THAR = "Thar";

        public const string VORN = "Vorn";
        public const string NYX = "Nyx";
        public const string AROS = "Aros";
        public const string HEX = "Hex";
        public const string LORN = "Lorn";
        public const string BAXX = "Baxx";
        public const string ZEPH = "Zeph";

        public const string KAEL = "Kael";
        public const string DRAV = "Drav";
        public const string TORN = "Torn";
        public const string MYRR = "Myrr";
        public const string VASK = "Vask";
        public const string JORR = "Jorr";
        public const string QUEN = "Quen";
    }
    public static class MainMenuSet5
    {
        public const string ASTRAL_VOICE = "Astral Voice";
        public const string BRANCH_BLADE_SONG = "Branch Blade Song";
        public const string CHAOS_JAZZ = "Chaos Jazz";
        public const string CHAOTIC_METAL = "Chaotic Metal";
        public const string DAWN_S_BLOOM = "Dawn s Bloom";
        public const string FANGED_METAL = "Fanged Metal";
        public const string FREEDOM_BLUES = "Freedom Blues";
        public const string HORMONE_PUNK = "Hormone Punk";
        public const string INFERNO_METAL = "Inferno Metal";
        public const string KING_OF_THE_SUMMIT = "King Of The Summit";
        public const string MOONLIGHT_LULLABY = "Moonlight Lullaby";
        public const string PHAETON_S_MELODY = "Phaeton s Melody";
        public const string POLAR_METAL = "Polar Metal";
        public const string PROTO_PUNK = "Proto Punk";
        public const string PUFFER_ELECTRO = "Puffer Electro";
        public const string SHADOW_HARMONY = "Shadow Harmony";
        public const string SHOCKSTAR_DISCO = "Shockstar Disco";
        public const string SOUL_ROCK = "Soul Rock";
        public const string SWING_JAZZ = "Swing Jazz";
        public const string THUNDER_METAL = "Thunder Metal";
        public const string WOODPECKER_ELECTRO = "Woodpecker Electro";
        public const string YUNKUI_TALES = "Yunkui Tales";
        public const string CHIP = "Chip";
    }
    public static class MainMenuSet6
    {
        public const string FLUX = "Flux";
        public const string NEXUS = "Nexus";
        public const string ECLIPSE = "Eclipse";
        public const string OBLIVION = "Oblivion";
        public const string CATALYST = "Catalyst";
        public const string AXIOM = "Axiom";
        public const string PARALLAX = "Parallax";
        public const string ENTROPY = "Entropy";
        public const string SINGULARITY_POWER = "Singularity Power";
        public const string GENESIS = "Genesis";
        public const string INFERNUM = "Infernum";
        public const string ELYSIUM = "Elysium";
        public const string APOTHEON = "Apotheon";
        public const string PARAGON = "Paragon";
        public const string NULLITY = "Nullity";
        public const string CATACLYSM = "Cataclysm";
        public const string EMPYREAN = "Empyrean";
        public const string HYPERION = "Hyperion";
        public const string DOMINION = "Dominion";
        public const string ZENITH = "Zenith";
        public const string OBLIVIUM = "Oblivium";
        public const string HELIX = "Helix";
        public const string UMBRA = "Umbra";
    }
    public static class MainMenuSet7
    {
        public const string AXIOMATA = "Axiomata";
        public const string CONTINUUM = "Continuum";
        public const string NOVA = "Nova";
        public const string PARADOX = "Paradox";
        public const string ABYSSAL = "Abyssal";
        public const string ARCANE = "Arcane";
        public const string ETERNUM = "Eternum";
        public const string LUMINARY = "Luminary";
        public const string COSMOS = "Cosmos";
        public const string ASTRION = "Astrion";
        public const string NEOTERRA = "Neoterra";
        public const string HORIZON = "Horizon";
        public const string NEXARIUM = "Nexarium";
        public const string CHRONYX = "Chronyx";
        public const string FERRUMAX = "Ferrumax";
        public const string COGNITUM = "Cognitum";
        public const string ASHFRAME = "Ashframe";
        public const string THRENODY = "Threnody";
        public const string MORVANE = "Morvane";
        public const string VELKRYN = "Velkryn";
        public const string XARPHIS = "Xarphis";
        public const string OMNIVEX = "Omnivex";
        public const string KAELTHRA = "Kaelthra";
    }
    public static class Master
    {
        public const string MASTER_OF_BEAST = "Master Of Beast";
        public const string MASTER_OF_DRAGON = "Master Of Dragon";
        public const string MASTER_OF_MAGIC = "Master Of Magic";
        public const string MASTER_OF_MUSIC = "Master Of Music";
        public const string MASTER_OF_SCIENCE = "Master Of Science";
        public const string MASTER_OF_SPIRIT = "Master Of Spirit";
        public const string MASTER_OF_WEAPON = "Master Of Weapon";
        public const string MASTER_OF_CHEMICAL = "Master Of Chemical";
        public const string MASTER_OF_PHYSICAL = "Master Of Physical";
        public const string MASTER_OF_ATOMIC = "Master Of Atomic";
        public const string MASTER_OF_MENTAL = "Master Of Mental";
    }
    public static class Equipment
    {
        public const string AMNITUS = "Amnitus_Equipment";
        public const string ANGELIS = "Angelis_Equipment";
        public const string BELLION = "Bellion_Equipment";
        public const string BENZAMIN = "Benzamin_Equipment";
        public const string CELESTIAL = "Celestial_Equipment";
        public const string CEVERUS = "Ceverus_Equipment";
        public const string DELIUS = "Delius_Equipment";
        public const string DOMITIUS = "Domitius_Equipment";
        public const string EVERLYN = "Everlyn_Equipment";
        public const string EXTRA = "Extra_Equipment";
        public const string FAILTUS = "Faltus_Equipment";
        public const string FEALAN = "Fealan_Equipment";
        public const string GAMMA = "Gamma_Equipment";
        public const string GEM = "Gem_Equipment";
        public const string HAGORO = "Hagoro_Equipment";
        public const string HAKALITE = "Hakalite_Equipment";
        public const string IGNIS = "Ignis_Equipment";
        public const string IVITUS = "Ivitus_Equipment";
        public const string JORVAN = "Jorvan_Equipment";
        public const string JULLIAN = "Jullian_Equipment";
        public const string KARIS = "Karis_Equipment";
        public const string KARMUS = "Karmus_Equipment";
        public const string LOTUS = "Lotus_Equipment";
        public const string LUMINIUS = "Luminius_Equipment";
        public const string MACUS = "Macus_Equipment";
        public const string MORGANIS = "Morganis_Equipment";
        public const string NIMIGAZIN = "Nimigazin_Equipment";
        public const string NOVA = "Nova_Equipment";
        public const string OMONITUS = "Omonitus_Equipment";
        public const string OMEGA = "Omega_Equipment";
        public const string PARIUS = "Parius_Equipment";
        public const string PYROS = "Pyros_Equipment";
        public const string QIYANTUS = "Qiyantus_Equipment";
        public const string QUASAR = "Quasar_Equipment";
        public const string RAINBOW = "Rainbow_Equipment";
        public const string REDVENGER = "Redvenger_Equipment";
        public const string SOULS = "Souls_Equipment";
        public const string SYNCROHARON = "Syncroharon_Equipment";
        public const string TARIAN = "Tarian_Equipment";
        public const string TEYRIC = "Teyric_Equipment";
        public const string UNI = "Uni_Equipment";
        public const string ULTRION = "Ultrion_Equipment";
        public const string VARETHION = "Varethion_Equipment";
        public const string VELMIRA = "Velmira_Equipment";
        public const string WENLITHAR = "Wenlithar_Equipment";
        public const string WYRMORA = "Wyrmora_Equipment";
        public const string XALTHEON = "Xaltheon_Equipment";
        public const string XYRALIS = "Xyralis_Equipment";
        public const string YLORAN = "Yloran_Equipment";
        public const string YVARION = "Yvarion_Equipment";
        public const string ZODIAC = "Zodiac_Equipment";
        public const string ZEROX = "Zerox_Equipment";
    }
    public static class ScienceFiction
    {
        public const string SCIENCE_FICTION_I = "Science Fiction I";
        public const string SCIENCE_FICTION_II = "Science Fiction II";
        public const string SCIENCE_FICTION_III = "Science Fiction III";
        public const string SCIENCE_FICTION_IV = "Science Fiction IV";
        public const string SCIENCE_FICTION_V = "Science Fiction V";
        public const string SCIENCE_FICTION_VI = "Science Fiction VI";
        public const string SCIENCE_FICTION_VII = "Science Fiction VII";
        public const string SCIENCE_FICTION_VIII = "Science Fiction VIII";
        public const string SCIENCE_FICTION_IX = "Science Fiction IX";
        public const string SCIENCE_FICTION_X = "Science Fiction X";
        public const string SCIENCE_FICTION_XI = "Science Fiction XI";
        public const string SCIENCE_FICTION_XII = "Science Fiction XII";
        public const string SCIENCE_FICTION_XIII = "Science Fiction XIII";
        public const string SCIENCE_FICTION_XIV = "Science Fiction XIV";
        public const string SCIENCE_FICTION_XV = "Science Fiction XV";
        public const string SCIENCE_FICTION_XVI = "Science Fiction XVI";
        public const string SCIENCE_FICTION_XVII = "Science Fiction XVII";
        public const string SCIENCE_FICTION_XVIII = "Science Fiction XVIII";
        public const string SCIENCE_FICTION_XIX = "Science Fiction XIX";
        public const string SCIENCE_FICTION_XX = "Science Fiction XX";
    }
    public static class Realm
    {
        public static class Type
        {
            public const string VITAL = "vital";
            public const string SPIRIT = "spirit";
            public const string ARCANE = "arcane";
        }
        public static class Step
        {
            public const string TRANSCENDENT = "TRANSCENDENT";
            public const string DETACHED = "DETACHED";
            public const string SUPREME_POWER = "SUPREME_POWER";
            public const string SOVEREIGN = "SOVEREIGN";
            public const string FLAWLESS = "FLAWLESS";
            public const string PINNACLE = "PINNACLE";
            public const string ULTIMATE_DAO = "ULTIMATE_DAO";
            public const string ORIGIN_SOURCE = "ORIGIN_SOURCE";
            public const string PRIMORDIAL = "PRIMORDIAL";
            public const string MYSTIC = "MYSTIC";
            public const string SAINT = "SAINT";
            public const string HEAVENLY_FATE = "HEAVENLY_FATE";
            public const string DAO_EMBODIMENT = "DAO_EMBODIMENT";
            public const string MYRIAD_DAOS = "MYRIAD_DAOS";
            public const string DIVINE = "DIVINE";
            public const string APOCALYPSE = "APOCALYPSE";
            public const string MYRIAD_PHENOMENA = "MYRIAD_PHENOMENA";
            public const string CREATION_LORD = "CREATION_LORD";
            public const string IMMORTAL = "IMMORTAL";
            public const string ETERNAL = "ETERNAL";
        }

        public static class Ascension
        {
            public const string APPRENTICE = "APPRENTICE";
            public const string MARTIAL_WARRIOR = "MARTIAL_WARRIOR";
            public const string SPIRIT_MASTER = "SPIRIT_MASTER";
            public const string GRANDMASTER = "GRANDMASTER";
            public const string MARTIAL_MASTER = "MARTIAL_MASTER";
            public const string KING = "KING";
            public const string EMPEROR = "EMPEROR";
            public const string HEAVENLY_KING = "HEAVENLY_KING";
            public const string HEAVENLY_EMPEROR = "HEAVENLY_EMPEROR";
            public const string HEAVENLY_MONARCH = "HEAVENLY_MONARCH";
            public const string HEAVENLY_VENERABLE = "HEAVENLY_VENERABLE";
            public const string SOVEREIGN_EMPEROR = "SOVEREIGN_EMPEROR";
            public const string GREAT_EMPEROR = "GREAT_EMPEROR";
            public const string ANCIENT_EMPEROR = "ANCIENT_EMPEROR";
            public const string ANCESTRAL_EMPEROR = "ANCESTRAL_EMPEROR";
            public const string SUPREME = "SUPREME";
            public const string PARAMOUNT = "PARAMOUNT";
            public const string ULTIMATE_DAO = "ULTIMATE_DAO";
            public const string DAO_MONARCH = "DAO_MONARCH";
            public const string DAO_VENERABLE = "DAO_VENERABLE";
            public const string DAO_ANCESTOR = "DAO_ANCESTOR";
            public const string DIVINE_KING = "DIVINE_KING";
            public const string DIVINE_SAINT = "DIVINE_SAINT";
            public const string DIVINE_EMPEROR = "DIVINE_EMPEROR";
            public const string DIVINE_ANCESTOR = "DIVINE_ANCESTOR";
            public const string FINALITY = "FINALITY";
        }

        public static class Major
        {
            public const string LUMLIA = "LUMLIA";
            public const string NYXLIA = "NYXLIA";
            public const string SOLTHLIA = "SOLTHLIA";
            public const string DRAVLIA = "DRAVLIA";
            public const string PYTHERLIA = "PYTHERLIA";
            public const string FAYLIA = "FAYLIA";
            public const string OBLIVIA = "OBLIVIA";
            public const string MYTHLIA = "MYTHLIA";
            public const string KYTHERLIA = "KYTHERLIA";
            public const string AELLIA = "AELLIA";
            public const string VYLORIA = "VYLORIA";
            public const string ZERLIA = "ZERLIA";
            public const string QUENLIA = "QUENLIA";
            public const string THYRLIA = "THYRLIA";
            public const string ORVALIA = "ORVALIA";
            public const string CYRALIA = "CYRALIA";
            public const string EPHILIA = "EPHILIA";
            public const string ROVLIA = "ROVLIA";
            public const string SYLPHLIA = "SYLPHLIA";
            public const string NYVALIA = "NYVALIA";
            public const string RINELIA = "RINELIA";
            public const string VELOLIA = "VELOLIA";
            public const string SERALIA = "SERALIA";
            public const string AURELIA = "AURELIA";
            public const string ELALIA = "ELALIA";
            public const string THALOLIA = "THALOLIA";
            public const string VALELIA = "VALELIA";
            public const string CAELIA = "CAELIA";
            public const string AETHERLIA = "AETHERLIA";
            public const string ARTALIA = "ARTALIA";
            public const string MICRALIA = "MICRALIA";
            public const string ATOMELIA = "ATOMELIA";
            public const string PARTELIA = "PARTELIA";
            public const string QUANTILIA = "QUANTILIA";
            public const string ESSELIA = "ESSELIA";
            public const string SUBTERIA = "SUBTERIA";
            public const string FUNDALIA = "FUNDALIA";
            public const string PRIMELIA = "PRIMELIA";
            public const string ARCHELIA = "ARCHELIA";
            public const string BERTALIA = "BERTALIA";
            public const string FORMELIA = "FORMELIA";
            public const string ASTERLIA = "ASTERLIA";
            public const string VELTHLIA = "VELTHLIA";
            public const string EIDORLIA = "EIDORLIA";
            public const string NORELIA = "NORELIA";
            public const string CAELORLIA = "CAELORLIA";
            public const string ABYSSLIA = "ABYSSLIA";
            public const string ORINERLIA = "ORINERLIA";
            public const string ZENITHLIA = "ZENITHLIA";
            public const string MATELIA = "MATELIA";
            public const string CORLIA = "CORLIA";
            public const string SYNLIAN = "SYNLIAN";
            public const string MERLIA = "MERLIA";
            public const string UNILIA = "UNILIA";
            public const string ASSIMLIA = "ASSIMLIA";
            public const string HOMELIA = "HOMELIA";
            public const string AEQULIA = "AEQULIA";
            public const string OMNILIA = "OMNILIA";
            public const string TOTALLIA = "TOTALLIA";
            public const string NAMELIA = "NAMELIA";
            public const string MENTHALIA = "MENTHALIA";
            public const string VOLUNTLIA = "VOLUNTLIA";
            public const string CLARILIA = "CLARILIA";
            public const string VERILIA = "VERILIA";
            public const string DEEPLIA = "DEEPLIA";
            public const string MYSTLIA = "MYSTLIA";
            public const string VERITIA = "VERITIA";
            public const string ABSOLIA = "ABSOLIA";
            public const string TRUTHLIA = "TRUTHLIA";
            public const string PHETALIA = "PHETALIA";
            public const string EGOLIA = "EGOLIA";
            public const string NULLIA = "NULLIA";
            public const string ZENLIA = "ZENLIA";
            public const string SILENCLIA = "SILENCLIA";
            public const string VACULIA = "VACULIA";
            public const string OBLIA = "OBLIA";
            public const string UNLIA = "UNLIA";
            public const string VOIDLIA = "VOIDLIA";
            public const string NIRLIA = "NIRLIA";
            public const string DETALIA = "DETALIA";
            public const string SOURLIA = "SOURLIA";
            public const string INILIA = "INILIA";
            public const string NATURLIA = "NATURLIA";
            public const string RUSTLIA = "RUSTLIA";
            public const string ORIGINLIA = "ORIGINLIA";
            public const string ROOTLIA = "ROOTLIA";
            public const string ANCILIA = "ANCILIA";
            public const string PURILIA = "PURILIA";
            public const string TRUELIA = "TRUELIA";
            public const string FERNALIA = "FERNALIA";
            public const string DOMINLIA = "DOMINLIA";
            public const string IMPERLIA = "IMPERLIA";
            public const string SOVERELIA = "SOVERELIA";
            public const string OMNIALIA = "OMNIALIA";
            public const string ULTILIA = "ULTILIA";
            public const string PARALIA = "PARALIA";
            public const string EXCELLIA = "EXCELLIA";
            public const string INFILIA = "INFILIA";
            public const string TRANSLIA = "TRANSLIA";
            public const string ETERLIA = "ETERLIA";
        }

        public static class Path
        {
            public const string PATH_ULTIMATE = "PATH_ULTIMATE";
            public const string PATH_DOMAIN = "PATH_DOMAIN";
            public const string PATH_MYTH = "PATH_MYTH";
            public const string PATH_TRUTH = "PATH_TRUTH";
            public const string PATH_MYRIAD_PHENOMENA = "PATH_MYRIAD_PHENOMENA";
            public const string PATH_PRINCIPLE = "PATH_PRINCIPLE";
            public const string PATH_EERIE = "PATH_EERIE";
            public const string PATH_CIVILIZATION = "PATH_CIVILIZATION";
            public const string PATH_SELF = "PATH_SELF";
            public const string PATH_ALL_BEINGS = "PATH_ALL_BEINGS";
            public const string PATH_ELEMENTS = "PATH_ELEMENTS";
            public const string PATH_STARS = "PATH_STARS";
            public const string PATH_LIFE_AND_DEATH = "PATH_LIFE_AND_DEATH";
            public const string PATH_DECEPTION = "PATH_DECEPTION";
            public const string PATH_BEASTS = "PATH_BEASTS";
            public const string PATH_FLORA = "PATH_FLORA";
            public const string PATH_POISON = "PATH_POISON";
            public const string PATH_SUN = "PATH_SUN";
            public const string PATH_MOON = "PATH_MOON";
            public const string PATH_ARTS = "PATH_ARTS";
            public const string PATH_SIN = "PATH_SIN";
            public const string PATH_VIRTUE = "PATH_VIRTUE";
            public const string PATH_FATE = "PATH_FATE";
            public const string PATH_MACHINERY = "PATH_MACHINERY";
        }

        public static class Branch
        {
            public const string BRANCH_ULTIMATE_SWORDSMAN = "BRANCH_ULTIMATE_SWORDSMAN";
            public const string BRANCH_ULTIMATE_ARCHER = "BRANCH_ULTIMATE_ARCHER";
            public const string BRANCH_ULTIMATE_CAVALIER = "BRANCH_ULTIMATE_CAVALIER";
            public const string BRANCH_ULTIMATE_LANCER = "BRANCH_ULTIMATE_LANCER";
            public const string BRANCH_ULTIMATE_EXECUTIONER = "BRANCH_ULTIMATE_EXECUTIONER";
            public const string BRANCH_ULTIMATE_SHIELDBEARER = "BRANCH_ULTIMATE_SHIELDBEARER";
            public const string BRANCH_ULTIMATE_PUGILIST = "BRANCH_ULTIMATE_PUGILIST";
            public const string BRANCH_ULTIMATE_ASSASSIN = "BRANCH_ULTIMATE_ASSASSIN";
            public const string BRANCH_ULTIMATE_HEAVY_INFANTRY = "BRANCH_ULTIMATE_HEAVY_INFANTRY";
            public const string BRANCH_ULTIMATE_CHESS_MASTER = "BRANCH_ULTIMATE_CHESS_MASTER";
            public const string BRANCH_ULTIMATE_TEN_TURN_UNIFICATION = "BRANCH_ULTIMATE_TEN_TURN_UNIFICATION";
            public const string BRANCH_DOMAIN_FOUNDATIONAL_INFRASTRUCTURE = "BRANCH_DOMAIN_FOUNDATIONAL_INFRASTRUCTURE";
            public const string BRANCH_DOMAIN_CORE_SYSTEMS = "BRANCH_DOMAIN_CORE_SYSTEMS";
            public const string BRANCH_DOMAIN_DEFENSE_AND_SECURITY = "BRANCH_DOMAIN_DEFENSE_AND_SECURITY";
            public const string BRANCH_DOMAIN_ECONOMY_AND_PRODUCTION = "BRANCH_DOMAIN_ECONOMY_AND_PRODUCTION";
            public const string BRANCH_DOMAIN_ENVIRONMENT_AND_SUSTAINABILITY = "BRANCH_DOMAIN_ENVIRONMENT_AND_SUSTAINABILITY";
            public const string BRANCH_DOMAIN_EXPANSION_AND_EXPLORATION = "BRANCH_DOMAIN_EXPANSION_AND_EXPLORATION";
            public const string BRANCH_DOMAIN_HEALTH_AND_LIFE = "BRANCH_DOMAIN_HEALTH_AND_LIFE";
            public const string BRANCH_DOMAIN_INFORMATION_AND_CONTROL = "BRANCH_DOMAIN_INFORMATION_AND_CONTROL";
            public const string BRANCH_DOMAIN_SCIENCE_AND_TECHNOLOGY = "BRANCH_DOMAIN_SCIENCE_AND_TECHNOLOGY";
            public const string BRANCH_DOMAIN_SOCIETY_AND_POPULATION = "BRANCH_DOMAIN_SOCIETY_AND_POPULATION";
            public const string BRANCH_DOMAIN_TEN_TURN_UNIFICATION = "BRANCH_DOMAIN_TEN_TURN_UNIFICATION";
            public const string BRANCH_MYTH_MATTER_AND_ENERGY = "BRANCH_MYTH_MATTER_AND_ENERGY";
            public const string BRANCH_MYTH_TIME_AND_SPACE = "BRANCH_MYTH_TIME_AND_SPACE";
            public const string BRANCH_MYTH_LIFE_AND_EVOLUTION = "BRANCH_MYTH_LIFE_AND_EVOLUTION";
            public const string BRANCH_MYTH_SOUL_AND_THE_DARK_REALM = "BRANCH_MYTH_SOUL_AND_THE_DARK_REALM";
            public const string BRANCH_MYTH_WISDOM_AND_TRUTH = "BRANCH_MYTH_WISDOM_AND_TRUTH";
            public const string BRANCH_MYTH_FAITH_AND_ORDER = "BRANCH_MYTH_FAITH_AND_ORDER";
            public const string BRANCH_MYTH_DREAMS_AND_FEAR = "BRANCH_MYTH_DREAMS_AND_FEAR";
            public const string BRANCH_MYTH_CALAMITY_AND_FATE = "BRANCH_MYTH_CALAMITY_AND_FATE";
            public const string BRANCH_MYTH_GENESIS_AND_CREATION = "BRANCH_MYTH_GENESIS_AND_CREATION";
            public const string BRANCH_MYTH_ULTIMATE_AND_PRIMORDIAL = "BRANCH_MYTH_ULTIMATE_AND_PRIMORDIAL";
            public const string BRANCH_MYTH_TEN_TURN_UNIFICATION = "BRANCH_MYTH_TEN_TURN_UNIFICATION";
            public const string BRANCH_TRUTH_EXISTENCE = "BRANCH_TRUTH_EXISTENCE";
            public const string BRANCH_TRUTH_CAUSALITY = "BRANCH_TRUTH_CAUSALITY";
            public const string BRANCH_TRUTH_NATURAL_LAW = "BRANCH_TRUTH_NATURAL_LAW";
            public const string BRANCH_TRUTH_TIME = "BRANCH_TRUTH_TIME";
            public const string BRANCH_TRUTH_COORDINATES = "BRANCH_TRUTH_COORDINATES";
            public const string BRANCH_TRUTH_COGNITION = "BRANCH_TRUTH_COGNITION";
            public const string BRANCH_TRUTH_SATURATION = "BRANCH_TRUTH_SATURATION";
            public const string BRANCH_TRUTH_KNOWLEDGE = "BRANCH_TRUTH_KNOWLEDGE";
            public const string BRANCH_TRUTH_CALAMITY = "BRANCH_TRUTH_CALAMITY";
            public const string BRANCH_TRUTH_PRIMORDIAL = "BRANCH_TRUTH_PRIMORDIAL";
            public const string BRANCH_TRUTH_TEN_TURN_UNIFICATION = "BRANCH_TRUTH_TEN_TURN_UNIFICATION";
            public const string BRANCH_MYRIAD_MECHANISM_AND_PENAL_LAW = "BRANCH_MYRIAD_MECHANISM_AND_PENAL_LAW";
            public const string BRANCH_MYRIAD_YIN_YANG_AND_VERTICAL_HORIZONTAL_STRATEGY = "BRANCH_MYRIAD_YIN_YANG_AND_VERTICAL_HORIZONTAL_STRATEGY";
            public const string BRANCH_MYRIAD_MARTIAL_SLAUGHTER_AND_QIMEN = "BRANCH_MYRIAD_MARTIAL_SLAUGHTER_AND_QIMEN";
            public const string BRANCH_MYRIAD_NAMES_WORDS_AND_TALISMANIC_SCRIPT = "BRANCH_MYRIAD_NAMES_WORDS_AND_TALISMANIC_SCRIPT";
            public const string BRANCH_MYRIAD_AGRICULTURE_PULSE_AND_MEDICINE = "BRANCH_MYRIAD_AGRICULTURE_PULSE_AND_MEDICINE";
            public const string BRANCH_MYRIAD_MOHIST_PHILOSOPHY_AND_ENLIGHTENMENT = "BRANCH_MYRIAD_MOHIST_PHILOSOPHY_AND_ENLIGHTENMENT";
            public const string BRANCH_MYRIAD_LAW_SLAUGHTER_AND_BATTLE_FORMATIONS = "BRANCH_MYRIAD_LAW_SLAUGHTER_AND_BATTLE_FORMATIONS";
            public const string BRANCH_MYRIAD_DAO_SOUND_LIFE_AND_DEATH = "BRANCH_MYRIAD_DAO_SOUND_LIFE_AND_DEATH";
            public const string BRANCH_MYRIAD_QIMEN_AND_VERTICAL_HORIZONTAL_STRATEGY = "BRANCH_MYRIAD_QIMEN_AND_VERTICAL_HORIZONTAL_STRATEGY";
            public const string BRANCH_MYRIAD_HUNDRED_SCHOOLS_RETURNING_TO_THE_VOID = "BRANCH_MYRIAD_HUNDRED_SCHOOLS_RETURNING_TO_THE_VOID";
            public const string BRANCH_MYRIAD_TEN_TURN_UNIFICATION = "BRANCH_MYRIAD_TEN_TURN_UNIFICATION";
            public const string BRANCH_PRINCIPLE_EXISTENCE = "BRANCH_PRINCIPLE_EXISTENCE";
            public const string BRANCH_PRINCIPLE_CAUSALITY = "BRANCH_PRINCIPLE_CAUSALITY";
            public const string BRANCH_PRINCIPLE_BALANCE = "BRANCH_PRINCIPLE_BALANCE";
            public const string BRANCH_PRINCIPLE_LIMITS = "BRANCH_PRINCIPLE_LIMITS";
            public const string BRANCH_PRINCIPLE_STATE_LOCKING = "BRANCH_PRINCIPLE_STATE_LOCKING";
            public const string BRANCH_PRINCIPLE_RELATIVITY = "BRANCH_PRINCIPLE_RELATIVITY";
            public const string BRANCH_PRINCIPLE_ASSIMILATION = "BRANCH_PRINCIPLE_ASSIMILATION";
            public const string BRANCH_PRINCIPLE_ORDER = "BRANCH_PRINCIPLE_ORDER";
            public const string BRANCH_PRINCIPLE_KNOWLEDGE = "BRANCH_PRINCIPLE_KNOWLEDGE";
            public const string BRANCH_PRINCIPLE_PRIMORDIAL = "BRANCH_PRINCIPLE_PRIMORDIAL";
            public const string BRANCH_PRINCIPLE_TEN_TURN_UNIFICATION = "BRANCH_PRINCIPLE_TEN_TURN_UNIFICATION";
            public const string BRANCH_EERIE_RULES = "BRANCH_EERIE_RULES";
            public const string BRANCH_EERIE_ILLUSION = "BRANCH_EERIE_ILLUSION";
            public const string BRANCH_EERIE_CURSE_SEAL = "BRANCH_EERIE_CURSE_SEAL";
            public const string BRANCH_EERIE_BODY_SNATCHING = "BRANCH_EERIE_BODY_SNATCHING";
            public const string BRANCH_EERIE_VENGEFUL_SPIRIT = "BRANCH_EERIE_VENGEFUL_SPIRIT";
            public const string BRANCH_EERIE_VENGEFUL_OBJECT = "BRANCH_EERIE_VENGEFUL_OBJECT";
            public const string BRANCH_EERIE_DREAMSCAPE = "BRANCH_EERIE_DREAMSCAPE";
            public const string BRANCH_EERIE_FORMLESSNESS = "BRANCH_EERIE_FORMLESSNESS";
            public const string BRANCH_EERIE_MUTATION = "BRANCH_EERIE_MUTATION";
            public const string BRANCH_EERIE_CHAOS = "BRANCH_EERIE_CHAOS";
            public const string BRANCH_EERIE_TEN_TURN_UNIFICATION = "BRANCH_EERIE_TEN_TURN_UNIFICATION";
            public const string BRANCH_CIVILIZATION_ENLIGHTENMENT = "BRANCH_CIVILIZATION_ENLIGHTENMENT";
            public const string BRANCH_CIVILIZATION_LAW = "BRANCH_CIVILIZATION_LAW";
            public const string BRANCH_CIVILIZATION_CRAFT_AND_TECHNOLOGY = "BRANCH_CIVILIZATION_CRAFT_AND_TECHNOLOGY";
            public const string BRANCH_CIVILIZATION_EPOCHS = "BRANCH_CIVILIZATION_EPOCHS";
            public const string BRANCH_CIVILIZATION_WRITING = "BRANCH_CIVILIZATION_WRITING";
            public const string BRANCH_CIVILIZATION_RITES_AND_ETIQUETTE = "BRANCH_CIVILIZATION_RITES_AND_ETIQUETTE";
            public const string BRANCH_CIVILIZATION_CITIES = "BRANCH_CIVILIZATION_CITIES";
            public const string BRANCH_CIVILIZATION_HERITAGE = "BRANCH_CIVILIZATION_HERITAGE";
            public const string BRANCH_CIVILIZATION_COLLAPSE = "BRANCH_CIVILIZATION_COLLAPSE";
            public const string BRANCH_CIVILIZATION_IMMORTALITY = "BRANCH_CIVILIZATION_IMMORTALITY";
            public const string BRANCH_CIVILIZATION_TEN_TURN_UNIFICATION = "BRANCH_CIVILIZATION_TEN_TURN_UNIFICATION";
            public const string BRANCH_SELF_STEADFAST_MIND = "BRANCH_SELF_STEADFAST_MIND";
            public const string BRANCH_SELF_SUCHNESS = "BRANCH_SELF_SUCHNESS";
            public const string BRANCH_SELF_WILLPOWER = "BRANCH_SELF_WILLPOWER";
            public const string BRANCH_SELF_ATTACHMENT = "BRANCH_SELF_ATTACHMENT";
            public const string BRANCH_SELF_MIND_REFLECTION = "BRANCH_SELF_MIND_REFLECTION";
            public const string BRANCH_SELF_HIDDEN_TRACES = "BRANCH_SELF_HIDDEN_TRACES";
            public const string BRANCH_SELF_REFUSAL = "BRANCH_SELF_REFUSAL";
            public const string BRANCH_SELF_DIVIDED_THOUGHT = "BRANCH_SELF_DIVIDED_THOUGHT";
            public const string BRANCH_SELF_RECONSTRUCTION = "BRANCH_SELF_RECONSTRUCTION";
            public const string BRANCH_SELF_SOLE_SELF = "BRANCH_SELF_SOLE_SELF";
            public const string BRANCH_SELF_TEN_TURN_UNIFICATION = "BRANCH_SELF_TEN_TURN_UNIFICATION";
            public const string BRANCH_BEINGS_FAITH = "BRANCH_BEINGS_FAITH";
            public const string BRANCH_BEINGS_HEARTFELT_WISH = "BRANCH_BEINGS_HEARTFELT_WISH";
            public const string BRANCH_BEINGS_SACRIFICIAL_RITES = "BRANCH_BEINGS_SACRIFICIAL_RITES";
            public const string BRANCH_BEINGS_SIX_DESIRES = "BRANCH_BEINGS_SIX_DESIRES";
            public const string BRANCH_BEINGS_EMOTION = "BRANCH_BEINGS_EMOTION";
            public const string BRANCH_BEINGS_HEROIC_SPIRIT = "BRANCH_BEINGS_HEROIC_SPIRIT";
            public const string BRANCH_BEINGS_KARMIC_OBSTRUCTION = "BRANCH_BEINGS_KARMIC_OBSTRUCTION";
            public const string BRANCH_BEINGS_OATH = "BRANCH_BEINGS_OATH";
            public const string BRANCH_BEINGS_REINCARNATION = "BRANCH_BEINGS_REINCARNATION";
            public const string BRANCH_BEINGS_BIRTH = "BRANCH_BEINGS_BIRTH";
            public const string BRANCH_BEINGS_TEN_TURN_UNIFICATION = "BRANCH_BEINGS_TEN_TURN_UNIFICATION";
            public const string BRANCH_ELEMENT_FLAME = "BRANCH_ELEMENT_FLAME";
            public const string BRANCH_ELEMENT_WATER = "BRANCH_ELEMENT_WATER";
            public const string BRANCH_ELEMENT_STORM_WIND = "BRANCH_ELEMENT_STORM_WIND";
            public const string BRANCH_ELEMENT_EARTH_VEIN = "BRANCH_ELEMENT_EARTH_VEIN";
            public const string BRANCH_ELEMENT_THUNDER = "BRANCH_ELEMENT_THUNDER";
            public const string BRANCH_ELEMENT_FROST = "BRANCH_ELEMENT_FROST";
            public const string BRANCH_ELEMENT_METAL = "BRANCH_ELEMENT_METAL";
            public const string BRANCH_ELEMENT_MAGMA = "BRANCH_ELEMENT_MAGMA";
            public const string BRANCH_ELEMENT_CRYSTAL = "BRANCH_ELEMENT_CRYSTAL";
            public const string BRANCH_ELEMENT_FUSION = "BRANCH_ELEMENT_FUSION";
            public const string BRANCH_ELEMENT_TEN_TURN_UNIFICATION = "BRANCH_ELEMENT_TEN_TURN_UNIFICATION";
            public const string BRANCH_STAR_STARGAZER = "BRANCH_STAR_STARGAZER";
            public const string BRANCH_STAR_STARLIGHT = "BRANCH_STAR_STARLIGHT";
            public const string BRANCH_STAR_PLANET = "BRANCH_STAR_PLANET";
            public const string BRANCH_STAR_NEBULA = "BRANCH_STAR_NEBULA";
            public const string BRANCH_STAR_COMET = "BRANCH_STAR_COMET";
            public const string BRANCH_STAR_BLACK_HOLE = "BRANCH_STAR_BLACK_HOLE";
            public const string BRANCH_STAR_CONSTELLATION = "BRANCH_STAR_CONSTELLATION";
            public const string BRANCH_STAR_GRAVITY = "BRANCH_STAR_GRAVITY";
            public const string BRANCH_STAR_VOID = "BRANCH_STAR_VOID";
            public const string BRANCH_STAR_GALAXY = "BRANCH_STAR_GALAXY";
            public const string BRANCH_STAR_TEN_TURN_UNIFICATION = "BRANCH_STAR_TEN_TURN_UNIFICATION";
            public const string BRANCH_LIFE_DEATH_REVIVAL = "BRANCH_LIFE_DEATH_REVIVAL";
            public const string BRANCH_LIFE_DEATH_DECAY = "BRANCH_LIFE_DEATH_DECAY";
            public const string BRANCH_LIFE_DEATH_REINCARNATION = "BRANCH_LIFE_DEATH_REINCARNATION";
            public const string BRANCH_LIFE_DEATH_NECROMANCY = "BRANCH_LIFE_DEATH_NECROMANCY";
            public const string BRANCH_LIFE_DEATH_VITALITY = "BRANCH_LIFE_DEATH_VITALITY";
            public const string BRANCH_LIFE_DEATH_AGING = "BRANCH_LIFE_DEATH_AGING";
            public const string BRANCH_LIFE_DEATH_FLESH = "BRANCH_LIFE_DEATH_FLESH";
            public const string BRANCH_LIFE_DEATH_DESTRUCTION = "BRANCH_LIFE_DEATH_DESTRUCTION";
            public const string BRANCH_LIFE_DEATH_REBIRTH = "BRANCH_LIFE_DEATH_REBIRTH";
            public const string BRANCH_LIFE_DEATH_PHANTOM = "BRANCH_LIFE_DEATH_PHANTOM";
            public const string BRANCH_LIFE_DEATH_TEN_TURN_UNIFICATION = "BRANCH_LIFE_DEATH_TEN_TURN_UNIFICATION";
            public const string BRANCH_DECEPTION_ILLUSIONIST = "BRANCH_DECEPTION_ILLUSIONIST";
            public const string BRANCH_DECEPTION_THIEF = "BRANCH_DECEPTION_THIEF";
            public const string BRANCH_DECEPTION_MASKED = "BRANCH_DECEPTION_MASKED";
            public const string BRANCH_DECEPTION_LIAR = "BRANCH_DECEPTION_LIAR";
            public const string BRANCH_DECEPTION_BETRAYER = "BRANCH_DECEPTION_BETRAYER";
            public const string BRANCH_DECEPTION_CONTRACT_TRICKSTER = "BRANCH_DECEPTION_CONTRACT_TRICKSTER";
            public const string BRANCH_DECEPTION_FORGER = "BRANCH_DECEPTION_FORGER";
            public const string BRANCH_DECEPTION_CHARMER = "BRANCH_DECEPTION_CHARMER";
            public const string BRANCH_DECEPTION_LAWBREAKER = "BRANCH_DECEPTION_LAWBREAKER";
            public const string BRANCH_DECEPTION_CHAOS = "BRANCH_DECEPTION_CHAOS";
            public const string BRANCH_DECEPTION_TEN_TURN_UNIFICATION = "BRANCH_DECEPTION_TEN_TURN_UNIFICATION";
            public const string BRANCH_BEAST_WILD_BEAST = "BRANCH_BEAST_WILD_BEAST";
            public const string BRANCH_BEAST_BIRD = "BRANCH_BEAST_BIRD";
            public const string BRANCH_BEAST_AQUATIC = "BRANCH_BEAST_AQUATIC";
            public const string BRANCH_BEAST_INSECT = "BRANCH_BEAST_INSECT";
            public const string BRANCH_BEAST_DRACONIC = "BRANCH_BEAST_DRACONIC";
            public const string BRANCH_BEAST_SHAPESHIFTER = "BRANCH_BEAST_SHAPESHIFTER";
            public const string BRANCH_BEAST_PACT_BEASTMASTER = "BRANCH_BEAST_PACT_BEASTMASTER";
            public const string BRANCH_BEAST_BEAST_SOVEREIGN = "BRANCH_BEAST_BEAST_SOVEREIGN";
            public const string BRANCH_BEAST_ANCIENT_BEAST = "BRANCH_BEAST_ANCIENT_BEAST";
            public const string BRANCH_BEAST_PACK = "BRANCH_BEAST_PACK";
            public const string BRANCH_BEAST_TEN_TURN_UNIFICATION = "BRANCH_BEAST_TEN_TURN_UNIFICATION";
            public const string BRANCH_FLORA_ELDER_TREE = "BRANCH_FLORA_ELDER_TREE";
            public const string BRANCH_FLORA_BLOSSOM = "BRANCH_FLORA_BLOSSOM";
            public const string BRANCH_FLORA_VINE = "BRANCH_FLORA_VINE";
            public const string BRANCH_FLORA_FUNGUS = "BRANCH_FLORA_FUNGUS";
            public const string BRANCH_FLORA_DEEP_FOREST = "BRANCH_FLORA_DEEP_FOREST";
            public const string BRANCH_FLORA_SEED = "BRANCH_FLORA_SEED";
            public const string BRANCH_FLORA_WOOD_FORM = "BRANCH_FLORA_WOOD_FORM";
            public const string BRANCH_FLORA_HERBALIST = "BRANCH_FLORA_HERBALIST";
            public const string BRANCH_FLORA_ROOT = "BRANCH_FLORA_ROOT";
            public const string BRANCH_FLORA_SYMBIOSIS = "BRANCH_FLORA_SYMBIOSIS";
            public const string BRANCH_FLORA_TEN_TURN_UNIFICATION = "BRANCH_FLORA_TEN_TURN_UNIFICATION";
            public const string BRANCH_POISON_VENOMANCER = "BRANCH_POISON_VENOMANCER";
            public const string BRANCH_POISON_PARASITE = "BRANCH_POISON_PARASITE";
            public const string BRANCH_POISON_PLAGUE = "BRANCH_POISON_PLAGUE";
            public const string BRANCH_POISON_ALCHEMIST = "BRANCH_POISON_ALCHEMIST";
            public const string BRANCH_POISON_ANTIDOTE = "BRANCH_POISON_ANTIDOTE";
            public const string BRANCH_POISON_MIASMA = "BRANCH_POISON_MIASMA";
            public const string BRANCH_POISON_BLOOD_VENOM = "BRANCH_POISON_BLOOD_VENOM";
            public const string BRANCH_POISON_MIND_VENOM = "BRANCH_POISON_MIND_VENOM";
            public const string BRANCH_POISON_MUTATION = "BRANCH_POISON_MUTATION";
            public const string BRANCH_POISON_CORROSION = "BRANCH_POISON_CORROSION";
            public const string BRANCH_POISON_TEN_TURN_UNIFICATION = "BRANCH_POISON_TEN_TURN_UNIFICATION";
            public const string BRANCH_SUN_RADIANCE = "BRANCH_SUN_RADIANCE";
            public const string BRANCH_SUN_SCORCHING_SUN = "BRANCH_SUN_SCORCHING_SUN";
            public const string BRANCH_SUN_GOLDEN_AEGIS = "BRANCH_SUN_GOLDEN_AEGIS";
            public const string BRANCH_SUN_PURIFIER = "BRANCH_SUN_PURIFIER";
            public const string BRANCH_SUN_HALO = "BRANCH_SUN_HALO";
            public const string BRANCH_SUN_DAWN = "BRANCH_SUN_DAWN";
            public const string BRANCH_SUN_LIGHTSPEED = "BRANCH_SUN_LIGHTSPEED";
            public const string BRANCH_SUN_PRISM = "BRANCH_SUN_PRISM";
            public const string BRANCH_SUN_TRUTHLIGHT = "BRANCH_SUN_TRUTHLIGHT";
            public const string BRANCH_SUN_SOLAR_FLAME = "BRANCH_SUN_SOLAR_FLAME";
            public const string BRANCH_SUN_TEN_TURN_UNIFICATION = "BRANCH_SUN_TEN_TURN_UNIFICATION";
            public const string BRANCH_MOON_DARKNESS = "BRANCH_MOON_DARKNESS";
            public const string BRANCH_MOON_MOONLIGHT = "BRANCH_MOON_MOONLIGHT";
            public const string BRANCH_MOON_DREAM = "BRANCH_MOON_DREAM";
            public const string BRANCH_MOON_SHADOW = "BRANCH_MOON_SHADOW";
            public const string BRANCH_MOON_SILENCE = "BRANCH_MOON_SILENCE";
            public const string BRANCH_MOON_MYSTERY = "BRANCH_MOON_MYSTERY";
            public const string BRANCH_MOON_TIDE = "BRANCH_MOON_TIDE";
            public const string BRANCH_MOON_LONG_NIGHT = "BRANCH_MOON_LONG_NIGHT";
            public const string BRANCH_MOON_ECLIPSE = "BRANCH_MOON_ECLIPSE";
            public const string BRANCH_MOON_NOTHINGNESS = "BRANCH_MOON_NOTHINGNESS";
            public const string BRANCH_MOON_TEN_TURN_UNIFICATION = "BRANCH_MOON_TEN_TURN_UNIFICATION";
            public const string BRANCH_ARTS_MUSICIAN = "BRANCH_ARTS_MUSICIAN";
            public const string BRANCH_ARTS_PAINTER = "BRANCH_ARTS_PAINTER";
            public const string BRANCH_ARTS_DANCER = "BRANCH_ARTS_DANCER";
            public const string BRANCH_ARTS_ACTOR = "BRANCH_ARTS_ACTOR";
            public const string BRANCH_ARTS_POET = "BRANCH_ARTS_POET";
            public const string BRANCH_ARTS_SCULPTOR = "BRANCH_ARTS_SCULPTOR";
            public const string BRANCH_ARTS_SINGER = "BRANCH_ARTS_SINGER";
            public const string BRANCH_ARTS_CALLIGRAPHER = "BRANCH_ARTS_CALLIGRAPHER";
            public const string BRANCH_ARTS_ARCHITECT = "BRANCH_ARTS_ARCHITECT";
            public const string BRANCH_ARTS_BEAUTY = "BRANCH_ARTS_BEAUTY";
            public const string BRANCH_ARTS_TEN_TURN_UNIFICATION = "BRANCH_ARTS_TEN_TURN_UNIFICATION";
            public const string BRANCH_SIN_SLAUGHTER = "BRANCH_SIN_SLAUGHTER";
            public const string BRANCH_SIN_GREED = "BRANCH_SIN_GREED";
            public const string BRANCH_SIN_HATRED = "BRANCH_SIN_HATRED";
            public const string BRANCH_SIN_REBELLION = "BRANCH_SIN_REBELLION";
            public const string BRANCH_SIN_ARSON = "BRANCH_SIN_ARSON";
            public const string BRANCH_SIN_HERESY = "BRANCH_SIN_HERESY";
            public const string BRANCH_SIN_ENSLAVEMENT = "BRANCH_SIN_ENSLAVEMENT";
            public const string BRANCH_SIN_RIOT = "BRANCH_SIN_RIOT";
            public const string BRANCH_SIN_CORRUPTION = "BRANCH_SIN_CORRUPTION";
            public const string BRANCH_SIN_MALICE = "BRANCH_SIN_MALICE";
            public const string BRANCH_SIN_TEN_TURN_UNIFICATION = "BRANCH_SIN_TEN_TURN_UNIFICATION";
            public const string BRANCH_VIRTUE_HEALER = "BRANCH_VIRTUE_HEALER";
            public const string BRANCH_VIRTUE_PROTECTOR = "BRANCH_VIRTUE_PROTECTOR";
            public const string BRANCH_VIRTUE_COMPASSION = "BRANCH_VIRTUE_COMPASSION";
            public const string BRANCH_VIRTUE_JUSTICE = "BRANCH_VIRTUE_JUSTICE";
            public const string BRANCH_VIRTUE_SACRIFICE = "BRANCH_VIRTUE_SACRIFICE";
            public const string BRANCH_VIRTUE_PEACEMAKER = "BRANCH_VIRTUE_PEACEMAKER";
            public const string BRANCH_VIRTUE_REDEMPTION = "BRANCH_VIRTUE_REDEMPTION";
            public const string BRANCH_VIRTUE_FORGIVENESS = "BRANCH_VIRTUE_FORGIVENESS";
            public const string BRANCH_VIRTUE_SINCERITY = "BRANCH_VIRTUE_SINCERITY";
            public const string BRANCH_VIRTUE_BLESSING = "BRANCH_VIRTUE_BLESSING";
            public const string BRANCH_VIRTUE_TEN_TURN_UNIFICATION = "BRANCH_VIRTUE_TEN_TURN_UNIFICATION";
            public const string BRANCH_FATE_PROPHET = "BRANCH_FATE_PROPHET";
            public const string BRANCH_FATE_RETROSPECT = "BRANCH_FATE_RETROSPECT";
            public const string BRANCH_FATE_DIVINER = "BRANCH_FATE_DIVINER";
            public const string BRANCH_FATE_DEDUCTIONIST = "BRANCH_FATE_DEDUCTIONIST";
            public const string BRANCH_FATE_DESTINY = "BRANCH_FATE_DESTINY";
            public const string BRANCH_FATE_GEOMANCER = "BRANCH_FATE_GEOMANCER";
            public const string BRANCH_FATE_KARMA = "BRANCH_FATE_KARMA";
            public const string BRANCH_FATE_PATHFINDER = "BRANCH_FATE_PATHFINDER";
            public const string BRANCH_FATE_DECIPHERER = "BRANCH_FATE_DECIPHERER";
            public const string BRANCH_FATE_CALCULATOR = "BRANCH_FATE_CALCULATOR";
            public const string BRANCH_FATE_TEN_TURN_UNIFICATION = "BRANCH_FATE_TEN_TURN_UNIFICATION";
            public const string BRANCH_MACHINERY_MECHANIST = "BRANCH_MACHINERY_MECHANIST";
            public const string BRANCH_MACHINERY_GUNSMITH = "BRANCH_MACHINERY_GUNSMITH";
            public const string BRANCH_MACHINERY_BIO_MECHANIC = "BRANCH_MACHINERY_BIO_MECHANIC";
            public const string BRANCH_MACHINERY_PUPPETEER = "BRANCH_MACHINERY_PUPPETEER";
            public const string BRANCH_MACHINERY_ARMOR_ENGINEER = "BRANCH_MACHINERY_ARMOR_ENGINEER";
            public const string BRANCH_MACHINERY_CLOCKWRIGHT = "BRANCH_MACHINERY_CLOCKWRIGHT";
            public const string BRANCH_MACHINERY_ENGINE_MASTER = "BRANCH_MACHINERY_ENGINE_MASTER";
            public const string BRANCH_MACHINERY_AERONAUT = "BRANCH_MACHINERY_AERONAUT";
            public const string BRANCH_MACHINERY_CONSTRUCTOR = "BRANCH_MACHINERY_CONSTRUCTOR";
            public const string BRANCH_MACHINERY_COGITATOR = "BRANCH_MACHINERY_COGITATOR";
            public const string BRANCH_MACHINERY_TEN_TURN_UNIFICATION = "BRANCH_MACHINERY_TEN_TURN_UNIFICATION";
        }
    }
    public static class Transform
    {
        public const string ROOT_PANEL = "RootPanel";
        public const string MAIN_PANEL = "MainPanel";
        public const string WAITING_PANEL = "WaitingPanel";
        public const string NOTIFICATION_PANEL = "NotificationPanel";
        public const string POPUP_PANEL = "PopupPanel";
        public const string LOADING_PANEL = "LoadingPanel";
    }
}