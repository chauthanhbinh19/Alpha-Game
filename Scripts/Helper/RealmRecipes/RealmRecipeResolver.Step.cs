public static partial class RealmRecipeResolver
{
    public static bool TryGetStepRecipe(string objectType, string realmStep, out string recipe)
    {
        switch (objectType)
        {
            case AppConstants.ObjectType.ACHIEVEMENTS: recipe = StepAchievements(realmStep); break;
            case AppConstants.ObjectType.CARD_HEROES: recipe = StepCardHeroes(realmStep); break;
            case AppConstants.ObjectType.BOOKS: recipe = StepBooks(realmStep); break;
            case AppConstants.ObjectType.PETS: recipe = StepPets(realmStep); break;
            case AppConstants.ObjectType.CARD_CAPTAINS: recipe = StepCardCaptains(realmStep); break;
            case AppConstants.ObjectType.COLLABORATION_EQUIPMENTS: recipe = StepCollaborationEquipments(realmStep); break;
            case AppConstants.ObjectType.CARD_MILITARIES: recipe = StepCardMilitaries(realmStep); break;
            case AppConstants.ObjectType.CARD_SPELLS: recipe = StepCardSpells(realmStep); break;
            case AppConstants.ObjectType.COLLABORATIONS: recipe = StepCollaborations(realmStep); break;
            case AppConstants.ObjectType.CARD_MONSTERS: recipe = StepCardMonsters(realmStep); break;
            case AppConstants.ObjectType.EQUIPMENTS: recipe = StepEquipments(realmStep); break;
            case AppConstants.ObjectType.MEDALS: recipe = StepMedals(realmStep); break;
            case AppConstants.ObjectType.SKILLS: recipe = StepSkills(realmStep); break;
            case AppConstants.ObjectType.SYMBOLS: recipe = StepSymbols(realmStep); break;
            case AppConstants.ObjectType.TITLES: recipe = StepTitles(realmStep); break;
            case AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES: recipe = StepMagicFormationCircles(realmStep); break;
            case AppConstants.ObjectType.RELICS: recipe = StepRelics(realmStep); break;
            case AppConstants.ObjectType.CARD_COLONELS: recipe = StepCardColonels(realmStep); break;
            case AppConstants.ObjectType.CARD_GENERALS: recipe = StepCardGenerals(realmStep); break;
            case AppConstants.ObjectType.CARD_ADMIRALS: recipe = StepCardAdmirals(realmStep); break;
            case AppConstants.ObjectType.CARD_SOLDIERS: recipe = StepCardSoldiers(realmStep); break;
            case AppConstants.ObjectType.BORDERS: recipe = StepBorders(realmStep); break;
            case AppConstants.ObjectType.TALISMANS: recipe = StepTalismans(realmStep); break;
            case AppConstants.ObjectType.PUPPETS: recipe = StepPuppets(realmStep); break;
            case AppConstants.ObjectType.ALCHEMIES: recipe = StepAlchemies(realmStep); break;
            case AppConstants.ObjectType.FORGES: recipe = StepForges(realmStep); break;
            case AppConstants.ObjectType.CARD_LIVES: recipe = StepCardLives(realmStep); break;
            case AppConstants.ObjectType.ARTWORKS: recipe = StepArtworks(realmStep); break;
            case AppConstants.ObjectType.SPIRIT_BEASTS: recipe = StepSpiritBeasts(realmStep); break;
            case AppConstants.ObjectType.AVATARS: recipe = StepAvatars(realmStep); break;
            case AppConstants.ObjectType.SPIRIT_CARDS: recipe = StepSpiritCards(realmStep); break;
            case AppConstants.ObjectType.ARTIFACTS: recipe = StepArtifacts(realmStep); break;
            case AppConstants.ObjectType.ARCHITECTURES: recipe = StepArchitectures(realmStep); break;
            case AppConstants.ObjectType.TECHNOLOGIES: recipe = StepTechnologies(realmStep); break;
            case AppConstants.ObjectType.VEHICLES: recipe = StepVehicles(realmStep); break;
            case AppConstants.ObjectType.CORES: recipe = StepCores(realmStep); break;
            case AppConstants.ObjectType.WEAPONS: recipe = StepWeapons(realmStep); break;
            case AppConstants.ObjectType.ROBOTS: recipe = StepRobots(realmStep); break;
            case AppConstants.ObjectType.BADGES: recipe = StepBadges(realmStep); break;
            case AppConstants.ObjectType.MECHA_BEASTS: recipe = StepMechaBeasts(realmStep); break;
            case AppConstants.ObjectType.RUNES: recipe = StepRunes(realmStep); break;
            case AppConstants.ObjectType.FURNITURES: recipe = StepFurnitures(realmStep); break;
            case AppConstants.ObjectType.FOODS: recipe = StepFoods(realmStep); break;
            case AppConstants.ObjectType.BEVERAGES: recipe = StepBeverages(realmStep); break;
            case AppConstants.ObjectType.BUILDINGS: recipe = StepBuildings(realmStep); break;
            case AppConstants.ObjectType.PLANTS: recipe = StepPlants(realmStep); break;
            case AppConstants.ObjectType.FASHIONS: recipe = StepFashions(realmStep); break;
            case AppConstants.ObjectType.EMOJIS: recipe = StepEmojis(realmStep); break;
            case AppConstants.ObjectType.OUTFITS: recipe = StepOutfits(realmStep); break;
            default: recipe = null; break;
        }
        return recipe != null;
    }

    private static string StepAchievements(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ACHIEVEMENT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ACHIEVEMENT_RECIPE;
            default: return null;
        }
    }

    private static string StepCardHeroes(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_HERO_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_HERO_RECIPE;
            default: return null;
        }
    }

    private static string StepBooks(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_BOOK_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_BOOK_RECIPE;
            default: return null;
        }
    }

    private static string StepPets(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_PET_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_PET_RECIPE;
            default: return null;
        }
    }

    private static string StepCardCaptains(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_CAPTAIN_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_CAPTAIN_RECIPE;
            default: return null;
        }
    }

    private static string StepCollaborationEquipments(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_COLLABORATION_EQUIPMENT_RECIPE;
            default: return null;
        }
    }

    private static string StepCardMilitaries(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_MILITARY_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_MILITARY_RECIPE;
            default: return null;
        }
    }

    private static string StepCardSpells(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_SPELL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_SPELL_RECIPE;
            default: return null;
        }
    }

    private static string StepCollaborations(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_COLLABORATION_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_COLLABORATION_RECIPE;
            default: return null;
        }
    }

    private static string StepCardMonsters(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_MONSTER_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_MONSTER_RECIPE;
            default: return null;
        }
    }

    private static string StepEquipments(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_EQUIPMENT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_EQUIPMENT_RECIPE;
            default: return null;
        }
    }

    private static string StepMedals(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_MEDAL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_MEDAL_RECIPE;
            default: return null;
        }
    }

    private static string StepSkills(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_SKILL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_SKILL_RECIPE;
            default: return null;
        }
    }

    private static string StepSymbols(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_SYMBOL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_SYMBOL_RECIPE;
            default: return null;
        }
    }

    private static string StepTitles(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_TITLE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_TITLE_RECIPE;
            default: return null;
        }
    }

    private static string StepMagicFormationCircles(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_MAGIC_FORMATION_CIRCLE_RECIPE;
            default: return null;
        }
    }

    private static string StepRelics(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_RELIC_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_RELIC_RECIPE;
            default: return null;
        }
    }

    private static string StepCardColonels(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_COLONEL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_COLONEL_RECIPE;
            default: return null;
        }
    }

    private static string StepCardGenerals(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_GENERAL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_GENERAL_RECIPE;
            default: return null;
        }
    }

    private static string StepCardAdmirals(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_ADMIRAL_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_ADMIRAL_RECIPE;
            default: return null;
        }
    }

    private static string StepCardSoldiers(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_SOLDIER_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_SOLDIER_RECIPE;
            default: return null;
        }
    }

    private static string StepBorders(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_BORDER_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_BORDER_RECIPE;
            default: return null;
        }
    }

    private static string StepTalismans(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_TALISMAN_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_TALISMAN_RECIPE;
            default: return null;
        }
    }

    private static string StepPuppets(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_PUPPET_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_PUPPET_RECIPE;
            default: return null;
        }
    }

    private static string StepAlchemies(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ALCHEMY_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ALCHEMY_RECIPE;
            default: return null;
        }
    }

    private static string StepForges(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_FORGE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_FORGE_RECIPE;
            default: return null;
        }
    }

    private static string StepCardLives(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CARD_LIFE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CARD_LIFE_RECIPE;
            default: return null;
        }
    }

    private static string StepArtworks(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ARTWORK_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ARTWORK_RECIPE;
            default: return null;
        }
    }

    private static string StepSpiritBeasts(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_SPIRIT_BEAST_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_SPIRIT_BEAST_RECIPE;
            default: return null;
        }
    }

    private static string StepAvatars(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_AVATAR_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_AVATAR_RECIPE;
            default: return null;
        }
    }

    private static string StepSpiritCards(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_SPIRIT_CARD_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_SPIRIT_CARD_RECIPE;
            default: return null;
        }
    }

    private static string StepArtifacts(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ARTIFACT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ARTIFACT_RECIPE;
            default: return null;
        }
    }

    private static string StepArchitectures(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ARCHITECTURE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ARCHITECTURE_RECIPE;
            default: return null;
        }
    }

    private static string StepTechnologies(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_TECHNOLOGY_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_TECHNOLOGY_RECIPE;
            default: return null;
        }
    }

    private static string StepVehicles(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_VEHICLE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_VEHICLE_RECIPE;
            default: return null;
        }
    }

    private static string StepCores(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_CORE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_CORE_RECIPE;
            default: return null;
        }
    }

    private static string StepWeapons(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_WEAPON_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_WEAPON_RECIPE;
            default: return null;
        }
    }

    private static string StepRobots(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_ROBOT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_ROBOT_RECIPE;
            default: return null;
        }
    }

    private static string StepBadges(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_BADGE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_BADGE_RECIPE;
            default: return null;
        }
    }

    private static string StepMechaBeasts(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_MECHA_BEAST_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_MECHA_BEAST_RECIPE;
            default: return null;
        }
    }

    private static string StepRunes(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_RUNE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_RUNE_RECIPE;
            default: return null;
        }
    }

    private static string StepFurnitures(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_FURNITURE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_FURNITURE_RECIPE;
            default: return null;
        }
    }

    private static string StepFoods(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_FOOD_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_FOOD_RECIPE;
            default: return null;
        }
    }

    private static string StepBeverages(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_BEVERAGE_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_BEVERAGE_RECIPE;
            default: return null;
        }
    }

    private static string StepBuildings(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_BUILDING_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_BUILDING_RECIPE;
            default: return null;
        }
    }

    private static string StepPlants(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_PLANT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_PLANT_RECIPE;
            default: return null;
        }
    }

    private static string StepFashions(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_FASHION_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_FASHION_RECIPE;
            default: return null;
        }
    }

    private static string StepEmojis(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_EMOJI_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_EMOJI_RECIPE;
            default: return null;
        }
    }

    private static string StepOutfits(string realmStep)
    {
        switch (realmStep)
        {
            case AppConstants.Realm.Step.TRANSCENDENT: return RecipeConstants.Realm.Step.S01_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.DETACHED: return RecipeConstants.Realm.Step.S02_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.SUPREME_POWER: return RecipeConstants.Realm.Step.S03_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.SOVEREIGN: return RecipeConstants.Realm.Step.S04_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.FLAWLESS: return RecipeConstants.Realm.Step.S05_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.PINNACLE: return RecipeConstants.Realm.Step.S06_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.ULTIMATE_DAO: return RecipeConstants.Realm.Step.S07_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.ORIGIN_SOURCE: return RecipeConstants.Realm.Step.S08_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.PRIMORDIAL: return RecipeConstants.Realm.Step.S09_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.MYSTIC: return RecipeConstants.Realm.Step.S10_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.SAINT: return RecipeConstants.Realm.Step.S11_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.HEAVENLY_FATE: return RecipeConstants.Realm.Step.S12_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.DAO_EMBODIMENT: return RecipeConstants.Realm.Step.S13_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_DAOS: return RecipeConstants.Realm.Step.S14_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.DIVINE: return RecipeConstants.Realm.Step.S15_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.APOCALYPSE: return RecipeConstants.Realm.Step.S16_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.MYRIAD_PHENOMENA: return RecipeConstants.Realm.Step.S17_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.CREATION_LORD: return RecipeConstants.Realm.Step.S18_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.IMMORTAL: return RecipeConstants.Realm.Step.S19_REALM_OUTFIT_RECIPE;
            case AppConstants.Realm.Step.ETERNAL: return RecipeConstants.Realm.Step.S20_REALM_OUTFIT_RECIPE;
            default: return null;
        }
    }
}
