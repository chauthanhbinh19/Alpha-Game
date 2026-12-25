using System;
using System.Collections.Generic;
using System.Linq;

public static partial class RealmPathBranchRecipeResolver
{
    private static readonly Dictionary<string, string[]> PathBranches = new Dictionary<string, string[]>
    {
        [AppConstants.Realm.Path.PATH_ULTIMATE] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_SWORDSMAN,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_ARCHER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_CAVALIER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_LANCER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_EXECUTIONER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_SHIELDBEARER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_PUGILIST,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_ASSASSIN,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_HEAVY_INFANTRY,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_CHESS_MASTER,
            AppConstants.Realm.Branch.BRANCH_ULTIMATE_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_DOMAIN] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_DOMAIN_FOUNDATIONAL_INFRASTRUCTURE,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_CORE_SYSTEMS,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_DEFENSE_AND_SECURITY,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_ECONOMY_AND_PRODUCTION,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_ENVIRONMENT_AND_SUSTAINABILITY,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_EXPANSION_AND_EXPLORATION,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_HEALTH_AND_LIFE,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_INFORMATION_AND_CONTROL,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_SCIENCE_AND_TECHNOLOGY,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_SOCIETY_AND_POPULATION,
            AppConstants.Realm.Branch.BRANCH_DOMAIN_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_MYTH] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_MYTH_MATTER_AND_ENERGY,
            AppConstants.Realm.Branch.BRANCH_MYTH_TIME_AND_SPACE,
            AppConstants.Realm.Branch.BRANCH_MYTH_LIFE_AND_EVOLUTION,
            AppConstants.Realm.Branch.BRANCH_MYTH_SOUL_AND_THE_DARK_REALM,
            AppConstants.Realm.Branch.BRANCH_MYTH_WISDOM_AND_TRUTH,
            AppConstants.Realm.Branch.BRANCH_MYTH_FAITH_AND_ORDER,
            AppConstants.Realm.Branch.BRANCH_MYTH_DREAMS_AND_FEAR,
            AppConstants.Realm.Branch.BRANCH_MYTH_CALAMITY_AND_FATE,
            AppConstants.Realm.Branch.BRANCH_MYTH_GENESIS_AND_CREATION,
            AppConstants.Realm.Branch.BRANCH_MYTH_ULTIMATE_AND_PRIMORDIAL,
            AppConstants.Realm.Branch.BRANCH_MYTH_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_TRUTH] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_TRUTH_EXISTENCE,
            AppConstants.Realm.Branch.BRANCH_TRUTH_CAUSALITY,
            AppConstants.Realm.Branch.BRANCH_TRUTH_NATURAL_LAW,
            AppConstants.Realm.Branch.BRANCH_TRUTH_TIME,
            AppConstants.Realm.Branch.BRANCH_TRUTH_COORDINATES,
            AppConstants.Realm.Branch.BRANCH_TRUTH_COGNITION,
            AppConstants.Realm.Branch.BRANCH_TRUTH_SATURATION,
            AppConstants.Realm.Branch.BRANCH_TRUTH_KNOWLEDGE,
            AppConstants.Realm.Branch.BRANCH_TRUTH_CALAMITY,
            AppConstants.Realm.Branch.BRANCH_TRUTH_PRIMORDIAL,
            AppConstants.Realm.Branch.BRANCH_TRUTH_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_MYRIAD_PHENOMENA] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_MYRIAD_MECHANISM_AND_PENAL_LAW,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_YIN_YANG_AND_VERTICAL_HORIZONTAL_STRATEGY,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_MARTIAL_SLAUGHTER_AND_QIMEN,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_NAMES_WORDS_AND_TALISMANIC_SCRIPT,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_AGRICULTURE_PULSE_AND_MEDICINE,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_MOHIST_PHILOSOPHY_AND_ENLIGHTENMENT,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_LAW_SLAUGHTER_AND_BATTLE_FORMATIONS,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_DAO_SOUND_LIFE_AND_DEATH,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_QIMEN_AND_VERTICAL_HORIZONTAL_STRATEGY,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_HUNDRED_SCHOOLS_RETURNING_TO_THE_VOID,
            AppConstants.Realm.Branch.BRANCH_MYRIAD_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_PRINCIPLE] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_EXISTENCE,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_CAUSALITY,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_BALANCE,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_LIMITS,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_STATE_LOCKING,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_RELATIVITY,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_ASSIMILATION,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_ORDER,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_KNOWLEDGE,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_PRIMORDIAL,
            AppConstants.Realm.Branch.BRANCH_PRINCIPLE_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_EERIE] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_EERIE_RULES,
            AppConstants.Realm.Branch.BRANCH_EERIE_ILLUSION,
            AppConstants.Realm.Branch.BRANCH_EERIE_CURSE_SEAL,
            AppConstants.Realm.Branch.BRANCH_EERIE_BODY_SNATCHING,
            AppConstants.Realm.Branch.BRANCH_EERIE_VENGEFUL_SPIRIT,
            AppConstants.Realm.Branch.BRANCH_EERIE_VENGEFUL_OBJECT,
            AppConstants.Realm.Branch.BRANCH_EERIE_DREAMSCAPE,
            AppConstants.Realm.Branch.BRANCH_EERIE_FORMLESSNESS,
            AppConstants.Realm.Branch.BRANCH_EERIE_MUTATION,
            AppConstants.Realm.Branch.BRANCH_EERIE_CHAOS,
            AppConstants.Realm.Branch.BRANCH_EERIE_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_CIVILIZATION] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_ENLIGHTENMENT,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_LAW,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_CRAFT_AND_TECHNOLOGY,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_EPOCHS,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_WRITING,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_RITES_AND_ETIQUETTE,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_CITIES,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_HERITAGE,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_COLLAPSE,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_IMMORTALITY,
            AppConstants.Realm.Branch.BRANCH_CIVILIZATION_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_SELF] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_SELF_STEADFAST_MIND,
            AppConstants.Realm.Branch.BRANCH_SELF_SUCHNESS,
            AppConstants.Realm.Branch.BRANCH_SELF_WILLPOWER,
            AppConstants.Realm.Branch.BRANCH_SELF_ATTACHMENT,
            AppConstants.Realm.Branch.BRANCH_SELF_MIND_REFLECTION,
            AppConstants.Realm.Branch.BRANCH_SELF_HIDDEN_TRACES,
            AppConstants.Realm.Branch.BRANCH_SELF_REFUSAL,
            AppConstants.Realm.Branch.BRANCH_SELF_DIVIDED_THOUGHT,
            AppConstants.Realm.Branch.BRANCH_SELF_RECONSTRUCTION,
            AppConstants.Realm.Branch.BRANCH_SELF_SOLE_SELF,
            AppConstants.Realm.Branch.BRANCH_SELF_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_ALL_BEINGS] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_BEINGS_FAITH,
            AppConstants.Realm.Branch.BRANCH_BEINGS_HEARTFELT_WISH,
            AppConstants.Realm.Branch.BRANCH_BEINGS_SACRIFICIAL_RITES,
            AppConstants.Realm.Branch.BRANCH_BEINGS_SIX_DESIRES,
            AppConstants.Realm.Branch.BRANCH_BEINGS_EMOTION,
            AppConstants.Realm.Branch.BRANCH_BEINGS_HEROIC_SPIRIT,
            AppConstants.Realm.Branch.BRANCH_BEINGS_KARMIC_OBSTRUCTION,
            AppConstants.Realm.Branch.BRANCH_BEINGS_OATH,
            AppConstants.Realm.Branch.BRANCH_BEINGS_REINCARNATION,
            AppConstants.Realm.Branch.BRANCH_BEINGS_BIRTH,
            AppConstants.Realm.Branch.BRANCH_BEINGS_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_ELEMENTS] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_ELEMENT_FLAME,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_WATER,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_STORM_WIND,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_EARTH_VEIN,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_THUNDER,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_FROST,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_METAL,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_MAGMA,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_CRYSTAL,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_FUSION,
            AppConstants.Realm.Branch.BRANCH_ELEMENT_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_STARS] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_STAR_STARGAZER,
            AppConstants.Realm.Branch.BRANCH_STAR_STARLIGHT,
            AppConstants.Realm.Branch.BRANCH_STAR_PLANET,
            AppConstants.Realm.Branch.BRANCH_STAR_NEBULA,
            AppConstants.Realm.Branch.BRANCH_STAR_COMET,
            AppConstants.Realm.Branch.BRANCH_STAR_BLACK_HOLE,
            AppConstants.Realm.Branch.BRANCH_STAR_CONSTELLATION,
            AppConstants.Realm.Branch.BRANCH_STAR_GRAVITY,
            AppConstants.Realm.Branch.BRANCH_STAR_VOID,
            AppConstants.Realm.Branch.BRANCH_STAR_GALAXY,
            AppConstants.Realm.Branch.BRANCH_STAR_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_LIFE_AND_DEATH] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_REVIVAL,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_DECAY,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_REINCARNATION,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_NECROMANCY,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_VITALITY,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_AGING,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_FLESH,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_DESTRUCTION,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_REBIRTH,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_PHANTOM,
            AppConstants.Realm.Branch.BRANCH_LIFE_DEATH_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_DECEPTION] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_DECEPTION_ILLUSIONIST,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_THIEF,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_MASKED,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_LIAR,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_BETRAYER,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_CONTRACT_TRICKSTER,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_FORGER,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_CHARMER,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_LAWBREAKER,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_CHAOS,
            AppConstants.Realm.Branch.BRANCH_DECEPTION_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_BEASTS] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_BEAST_WILD_BEAST,
            AppConstants.Realm.Branch.BRANCH_BEAST_BIRD,
            AppConstants.Realm.Branch.BRANCH_BEAST_AQUATIC,
            AppConstants.Realm.Branch.BRANCH_BEAST_INSECT,
            AppConstants.Realm.Branch.BRANCH_BEAST_DRACONIC,
            AppConstants.Realm.Branch.BRANCH_BEAST_SHAPESHIFTER,
            AppConstants.Realm.Branch.BRANCH_BEAST_PACT_BEASTMASTER,
            AppConstants.Realm.Branch.BRANCH_BEAST_BEAST_SOVEREIGN,
            AppConstants.Realm.Branch.BRANCH_BEAST_ANCIENT_BEAST,
            AppConstants.Realm.Branch.BRANCH_BEAST_PACK,
            AppConstants.Realm.Branch.BRANCH_BEAST_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_FLORA] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_FLORA_ELDER_TREE,
            AppConstants.Realm.Branch.BRANCH_FLORA_BLOSSOM,
            AppConstants.Realm.Branch.BRANCH_FLORA_VINE,
            AppConstants.Realm.Branch.BRANCH_FLORA_FUNGUS,
            AppConstants.Realm.Branch.BRANCH_FLORA_DEEP_FOREST,
            AppConstants.Realm.Branch.BRANCH_FLORA_SEED,
            AppConstants.Realm.Branch.BRANCH_FLORA_WOOD_FORM,
            AppConstants.Realm.Branch.BRANCH_FLORA_HERBALIST,
            AppConstants.Realm.Branch.BRANCH_FLORA_ROOT,
            AppConstants.Realm.Branch.BRANCH_FLORA_SYMBIOSIS,
            AppConstants.Realm.Branch.BRANCH_FLORA_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_POISON] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_POISON_VENOMANCER,
            AppConstants.Realm.Branch.BRANCH_POISON_PARASITE,
            AppConstants.Realm.Branch.BRANCH_POISON_PLAGUE,
            AppConstants.Realm.Branch.BRANCH_POISON_ALCHEMIST,
            AppConstants.Realm.Branch.BRANCH_POISON_ANTIDOTE,
            AppConstants.Realm.Branch.BRANCH_POISON_MIASMA,
            AppConstants.Realm.Branch.BRANCH_POISON_BLOOD_VENOM,
            AppConstants.Realm.Branch.BRANCH_POISON_MIND_VENOM,
            AppConstants.Realm.Branch.BRANCH_POISON_MUTATION,
            AppConstants.Realm.Branch.BRANCH_POISON_CORROSION,
            AppConstants.Realm.Branch.BRANCH_POISON_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_SUN] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_SUN_RADIANCE,
            AppConstants.Realm.Branch.BRANCH_SUN_SCORCHING_SUN,
            AppConstants.Realm.Branch.BRANCH_SUN_GOLDEN_AEGIS,
            AppConstants.Realm.Branch.BRANCH_SUN_PURIFIER,
            AppConstants.Realm.Branch.BRANCH_SUN_HALO,
            AppConstants.Realm.Branch.BRANCH_SUN_DAWN,
            AppConstants.Realm.Branch.BRANCH_SUN_LIGHTSPEED,
            AppConstants.Realm.Branch.BRANCH_SUN_PRISM,
            AppConstants.Realm.Branch.BRANCH_SUN_TRUTHLIGHT,
            AppConstants.Realm.Branch.BRANCH_SUN_SOLAR_FLAME,
            AppConstants.Realm.Branch.BRANCH_SUN_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_MOON] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_MOON_DARKNESS,
            AppConstants.Realm.Branch.BRANCH_MOON_MOONLIGHT,
            AppConstants.Realm.Branch.BRANCH_MOON_DREAM,
            AppConstants.Realm.Branch.BRANCH_MOON_SHADOW,
            AppConstants.Realm.Branch.BRANCH_MOON_SILENCE,
            AppConstants.Realm.Branch.BRANCH_MOON_MYSTERY,
            AppConstants.Realm.Branch.BRANCH_MOON_TIDE,
            AppConstants.Realm.Branch.BRANCH_MOON_LONG_NIGHT,
            AppConstants.Realm.Branch.BRANCH_MOON_ECLIPSE,
            AppConstants.Realm.Branch.BRANCH_MOON_NOTHINGNESS,
            AppConstants.Realm.Branch.BRANCH_MOON_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_ARTS] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_ARTS_MUSICIAN,
            AppConstants.Realm.Branch.BRANCH_ARTS_PAINTER,
            AppConstants.Realm.Branch.BRANCH_ARTS_DANCER,
            AppConstants.Realm.Branch.BRANCH_ARTS_ACTOR,
            AppConstants.Realm.Branch.BRANCH_ARTS_POET,
            AppConstants.Realm.Branch.BRANCH_ARTS_SCULPTOR,
            AppConstants.Realm.Branch.BRANCH_ARTS_SINGER,
            AppConstants.Realm.Branch.BRANCH_ARTS_CALLIGRAPHER,
            AppConstants.Realm.Branch.BRANCH_ARTS_ARCHITECT,
            AppConstants.Realm.Branch.BRANCH_ARTS_BEAUTY,
            AppConstants.Realm.Branch.BRANCH_ARTS_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_SIN] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_SIN_SLAUGHTER,
            AppConstants.Realm.Branch.BRANCH_SIN_GREED,
            AppConstants.Realm.Branch.BRANCH_SIN_HATRED,
            AppConstants.Realm.Branch.BRANCH_SIN_REBELLION,
            AppConstants.Realm.Branch.BRANCH_SIN_ARSON,
            AppConstants.Realm.Branch.BRANCH_SIN_HERESY,
            AppConstants.Realm.Branch.BRANCH_SIN_ENSLAVEMENT,
            AppConstants.Realm.Branch.BRANCH_SIN_RIOT,
            AppConstants.Realm.Branch.BRANCH_SIN_CORRUPTION,
            AppConstants.Realm.Branch.BRANCH_SIN_MALICE,
            AppConstants.Realm.Branch.BRANCH_SIN_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_VIRTUE] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_VIRTUE_HEALER,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_PROTECTOR,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_COMPASSION,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_JUSTICE,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_SACRIFICE,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_PEACEMAKER,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_REDEMPTION,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_FORGIVENESS,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_SINCERITY,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_BLESSING,
            AppConstants.Realm.Branch.BRANCH_VIRTUE_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_FATE] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_FATE_PROPHET,
            AppConstants.Realm.Branch.BRANCH_FATE_RETROSPECT,
            AppConstants.Realm.Branch.BRANCH_FATE_DIVINER,
            AppConstants.Realm.Branch.BRANCH_FATE_DEDUCTIONIST,
            AppConstants.Realm.Branch.BRANCH_FATE_DESTINY,
            AppConstants.Realm.Branch.BRANCH_FATE_GEOMANCER,
            AppConstants.Realm.Branch.BRANCH_FATE_KARMA,
            AppConstants.Realm.Branch.BRANCH_FATE_PATHFINDER,
            AppConstants.Realm.Branch.BRANCH_FATE_DECIPHERER,
            AppConstants.Realm.Branch.BRANCH_FATE_CALCULATOR,
            AppConstants.Realm.Branch.BRANCH_FATE_TEN_TURN_UNIFICATION,
        },
        [AppConstants.Realm.Path.PATH_MACHINERY] = new[]
        {
            AppConstants.Realm.Branch.BRANCH_MACHINERY_MECHANIST,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_GUNSMITH,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_BIO_MECHANIC,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_PUPPETEER,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_ARMOR_ENGINEER,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_CLOCKWRIGHT,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_ENGINE_MASTER,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_AERONAUT,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_CONSTRUCTOR,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_COGITATOR,
            AppConstants.Realm.Branch.BRANCH_MACHINERY_TEN_TURN_UNIFICATION,
        },
    };

    // ObjectType -> (Realm Branch -> công thức)
    private static readonly Dictionary<string, Dictionary<string, string>> Recipes =
        new Dictionary<string, Dictionary<string, string>>
    {
        [AppConstants.ObjectType.ACHIEVEMENTS] = Achievements(),
        [AppConstants.ObjectType.CARD_HEROES] = CardHeroes(),
        [AppConstants.ObjectType.BOOKS] = Books(),
        [AppConstants.ObjectType.PETS] = Pets(),
        [AppConstants.ObjectType.CARD_CAPTAINS] = CardCaptains(),
        [AppConstants.ObjectType.COLLABORATION_EQUIPMENTS] = CollaborationEquipments(),
        [AppConstants.ObjectType.CARD_MILITARIES] = CardMilitaries(),
        [AppConstants.ObjectType.CARD_SPELLS] = CardSpells(),
        [AppConstants.ObjectType.COLLABORATIONS] = Collaborations(),
        [AppConstants.ObjectType.CARD_MONSTERS] = CardMonsters(),
        [AppConstants.ObjectType.EQUIPMENTS] = Equipments(),
        [AppConstants.ObjectType.MEDALS] = Medals(),
        [AppConstants.ObjectType.SKILLS] = Skills(),
        [AppConstants.ObjectType.SYMBOLS] = Symbols(),
        [AppConstants.ObjectType.TITLES] = Titles(),
        [AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES] = MagicFormationCircles(),
        [AppConstants.ObjectType.RELICS] = Relics(),
        [AppConstants.ObjectType.CARD_COLONELS] = CardColonels(),
        [AppConstants.ObjectType.CARD_GENERALS] = CardGenerals(),
        [AppConstants.ObjectType.CARD_ADMIRALS] = CardAdmirals(),
        [AppConstants.ObjectType.CARD_SOLDIERS] = CardSoldiers(),
        [AppConstants.ObjectType.BORDERS] = Borders(),
        [AppConstants.ObjectType.TALISMANS] = Talismans(),
        [AppConstants.ObjectType.PUPPETS] = Puppets(),
        [AppConstants.ObjectType.ALCHEMIES] = Alchemies(),
        [AppConstants.ObjectType.FORGES] = Forges(),
        [AppConstants.ObjectType.CARD_LIVES] = CardLives(),
        [AppConstants.ObjectType.ARTWORKS] = Artworks(),
        [AppConstants.ObjectType.SPIRIT_BEASTS] = SpiritBeasts(),
        [AppConstants.ObjectType.AVATARS] = Avatars(),
        [AppConstants.ObjectType.SPIRIT_CARDS] = SpiritCards(),
        [AppConstants.ObjectType.ARTIFACTS] = Artifacts(),
        [AppConstants.ObjectType.ARCHITECTURES] = Architectures(),
        [AppConstants.ObjectType.TECHNOLOGIES] = Technologies(),
        [AppConstants.ObjectType.VEHICLES] = Vehicles(),
        [AppConstants.ObjectType.CORES] = Cores(),
        [AppConstants.ObjectType.WEAPONS] = Weapons(),
        [AppConstants.ObjectType.ROBOTS] = Robots(),
        [AppConstants.ObjectType.BADGES] = Badges(),
        [AppConstants.ObjectType.MECHA_BEASTS] = MechaBeasts(),
        [AppConstants.ObjectType.RUNES] = Runes(),
        [AppConstants.ObjectType.FURNITURES] = Furnitures(),
        [AppConstants.ObjectType.FOODS] = Foods(),
        [AppConstants.ObjectType.BEVERAGES] = Beverages(),
        [AppConstants.ObjectType.BUILDINGS] = Buildings(),
        [AppConstants.ObjectType.PLANTS] = Plants(),
        [AppConstants.ObjectType.FASHIONS] = Fashions(),
        [AppConstants.ObjectType.EMOJIS] = Emojis(),
        [AppConstants.ObjectType.OUTFITS] = Outfits(),
    };

    /// <summary>Lọc theo ObjectType, Realm Path và Realm Branch.</summary>
    /// <returns>false nếu mã không hợp lệ hoặc Branch không thuộc Path.</returns>
    public static bool TryGetRecipe(string objectType, string realmPath, string realmBranch, out string recipe)
    {
        recipe = null;
        if (objectType == null || realmPath == null || realmBranch == null)
            return false;

        if (!PathBranches.TryGetValue(realmPath, out var branches) || !branches.Contains(realmBranch))
            return false;

        return Recipes.TryGetValue(objectType, out var byBranch)
            && byBranch.TryGetValue(realmBranch, out recipe);
    }

    /// <summary>Lấy cả 11 công thức của một Path theo ObjectType.</summary>
    public static IReadOnlyList<string> GetRecipes(string objectType, string realmPath)
    {
        if (objectType == null || realmPath == null
            || !Recipes.TryGetValue(objectType, out var byBranch)
            || !PathBranches.TryGetValue(realmPath, out var branches))
            return Array.Empty<string>();

        return branches.Select(branch => byBranch[branch]).ToList();
    }
}
