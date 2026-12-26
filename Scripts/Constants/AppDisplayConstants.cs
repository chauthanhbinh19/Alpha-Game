using System.Collections.Generic;
public static class AppDisplayConstants
{
    public static class Rare
    {
        public const string ALL = "Rare.All";
        public const string SR = "Rare.SR";
        public const string SSR = "Rare.SSR";
        public const string UR = "Rare.UR";
        public const string LG = "Rare.LG";
        public const string LGPlus = "Rare.LGPlus";
        public const string MR = "Rare.MR";
        public const string SLG = "Rare.SLG";
        public const string SLGPlus = "Rare.SLGPlus";
        public const string SP = "Rare.SP";
    }
    public static class Feature
    {
        public const string BASE = "Feature.Base";
        public const string TRAIN = "Feature.Train";
        public const string RESEARCH = "Feature.Research";
        public const string EMPLOYEE = "Feature.Employee";
        public const string WORLD = "Feature.World";
        public const string CITY = "Feature.City";
    }
    public static class StatFields
    {
        public const string ID = "StatFields.Id";
        public const string NAME = "StatFields.Name";
        public const string RARE = "StatFields.Rare";
        public const string TYPE = "StatFields.Type";
        public const string STAR = "StatFields.Star";
        public const string LEVEL = "StatFields.Level";
        public const string IMAGE = "StatFields.Image";
        public const string QUANTITY = "StatFields.Quantity";
        public const string BLOCK = "StatFields.Block";
        public const string STATUS = "StatFields.Status";
        public const string EXPERIMENT = "StatFields.Experiment";
        public const string POWER = "StatFields.Power";
        public const string HEALTH = "StatFields.Health";
        public const string PHYSICAL_ATTACK = "StatFields.PhysicalAttack";
        public const string PHYSICAL_DEFENSE = "StatFields.PhysicalDefense";
        public const string MAGICAL_ATTACK = "StatFields.MagicalAttack";
        public const string MAGICAL_DEFENSE = "StatFields.MagicalDefense";
        public const string CHEMICAL_ATTACK = "StatFields.ChemicalAttack";
        public const string CHEMICAL_DEFENSE = "StatFields.ChemicalDefense";
        public const string ATOMIC_ATTACK = "StatFields.AtomicAttack";
        public const string ATOMIC_DEFENSE = "StatFields.AtomicDefense";
        public const string MENTAL_ATTACK = "StatFields.MentalAttack";
        public const string MENTAL_DEFENSE = "StatFields.MentalDefense";
        public const string SPEED = "StatFields.Speed";
        public const string CRITICAL_DAMAGE_RATE = "StatFields.CriticalDamageRate";
        public const string CRITICAL_RATE = "StatFields.CriticalRate";
        public const string CRITICAL_RESISTANCE_RATE = "StatFields.CriticalResistanceRate";
        public const string IGNORE_CRITICAL_RATE = "StatFields.IgnoreCriticalRate";
        public const string PENETRATION_RATE = "StatFields.PenetrationRate";
        public const string PENETRATION_RESISTANCE_RATE = "StatFields.PenetrationResistanceRate";
        public const string EVASION_RATE = "StatFields.EvasionRate";
        public const string DAMAGE_ABSORPTION_RATE = "StatFields.DamageAbsorptionRate";
        public const string IGNORE_DAMAGE_ABSORPTION_RATE = "StatFields.IgnoreDamageAbsorptionRate";
        public const string ABSORBED_DAMAGE_RATE = "StatFields.AbsorbedDamageRate";
        public const string VITALITY_REGENERATION_RATE = "StatFields.VitalityRegenerationRate";
        public const string VITALITY_REGENERATION_RESISTANCE_RATE = "StatFields.VitalityRegenerationResistanceRate";
        public const string ACCURACY_RATE = "StatFields.AccuracyRate";
        public const string LIFE_STEAL_RATE = "StatFields.LifestealRate";
        public const string VITAL_ENERGY = "StatFields.VitalEnergy";
        public const string VITAL_ENERGY_REGENERATION_RATE = "StatFields.VitalEnergyRegenerationRate";
        public const string SPIRIT_ENERGY = "StatFields.SpiritEnergy";
        public const string SPIRIT_ENERGY_REGENERATION_RATE = "StatFields.SpiritEnergyRegenerationRate";
        public const string ARCANE_ENERGY = "StatFields.ArcaneEnergy";
        public const string ARCANE_ENERGY_REGENERATION_RATE = "StatFields.ArcaneEnergyRegenerationRate";
        public const string SHIELD_STRENGTH = "StatFields.ShieldStrength";
        public const string TENACITY = "StatFields.Tenacity";
        public const string RESISTANCE_RATE = "StatFields.ResistanceRate";
        public const string COMBO_RATE = "StatFields.ComboRate";
        public const string IGNORE_COMBO_RATE = "StatFields.IgnoreComboRate";
        public const string COMBO_DAMAGE_RATE = "StatFields.ComboDamageRate";
        public const string COMBO_RESISTANCE_RATE = "StatFields.ComboResistanceRate";
        public const string STUN_RATE = "StatFields.StunRate";
        public const string IGNORE_STUN_RATE = "StatFields.IgnoreStunRate";
        public const string REFLECTION_RATE = "StatFields.ReflectionRate";
        public const string IGNORE_REFLECTION_RATE = "StatFields.IgnoreReflectionRate";
        public const string REFLECTION_DAMAGE_RATE = "StatFields.ReflectionDamageRate";
        public const string REFLECTION_RESISTANCE_RATE = "StatFields.ReflectionResistanceRate";
        public const string DAMAGE_TO_DIFFERENT_FACTION_RATE = "StatFields.DamageToDifferentFactionRate";
        public const string RESISTANCE_TO_DIFFERENT_FACTION_RATE = "StatFields.ResistanceToDifferentFactionRate";
        public const string DAMAGE_TO_SAME_FACTION_RATE = "StatFields.DamageToSameFactionRate";
        public const string RESISTANCE_TO_SAME_FACTION_RATE = "StatFields.ResistanceToSameFactionRate";
        public const string NORMAL_DAMAGE_RATE = "StatFields.NormalDamageRate";
        public const string NORMAL_RESISTANCE_RATE = "StatFields.NormalResistanceRate";
        public const string SKILL_DAMAGE_RATE = "StatFields.SkillDamageRate";
        public const string SKILL_RESISTANCE_RATE = "StatFields.SkillResistanceRate";
        public const string PERCENT_ALL_HEALTH = "StatFields.PercentAllHealth";
        public const string PERCENT_ALL_PHYSICAL_ATTACK = "StatFields.PercentAllPhysicalAttack";
        public const string PERCENT_ALL_PHYSICAL_DEFENSE = "StatFields.PercentAllPhysicalDefense";
        public const string PERCENT_ALL_MAGICAL_ATTACK = "StatFields.PercentAllMagicalAttack";
        public const string PERCENT_ALL_MAGICAL_DEFENSE = "StatFields.PercentAllMagicalDefense";
        public const string PERCENT_ALL_CHEMICAL_ATTACK = "StatFields.PercentAllChemicalAttack";
        public const string PERCENT_ALL_CHEMICAL_DEFENSE = "StatFields.PercentAllChemicalDefense";
        public const string PERCENT_ALL_ATOMIC_ATTACK = "StatFields.PercentAllAtomicAttack";
        public const string PERCENT_ALL_ATOMIC_DEFENSE = "StatFields.PercentAllAtomicDefense";
        public const string PERCENT_ALL_MENTAL_ATTACK = "StatFields.PercentAllMentalAttack";
        public const string PERCENT_ALL_MENTAL_DEFENSE = "StatFields.PercentAllMentalDefense";
        public const string DESCRIPTION = "StatFields.Description";
    }
    public static class StatFieldsShort
    {
        public const string MULTIPLIER = "StatFieldsShort.Multiplier";
        public const string POWER = "StatFieldsShort.Power";
        public const string HEALTH = "StatFieldsShort.Health";
        public const string PHYSICAL_ATTACK = "StatFieldsShort.PhysicalAttack";
        public const string PHYSICAL_DEFENSE = "StatFieldsShort.PhysicalDefense";
        public const string MAGICAL_ATTACK = "StatFieldsShort.MagicalAttack";
        public const string MAGICAL_DEFENSE = "StatFieldsShort.MagicalDefense";
        public const string CHEMICAL_ATTACK = "StatFieldsShort.ChemicalAttack";
        public const string CHEMICAL_DEFENSE = "StatFieldsShort.ChemicalDefense";
        public const string ATOMIC_ATTACK = "StatFieldsShort.AtomicAttack";
        public const string ATOMIC_DEFENSE = "StatFieldsShort.AtomicDefense";
        public const string MENTAL_ATTACK = "StatFieldsShort.MentalAttack";
        public const string MENTAL_DEFENSE = "StatFieldsShort.MentalDefense";
        public const string SPEED = "StatFieldsShort.Speed";
        public const string CRITICAL_DAMAGE_RATE = "StatFieldsShort.CriticalDamageRate";
        public const string CRITICAL_RATE = "StatFieldsShort.CriticalRate";
        public const string CRITICAL_RESISTANCE_RATE = "StatFieldsShort.CriticalResistanceRate";
        public const string IGNORE_CRITICAL_RATE = "StatFieldsShort.IgnoreCriticalRate";
        public const string PENETRATION_RATE = "StatFieldsShort.PenetrationRate";
        public const string PENETRATION_RESISTANCE_RATE = "StatFieldsShort.PenetrationResistanceRate";
        public const string EVASION_RATE = "StatFieldsShort.EvasionRate";
        public const string DAMAGE_ABSORPTION_RATE = "StatFieldsShort.DamageAbsorptionRate";
        public const string IGNORE_DAMAGE_ABSORPTION_RATE = "StatFieldsShort.IgnoreDamageAbsorptionRate";
        public const string ABSORBED_DAMAGE_RATE = "StatFieldsShort.AbsorbedDamageRate";
        public const string VITALITY_REGENERATION_RATE = "StatFieldsShort.VitalityRegenerationRate";
        public const string VITALITY_REGENERATION_RESISTANCE_RATE = "StatFieldsShort.VitalityRegenerationResistanceRate";
        public const string ACCURACY_RATE = "StatFieldsShort.AccuracyRate";
        public const string LIFE_STEAL_RATE = "StatFieldsShort.LifestealRate";
        public const string VITAL_ENERGY = "StatFieldsShort.VitalEnergy";
        public const string VITAL_ENERGY_REGENERATION_RATE = "StatFieldsShort.VitalEnergyRegenerationRate";
        public const string SPIRIT_ENERGY = "StatFieldsShort.SpiritEnergy";
        public const string SPIRIT_ENERGY_REGENERATION_RATE = "StatFieldsShort.SpiritEnergyRegenerationRate";
        public const string ARCANE_ENERGY = "StatFieldsShort.ArcaneEnergy";
        public const string ARCANE_ENERGY_REGENERATION_RATE = "StatFieldsShort.ArcaneEnergyRegenerationRate";
        public const string SHIELD_STRENGTH = "StatFieldsShort.ShieldStrength";
        public const string TENACITY = "StatFieldsShort.Tenacity";
        public const string RESISTANCE_RATE = "StatFieldsShort.ResistanceRate";
        public const string COMBO_RATE = "StatFieldsShort.ComboRate";
        public const string IGNORE_COMBO_RATE = "StatFieldsShort.IgnoreComboRate";
        public const string COMBO_DAMAGE_RATE = "StatFieldsShort.ComboDamageRate";
        public const string COMBO_RESISTANCE_RATE = "StatFieldsShort.ComboResistanceRate";
        public const string STUN_RATE = "StatFieldsShort.StunRate";
        public const string IGNORE_STUN_RATE = "StatFieldsShort.IgnoreStunRate";
        public const string REFLECTION_RATE = "StatFieldsShort.ReflectionRate";
        public const string IGNORE_REFLECTION_RATE = "StatFieldsShort.IgnoreReflectionRate";
        public const string REFLECTION_DAMAGE_RATE = "StatFieldsShort.ReflectionDamageRate";
        public const string REFLECTION_RESISTANCE_RATE = "StatFieldsShort.ReflectionResistanceRate";
        public const string DAMAGE_TO_DIFFERENT_FACTION_RATE = "StatFieldsShort.DamageToDifferentFactionRate";
        public const string RESISTANCE_TO_DIFFERENT_FACTION_RATE = "StatFieldsShort.ResistanceToDifferentFactionRate";
        public const string DAMAGE_TO_SAME_FACTION_RATE = "StatFieldsShort.DamageToSameFactionRate";
        public const string RESISTANCE_TO_SAME_FACTION_RATE = "StatFieldsShort.ResistanceToSameFactionRate";
        public const string NORMAL_DAMAGE_RATE = "StatFieldsShort.NormalDamageRate";
        public const string NORMAL_RESISTANCE_RATE = "StatFieldsShort.NormalResistanceRate";
        public const string SKILL_DAMAGE_RATE = "StatFieldsShort.SkillDamageRate";
        public const string SKILL_RESISTANCE_RATE = "StatFieldsShort.SkillResistanceRate";
        public const string PERCENT_ALL_HEALTH = "StatFieldsShort.PercentAllHealth";
        public const string PERCENT_ALL_PHYSICAL_ATTACK = "StatFieldsShort.PercentAllPhysicalAttack";
        public const string PERCENT_ALL_PHYSICAL_DEFENSE = "StatFieldsShort.PercentAllPhysicalDefense";
        public const string PERCENT_ALL_MAGICAL_ATTACK = "StatFieldsShort.PercentAllMagicalAttack";
        public const string PERCENT_ALL_MAGICAL_DEFENSE = "StatFieldsShort.PercentAllMagicalDefense";
        public const string PERCENT_ALL_CHEMICAL_ATTACK = "StatFieldsShort.PercentAllChemicalAttack";
        public const string PERCENT_ALL_CHEMICAL_DEFENSE = "StatFieldsShort.PercentAllChemicalDefense";
        public const string PERCENT_ALL_ATOMIC_ATTACK = "StatFieldsShort.PercentAllAtomicAttack";
        public const string PERCENT_ALL_ATOMIC_DEFENSE = "StatFieldsShort.PercentAllAtomicDefense";
        public const string PERCENT_ALL_MENTAL_ATTACK = "StatFieldsShort.PercentAllMentalAttack";
        public const string PERCENT_ALL_MENTAL_DEFENSE = "StatFieldsShort.PercentAllMentalDefense";
        public const string DESCRIPTION = "StatFieldsShort.Description";
    }
    public static class Title
    {
        public const string USERNAME = "username";
        public const string PASSWORD = "password";
        public const string FEATURE = "Title.Feature";
        public const string ADD = "Title.Add";
        public const string INSERT = "Title.Insert";
        public const string UPDATE = "Title.Update";
        public const string EDIT = "Title.Edit";
        public const string REMOVE = "Title.Remove";
        public const string DELETE = "Title.Delete";

        public const string ACHIEVEMENT = "Title.Achievement";
        public const string ACHIEVEMENTS = "Title.Achievements";
        public const string CARD_HERO = "Title.CardHero";
        public const string CARD_HEROES = "Title.CardHeroes";

        public const string ALCHEMY = "Title.Alchemy";
        public const string ALCHEMIES = "Title.Alchemies";

        public const string AVATAR = "Title.Avatar";
        public const string AVATARS = "Title.Avatars";

        public const string BORDER = "Title.Border";
        public const string BORDERS = "Title.Borders";

        public const string BOOK = "Title.Book";
        public const string BOOKS = "Title.Books";

        public const string CARD_ADMIRAL = "Title.CardAdmiral";
        public const string CARD_ADMIRALS = "Title.CardAdmirals";

        public const string CARD_CAPTAIN = "Title.CardCaptain";
        public const string CARD_CAPTAINS = "Title.CardCaptains";

        public const string CARD_COLONEL = "Title.CardColonel";
        public const string CARD_COLONELS = "Title.CardColonels";

        public const string CARD_GENERAL = "Title.CardGeneral";
        public const string CARD_GENERALS = "Title.CardGenerals";

        public const string CARD_LIFE = "Title.CardLife";
        public const string CARD_LIVES = "Title.CardLives";

        public const string CARD_MILITARY = "Title.CardMilitary";
        public const string CARD_MILITARIES = "Title.CardMilitaries";

        public const string CARD_MONSTER = "Title.CardMonster";
        public const string CARD_MONSTERS = "Title.CardMonsters";

        public const string CARD_SPELL = "Title.CardSpell";
        public const string CARD_SPELLS = "Title.CardSpells";

        public const string CARD_SOLDIER = "Title.CardSoldier";
        public const string CARD_SOLDIERS = "Title.CardSoldiers";

        public const string COLLABORATION_EQUIPMENT = "Title.CollaborationEquipment";
        public const string COLLABORATION_EQUIPMENTS = "Title.CollaborationEquipments";

        public const string COLLABORATION = "Title.Collaboration";
        public const string COLLABORATIONS = "Title.Collaborations";

        public const string EQUIPMENT = "Title.Equipment";
        public const string EQUIPMENTS = "Title.Equipments"; // nếu bạn cho phép dạng số nhiều của uncountable

        public const string FORGE = "Title.Forge";
        public const string FORGES = "Title.Forges";

        public const string MAGIC_FORMATION_CIRCLE = "Title.MagicFormationCircle";
        public const string MAGIC_FORMATION_CIRCLES = "Title.MagicFormationCircles";

        public const string MEDAL = "Title.Medal";
        public const string MEDALS = "Title.Medals";

        public const string PET = "Title.Pet";
        public const string PETS = "Title.Pets";

        public const string PUPPET = "Title.Puppet";
        public const string PUPPETS = "Title.Puppets";

        public const string RELIC = "Title.Relic";
        public const string RELICS = "Title.Relics";

        public const string SKILL = "Title.Skill";
        public const string SKILLS = "Title.Skills";

        public const string SYMBOL = "Title.Symbol";
        public const string SYMBOLS = "Title.Symbols";

        public const string TALISMAN = "Title.Talisman";
        public const string TALISMANS = "Title.Talismans";

        public const string TITLE = "Title.Title";
        public const string TITLES = "Title.Titles";

        public const string ITEM = "item";
        public const string ITEMS = "items";

        public const string ARTWORK = "Title.Artwork";
        public const string ARTWORKS = "Title.Artworks";

        public const string SPIRIT_BEAST = "Title.SpiritBeast";
        public const string SPIRIT_BEASTS = "Title.SpiritBeasts";

        public const string SPIRIT_CARD = "Title.SpiritCard";
        public const string SPIRIT_CARDS = "Title.SpiritCards";

        public const string ARCHITECTURE = "Title.Architecture";
        public const string ARCHITECTURES = "Title.Architectures";

        public const string TECHNOLOGY = "Title.Technology";
        public const string TECHNOLOGIES = "Title.Technologies";

        public const string VEHICLE = "Title.Vehicle";
        public const string VEHICLES = "Title.Vehicles";

        public const string ARTIFACT = "Title.Artifact";
        public const string ARTIFACTS = "Title.Artifacts";

        public const string CORE = "Title.Core";
        public const string CORES = "Title.Cores";

        public const string WEAPON = "Title.Weapon";
        public const string WEAPONS = "Title.Weapons";

        public const string ROBOT = "Title.Robot";
        public const string ROBOTS = "Title.Robots";

        public const string BADGE = "Title.Badge";
        public const string BADGES = "Title.Badges";

        public const string MECHA_BEAST = "Title.MechaBeast";
        public const string MECHA_BEASTS = "Title.MechaBeasts";

        public const string RUNE = "Title.Rune";
        public const string RUNES = "Title.Runes";

        public const string FURNITURE = "Title.Furniture";
        public const string FURNITURES = "Title.Furnitures";

        public const string FOOD = "Title.Food";
        public const string FOODS = "Title.Foods";

        public const string BEVERAGE = "Title.Beverage";
        public const string BEVERAGES = "Title.Beverages";

        public const string BUILDING = "Title.Building";
        public const string BUILDINGS = "Title.Buildings";

        public const string PLANT = "Title.Plant";
        public const string PLANTS = "Title.Plants";

        public const string FASHION = "Title.Fashion";
        public const string FASHIONS = "Title.Fashions";

        public const string EMOJI = "Title.Emoji";
        public const string EMOJIS = "Title.Emojis";

        public const string OUTFIT = "Title.Outfit";
        public const string OUTFITS = "Title.Outfits";

        public const string SUMMON_CARD_HERO = "Title.SummonCardHero";
        public const string SUMMON_BOOK = "Title.SummonBook";
        public const string SUMMON_CARD_CAPTAIN = "Title.SummonCardCaptain";
        public const string SUMMON_CARD_MONSTER = "Title.SummonCardMonster";
        public const string SUMMON_CARD_MILITARY = "Title.SummonCardMilitary";
        public const string SUMMON_CARD_SPELL = "Title.SummonCardSpell";
        public const string SUMMON_CARD_COLONEL = "Title.SummonCardColonel";
        public const string SUMMON_CARD_GENERAL = "Title.SummonCardGeneral";
        public const string SUMMON_CARD_ADMIRAL = "Title.SummonCardAdmiral";

        public const string CAMPAIGN = "campaign";
        public const string CAMPAIGNS = "campaigns";
        public const string BAG = "Title.Bag";
        public const string TEAMS = "Title.Teams";
        public const string MORE = "Title.More";
        public const string SHOP = "Title.Shop";
        public const string GALLERY = "Title.Gallery";
        public const string COLLECTION = "Title.Collection";
        public const string ANIME = "Title.Anime";
        public const string ARENA = "Title.Arena";
        public const string GUILD = "Title.Guild";
        public const string TOWER = "Title.Tower";
        public const string EVENT = "Title.Event";
        public const string GACHA = "Title.Gacha";
        public const string MASTER_BOARD = "Title.MasterBoard";
        public const string DAILY_CHECKIN = "Title.DailyCheckin";
        public const string EMAIL = "Title.Email";
        public const string CHAT = "Title.Chat";
        public const string REWARD = "Title.Reward";
        public const string BONUS = "Title.Bonus";
        public const string PRICE = "Title.Price";
        public const string RARE = "Title.Rare";
        public const string LOCK = "Title.Lock";
        public const string STAR = "Title.Star";
        public const string POWER = "Title.Power";
        public const string SET = "Title.Set";
        public const string POSITION = "Title.Position";

        public const string BUY = "Title.Buy";
        public const string PACKAGE_ITEM = "Title.Package";
        public const string SHOP_PACKAGE = "Title.ShopPackage";
        public const string SIGN_IN = "Title.SignIn";
        public const string SIGN_UP = "Title.SignUp";
        public const string BACK = "Title.Back";
        public const string SUMMON_ONE = "Title.SummonOne";
        public const string SUMMON_TEN = "Title.SummonTen";
        public const string UP_ONE_LEVEL = "Title.UpOneLevel";
        public const string UP_MAX_LEVEL = "Title.UpMaxLevel";
        public const string TEAM = "Title.Team";
        public const string STOCK = "Title.Stock";

        public const string INVENTORY = "Title.Inventory";
        public const string SCIENCE_FICTION = "Title.ScienceFiction";
        public const string STATS = "Title.Stats";

        public const string ARCHIVE = "Title.Archive";
        public const string UNIVERSE = "Title.Universe";
        public const string RESEARCH = "Title.Research";
        public const string HIIN = "Title.HIIN";
        public const string SSWN = "Title.SSWN";
        public const string HITN = "Title.HITN";
        public const string HIHN = "Title.HIHN";
        public const string HIEN = "Title.HIEN";
        public const string HICA = "Title.HICA";
        public const string HIRN = "Title.HIRN";
        public const string HIDC = "Title.HIDC";
        public const string HICB = "Title.HICB";
        public const string HISN = "Title.HISN";
        public const string MASTER = "Title.Master";
        public const string RANK = "Title.Rank";
        public const string COSMIC_IMPRINT = "Title.CosmicImprint";
        public const string PRIMORDIAL_IMPRINT = "Title.PrimordialImprint";
        public const string PATH_OF_LORD_IMPRINT = "Title.PathOfLordImprint";
        public const string TRADING = "Title.Trading";
        public const string REQUIRED = "Title.Required";
        public const string PRODUCED = "Title.Produced";
        public const string AVAILABLE = "Title.Available";

        public const string HIIN_FULLNAME = "Title.HIIN_FULLNAME";
        public const string SSWN_FULLNAME = "Title.SSWN_FULLNAME";
        public const string HITN_FULLNAME = "Title.HITN_FULLNAME";
        public const string HIHN_FULLNAME = "Title.HIHN_FULLNAME";
        public const string HIEN_FULLNAME = "Title.HIEN_FULLNAME";
        public const string HICA_FULLNAME = "Title.HICA_FULLNAME";
        public const string HIRN_FULLNAME = "Title.HIRN_FULLNAME";
        public const string HIDC_FULLNAME = "Title.HIDC_FULLNAME";
        public const string HICB_FULLNAME = "Title.HICB_FULLNAME";
        public const string HISN_FULLNAME = "Title.HISN_FULLNAME";
        public static class Play
        {
            public const string EVENT = "Title.Play.Event";
            public const string ALLITERIA_CAMPAIGN_WORLD = "Title.Play.AlliteriaCampaignWorld";
            public const string ARENA = "Title.Play.Arena";
            public const string GACHA = "Title.Play.Gacha";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD = "Title.Play.AlliteriaPathNumber1World";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD = "Title.Play.AlliteriaPathNumber2World";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD = "Title.Play.AlliteriaPathNumber3World";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD = "Title.Play.AlliteriaPathNumber4World";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD = "Title.Play.AlliteriaPathNumber5World";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD = "Title.Play.AlliteriaPathNumber6World";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD = "Title.Play.AlliteriaPathNumber7World";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD = "Title.Play.AlliteriaPathNumber8World";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD = "Title.Play.AlliteriaPathNumber9World";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD = "Title.Play.AlliteriaPathNumber10World";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD = "Title.Play.AlliteriaPathNumber11World";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD = "Title.Play.AlliteriaPathNumber12World";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD = "Title.Play.AlliteriaPathNumber13World";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD = "Title.Play.AlliteriaPathNumber14World";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD = "Title.Play.AlliteriaPathNumber15World";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD = "Title.Play.AlliteriaPathNumber16World";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD = "Title.Play.AlliteriaPathNumber17World";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD = "Title.Play.AlliteriaPathNumber18World";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD = "Title.Play.AlliteriaPathNumber19World";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD = "Title.Play.AlliteriaPathNumber20World";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD = "Title.Play.AlliteriaPathNumber21World";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD = "Title.Play.AlliteriaPathNumber22World";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD = "Title.Play.AlliteriaPathNumber23World";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD = "Title.Play.AlliteriaPathNumber24World";
        
        }
        public static class Inventory
        {
            public const string GENERAL_INVENTORY = "Title.Inventory.GeneralInventory";
            public const string ITEM_INVENTORY = "Title.Inventory.ItemInventory";
            public const string MILITARY = "Title.Inventory.Military";
            public const string DEPLOYMENT = "Title.Inventory.Deployment";
        }

        public static class Shop
        {
            public const string ACHIEVEMENTS_SHOP = "Title.Shop.AchievementsShop";
            public const string CARD_HEROES_SHOP = "Title.Shop.CardHeroesShop";
            public const string ALCHEMIES_SHOP = "Title.Shop.AlchemiesShop";
            public const string AVATARS_SHOP = "Title.Shop.AvatarsShop";
            public const string BORDERS_SHOP = "Title.Shop.BordersShop";
            public const string BOOKS_SHOP = "Title.Shop.BooksShop";
            public const string CARD_ADMIRALS_SHOP = "Title.Shop.CardAdmiralsShop";
            public const string CARD_CAPTAINS_SHOP = "Title.Shop.CardCaptainsShop";
            public const string CARD_COLONELS_SHOP = "Title.Shop.CardColonelsShop";
            public const string CARD_GENERALS_SHOP = "Title.Shop.CardGeneralsShop";
            public const string CARD_LIVES_SHOP = "Title.Shop.CardLivesShop";
            public const string CARD_MILITARIES_SHOP = "Title.Shop.CardMilitariesShop";
            public const string CARD_MONSTERS_SHOP = "Title.Shop.CardMonstersShop";
            public const string CARD_SPELLS_SHOP = "Title.Shop.CardSpellsShop";
            public const string CARD_SOLDIERS_SHOP = "Title.Shop.CardSoldiersShop";
            public const string COLLABORATION_EQUIPMENTS_SHOP = "Title.Shop.CollaborationEquipmentsShop";
            public const string COLLABORATIONS_SHOP = "Title.Shop.CollaborationsShop";
            public const string EQUIPMENTS_SHOP = "Title.Shop.EquipmentsShop";
            public const string FORGES_SHOP = "Title.Shop.ForgesShop";
            public const string MAGIC_FORMATION_CIRCLES_SHOP = "Title.Shop.MagicFormationCirclesShop";
            public const string MEDALS_SHOP = "Title.Shop.MedalsShop";
            public const string PETS_SHOP = "Title.Shop.PetsShop";
            public const string PUPPETS_SHOP = "Title.Shop.PuppetsShop";
            public const string RELICS_SHOP = "Title.Shop.RelicsShop";
            public const string SKILLS_SHOP = "Title.Shop.SkillsShop";
            public const string SYMBOLS_SHOP = "Title.Shop.SymbolsShop";
            public const string TALISMANS_SHOP = "Title.Shop.TalismansShop";
            public const string TITLES_SHOP = "Title.Shop.TitlesShop";
            public const string ITEMS_SHOP = "itemsShop";
            public const string ARTWORKS_SHOP = "Title.Shop.ArtworksShop";
            public const string SPIRIT_BEASTS_SHOP = "Title.Shop.SpiritBeastsShop";
            public const string SPIRIT_CARDS_SHOP = "Title.Shop.SpiritCardsShop";
            public const string ARCHITECTURES_SHOP = "Title.Shop.ArchitecturesShop";
            public const string TECHNOLOGIES_SHOP = "Title.Shop.TechnologiesShop";
            public const string VEHICLES_SHOP = "Title.Shop.VehiclesShop";
            public const string ARTIFACTS_SHOP = "Title.Shop.ArtifactsShop";
            public const string CORES_SHOP = "Title.Shop.CoresShop";
            public const string WEAPONS_SHOP = "Title.Shop.WeaponsShop";
            public const string ROBOTS_SHOP = "Title.Shop.RobotsShop";
            public const string BADGES_SHOP = "Title.Shop.BadgesShop";
            public const string MECHA_BEASTS_SHOP = "Title.Shop.MechaBeastsShop";
            public const string RUNES_SHOP = "Title.Shop.RunesShop";
            public const string FURNITURES_SHOP = "Title.Shop.FurnituresShop";
            public const string FOODS_SHOP = "Title.Shop.FoodsShop";
            public const string BEVERAGES_SHOP = "Title.Shop.BeveragesShop";
            public const string BUILDINGS_SHOP = "Title.Shop.BuildingsShop";
            public const string PLANTS_SHOP = "Title.Shop.PlantsShop";
            public const string FASHIONS_SHOP = "Title.Shop.FashionsShop";
            public const string EMOJIS_SHOP = "Title.Shop.EmojisShop";
            public const string OUTFITS_SHOP = "Title.Shop.OutfitsShop";

            public const string GENERAL_SHOP = "Title.Shop.GeneralShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_SHOP = "Title.Shop.AlliteriaCampaignWorldShop";

            public const string ALLITERIA_CAMPAIGN_WORLD_A_SHOP = "Title.Shop.AlliteriaCampaignWorldAShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_B_SHOP = "Title.Shop.AlliteriaCampaignWorldBShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_C_SHOP = "Title.Shop.AlliteriaCampaignWorldCShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_D_SHOP = "Title.Shop.AlliteriaCampaignWorldDShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_E_SHOP = "Title.Shop.AlliteriaCampaignWorldEShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_F_SHOP = "Title.Shop.AlliteriaCampaignWorldFShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_G_SHOP = "Title.Shop.AlliteriaCampaignWorldGShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_H_SHOP = "Title.Shop.AlliteriaCampaignWorldHShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_I_SHOP = "Title.Shop.AlliteriaCampaignWorldIShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_J_SHOP = "Title.Shop.AlliteriaCampaignWorldJShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_K_SHOP = "Title.Shop.AlliteriaCampaignWorldKShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_L_SHOP = "Title.Shop.AlliteriaCampaignWorldLShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_M_SHOP = "Title.Shop.AlliteriaCampaignWorldMShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_N_SHOP = "Title.Shop.AlliteriaCampaignWorldNShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_O_SHOP = "Title.Shop.AlliteriaCampaignWorldOShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_P_SHOP = "Title.Shop.AlliteriaCampaignWorldPShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Q_SHOP = "Title.Shop.AlliteriaCampaignWorldQShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_R_SHOP = "Title.Shop.AlliteriaCampaignWorldRShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_S_SHOP = "Title.Shop.AlliteriaCampaignWorldSShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_T_SHOP = "Title.Shop.AlliteriaCampaignWorldTShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_U_SHOP = "Title.Shop.AlliteriaCampaignWorldUShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_V_SHOP = "Title.Shop.AlliteriaCampaignWorldVShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_W_SHOP = "Title.Shop.AlliteriaCampaignWorldWShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_X_SHOP = "Title.Shop.AlliteriaCampaignWorldXShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Y_SHOP = "Title.Shop.AlliteriaCampaignWorldYShop";
            public const string ALLITERIA_CAMPAIGN_WORLD_Z_SHOP = "Title.Shop.AlliteriaCampaignWorldZShop";

            public const string ALLITERIA_DARK_WORLD_BRONZE_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldBronzeMythicShop";
            public const string ALLITERIA_DARK_WORLD_SILVER_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldSilverMythicShop";
            public const string ALLITERIA_DARK_WORLD_EMERALD_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldEmeraldMythicShop";
            public const string ALLITERIA_DARK_WORLD_AMETHYST_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldAmethystMythicShop";
            public const string ALLITERIA_DARK_WORLD_GOLD_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldGoldMythicShop";
            public const string ALLITERIA_DARK_WORLD_DIAMOND_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldDiamondMythicShop";
            public const string ALLITERIA_DARK_WORLD_SOLAR_MYTHIC_SHOP = "Title.Shop.AlliteriaDarkWorldSolarMythicShop";

            public const string ALLITERIA_LIGHT_WORLD_BRONZE_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldBronzeMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_SILVER_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldSilverMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_EMERALD_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldEmeraldMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_AMETHYST_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldAmethystMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_GOLD_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldGoldMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_DIAMOND_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldDiamondMythicShop";
            public const string ALLITERIA_LIGHT_WORLD_SOLAR_MYTHIC_SHOP = "Title.Shop.AlliteriaLightWorldSolarMythicShop";

            public const string ALLITERIA_DARK_WORLD_SHOP = "Title.Shop.AlliteriaDarkWorldShop";
            public const string ALLITERIA_LIGHT_WORLD_SHOP = "Title.Shop.AlliteriaLightWorldShop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber1WorldShop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber2WorldShop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber3WorldShop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber4WorldShop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber5WorldShop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber6WorldShop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber7WorldShop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber8WorldShop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber9WorldShop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber10WorldShop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber11WorldShop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber12WorldShop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber13WorldShop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber14WorldShop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber15WorldShop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber16WorldShop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber17WorldShop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber18WorldShop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber19WorldShop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber20WorldShop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber21WorldShop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber22WorldShop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber23WorldShop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_SHOP = "Title.Shop.AlliteriaPathNumber24WorldShop";

            public const string ALLITERIA_PATH_NUMBER_1_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber1WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber1WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber1WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_1_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber1WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_2_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber2WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber2WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber2WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_2_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber2WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_3_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber3WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber3WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber3WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_3_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber3WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_4_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber4WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber4WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber4WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_4_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber4WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_5_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber5WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber5WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber5WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_5_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber5WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_6_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber6WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber6WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber6WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_6_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber6WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_7_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber7WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber7WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber7WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_7_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber7WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_8_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber8WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber8WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber8WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_8_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber8WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_9_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber9WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber9WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber9WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_9_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber9WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_10_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber10WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber10WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber10WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_10_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber10WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_11_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber11WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber11WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber11WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_11_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber11WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_12_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber12WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber12WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber12WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_12_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber12WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_13_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber13WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber13WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber13WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_13_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber13WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_14_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber14WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber14WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber14WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_14_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber14WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_15_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber15WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber15WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber15WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_15_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber15WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_16_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber16WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber16WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber16WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_16_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber16WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_17_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber17WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber17WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber17WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_17_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber17WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_18_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber18WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber18WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber18WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_18_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber18WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_19_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber19WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber19WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber19WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_19_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber19WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_20_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber20WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber20WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber20WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_20_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber20WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_21_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber21WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber21WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber21WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_21_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber21WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_22_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber22WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber22WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber22WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_22_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber22WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_23_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber23WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber23WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber23WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_23_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber23WorldLegendaryShop";

            public const string ALLITERIA_PATH_NUMBER_24_WORLD_RARE_SHOP = "Title.Shop.AlliteriaPathNumber24WorldRareShop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_SUPER_RARE_SHOP = "Title.Shop.AlliteriaPathNumber24WorldSuperRareShop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_ULTRA_RARE_SHOP = "Title.Shop.AlliteriaPathNumber24WorldUltraRareShop";
            public const string ALLITERIA_PATH_NUMBER_24_WORLD_LEGENDARY_SHOP = "Title.Shop.AlliteriaPathNumber24WorldLegendaryShop";

        }
        public static class Build
        {
            public const string TEAM = "Title.Build.Team";
            public const string MASTER_BOARD = "Title.Build.MasterBoard";
            public const string SCIENCE_FICTION = "Title.Build.ScienceFiction";
            public const string GALLERY = "Title.Build.Gallery";
            public const string COLLECTION = "Title.Build.Collection";
            public const string EQUIPMENT = "Title.Build.Equipment";
            public const string FEATURE = "Title..Build.Feature";
            public const string RESEARCH = "Title.Build.Research";
            public const string ARCHIVE = "Title.Build.Archive";
            public const string UNIVERSE = "Title.Build.Universe";
            public const string STRUCTURE = "Title.Build.Structure";
            public const string ANIME = "Title.Build.Anime";
            public const string PATTERN = "Title.Build.Pattern";
            public const string COSMIC_IMPRINT = "Title.Build.CosmicImprint";
            public const string PRIMORDIAL_IMPRINT = "Title.Build.PrimordialImprint";
            public const string PATH_OF_LORD_IMPRINT = "Title.Build.PathOfLordImprint";
        }
        public static class Mission
        {
            public const string MISSION = "Title.Mission.Mission";
        }
        public static class Social
        {
            public const string GUILD = "Title.Social.Guild";
        }
    }
    public static class Gallery
    {
        public const string CARD_HEROES_GALLERY = "Gallery.CardHeroes";
        public const string BOOKS_GALLERY = "Gallery.Books";
        public const string PETS_GALLERY = "Gallery.Pets";
        public const string CARD_CAPTAINS_GALLERY = "Gallery.CardCaptains";
        public const string COLLABORATION_EQUIPMENTS_GALLERY = "Gallery.CollaborationEquipments";
        public const string CARD_MILITARIES_GALLERY = "Gallery.CardMilitaries";
        public const string CARD_SPELLS_GALLERY = "Gallery.CardSpells";
        public const string COLLABORATIONS_GALLERY = "Gallery.Collaborations";
        public const string CARD_MONSTERS_GALLERY = "Gallery.CardMonsters";
        public const string EQUIPMENTS_GALLERY = "Gallery.Equipments";
        public const string MEDALS_GALLERY = "Gallery.Medals";
        public const string SKILLS_GALLERY = "Gallery.Skills";
        public const string SYMBOLS_GALLERY = "Gallery.Symbols";
        public const string TITLES_GALLERY = "Gallery.Titles";
        public const string MAGIC_FORMATION_CIRCLES_GALLERY = "Gallery.MagicFormationCircles";
        public const string RELICS_GALLERY = "Gallery.Relics";
        public const string CARD_COLONELS_GALLERY = "Gallery.CardColonels";
        public const string CARD_GENERALS_GALLERY = "Gallery.CardGenerals";
        public const string CARD_ADMIRALS_GALLERY = "Gallery.CardAdmirals";
        public const string CARD_SOLDIERS_GALLERY = "Gallery.CardSoldiers";
        public const string BORDERS_GALLERY = "Gallery.Borders";
        public const string TALISMANS_GALLERY = "Gallery.Talismans";
        public const string PUPPETS_GALLERY = "Gallery.Puppets";
        public const string ALCHEMIES_GALLERY = "Gallery.Alchemies";
        public const string FORGES_GALLERY = "Gallery.Forges";
        public const string CARD_LIVES_GALLERY = "Gallery.Lives";
        public const string ARTWORKS_GALLERY = "Gallery.Artworks";
        public const string SPIRIT_BEASTS_GALLERY = "Gallery.SpiritBeasts";
        public const string AVATARS_GALLERY = "Gallery.Avatars";
        public const string SPIRIT_CARDS_GALLERY = "Gallery.SpiritCards";
        public const string ACHIEVEMENTS_GALLERY = "Gallery.Achievements";
        public const string ARTIFACTS_GALLERY = "Gallery.Artifacts";
        public const string ARCHITECTURES_GALLERY = "Gallery.Architectures";
        public const string TECHNOLOGIES_GALLERY = "Gallery.Technologies";
        public const string VEHICLES_GALLERY = "Gallery.Vehicles";
        public const string CORES_GALLERY = "Gallery.Cores";
        public const string WEAPONS_GALLERY = "Gallery.Weapons";
        public const string ROBOTS_GALLERY = "Gallery.Robots";
        public const string BADGES_GALLERY = "Gallery.Badges";
        public const string MECHA_BEASTS_GALLERY = "Gallery.MechaBeasts";
        public const string RUNES_GALLERY = "Gallery.Runes";
        public const string FURNITURES_GALLERY = "Gallery.Furnitures";
        public const string FOODS_GALLERY = "Gallery.Foods";
        public const string BEVERAGES_GALLERY = "Gallery.Beverages";
        public const string BUILDINGS_GALLERY = "Gallery.Buildings";
        public const string PLANTS_GALLERY = "Gallery.Plants";
        public const string FASHIONS_GALLERY = "Gallery.Fashions";
        public const string EMOJIS_GALLERY = "Gallery.Emojis";
        public const string OUTFITS_GALLERY = "Gallery.Outfits";
    }
    public static class Collection
    {
        public const string CARD_HEROES_COLLECTION = "Collection.CardHeroes";
        public const string BOOKS_COLLECTION = "Collection.Books";
        public const string PETS_COLLECTION = "Collection.Pets";
        public const string CARD_CAPTAINS_COLLECTION = "Collection.CardCaptains";
        public const string COLLABORATION_EQUIPMENTS_COLLECTION = "Collection.CollaborationEquipments";
        public const string CARD_MILITARIES_COLLECTION = "Collection.CardMilitaries";
        public const string CARD_SPELLS_COLLECTION = "Collection.CardSpells";
        public const string COLLABORATIONS_COLLECTION = "Collection.Collaborations";
        public const string CARD_MONSTERS_COLLECTION = "Collection.CardMonsters";
        public const string EQUIPMENTS_COLLECTION = "Collection.Equipments";
        public const string MEDALS_COLLECTION = "Collection.Medals";
        public const string SKILLS_COLLECTION = "Collection.Skills";
        public const string SYMBOLS_COLLECTION = "Collection.Symbols";
        public const string TITLES_COLLECTION = "Collection.Titles";
        public const string MAGIC_FORMATION_CIRCLES_COLLECTION = "Collection.MagicFormationCircles";
        public const string RELICS_COLLECTION = "Collection.Relics";
        public const string CARD_COLONELS_COLLECTION = "Collection.CardColonels";
        public const string CARD_GENERALS_COLLECTION = "Collection.CardGenerals";
        public const string CARD_ADMIRALS_COLLECTION = "Collection.CardAdmirals";
        public const string CARD_SOLDIERS_COLLECTION = "Collection.CardSoldiers";
        public const string BORDERS_COLLECTION = "Collection.Borders";
        public const string TALISMANS_COLLECTION = "Collection.Talismans";
        public const string PUPPETS_COLLECTION = "Collection.Puppets";
        public const string ALCHEMIES_COLLECTION = "Collection.Alchemies";
        public const string FORGES_COLLECTION = "Collection.Forges";
        public const string CARD_LIVES_COLLECTION = "Collection.Lives";
        public const string ARTWORKS_COLLECTION = "Collection.Artworks";
        public const string SPIRIT_BEASTS_COLLECTION = "Collection.SpiritBeasts";
        public const string AVATARS_COLLECTION = "Collection.Avatars";
        public const string SPIRIT_CARDS_COLLECTION = "Collection.SpiritCards";
        public const string ACHIEVEMENTS_COLLECTION = "Collection.Achievements";
        public const string ARTIFACTS_COLLECTION = "Collection.Artifacts";
        public const string ARCHITECTURES_COLLECTION = "Collection.Architectures";
        public const string TECHNOLOGIES_COLLECTION = "Collection.Technologies";
        public const string VEHICLES_COLLECTION = "Collection.Vehicles";
        public const string CORES_COLLECTION = "Collection.Cores";
        public const string WEAPONS_COLLECTION = "Collection.Weapons";
        public const string ROBOTS_COLLECTION = "Collection.Robots";
        public const string BADGES_COLLECTION = "Collection.Badges";
        public const string MECHA_BEASTS_COLLECTION = "Collection.MechaBeasts";
        public const string RUNES_COLLECTION = "Collection.Runes";
        public const string FURNITURES_COLLECTION = "Collection.Furnitures";
        public const string FOODS_COLLECTION = "Collection.Foods";
        public const string BEVERAGES_COLLECTION = "Collection.Beverages";
        public const string BUILDINGS_COLLECTION = "Collection.Buildings";
        public const string PLANTS_COLLECTION = "Collection.Plants";
        public const string FASHIONS_COLLECTION = "Collection.Fashions";
        public const string EMOJIS_COLLECTION = "Collection.Emojis";
        public const string OUTFITS_COLLECTION = "Collection.Outfits";
    }
    public static class Gacha
    {
        public const string CARD_HEROES_GACHA = "Gacha.CardHeroes";
        public const string BOOKS_GACHA = "Gacha.Books";
        public const string PETS_GACHA = "Gacha.Pets";
        public const string CARD_CAPTAINS_GACHA = "Gacha.CardCaptains";
        public const string COLLABORATION_EQUIPMENTS_GACHA = "Gacha.CollaborationEquipments";
        public const string CARD_MILITARIES_GACHA = "Gacha.CardMilitaries";
        public const string CARD_SPELLS_GACHA = "Gacha.CardSpells";
        public const string COLLABORATIONS_GACHA = "Gacha.Collaborations";
        public const string CARD_MONSTERS_GACHA = "Gacha.CardMonsters";
        public const string EQUIPMENTS_GACHA = "Gacha.Equipments";
        public const string MEDALS_GACHA = "Gacha.Medals";
        public const string SKILLS_GACHA = "Gacha.Skills";
        public const string SYMBOLS_GACHA = "Gacha.Symbols";
        public const string TITLES_GACHA = "Gacha.Titles";
        public const string MAGIC_FORMATION_CIRCLES_GACHA = "Gacha.MagicFormationCircles";
        public const string RELICS_GACHA = "Gacha.Relics";
        public const string CARD_COLONELS_GACHA = "Gacha.CardColonels";
        public const string CARD_GENERALS_GACHA = "Gacha.CardGenerals";
        public const string CARD_ADMIRALS_GACHA = "Gacha.CardAdmirals";
        public const string CARD_SOLDIERS_GACHA = "Gacha.CardSoldiers";
        public const string BORDERS_GACHA = "Gacha.Borders";
        public const string TALISMANS_GACHA = "Gacha.Talismans";
        public const string PUPPETS_GACHA = "Gacha.Puppets";
        public const string ALCHEMIES_GACHA = "Gacha.Alchemies";
        public const string FORGES_GACHA = "Gacha.Forges";
        public const string CARD_LIVES_GACHA = "Gacha.Lives";
        public const string ARTWORKS_GACHA = "Gacha.Artworks";
        public const string SPIRIT_BEASTS_GACHA = "Gacha.SpiritBeasts";
        public const string AVATARS_GACHA = "Gacha.Avatars";
        public const string SPIRIT_CARDS_GACHA = "Gacha.SpiritCards";
        public const string ACHIEVEMENTS_GACHA = "Gacha.Achievements";
        public const string ARTIFACTS_GACHA = "Gacha.Artifacts";
        public const string ARCHITECTURES_GACHA = "Gacha.Architectures";
        public const string TECHNOLOGIES_GACHA = "Gacha.Technologies";
        public const string VEHICLES_GACHA = "Gacha.Vehicles";
        public const string CORES_GACHA = "Gacha.Cores";
        public const string WEAPONS_GACHA = "Gacha.Weapons";
        public const string ROBOTS_GACHA = "Gacha.Robots";
        public const string BADGES_GACHA = "Gacha.Badges";
        public const string MECHA_BEASTS_GACHA = "Gacha.MechaBeasts";
        public const string RUNES_GACHA = "Gacha.Runes";
        public const string FURNITURES_GACHA = "Gacha.Furnitures";
        public const string FOODS_GACHA = "Gacha.Foods";
        public const string BEVERAGES_GACHA = "Gacha.Beverages";
        public const string BUILDINGS_GACHA = "Gacha.Buildings";
        public const string PLANTS_GACHA = "Gacha.Plants";
        public const string FASHIONS_GACHA = "Gacha.Fashions";
        public const string EMOJIS_GACHA = "Gacha.Emojis";
        public const string OUTFITS_GACHA = "Gacha.Outfits";
    }
    public static class Anime
    {
        public const string ONE_PIECE = "Anime.OnePiece";
        public const string NARUTO = "Anime.Naruto";
        public const string DRAGON_BALL = "Anime.DragonBall";
        public const string FAIRY_TAIL = "Anime.FairyTail";
        public const string SWORD_ART_ONLINE = "Anime.SwordArtOnline";
        public const string DEMON_SLAYER = "Anime.DemonSlayer";
        public const string BLEACH = "Anime.Bleach";
        public const string JUJUTSU_KAISEN = "Anime.JujutsuKaisen";
        public const string BLACK_CLOVER = "Anime.BlackClover";
        public const string HUNTER_X_HUNTER = "Anime.HunterXHunter";
        public const string ONE_PUNCH_MAN = "Anime.OnePunchMan";
    }
    public static class ScienceFiction
    {
        public const string REACTOR_NUMBER_1 = "ScienceFiction.ReactorNumber1";
        public const string REACTOR_NUMBER_2 = "ScienceFiction.ReactorNumber2";
        public const string REACTOR_NUMBER_3 = "ScienceFiction.ReactorNumber3";
        public const string REACTOR_NUMBER_4 = "ScienceFiction.ReactorNumber4";
        public const string REACTOR_NUMBER_5 = "ScienceFiction.ReactorNumber5";
        public const string REACTOR_NUMBER_6 = "ScienceFiction.ReactorNumber6";
        public const string REACTOR_NUMBER_7 = "ScienceFiction.ReactorNumber7";
        public const string REACTOR_NUMBER_8 = "ScienceFiction.ReactorNumber8";
        public const string REACTOR_NUMBER_9 = "ScienceFiction.ReactorNumber9";
        public const string REACTOR_NUMBER_10 = "ScienceFiction.ReactorNumber10";
        public const string REACTOR_NUMBER_11 = "ScienceFiction.ReactorNumber11";
        public const string REACTOR_NUMBER_12 = "ScienceFiction.ReactorNumber12";
        public const string REACTOR_NUMBER_13 = "ScienceFiction.ReactorNumber13";
        public const string REACTOR_NUMBER_14 = "ScienceFiction.ReactorNumber14";
        public const string REACTOR_NUMBER_15 = "ScienceFiction.ReactorNumber15";
        public const string REACTOR_NUMBER_16 = "ScienceFiction.ReactorNumber16";
        public const string REACTOR_NUMBER_17 = "ScienceFiction.ReactorNumber17";
        public const string REACTOR_NUMBER_18 = "ScienceFiction.ReactorNumber18";
        public const string REACTOR_NUMBER_19 = "ScienceFiction.ReactorNumber19";
        public const string REACTOR_NUMBER_20 = "ScienceFiction.ReactorNumber20";
    }
    public static class Market
    {
        public const string RARE_MARKET = "Market.RareMarket";
        public const string ULTRA_RARE_MARKET = "Market.UltraRareMarket";
        public const string LEGENDARY_MARKET = "Market.LegendaryMarket";
        public const string MYSTIC_MARKET = "Market.MysticMarket";
        public const string RARE_MATERIAL_ITEM = "Market.RareMaterialItem";
        public const string ULTRA_RARE_MATERIAL_ITEM = "Market.UltraRareMaterialItem";
        public const string LEGENDARY_MATERIAL_ITEM = "Market.LegendaryMaterialItem";
        public const string MYSTIC_MATERIAL_ITEM = "Market.MysticMaterialItem";
    }
    public static class Research
    {
        public const string HOUSING = "Research.Housing";
        public const string INFRASTRUCTURE = "Research.Infrastructure";
        public const string LOGISTICS = "Research.Logistics";
        public const string SANITATION = "Research.Sanitation";
        public const string TRANSPORTATION = "Research.Transportation";
        public const string URBANIZATION = "Research.Urbanization";
        public const string UTILITIES = "Research.Utilities";
        public const string WASTE = "Research.Waste";
        public const string WATER = "Research.Water";
        public const string FACILITIES = "Research.Facilities";

        public const string CONSTRUCTION = "Research.Construction";
        public const string ENERGY = "Research.Energy";
        public const string ENGINEERING = "Research.Engineering";
        public const string INDUSTRY = "Research.Industry";
        public const string MANUFACTURING = "Research.Manufacturing";
        public const string MATERIALS = "Research.Materials";
        public const string POWER = "Research.Power";
        public const string RESOURCE = "Research.Resource";
        public const string SYSTEM = "Research.System";
        public const string MECHANICS = "Research.Mechanics";

        public const string ARMOR = "Research.Armor";
        public const string DEFENSE = "Research.Defense";
        public const string DISASTER = "Research.Disaster";
        public const string EMERGENCY = "Research.Emergency";
        public const string MILITARY = "Research.Military";
        public const string SAFETY = "Research.Safety";
        public const string SHIELDING = "Research.Shielding";
        public const string WEAPONS = "Research.Weapons";
        public const string FORTIFICATION = "Research.Fortification";
        public const string TACTICS = "Research.Tactics";

        public const string COMMERCE = "Research.Commerce";
        public const string ECONOMY = "Research.Economy";
        public const string FINANCE = "Research.Finance";
        public const string INVESTMENT = "Research.Investment";
        public const string PRODUCTIVITY = "Research.Productivity";
        public const string TRADE = "Research.Trade";
        public const string MARKET = "Research.Market";
        public const string ENTERPRISE = "Research.Enterprise";
        public const string SUPPLY = "Research.Supply";
        public const string DISTRIBUTION = "Research.Distribution";

        public const string CLIMATE = "Research.Climate";
        public const string CONSERVATION = "Research.Conservation";
        public const string ECOLOGY = "Research.Ecology";
        public const string ENVIRONMENT = "Research.Environment";
        public const string POLLUTION = "Research.Pollution";
        public const string RECYCLING = "Research.Recycling";
        public const string SUSTAINABILITY = "Research.Sustainability";
        public const string RESTORATION = "Research.Restoration";
        public const string RENEWABLES = "Research.Renewables";
        public const string PRESERVATION = "Research.Preservation";

        public const string ASCENSION = "Research.Ascension";
        public const string COLONIZATION = "Research.Colonization";
        public const string DIMENSIONAL = "Research.Dimensional";
        public const string EXPANSION = "Research.Expansion";
        public const string EXPLORATION = "Research.Exploration";
        public const string MEGASTRUCTURE = "Research.Megastructure";
        public const string SINGULARITY = "Research.Singularity";
        public const string TERRAFORMING = "Research.Terraforming";
        public const string TIME = "Research.Time";
        public const string COSMOLOGY = "Research.Cosmology";

        public const string EPIDEMIOLOGY = "Research.Epidemiology";
        public const string GENETICS = "Research.Genetics";
        public const string HEALTH = "Research.Health";
        public const string LONGEVITY = "Research.Longevity";
        public const string MEDICINE = "Research.Medicine";
        public const string IMMUNOLOGY = "Research.Immunology";
        public const string BIOTECH = "Research.Biotech";
        public const string PHARMACEUTICALS = "Research.Pharmaceuticals";
        public const string NUTRITION = "Research.Nutrition";
        public const string REGENERATION = "Research.Regeneration";

        public const string AI = "Research.AI";
        public const string COMMUNICATION = "Research.Communication";
        public const string CYBERSECURITY = "Research.Cybersecurity";
        public const string DATA = "Research.Data";
        public const string INFORMATION = "Research.Information";
        public const string NETWORKING = "Research.Networking";
        public const string SECURITY = "Research.Security";
        public const string SURVEILLANCE = "Research.Surveillance";
        public const string ANALYTICS = "Research.Analytics";
        public const string CONTROL = "Research.Control";

        public const string AUTOMATION = "Research.Automation";
        public const string BIOLOGY = "Research.Biology";
        public const string CHEMISTRY = "Research.Chemistry";
        public const string COMPUTING = "Research.Computing";
        public const string NANOTECHNOLOGY = "Research.Nanotechnology";
        public const string PHYSICS = "Research.Physics";
        public const string QUANTUM = "Research.Quantum";
        public const string ROBOTICS = "Research.Robotics";
        public const string SCIENCE = "Research.Science";
        public const string INNOVATION = "Research.Innovation";

        public const string CULTURE = "Research.Culture";
        public const string DEMOGRAPHY = "Research.Demography";
        public const string EDUCATION = "Research.Education";
        public const string GOVERNANCE = "Research.Governance";
        public const string HAPPINESS = "Research.Happiness";
        public const string LAW = "Research.Law";
        public const string POLICY = "Research.Policy";
        public const string POPULATION = "Research.Population";
        public const string SOCIETY = "Research.Society";
        public const string CIVICS = "Research.Civics";
    }
    public static class Archive
    {
        public const string ARCHIVE_I = "Archive.ArchiveI";
        public const string ARCHIVE_II = "Archive.ArchiveII";
        public const string ARCHIVE_III = "Archive.ArchiveIII";
        public const string ARCHIVE_IV = "Archive.ArchiveIV";
        public const string ARCHIVE_V = "Archive.ArchiveV";
        public const string ARCHIVE_VI = "Archive.ArchiveVI";
        public const string ARCHIVE_VII = "Archive.ArchiveVII";
        public const string ARCHIVE_VIII = "Archive.ArchiveVIII";
        public const string ARCHIVE_IX = "Archive.ArchiveIX";
        public const string ARCHIVE_X = "Archive.ArchiveX";
        public const string ARCHIVE_XI = "Archive.ArchiveXI";
        public const string ARCHIVE_XII = "Archive.ArchiveXII";
        public const string ARCHIVE_XIII = "Archive.ArchiveXIII";
        public const string ARCHIVE_XIV = "Archive.ArchiveXIV";
        public const string ARCHIVE_XV = "Archive.ArchiveXV";
        public const string ARCHIVE_XVI = "Archive.ArchiveXVI";
        public const string ARCHIVE_XVII = "Archive.ArchiveXVII";
        public const string ARCHIVE_XVIII = "Archive.ArchiveXVIII";
        public const string ARCHIVE_XIX = "Archive.ArchiveXIX";
        public const string ARCHIVE_XX = "Archive.ArchiveXX";
        public const string ARCHIVE_XXI = "Archive.ArchiveXXI";
        public const string ARCHIVE_XXII = "Archive.ArchiveXXII";
        public const string ARCHIVE_XXIII = "Archive.ArchiveXXIII";
        public const string ARCHIVE_XXIV = "Archive.ArchiveXXIV";
        public const string ARCHIVE_XXV = "Archive.ArchiveXXV";
        public const string ARCHIVE_XXVI = "Archive.ArchiveXXVI";
        public const string ARCHIVE_XXVII = "Archive.ArchiveXXVII";
        public const string ARCHIVE_XXVIII = "Archive.ArchiveXXVIII";
        public const string ARCHIVE_XXIX = "Archive.ArchiveXXIX";
        public const string ARCHIVE_XXX = "Archive.ArchiveXXX";
        public const string ARCHIVE_XXXI = "Archive.ArchiveXXXI";
        public const string ARCHIVE_XXXII = "Archive.ArchiveXXXII";
        public const string ARCHIVE_XXXIII = "Archive.ArchiveXXXIII";
        public const string ARCHIVE_XXXIV = "Archive.ArchiveXXXIV";
        public const string ARCHIVE_XXXV = "Archive.ArchiveXXXV";
        public const string ARCHIVE_XXXVI = "Archive.ArchiveXXXVI";
        public const string ARCHIVE_XXXVII = "Archive.ArchiveXXXVII";
        public const string ARCHIVE_XXXVIII = "Archive.ArchiveXXXVIII";
        public const string ARCHIVE_XXXIX = "Archive.ArchiveXXXIX";
    }
    public static class Universe
    {
        public const string UNIVERSE_I = "Universe.UniverseI";
        public const string UNIVERSE_II = "Universe.UniverseII";
        public const string UNIVERSE_III = "Universe.UniverseIII";
        public const string UNIVERSE_IV = "Universe.UniverseIV";
        public const string UNIVERSE_V = "Universe.UniverseV";
        public const string UNIVERSE_VI = "Universe.UniverseVI";
        public const string UNIVERSE_VII = "Universe.UniverseVII";
        public const string UNIVERSE_VIII = "Universe.UniverseVIII";
        public const string UNIVERSE_IX = "Universe.UniverseIX";
        public const string UNIVERSE_X = "Universe.UniverseX";
    }
    public static class HIIN
    {
        public const string HIIN_I = "HIIN.HIINI";
        public const string HIIN_II = "HIIN.HIINII";
        public const string HIIN_III = "HIIN.HIINIII";
        public const string HIIN_IV = "HIIN.HIINIV";
        public const string HIIN_V = "HIIN.HIINV";
        public const string HIIN_VI = "HIIN.HIINVI";
        public const string HIIN_VII = "HIIN.HIINVII";
        public const string HIIN_VIII = "HIIN.HIINVIII";
        public const string HIIN_IX = "HIIN.HIINIX";
        public const string HIIN_X = "HIIN.HIINX";
    }
    public static class SSWN
    {
        public const string SSWN_I = "SSWN.SSWNI";
        public const string SSWN_II = "SSWN.SSWNII";
        public const string SSWN_III = "SSWN.SSWNIII";
        public const string SSWN_IV = "SSWN.SSWNIV";
        public const string SSWN_V = "SSWN.SSWNV";
        public const string SSWN_VI = "SSWN.SSWNVI";
        public const string SSWN_VII = "SSWN.SSWNVII";
        public const string SSWN_VIII = "SSWN.SSWNVIII";
        public const string SSWN_IX = "SSWN.SSWNIX";
        public const string SSWN_X = "SSWN.SSWNX";
    }
    public static class HITN
    {
        public const string HITN_I = "HITN.HITNI";
        public const string HITN_II = "HITN.HITNII";
        public const string HITN_III = "HITN.HITNIII";
        public const string HITN_IV = "HITN.HITNIV";
        public const string HITN_V = "HITN.HITNV";
        public const string HITN_VI = "HITN.HITNVI";
        public const string HITN_VII = "HITN.HITNVII";
        public const string HITN_VIII = "HITN.HITNVIII";
        public const string HITN_IX = "HITN.HITNIX";
        public const string HITN_X = "HITN.HITNX";
    }
    public static class HIHN
    {
        public const string HIHN_I = "HIHN.HIHNI";
        public const string HIHN_II = "HIHN.HIHNII";
        public const string HIHN_III = "HIHN.HIHNIII";
        public const string HIHN_IV = "HIHN.HIHNIV";
        public const string HIHN_V = "HIHN.HIHNV";
        public const string HIHN_VI = "HIHN.HIHNVI";
        public const string HIHN_VII = "HIHN.HIHNVII";
        public const string HIHN_VIII = "HIHN.HIHNVIII";
        public const string HIHN_IX = "HIHN.HIHNIX";
        public const string HIHN_X = "HIHN.HIHNX";
    }
    public static class HIEN
    {
        public const string HIEN_I = "HIEN.HIENI";
        public const string HIEN_II = "HIEN.HIENII";
        public const string HIEN_III = "HIEN.HIENIII";
        public const string HIEN_IV = "HIEN.HIENIV";
        public const string HIEN_V = "HIEN.HIENV";
        public const string HIEN_VI = "HIEN.HIENVI";
        public const string HIEN_VII = "HIEN.HIENVII";
        public const string HIEN_VIII = "HIEN.HIENVIII";
        public const string HIEN_IX = "HIEN.HIENIX";
        public const string HIEN_X = "HIEN.HIENX";
    }
    public static class HICA
    {
        public const string HICA_I = "HICA.HICAI";
        public const string HICA_II = "HICA.HICAII";
        public const string HICA_III = "HICA.HICAIII";
        public const string HICA_IV = "HICA.HICAIV";
        public const string HICA_V = "HICA.HICAV";
        public const string HICA_VI = "HICA.HICAVI";
        public const string HICA_VII = "HICA.HICAVII";
        public const string HICA_VIII = "HICA.HICAVIII";
        public const string HICA_IX = "HICA.HICAIX";
        public const string HICA_X = "HICA.HICAX";
    }
    public static class HIRN
    {
        public const string HIRN_I = "HIRN.HIRNI";
        public const string HIRN_II = "HIRN.HIRNII";
        public const string HIRN_III = "HIRN.HIRNIII";
        public const string HIRN_IV = "HIRN.HIRNIV";
        public const string HIRN_V = "HIRN.HIRNV";
        public const string HIRN_VI = "HIRN.HIRNVI";
        public const string HIRN_VII = "HIRN.HIRNVII";
        public const string HIRN_VIII = "HIRN.HIRNVIII";
        public const string HIRN_IX = "HIRN.HIRNIX";
        public const string HIRN_X = "HIRN.HIRNX";
    }
    public static class HIDC
    {
        public const string HIDC_I = "HIDC.HIDCI";
        public const string HIDC_II = "HIDC.HIDCII";
        public const string HIDC_III = "HIDC.HIDCIII";
        public const string HIDC_IV = "HIDC.HIDCIV";
        public const string HIDC_V = "HIDC.HIDCV";
        public const string HIDC_VI = "HIDC.HIDCVI";
        public const string HIDC_VII = "HIDC.HIDCVII";
        public const string HIDC_VIII = "HIDC.HIDCVIII";
        public const string HIDC_IX = "HIDC.HIDCIX";
        public const string HIDC_X = "HIDC.HIDCX";
    }
    public static class HICB
    {
        public const string HICB_I = "HICB.HICBI";
        public const string HICB_II = "HICB.HICBII";
        public const string HICB_III = "HICB.HICBIII";
        public const string HICB_IV = "HICB.HICBIV";
        public const string HICB_V = "HICB.HICBV";
        public const string HICB_VI = "HICB.HICBVI";
        public const string HICB_VII = "HICB.HICBVII";
        public const string HICB_VIII = "HICB.HICBVIII";
        public const string HICB_IX = "HICB.HICBIX";
        public const string HICB_X = "HICB.HICBX";
    }
    public static class HISN
    {
        public const string HISN_I = "HISN.HISNI";
        public const string HISN_II = "HISN.HISNII";
        public const string HISN_III = "HISN.HISNIII";
        public const string HISN_IV = "HISN.HISNIV";
        public const string HISN_V = "HISN.HISNV";
        public const string HISN_VI = "HISN.HISNVI";
        public const string HISN_VII = "HISN.HISNVII";
        public const string HISN_VIII = "HISN.HISNVIII";
        public const string HISN_IX = "HISN.HISNIX";
        public const string HISN_X = "HISN.HISNX";
    }
    public static class CosmicImprint
    {
        public const string COSMIC_IMPRINT_I = "CosmicImprint.CosmicImprintI";
        public const string COSMIC_IMPRINT_II = "CosmicImprint.CosmicImprintII";
        public const string COSMIC_IMPRINT_III = "CosmicImprint.CosmicImprintIII";
        public const string COSMIC_IMPRINT_IV = "CosmicImprint.CosmicImprintIV";
        public const string COSMIC_IMPRINT_V = "CosmicImprint.CosmicImprintV";
        public const string COSMIC_IMPRINT_VI = "CosmicImprint.CosmicImprintVI";
        public const string COSMIC_IMPRINT_VII = "CosmicImprint.CosmicImprintVII";
        public const string COSMIC_IMPRINT_VIII = "CosmicImprint.CosmicImprintVIII";
        public const string COSMIC_IMPRINT_IX = "CosmicImprint.CosmicImprintIX";
        public const string COSMIC_IMPRINT_X = "CosmicImprint.CosmicImprintX";
    }
    public static class PrimordialImprint
    {
        public const string PRIMORDIAL_IMPRINT_I = "PrimordialImprint.PrimordialImprintI";
        public const string PRIMORDIAL_IMPRINT_II = "PrimordialImprint.PrimordialImprintII";
        public const string PRIMORDIAL_IMPRINT_III = "PrimordialImprint.PrimordialImprintIII";
        public const string PRIMORDIAL_IMPRINT_IV = "PrimordialImprint.PrimordialImprintIV";
        public const string PRIMORDIAL_IMPRINT_V = "PrimordialImprint.PrimordialImprintV";
        public const string PRIMORDIAL_IMPRINT_VI = "PrimordialImprint.PrimordialImprintVI";
        public const string PRIMORDIAL_IMPRINT_VII = "PrimordialImprint.PrimordialImprintVII";
        public const string PRIMORDIAL_IMPRINT_VIII = "PrimordialImprint.PrimordialImprintVIII";
        public const string PRIMORDIAL_IMPRINT_IX = "PrimordialImprint.PrimordialImprintIX";
        public const string PRIMORDIAL_IMPRINT_X = "PrimordialImprint.PrimordialImprintX";
    }
    public static class PathOfLordImprint
    {
        public const string PATH_OF_LORD_IMPRINT_I = "PathOfLordImprint.PathOfLordImprintI";
        public const string PATH_OF_LORD_IMPRINT_II = "PathOfLordImprint.PathOfLordImprintII";
        public const string PATH_OF_LORD_IMPRINT_III = "PathOfLordImprint.PathOfLordImprintIII";
        public const string PATH_OF_LORD_IMPRINT_IV = "PathOfLordImprint.PathOfLordImprintIV";
        public const string PATH_OF_LORD_IMPRINT_V = "PathOfLordImprint.PathOfLordImprintV";
        public const string PATH_OF_LORD_IMPRINT_VI = "PathOfLordImprint.PathOfLordImprintVI";
        public const string PATH_OF_LORD_IMPRINT_VII = "PathOfLordImprint.PathOfLordImprintVII";
        public const string PATH_OF_LORD_IMPRINT_VIII = "PathOfLordImprint.PathOfLordImprintVIII";
        public const string PATH_OF_LORD_IMPRINT_IX = "PathOfLordImprint.PathOfLordImprintIX";
        public const string PATH_OF_LORD_IMPRINT_X = "PathOfLordImprint.PathOfLordImprintX";
        public const string PATH_OF_LORD_IMPRINT_XI = "PathOfLordImprint.PathOfLordImprintXI";
        public const string PATH_OF_LORD_IMPRINT_XII = "PathOfLordImprint.PathOfLordImprintXII";
        public const string PATH_OF_LORD_IMPRINT_XIII = "PathOfLordImprint.PathOfLordImprintXIII";
        public const string PATH_OF_LORD_IMPRINT_XIV = "PathOfLordImprint.PathOfLordImprintXIV";
        public const string PATH_OF_LORD_IMPRINT_XV = "PathOfLordImprint.PathOfLordImprintXV";
        public const string PATH_OF_LORD_IMPRINT_XVI = "PathOfLordImprint.PathOfLordImprintXVI";
        public const string PATH_OF_LORD_IMPRINT_XVII = "PathOfLordImprint.PathOfLordImprintXVII";
        public const string PATH_OF_LORD_IMPRINT_XVIII = "PathOfLordImprint.PathOfLordImprintXVIII";
        public const string PATH_OF_LORD_IMPRINT_XIX = "PathOfLordImprint.PathOfLordImprintXIX";
        public const string PATH_OF_LORD_IMPRINT_XX = "PathOfLordImprint.PathOfLordImprintXX";
        public const string PATH_OF_LORD_IMPRINT_XXI = "PathOfLordImprint.PathOfLordImprintXI";
        public const string PATH_OF_LORD_IMPRINT_XXII = "PathOfLordImprint.PathOfLordImprintXXII";
        public const string PATH_OF_LORD_IMPRINT_XXIII = "PathOfLordImprint.PathOfLordImprintXXIII";
        public const string PATH_OF_LORD_IMPRINT_XXIV = "PathOfLordImprint.PathOfLordImprintXXIV";
    }
    public static class Module
    {
        public const string MODULE_BREAKTHROUGH = "Module.ModuleBreakthrough";
        public const string MODULE_AWAKENING = "Module.ModuleAwakening";
        public const string MODULE_ASCENSION = "Module.ModuleAscension";
        public const string MODULE_RESONANCE = "Module.ModuleResonance";
        public const string MODULE_ENHANCEMENT = "Module.ModuleEnhancement";
        public const string MODULE_REFINEMENT = "Module.ModuleRefinement";
        public const string MODULE_EVOLUTION = "Module.ModuleEvolution";
        public const string MODULE_APOTHEOSIS = "Module.ModuleApotheosis";
        public const string MODULE_ENGRAVING = "Module.ModuleEngraving";
        public const string MODULE_SANCTIFICATION = "Module.ModuleSanctification";
        public const string MODULE_SYNCHRONIZATION = "Module.ModuleSynchronization";
        public const string MODULE_INTEGRATION = "Module.ModuleIntegration";
    }
    public static class Upgrade
    {
        public const string UPGRADE_BREAKTHROUGH = "Upgrade.UpgradeBreakthrough";
        public const string UPGRADE_AWAKENING = "Upgrade.UpgradeAwakening";
        public const string UPGRADE_ASCENSION = "Upgrade.UpgradeAscension";
        public const string UPGRADE_RESONANCE = "Upgrade.UpgradeResonance";
        public const string UPGRADE_ENHANCEMENT = "Upgrade.UpgradeEnhancement";
        public const string UPGRADE_REFINEMENT = "Upgrade.UpgradeRefinement";
        public const string UPGRADE_EVOLUTION = "Upgrade.UpgradeEvolution";
        public const string UPGRADE_APOTHEOSIS = "Upgrade.UpgradeApotheosis";
        public const string UPGRADE_ENGRAVING = "Upgrade.UpgradeEngraving";
        public const string UPGRADE_SANCTIFICATION = "Upgrade.UpgradeSanctification";
        public const string UPGRADE_SYNCHRONIZATION = "Upgrade.UpgradeSynchronization";
        public const string UPGRADE_INTEGRATION = "Upgrade.UpgradeIntegration";
    }
    public static class Realm
    {
        public const string VITAL = "Realm.Vital";
        public const string SPIRIT = "Realm.Spirit";
        public const string ARCANE = "Realm.Arcane";
    }
    public static class Message
    {
        public const string PURCHASE_FAILED = "Purchase Failed!";
    }
    public static class MainMenuSet1
    {
        //Set 1
        public const string EQUIPMENTS = "MainMenuSet1.Equipments";
        public const string REALM = "MainMenuSet1.Realm";
        public const string UPGRADE = "MainMenuSet1.Upgrade";
        public const string APTITUDE = "MainMenuSet1.Aptitude";
        public const string AFFINITY = "MainMenuSet1.Affinity";
        public const string BLESSING = "MainMenuSet1.Blessing";
        public const string CORE = "MainMenuSet1.Core";
        public const string PHYSIQUE = "MainMenuSet1.Physique";
        public const string BLOODLINE = "MainMenuSet1.Bloodline";

        public const string OMNIVISION = "MainMenuSet1.Omnivision";
        public const string OMNIPOTENCE = "MainMenuSet1.Omnipotence";
        public const string OMNIPRESENCE = "MainMenuSet1.Omnipresence";
        public const string OMNISCIENCE = "MainMenuSet1.Omniscience";
        public const string OMNIVORY = "MainMenuSet1.Omnivory";
        public const string ANGEL = "MainMenuSet1.Angel";
        public const string DEMON = "MainMenuSet1.Demon";

        public const string SWORD = "MainMenuSet1.Sword";
        public const string SPEAR = "MainMenuSet1.Spear";
        public const string SHIELD = "MainMenuSet1.Shield";
        public const string BOW = "MainMenuSet1.Bow";
        public const string GUN = "MainMenuSet1.Gun";
        public const string CYBER = "MainMenuSet1.Cyber";
        public const string FAIRY = "MainMenuSet1.Fairy";
    }
    public static class MainMenuSet2
    {
        //Set 2
        public const string DARK = "MainMenuSet2.Dark";
        public const string LIGHT = "MainMenuSet2.Light";
        public const string FIRE = "MainMenuSet2.Fire";
        public const string ICE = "MainMenuSet2.Ice";
        public const string EARTH = "MainMenuSet2.Earth";
        public const string THUNDER = "MainMenuSet2.Thunder";
        public const string LIFE = "MainMenuSet2.Life";
        public const string SPACE = "MainMenuSet2.Space";
        public const string TIME = "MainMenuSet2.Time";

        public const string NANOTECH = "MainMenuSet2.Nanotech";
        public const string QUANTUM = "MainMenuSet2.Quantum";
        public const string HOLOGRAPHY = "MainMenuSet2.Holography";
        public const string PLASMAN = "MainMenuSet2.Plasma";
        public const string BIOMECH = "MainMenuSet2.Biomech";
        public const string CRYOTECH = "MainMenuSet2.Cryotech";
        public const string PSIONICS = "MainMenuSet2.Psionics";

        public const string NEUROTECH = "MainMenuSet2.Neurotech";
        public const string ANIMATTER = "MainMenuSet2.Antimatter";
        public const string PHANTOMWARE = "MainMenuSet2.Phantomware";
        public const string GRAVITECH = "MainMenuSet2.Gravitech";
        public const string AETHERNET = "MainMenuSet2.Aethernet";
        public const string STARFORGE = "MainMenuSet2.Starforge";
        public const string ORBITALIS = "MainMenuSet2.Orbitalis";
    }
    public static class MainMenuSet3
    {
        //Set 3
        public const string AZATHOTH = "MainMenuSet3.Azathoth";
        public const string YOG_SOTHOTH = "MainMenuSet3.YogSothoth";
        public const string NYARLATHOTEP = "MainMenuSet3.Nyarlathotep";
        public const string SHUB_NIGGURATH = "MainMenuSet3.ShubNiggurath";
        public const string NIHORATH = "MainMenuSet3.Nihorath";
        public const string AEONAX = "MainMenuSet3.Aeonax";
        public const string SERAPHIROS = "MainMenuSet3.Seraphiros";
        public const string THORINDAR = "MainMenuSet3.Thorindar";
        public const string ZILTHROS = "MainMenuSet3.Zilthros";

        public const string KHORAZAL = "MainMenuSet3.Khorazal";
        public const string IXITHRA = "MainMenuSet3.Ixithra";
        public const string OMNITHEUS = "MainMenuSet3.Omnitheus";
        public const string PHYRIXA = "MainMenuSet3.Phyrixa";
        public const string ATHERION = "MainMenuSet3.Atherion";
        public const string VORATHOS = "MainMenuSet3.Vorathos";
        public const string TENEBRIS = "MainMenuSet3.Tenebris";

        public const string XYLKOR = "MainMenuSet3.Xylkor";
        public const string VELTHARION = "MainMenuSet3.Veltharion";
        public const string ARCANOS = "MainMenuSet3.Arcanos";
        public const string DOLOMATH = "MainMenuSet3.Dolomath";
        public const string ARATHOR = "MainMenuSet3.Arathor";
        public const string XYPHOS = "MainMenuSet3.Xyphos";
        public const string VAELITH = "MainMenuSet3.Vaelith";
    }
    public static class MainMenuSet4
    {
        //Set 4
        public const string ZARX = "MainMenuSet4.Zarx";
        public const string RAIK = "MainMenuSet4.Raik";
        public const string DRAX = "MainMenuSet4.Drax";
        public const string KRON = "MainMenuSet4.Kron";
        public const string ZOLT = "MainMenuSet4.Zolt";
        public const string GORR = "MainMenuSet4.Gorr";
        public const string RYZE = "MainMenuSet4.Ryze";
        public const string JAXX = "MainMenuSet4.Jaxx";
        public const string THAR = "MainMenuSet4.Thar";

        public const string VORN = "MainMenuSet4.Vorn";
        public const string NYX = "MainMenuSet4.Nyx";
        public const string AROS = "MainMenuSet4.Aros";
        public const string HEX = "MainMenuSet4.Hex";
        public const string LORN = "MainMenuSet4.Lorn";
        public const string BAXX = "MainMenuSet4.Baxx";
        public const string ZEPH = "MainMenuSet4.Zeph";

        public const string KAEL = "MainMenuSet4.Kael";
        public const string DRAV = "MainMenuSet4.Drav";
        public const string TORN = "MainMenuSet4.Torn";
        public const string MYRR = "MainMenuSet4.Myrr";
        public const string VASK = "MainMenuSet4.Vask";
        public const string JORR = "MainMenuSet4.Jorr";
        public const string QUEN = "MainMenuSet4.Quen";
    }
    public static class MainMenuSet5
    {
        public const string ASTRAL_VOICE = "MainMenuSet5.AstralVoice";
        public const string BRANCH_BLADE_SONG = "MainMenuSet5.BranchBladeSong";
        public const string CHAOS_JAZZ = "MainMenuSet5.ChaosJazz";
        public const string CHAOTIC_METAL = "MainMenuSet5.ChaoticMetal";
        public const string DAWN_S_BLOOM = "MainMenuSet5.DawnSBloom";
        public const string FANGED_METAL = "MainMenuSet5.FangedMetal";
        public const string FREEDOM_BLUES = "MainMenuSet5.FreedomBlues";
        public const string HORMONE_PUNK = "MainMenuSet5.HormonePunk";
        public const string INFERNO_METAL = "MainMenuSet5.InfernoMetal";
        public const string KING_OF_THE_SUMMIT = "MainMenuSet5.KingOfTheSummit";
        public const string MOONLIGHT_LULLABY = "MainMenuSet5.MoonlightLullaby";
        public const string PHAETON_S_MELODY = "MainMenuSet5.PhaetonSMelody";
        public const string POLAR_METAL = "MainMenuSet5.PolarMetal";
        public const string PROTO_PUNK = "MainMenuSet5.ProtoPunk";
        public const string PUFFER_ELECTRO = "MainMenuSet5.PufferElectro";
        public const string SHADOW_HARMONY = "MainMenuSet5.ShadowHarmony";
        public const string SHOCKSTAR_DISCO = "MainMenuSet5.ShockstarDisco";
        public const string SOUL_ROCK = "MainMenuSet5.SoulRock";
        public const string SWING_JAZZ = "MainMenuSet5.SwingJazz";
        public const string THUNDER_METAL = "MainMenuSet5.ThunderMetal";
        public const string WOODPECKER_ELECTRO = "MainMenuSet5.WoodpeckerElectro";
        public const string YUNKUI_TALES = "MainMenuSet5.YunkuiTales";
        public const string CHIP = "MainMenuSet5.Chip";
    }
    public static class MainMenuSet6
    {
        public const string FLUX = "MainMenuSet6.Flux";
        public const string NEXUS = "MainMenuSet6.Nexus";
        public const string ECLIPSE = "MainMenuSet6.Eclipse";
        public const string OBLIVION = "MainMenuSet6.Oblivion";
        public const string CATALYST = "MainMenuSet6.Catalyst";
        public const string AXIOM = "MainMenuSet6.Axiom";
        public const string PARALLAX = "MainMenuSet6.Parallax";
        public const string ENTROPY = "MainMenuSet6.Entropy";
        public const string SINGULARITY = "MainMenuSet6.Singularity";
        public const string GENESIS = "MainMenuSet6.Genesis";
        public const string INFERNUM = "MainMenuSet6.Infernum";
        public const string ELYSIUM = "MainMenuSet6.Elysium";
        public const string APOTHEON = "MainMenuSet6.Apotheon";
        public const string PARAGON = "MainMenuSet6.Paragon";
        public const string NULLITY = "MainMenuSet6.Nullity";
        public const string CATACLYSM = "MainMenuSet6.Cataclysm";
        public const string EMPYREAN = "MainMenuSet6.Empyrean";
        public const string HYPERION = "MainMenuSet6.Hyperion";
        public const string DOMINION = "MainMenuSet6.Dominion";
        public const string ZENITH = "MainMenuSet6.Zenith";
        public const string OBLIVIUM = "MainMenuSet6.Oblivium";
        public const string HELIX = "MainMenuSet6.Helix";
        public const string UMBRA = "MainMenuSet6.Umbra";
    }
    public static class MainMenuSet7
    {
        public const string AXIOMATA = "MainMenuSet7.Axiomata";
        public const string CONTINUUM = "MainMenuSet7.Continuum";
        public const string NOVA = "MainMenuSet7.Nova";
        public const string PARADOX = "MainMenuSet7.Paradox";
        public const string ABYSSAL = "MainMenuSet7.Abyssal";
        public const string ARCANE = "MainMenuSet7.Arcane";
        public const string ETERNUM = "MainMenuSet7.Eternum";
        public const string LUMINARY = "MainMenuSet7.Luminary";
        public const string COSMOS = "MainMenuSet7.Cosmos";
        public const string ASTRION = "MainMenuSet7.Astrion";
        public const string NEOTERRA = "MainMenuSet7.Neoterra";
        public const string HORIZON = "MainMenuSet7.Horizon";
        public const string NEXARIUM = "MainMenuSet7.Nexarium";
        public const string CHRONYX = "MainMenuSet7.Chronyx";
        public const string FERRUMAX = "MainMenuSet7.Ferrumax";
        public const string COGNITUM = "MainMenuSet7.Cognitum";
        public const string ASHFRAME = "MainMenuSet7.Ashframe";
        public const string THRENODY = "MainMenuSet7.Threnody";
        public const string MORVANE = "MainMenuSet7.Morvane";
        public const string VELKRYN = "MainMenuSet7.Velkryn";
        public const string XARPHIS = "MainMenuSet7.Xarphis";
        public const string OMNIVEX = "MainMenuSet7.Omnivex";
        public const string KAELTHRA = "MainMenuSet7.Kaelthra";
    }
    public static class Master
    {
        public const string MASTER_OF_BEAST = "Master.MasterOfBeast";
        public const string MASTER_OF_DRAGON = "Master.MasterOfDragon";
        public const string MASTER_OF_MAGIC = "Master.MasterOfMagic";
        public const string MASTER_OF_MUSIC = "Master.MasterOfMusic";
        public const string MASTER_OF_SCIENCE = "Master.MasterOfScience";
        public const string MASTER_OF_SPIRIT = "Master.MasterOfSpirit";
        public const string MASTER_OF_WEAPON = "Master.MasterOfWeapon";
        public const string MASTER_OF_CHEMICAL = "Master.MasterOfChemical";
        public const string MASTER_OF_PHYSICAL = "Master.MasterOfPhysical";
        public const string MASTER_OF_ATOMIC = "Master.MasterOfAtomic";
        public const string MASTER_OF_MENTAL = "Master.MasterOfMental";
    }
    public static class Equipment
    {
        public const string AMNITUS = "Equipment.AmnitusEquipment";
        public const string ANGELIS = "Equipment.AngelisEquipment";
        public const string BELLION = "Equipment.BellionEquipment";
        public const string BENZAMIN = "Equipment.BenzaminEquipment";
        public const string Celestial = "Equipment.CelestialEquipment";
        public const string Ceverus = "Equipment.CeverusEquipment";
        public const string Delius = "Equipment.DeliusEquipment";
        public const string Domitius = "Equipment.DomitiusEquipment";
        public const string Everlyn = "Equipment.EverlynEquipment";
        public const string Extra = "Equipment.ExtraEquipment";
        public const string Faltus = "Equipment.FaltusEquipment";
        public const string Fealan = "Equipment.FealanEquipment";
        public const string Gamma = "Equipment.GammaEquipment";
        public const string Gem = "Equipment.GemEquipment";
        public const string Hagoro = "Equipment.HagoroEquipment";
        public const string Hakalite = "Equipment.HakaliteEquipment";
        public const string Ignis = "Equipment.IgnisEquipment";
        public const string Ivitus = "Equipment.IvitusEquipment";
        public const string Jorvan = "Equipment.JorvanEquipment";
        public const string Jullian = "Equipment.JullianEquipment";
        public const string Karis = "Equipment.KarisEquipment";
        public const string Karmus = "Equipment.KarmusEquipment";
        public const string Lotus = "Equipment.LotusEquipment";
        public const string Luminius = "Equipment.LuminiusEquipment";
        public const string Macus = "Equipment.MacusEquipment";
        public const string Morganis = "Equipment.MorganisEquipment";
        public const string Nimigazin = "Equipment.NimigazinEquipment";
        public const string Nova = "Equipment.NovaEquipment";
        public const string Omonitus = "Equipment.OmonitusEquipment";
        public const string Omega = "Equipment.OmegaEquipment";
        public const string Pet = "Equipment.PetEquipment";
        public const string Pyros = "Equipment.PyrosEquipment";
        public const string Qiyantus = "Equipment.QiyantusEquipment";
        public const string Quasar = "Equipment.QuasarEquipment";
        public const string Rainbow = "Equipment.RainbowEquipment";
        public const string Redvenger = "Equipment.RedvengerEquipment";
        public const string Souls = "Equipment.SoulsEquipment";
        public const string Syncroharon = "Equipment.SyncroharonEquipment";
        public const string Tarian = "Equipment.TarianEquipment";
        public const string Teyric = "Equipment.TeyricEquipment";
        public const string Uni = "Equipment.UniEquipment";
        public const string Ultrion = "Equipment.UltrionEquipment";
        public const string Varethion = "Equipment.VarethionEquipment";
        public const string Velmira = "Equipment.VelmiraEquipment";
        public const string Wenlithar = "Equipment.WenlitharEquipment";
        public const string Wyrmora = "Equipment.WyrmoraEquipment";
        public const string Xaltheon = "Equipment.XaltheonEquipment";
        public const string Xyralis = "Equipment.XyralisEquipment";
        public const string Yloran = "Equipment.YloranEquipment";
        public const string Yvarion = "Equipment.YvarionEquipment";
        public const string Zodiac = "Equipment.ZodiacEquipment";
        public const string Zerox = "Equipment.ZeroxEquipment";
    }
}