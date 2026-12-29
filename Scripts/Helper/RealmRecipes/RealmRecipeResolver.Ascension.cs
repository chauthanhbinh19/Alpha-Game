public static partial class RealmRecipeResolver
{
    public static bool TryGetAscensionRecipe(string objectType, string realmAscension, out string recipe)
    {
        switch (objectType)
        {
            case AppConstants.ObjectType.ACHIEVEMENTS: recipe = AscensionAchievements(realmAscension); break;
            case AppConstants.ObjectType.CARD_HEROES: recipe = AscensionCardHeroes(realmAscension); break;
            case AppConstants.ObjectType.BOOKS: recipe = AscensionBooks(realmAscension); break;
            case AppConstants.ObjectType.PETS: recipe = AscensionPets(realmAscension); break;
            case AppConstants.ObjectType.CARD_CAPTAINS: recipe = AscensionCardCaptains(realmAscension); break;
            case AppConstants.ObjectType.COLLABORATION_EQUIPMENTS: recipe = AscensionCollaborationEquipments(realmAscension); break;
            case AppConstants.ObjectType.CARD_MILITARIES: recipe = AscensionCardMilitaries(realmAscension); break;
            case AppConstants.ObjectType.CARD_SPELLS: recipe = AscensionCardSpells(realmAscension); break;
            case AppConstants.ObjectType.COLLABORATIONS: recipe = AscensionCollaborations(realmAscension); break;
            case AppConstants.ObjectType.CARD_MONSTERS: recipe = AscensionCardMonsters(realmAscension); break;
            case AppConstants.ObjectType.EQUIPMENTS: recipe = AscensionEquipments(realmAscension); break;
            case AppConstants.ObjectType.MEDALS: recipe = AscensionMedals(realmAscension); break;
            case AppConstants.ObjectType.SKILLS: recipe = AscensionSkills(realmAscension); break;
            case AppConstants.ObjectType.SYMBOLS: recipe = AscensionSymbols(realmAscension); break;
            case AppConstants.ObjectType.TITLES: recipe = AscensionTitles(realmAscension); break;
            case AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES: recipe = AscensionMagicFormationCircles(realmAscension); break;
            case AppConstants.ObjectType.RELICS: recipe = AscensionRelics(realmAscension); break;
            case AppConstants.ObjectType.CARD_COLONELS: recipe = AscensionCardColonels(realmAscension); break;
            case AppConstants.ObjectType.CARD_GENERALS: recipe = AscensionCardGenerals(realmAscension); break;
            case AppConstants.ObjectType.CARD_ADMIRALS: recipe = AscensionCardAdmirals(realmAscension); break;
            case AppConstants.ObjectType.CARD_SOLDIERS: recipe = AscensionCardSoldiers(realmAscension); break;
            case AppConstants.ObjectType.BORDERS: recipe = AscensionBorders(realmAscension); break;
            case AppConstants.ObjectType.TALISMANS: recipe = AscensionTalismans(realmAscension); break;
            case AppConstants.ObjectType.PUPPETS: recipe = AscensionPuppets(realmAscension); break;
            case AppConstants.ObjectType.ALCHEMIES: recipe = AscensionAlchemies(realmAscension); break;
            case AppConstants.ObjectType.FORGES: recipe = AscensionForges(realmAscension); break;
            case AppConstants.ObjectType.CARD_LIVES: recipe = AscensionCardLives(realmAscension); break;
            case AppConstants.ObjectType.ARTWORKS: recipe = AscensionArtworks(realmAscension); break;
            case AppConstants.ObjectType.SPIRIT_BEASTS: recipe = AscensionSpiritBeasts(realmAscension); break;
            case AppConstants.ObjectType.AVATARS: recipe = AscensionAvatars(realmAscension); break;
            case AppConstants.ObjectType.SPIRIT_CARDS: recipe = AscensionSpiritCards(realmAscension); break;
            case AppConstants.ObjectType.ARTIFACTS: recipe = AscensionArtifacts(realmAscension); break;
            case AppConstants.ObjectType.ARCHITECTURES: recipe = AscensionArchitectures(realmAscension); break;
            case AppConstants.ObjectType.TECHNOLOGIES: recipe = AscensionTechnologies(realmAscension); break;
            case AppConstants.ObjectType.VEHICLES: recipe = AscensionVehicles(realmAscension); break;
            case AppConstants.ObjectType.CORES: recipe = AscensionCores(realmAscension); break;
            case AppConstants.ObjectType.WEAPONS: recipe = AscensionWeapons(realmAscension); break;
            case AppConstants.ObjectType.ROBOTS: recipe = AscensionRobots(realmAscension); break;
            case AppConstants.ObjectType.BADGES: recipe = AscensionBadges(realmAscension); break;
            case AppConstants.ObjectType.MECHA_BEASTS: recipe = AscensionMechaBeasts(realmAscension); break;
            case AppConstants.ObjectType.RUNES: recipe = AscensionRunes(realmAscension); break;
            case AppConstants.ObjectType.FURNITURES: recipe = AscensionFurnitures(realmAscension); break;
            case AppConstants.ObjectType.FOODS: recipe = AscensionFoods(realmAscension); break;
            case AppConstants.ObjectType.BEVERAGES: recipe = AscensionBeverages(realmAscension); break;
            case AppConstants.ObjectType.BUILDINGS: recipe = AscensionBuildings(realmAscension); break;
            case AppConstants.ObjectType.PLANTS: recipe = AscensionPlants(realmAscension); break;
            case AppConstants.ObjectType.FASHIONS: recipe = AscensionFashions(realmAscension); break;
            case AppConstants.ObjectType.EMOJIS: recipe = AscensionEmojis(realmAscension); break;
            case AppConstants.ObjectType.OUTFITS: recipe = AscensionOutfits(realmAscension); break;
            default: recipe = null; break;
        }
        return recipe != null;
    }

    private static string AscensionAchievements(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ACHIEVEMENT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardHeroes(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_HERO_RECIPE;
            default: return null;
        }
    }

    private static string AscensionBooks(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_BOOK_RECIPE;
            default: return null;
        }
    }

    private static string AscensionPets(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_PET_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_PET_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardCaptains(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_CAPTAIN_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCollaborationEquipments(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardMilitaries(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_MILITARY_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardSpells(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_SPELL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCollaborations(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_COLLABORATION_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardMonsters(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_MONSTER_RECIPE;
            default: return null;
        }
    }

    private static string AscensionEquipments(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_EQUIPMENT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionMedals(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_MEDAL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionSkills(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_SKILL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionSymbols(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_SYMBOL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionTitles(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_TITLE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionMagicFormationCircles(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionRelics(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_RELIC_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardColonels(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_COLONEL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardGenerals(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_GENERAL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardAdmirals(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_ADMIRAL_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardSoldiers(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_SOLDIER_RECIPE;
            default: return null;
        }
    }

    private static string AscensionBorders(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_BORDER_RECIPE;
            default: return null;
        }
    }

    private static string AscensionTalismans(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_TALISMAN_RECIPE;
            default: return null;
        }
    }

    private static string AscensionPuppets(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_PUPPET_RECIPE;
            default: return null;
        }
    }

    private static string AscensionAlchemies(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ALCHEMY_RECIPE;
            default: return null;
        }
    }

    private static string AscensionForges(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_FORGE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCardLives(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CARD_LIFE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionArtworks(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ARTWORK_RECIPE;
            default: return null;
        }
    }

    private static string AscensionSpiritBeasts(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_SPIRIT_BEAST_RECIPE;
            default: return null;
        }
    }

    private static string AscensionAvatars(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_AVATAR_RECIPE;
            default: return null;
        }
    }

    private static string AscensionSpiritCards(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_SPIRIT_CARD_RECIPE;
            default: return null;
        }
    }

    private static string AscensionArtifacts(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ARTIFACT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionArchitectures(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ARCHITECTURE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionTechnologies(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_TECHNOLOGY_RECIPE;
            default: return null;
        }
    }

    private static string AscensionVehicles(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_VEHICLE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionCores(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_CORE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_CORE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionWeapons(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_WEAPON_RECIPE;
            default: return null;
        }
    }

    private static string AscensionRobots(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_ROBOT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionBadges(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_BADGE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionMechaBeasts(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_MECHA_BEAST_RECIPE;
            default: return null;
        }
    }

    private static string AscensionRunes(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_RUNE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionFurnitures(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_FURNITURE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionFoods(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_FOOD_RECIPE;
            default: return null;
        }
    }

    private static string AscensionBeverages(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_BEVERAGE_RECIPE;
            default: return null;
        }
    }

    private static string AscensionBuildings(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_BUILDING_RECIPE;
            default: return null;
        }
    }

    private static string AscensionPlants(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_PLANT_RECIPE;
            default: return null;
        }
    }

    private static string AscensionFashions(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_FASHION_RECIPE;
            default: return null;
        }
    }

    private static string AscensionEmojis(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_EMOJI_RECIPE;
            default: return null;
        }
    }

    private static string AscensionOutfits(string realmAscension)
    {
        switch (realmAscension)
        {
            case AppConstants.Realm.Ascension.APPRENTICE: return RecipeConstants.Realm.Ascension.A01_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_WARRIOR: return RecipeConstants.Realm.Ascension.A02_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.SPIRIT_MASTER: return RecipeConstants.Realm.Ascension.A03_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.GRANDMASTER: return RecipeConstants.Realm.Ascension.A04_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.MARTIAL_MASTER: return RecipeConstants.Realm.Ascension.A05_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.KING: return RecipeConstants.Realm.Ascension.A06_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.EMPEROR: return RecipeConstants.Realm.Ascension.A07_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_KING: return RecipeConstants.Realm.Ascension.A08_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_EMPEROR: return RecipeConstants.Realm.Ascension.A09_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_MONARCH: return RecipeConstants.Realm.Ascension.A10_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.HEAVENLY_VENERABLE: return RecipeConstants.Realm.Ascension.A11_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.SOVEREIGN_EMPEROR: return RecipeConstants.Realm.Ascension.A12_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.GREAT_EMPEROR: return RecipeConstants.Realm.Ascension.A13_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.ANCIENT_EMPEROR: return RecipeConstants.Realm.Ascension.A14_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.ANCESTRAL_EMPEROR: return RecipeConstants.Realm.Ascension.A15_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.SUPREME: return RecipeConstants.Realm.Ascension.A16_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.PARAMOUNT: return RecipeConstants.Realm.Ascension.A17_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.ULTIMATE_DAO: return RecipeConstants.Realm.Ascension.A18_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_MONARCH: return RecipeConstants.Realm.Ascension.A19_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_VENERABLE: return RecipeConstants.Realm.Ascension.A20_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DAO_ANCESTOR: return RecipeConstants.Realm.Ascension.A21_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_KING: return RecipeConstants.Realm.Ascension.A22_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_SAINT: return RecipeConstants.Realm.Ascension.A23_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_EMPEROR: return RecipeConstants.Realm.Ascension.A24_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.DIVINE_ANCESTOR: return RecipeConstants.Realm.Ascension.A25_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Ascension.FINALITY: return RecipeConstants.Realm.Ascension.A26_REALM_OUTFIT_RECIPE;
            default: return null;
        }
    }
}
