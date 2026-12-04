using UnityEngine;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

public class Test : MonoBehaviour
{
    public string Search = "";
    public string Rare = AppConstants.Rare.ALL;
    public string Type = AppConstants.Type.ALL;
    public const int PAGE_SIZE = 10000;
    public int Offset = 0;
    public string userId;
    void Start()
    {

    }
    [ContextMenu("Run Initiate Async")]
    public async Task InitiateAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        // await PowerManagerService.Create().InsertUserStatsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=yellow>Start</color>");
        List<Achievements> achievements = await AchievementsService.Create()
            .GetAchievementsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserAchievementsService.Create()
            .InsertOrUpdateUserAchievementsBatchAsync(UserSession.CurrentUserId, achievements);
        Debug.Log("<color=cyan>Achievements initiate successfully</color>");

        List<Alchemies> alchemies = await AlchemiesService.Create()
            .GetAlchemiesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserAlchemiesService.Create()
            .InsertOrUpdateUserAlchemiesBatchAsync(UserSession.CurrentUserId, alchemies);
        Debug.Log("<color=cyan>Alchemies initiate successfully</color>");

        List<Architectures> architectures = await ArchitecturesService.Create()
            .GetArchitecturesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserArchitecturesService.Create()
            .InsertOrUpdateUserArchitecturesBatchAsync(UserSession.CurrentUserId, architectures);
        Debug.Log("<color=cyan>Architectures initiate successfully</color>");

        List<Artifacts> artifacts = await ArtifactsService.Create()
            .GetArtifactsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserArtifactsService.Create()
            .InsertOrUpdateUserArtifactsBatchAsync(UserSession.CurrentUserId, artifacts);
        Debug.Log("<color=cyan>Artifacts initiate successfully</color>");

        List<Artworks> artworks = await ArtworksService.Create()
            .GetArtworksAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserArtworksService.Create()
            .InsertOrUpdateUserArtworksBatchAsync(UserSession.CurrentUserId, artworks);
        Debug.Log("<color=cyan>Artworks initiate successfully</color>");

        List<Avatars> avatars = await AvatarsService.Create()
            .GetAvatarsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserAvatarsService.Create()
            .InsertOrUpdateUserAvatarsBatchAsync(UserSession.CurrentUserId, avatars);
        Debug.Log("<color=cyan>Avatars initiate successfully</color>");

        List<Badges> badges = await BadgesService.Create()
            .GetBadgesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserBadgesService.Create()
            .InsertOrUpdateUserBadgesBatchAsync(UserSession.CurrentUserId, badges);
        Debug.Log("<color=cyan>Badges initiate successfully</color>");

        List<Beverages> beverages = await BeveragesService.Create()
            .GetBeveragesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserBeveragesService.Create()
            .InsertOrUpdateUserBeveragesBatchAsync(UserSession.CurrentUserId, beverages);
        Debug.Log("<color=cyan>Beverages initiate successfully</color>");

        List<Books> books = await BooksService.Create()
            .GetBooksAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserBooksService.Create().InsertOrUpdateUserBooksBatchAsync(UserSession.CurrentUserId, books);
        Debug.Log("<color=cyan>Books initiate successfully</color>");

        List<Borders> borders = await BordersService.Create()
            .GetBordersAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserBordersService.Create()
            .InsertOrUpdateUserBordersBatchAsync(UserSession.CurrentUserId, borders);
        Debug.Log("<color=cyan>Borders initiate successfully</color>");

        List<Buildings> buildings = await BuildingsService.Create()
            .GetBuildingsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserBuildingsService.Create()
            .InsertOrUpdateUserBuildingsBatchAsync(UserSession.CurrentUserId, buildings);
        Debug.Log("<color=cyan>Buildings initiate successfully</color>");

        List<CardAdmirals> cardAdmirals = await CardAdmiralsService.Create()
            .GetCardAdmiralsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardAdmiralsService.Create()
            .InsertOrUpdateUserCardAdmiralsBatchAsync(UserSession.CurrentUserId, cardAdmirals);
        Debug.Log("<color=cyan>Card Admirals initiate successfully</color>");

        List<CardCaptains> cardCaptains = await CardCaptainsService.Create()
            .GetCardCaptainsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardCaptainsService.Create()
            .InsertOrUpdateUserCardCaptainsBatchAsync(UserSession.CurrentUserId, cardCaptains);
        Debug.Log("<color=cyan>Card Captains initiate successfully</color>");

        List<CardColonels> cardColonels = await CardColonelsService.Create()
            .GetCardColonelsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardColonelsService.Create()
            .InsertOrUpdateUserCardColonelsBatchAsync(UserSession.CurrentUserId, cardColonels);
        Debug.Log("<color=cyan>Card Colonels initiate successfully</color>");

        List<CardGenerals> cardGenerals = await CardGeneralsService.Create()
            .GetCardGeneralsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardGeneralsService.Create()
            .InsertOrUpdateUserCardGeneralsBatchAsync(UserSession.CurrentUserId, cardGenerals);
        Debug.Log("<color=cyan>Card Generals initiate successfully</color>");

        List<CardHeroes> cardHeroes = await CardHeroesService.Create()
            .GetCardHeroesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardHeroesService.Create()
            .InsertOrUpdateUserCardHeroesBatchAsync(UserSession.CurrentUserId, cardHeroes);
        Debug.Log("<color=cyan>Card Heroes initiate successfully</color>");

        List<CardMilitaries> cardMilitaries = await CardMilitariesService.Create()
            .GetCardMilitariesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardMilitariesService.Create()
            .InsertOrUpdateUserCardMilitariesBatchAsync(UserSession.CurrentUserId, cardMilitaries);
        Debug.Log("<color=cyan>Card Militaries initiate successfully</color>");

        List<CardMonsters> cardMonsters = await CardMonstersService.Create()
            .GetCardMonstersAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardMonstersService.Create()
            .InsertOrUpdateUserCardMonstersBatchAsync(UserSession.CurrentUserId, cardMonsters);
        Debug.Log("<color=cyan>Card Monsters initiate successfully</color>");

        List<CardSpells> cardSpells = await CardSpellsService.Create()
            .GetCardSpellsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardSpellsService.Create()
            .InsertOrUpdateUserCardSpellsBatchAsync(UserSession.CurrentUserId, cardSpells);
        Debug.Log("<color=cyan>Card Spells initiate successfully</color>");

        List<CardSoldiers> cardSoldiers = await CardSoldiersService.Create()
            .GetCardSoldiersAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardSoldiersService.Create()
            .InsertOrUpdateUserCardSoldiersBatchAsync(UserSession.CurrentUserId, cardSoldiers);
        Debug.Log("<color=cyan>Card Soldiers initiate successfully</color>");

        List<CardLives> cardLives = await CardLivesService.Create()
            .GetCardLivesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCardLivesService.Create()
            .InsertOrUpdateUserCardLivesBatchAsync(UserSession.CurrentUserId, cardLives);
        Debug.Log("<color=cyan>Card Lives initiate successfully</color>");

        List<CollaborationEquipments> collaborationEquipments = await CollaborationEquipmentsService.Create()
            .GetCollaborationEquipmentsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserCollaborationEquipmentsService.Create()
            .InsertOrUpdateUserCollaborationEquipmentsBatchAsync(UserSession.CurrentUserId, collaborationEquipments);
        Debug.Log("<color=cyan>Collaboration Equipments initiate successfully</color>");

        List<Collaborations> collaborations = await CollaborationsService.Create()
            .GetCollaborationsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserCollaborationsService.Create()
            .InsertOrUpdateUserCollaborationsBatchAsync(UserSession.CurrentUserId, collaborations);
        Debug.Log("<color=cyan>Collaborations initiate successfully</color>");

        List<Cores> cores = await CoresService.Create()
            .GetCoresAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserCoresService.Create()
            .InsertOrUpdateUserCoresBatchAsync(UserSession.CurrentUserId, cores);
        Debug.Log("<color=cyan>Cores initiate successfully</color>");

        List<Emojis> emojis = await EmojisService.Create()
            .GetEmojisAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserEmojisService.Create()
            .InsertOrUpdateUserEmojisBatchAsync(UserSession.CurrentUserId, emojis);
        Debug.Log("<color=cyan>Emojis initiate successfully</color>");

        List<Equipments> equipments = await EquipmentsService.Create()
            .GetEquipmentsAsync(Search, Type, Rare, 31000, Offset);
        var equipmentsWithQuantity = equipments
            .Select(x => (data: x, quantity: 1000000d))
            .ToList();
        await UserEquipmentsService.Create().InsertOrUpdateUserEquipmentsBatchAsync(UserSession.CurrentUserId, equipmentsWithQuantity);
        Debug.Log("<color=cyan>Equipments initiate successfully</color>");

        List<Fashions> fashions = await FashionsService.Create()
            .GetFashionsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserFashionsService.Create()
            .InsertOrUpdateUserFashionsBatchAsync(UserSession.CurrentUserId, fashions);
        Debug.Log("<color=cyan>Fashions initiate successfully</color>");

        List<Foods> foods = await FoodsService.Create()
            .GetFoodsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserFoodsService.Create()
            .InsertOrUpdateUserFoodsBatchAsync(UserSession.CurrentUserId, foods);
        Debug.Log("<color=cyan>Foods initiate successfully</color>");

        List<Forges> forges = await ForgesService.Create()
            .GetForgesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserForgesService.Create()
            .InsertOrUpdateUserForgesBatchAsync(UserSession.CurrentUserId, forges);
        Debug.Log("<color=cyan>Forges initiate successfully</color>");

        List<Furnitures> furnitures = await FurnituresService.Create()
            .GetFurnituresAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserFurnituresService.Create()
            .InsertOrUpdateUserFurnituresBatchAsync(UserSession.CurrentUserId, furnitures);
        Debug.Log("<color=cyan>Furnitures initiate successfully</color>");

        List<MagicFormationCircles> magicFormationCircles = await MagicFormationCirclesService.Create()
            .GetMagicFormationCirclesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserMagicFormationCirclesService.Create()
            .InsertOrUpdateUserMagicFormationCirclesBatchAsync(UserSession.CurrentUserId, magicFormationCircles);
        Debug.Log("<color=cyan>Magic Formation Circles initiate successfully</color>");

        List<MechaBeasts> mechaBeasts = await MechaBeastsService.Create()
            .GetMechaBeastsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserMechaBeastsService.Create()
            .InsertOrUpdateUserMechaBeastsBatchAsync(UserSession.CurrentUserId, mechaBeasts);
        Debug.Log("<color=cyan>Mecha Beasts initiate successfully</color>");

        List<Medals> medals = await MedalsService.Create()
            .GetMedalsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserMedalsService.Create()
            .InsertOrUpdateUserMedalsBatchAsync(UserSession.CurrentUserId, medals);
        Debug.Log("<color=cyan>Medals initiate successfully</color>");

        List<Pets> pets = await PetsService.Create()
            .GetPetsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserPetsService.Create()
            .InsertOrUpdateUserPetsBatchAsync(UserSession.CurrentUserId, pets);
        Debug.Log("<color=cyan>Pets initiate successfully</color>");

        List<Plants> plants = await PlantsService.Create()
            .GetPlantsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserPlantsService.Create()
            .InsertOrUpdateUserPlantsBatchAsync(UserSession.CurrentUserId, plants);
        Debug.Log("<color=cyan>Plants initiate successfully</color>");

        List<Puppets> puppets = await PuppetsService.Create()
            .GetPuppetsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserPuppetsService.Create()
            .InsertOrUpdateUserPuppetsBatchAsync(UserSession.CurrentUserId, puppets);
        Debug.Log("<color=cyan>Puppets initiate successfully</color>");

        List<Relics> relics = await RelicsService.Create()
            .GetRelicsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserRelicsService.Create()
            .InsertOrUpdateUserRelicsBatchAsync(UserSession.CurrentUserId, relics);
        Debug.Log("<color=cyan>Relics initiate successfully</color>");

        List<Robots> robots = await RobotsService.Create()
            .GetRobotsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserRobotsService.Create()
            .InsertOrUpdateUserRobotsBatchAsync(UserSession.CurrentUserId, robots);
        Debug.Log("<color=cyan>Robots initiate successfully</color>");

        List<Runes> runes = await RunesService.Create()
            .GetRunesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserRunesService.Create()
            .InsertOrUpdateUserRunesBatchAsync(UserSession.CurrentUserId, runes);
        Debug.Log("<color=cyan>Runes initiate successfully</color>");

        List<Skills> skills = await SkillsService.Create()
            .GetSkillsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserSkillsService.Create()
            .InsertOrUpdateUserSkillsBatchAsync(UserSession.CurrentUserId, skills);
        Debug.Log("<color=cyan>Skills initiate successfully</color>");

        List<SpiritBeasts> spiritBeasts = await SpiritBeastsService.Create()
            .GetSpiritBeastsAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserSpiritBeastsService.Create()
            .InsertOrUpdateUserSpiritBeastsBatchAsync(UserSession.CurrentUserId, spiritBeasts);
        Debug.Log("<color=cyan>Spirit Beasts initiate successfully</color>");

        List<SpiritCards> spiritCards = await SpiritCardsService.Create()
            .GetSpiritCardsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserSpiritCardsService.Create()
            .InsertOrUpdateUserSpiritCardsBatchAsync(UserSession.CurrentUserId, spiritCards);
        Debug.Log("<color=cyan>Spirit Cards initiate successfully</color>");

        List<Symbols> symbols = await SymbolsService.Create()
            .GetSymbolsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserSymbolsService.Create()
            .InsertOrUpdateUserSymbolsBatchAsync(UserSession.CurrentUserId, symbols);
        Debug.Log("<color=cyan>Symbols initiate successfully</color>");

        List<Talismans> talismans = await TalismansService.Create()
            .GetTalismansAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserTalismansService.Create()
            .InsertOrUpdateUserTalismansBatchAsync(UserSession.CurrentUserId, talismans);
        Debug.Log("<color=cyan>Talismans initiate successfully</color>");

        List<Technologies> technologies = await TechnologiesService.Create()
            .GetTechnologiesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserTechnologiesService.Create()
            .InsertOrUpdateUserTechnologiesBatchAsync(UserSession.CurrentUserId, technologies);
        Debug.Log("<color=cyan>Technologies initiate successfully</color>");

        List<Titles> titles = await TitlesService.Create()
            .GetTitlesAsync(Search, Rare, PAGE_SIZE, Offset);
        await UserTitlesService.Create()
            .InsertOrUpdateUserTitlesBatchAsync(UserSession.CurrentUserId, titles);
        Debug.Log("<color=cyan>Titles initiate successfully</color>");

        List<Vehicles> vehicles = await VehiclesService.Create()
            .GetVehiclesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserVehiclesService.Create()
            .InsertOrUpdateUserVehiclesBatchAsync(UserSession.CurrentUserId, vehicles);
        Debug.Log("<color=cyan>Vehicles initiate successfully</color>");

        List<Weapons> weapons = await WeaponsService.Create()
            .GetWeaponsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserWeaponsService.Create()
            .InsertOrUpdateUserWeaponsBatchAsync(UserSession.CurrentUserId, weapons);
        Debug.Log("<color=cyan>Weapons initiate successfully</color>");

        List<Outfits> outfits = await OutfitsService.Create()
            .GetOutfitsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await UserOutfitsService.Create()
            .InsertOrUpdateUserOutfitsBatchAsync(UserSession.CurrentUserId, outfits);
        Debug.Log("<color=cyan>Outfits initiate successfully</color>");

        List<Items> items = await ItemsService.Create()
            .GetItemsAsync();
        var itemsWithQuantity = items
            .Select(x => (data: x, quantity: 10000000000d))
            .ToList();
        await UserItemsService.Create().InsertOrUpdateUserItemsBatchAsync(UserSession.CurrentUserId, itemsWithQuantity);
        Debug.Log("<color=cyan>Items initiate successfully</color>");
        Debug.Log("<color=yellow>End</color>");
    }

    [ContextMenu("Run Initiate Gallery Async")]
    public async Task InitiateGalleryAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        Debug.Log("<color=yellow>Start</color>");
        List<Achievements> achievements = await AchievementsService.Create()
            .GetAchievementsAsync(Search, Rare, PAGE_SIZE, Offset);
        await AchievementsGalleryService.Create()
            .InsertBatchAchievementsGalleryAsync(UserSession.CurrentUserId, achievements);
        Debug.Log("<color=cyan>Achievements Gallery initiate successfully</color>");

        List<Alchemies> alchemies = await AlchemiesService.Create()
            .GetAlchemiesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await AlchemiesGalleryService.Create()
            .InsertBatchAlchemiesGalleryAsync(UserSession.CurrentUserId, alchemies);
        Debug.Log("<color=cyan>Alchemies Gallery initiate successfully</color>");

        List<Architectures> architectures = await ArchitecturesService.Create()
            .GetArchitecturesAsync(Search, Rare, PAGE_SIZE, Offset);
        await ArchitecturesGalleryService.Create()
            .InsertBatchArchitecturesGalleryAsync(UserSession.CurrentUserId, architectures);
        Debug.Log("<color=cyan>Architectures Gallery initiate successfully</color>");

        List<Artifacts> artifacts = await ArtifactsService.Create()
            .GetArtifactsAsync(Search, Rare, PAGE_SIZE, Offset);
        await ArtifactsGalleryService.Create()
            .InsertBatchArtifactsGalleryAsync(UserSession.CurrentUserId, artifacts);
        Debug.Log("<color=cyan>Artifacts Gallery initiate successfully</color>");

        List<Artworks> artworks = await ArtworksService.Create()
            .GetArtworksAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await ArtworksGalleryService.Create()
            .InsertBatchArtworksGalleryAsync(UserSession.CurrentUserId, artworks);
        Debug.Log("<color=cyan>Artworks Gallery initiate successfully</color>");

        List<Avatars> avatars = await AvatarsService.Create()
            .GetAvatarsAsync(Search, Rare, PAGE_SIZE, Offset);
        await AvatarsGalleryService.Create()
            .InsertBatchAvatarsGalleryAsync(UserSession.CurrentUserId, avatars);
        Debug.Log("<color=cyan>Avatars Gallery initiate successfully</color>");

        List<Badges> badges = await BadgesService.Create()
            .GetBadgesAsync(Search, Rare, PAGE_SIZE, Offset);
        await BadgesGalleryService.Create()
            .InsertBatchBadgesGalleryAsync(UserSession.CurrentUserId, badges);
        Debug.Log("<color=cyan>Badges Gallery initiate successfully</color>");

        List<Beverages> beverages = await BeveragesService.Create()
            .GetBeveragesAsync(Search, Rare, PAGE_SIZE, Offset);
        await BeveragesGalleryService.Create()
            .InsertBatchBeveragesGalleryAsync(UserSession.CurrentUserId, beverages);
        Debug.Log("<color=cyan>Beverages Gallery initiate successfully</color>");

        List<Books> books = await BooksService.Create()
            .GetBooksAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await BooksGalleryService.Create().InsertBatchBooksGalleryAsync(UserSession.CurrentUserId, books);
        Debug.Log("<color=cyan>Books Gallery initiate successfully</color>");

        List<Borders> borders = await BordersService.Create()
            .GetBordersAsync(Search, Rare, PAGE_SIZE, Offset);
        await BordersGalleryService.Create()
            .InsertBatchBordersGalleryAsync(UserSession.CurrentUserId, borders);
        Debug.Log("<color=cyan>Borders Gallery initiate successfully</color>");

        List<Buildings> buildings = await BuildingsService.Create()
            .GetBuildingsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await BuildingsGalleryService.Create()
            .InsertBatchBuildingsGalleryAsync(UserSession.CurrentUserId, buildings);
        Debug.Log("<color=cyan>Buildings Gallery initiate successfully</color>");

        List<CardAdmirals> cardAdmirals = await CardAdmiralsService.Create()
            .GetCardAdmiralsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardAdmiralsGalleryService.Create()
            .InsertBatchCardAdmiralsGalleryAsync(UserSession.CurrentUserId, cardAdmirals);
        Debug.Log("<color=cyan>Card Admirals Gallery initiate successfully</color>");

        List<CardCaptains> cardCaptains = await CardCaptainsService.Create()
            .GetCardCaptainsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardCaptainsGalleryService.Create()
            .InsertBatchCardCaptainsGalleryAsync(UserSession.CurrentUserId, cardCaptains);
        Debug.Log("<color=cyan>Card Captains Gallery initiate successfully</color>");

        List<CardColonels> cardColonels = await CardColonelsService.Create()
    .GetCardColonelsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardColonelsGalleryService.Create()
            .InsertBatchCardColonelsGalleryAsync(UserSession.CurrentUserId, cardColonels);
        Debug.Log("<color=cyan>Card Colonels Gallery initiate successfully</color>");

        List<CardGenerals> cardGenerals = await CardGeneralsService.Create()
            .GetCardGeneralsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardGeneralsGalleryService.Create()
            .InsertBatchCardGeneralsGalleryAsync(UserSession.CurrentUserId, cardGenerals);
        Debug.Log("<color=cyan>Card Generals Gallery initiate successfully</color>");

        List<CardHeroes> cardHeroes = await CardHeroesService.Create()
            .GetCardHeroesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardHeroesGalleryService.Create()
            .InsertBatchCardHeroesGalleryAsync(UserSession.CurrentUserId, cardHeroes);
        Debug.Log("<color=cyan>Card Heroes Gallery initiate successfully</color>");

        List<CardMilitaries> cardMilitaries = await CardMilitariesService.Create()
            .GetCardMilitariesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardMilitariesGalleryService.Create()
            .InsertBatchCardMilitariesGalleryAsync(UserSession.CurrentUserId, cardMilitaries);
        Debug.Log("<color=cyan>Card Militaries Gallery initiate successfully</color>");

        List<CardMonsters> cardMonsters = await CardMonstersService.Create()
            .GetCardMonstersAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardMonstersGalleryService.Create()
            .InsertBatchCardMonstersGalleryAsync(UserSession.CurrentUserId, cardMonsters);
        Debug.Log("<color=cyan>Card Monsters Gallery initiate successfully</color>");

        List<CardSpells> cardSpells = await CardSpellsService.Create()
            .GetCardSpellsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardSpellsGalleryService.Create()
            .InsertBatchCardSpellsGalleryAsync(UserSession.CurrentUserId, cardSpells);
        Debug.Log("<color=cyan>Card Spells Gallery initiate successfully</color>");

        List<CardSoldiers> cardSoldiers = await CardSoldiersService.Create()
            .GetCardSoldiersAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardSoldiersGalleryService.Create()
            .InsertBatchCardSoldiersGalleryAsync(UserSession.CurrentUserId, cardSoldiers);
        Debug.Log("<color=cyan>Card Soldiers Gallery initiate successfully</color>");

        List<CardLives> cardLives = await CardLivesService.Create()
            .GetCardLivesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CardLivesGalleryService.Create()
            .InsertBatchCardLivesGalleryAsync(UserSession.CurrentUserId, cardLives);
        Debug.Log("<color=cyan>Card Lives Gallery initiate successfully</color>");

        List<CollaborationEquipments> collaborationEquipments = await CollaborationEquipmentsService.Create()
            .GetCollaborationEquipmentsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await CollaborationEquipmentsGalleryService.Create()
            .InsertBatchCollaborationEquipmentsGalleryAsync(UserSession.CurrentUserId, collaborationEquipments);
        Debug.Log("<color=cyan>Collaboration Equipments Gallery initiate successfully</color>");

        List<Collaborations> collaborations = await CollaborationsService.Create()
            .GetCollaborationsAsync(Search, Rare, PAGE_SIZE, Offset);
        await CollaborationsGalleryService.Create()
            .InsertBatchCollaborationsGalleryAsync(UserSession.CurrentUserId, collaborations);
        Debug.Log("<color=cyan>Collaborations Gallery initiate successfully</color>");

        List<Cores> cores = await CoresService.Create()
            .GetCoresAsync(Search, Rare, PAGE_SIZE, Offset);
        await CoresGalleryService.Create()
            .InsertBatchCoresGalleryAsync(UserSession.CurrentUserId, cores);
        Debug.Log("<color=cyan>Cores Gallery initiate successfully</color>");

        List<Emojis> emojis = await EmojisService.Create()
            .GetEmojisAsync(Search, Rare, PAGE_SIZE, Offset);
        await EmojisGalleryService.Create()
            .InsertBatchEmojisGalleryAsync(UserSession.CurrentUserId, emojis);
        Debug.Log("<color=cyan>Emojis Gallery initiate successfully</color>");

        List<Equipments> equipments = await EquipmentsService.Create()
            .GetEquipmentsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await EquipmentsGalleryService.Create()
            .InsertBatchEquipmentsGalleryAsync(UserSession.CurrentUserId, equipments);
        Debug.Log("<color=cyan>Equipments Gallery initiate successfully</color>");

        List<Fashions> fashions = await FashionsService.Create()
            .GetFashionsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await FashionsGalleryService.Create()
            .InsertBatchFashionsGalleryAsync(UserSession.CurrentUserId, fashions);
        Debug.Log("<color=cyan>Fashions Gallery initiate successfully</color>");

        List<Foods> foods = await FoodsService.Create()
            .GetFoodsAsync(Search, Rare, PAGE_SIZE, Offset);
        await FoodsGalleryService.Create()
            .InsertBatchFoodsGalleryAsync(UserSession.CurrentUserId, foods);
        Debug.Log("<color=cyan>Foods Gallery initiate successfully</color>");

        List<Forges> forges = await ForgesService.Create()
            .GetForgesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await ForgesGalleryService.Create()
            .InsertBatchForgesGalleryAsync(UserSession.CurrentUserId, forges);
        Debug.Log("<color=cyan>Forges Gallery initiate successfully</color>");

        List<Furnitures> furnitures = await FurnituresService.Create()
            .GetFurnituresAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await FurnituresGalleryService.Create()
            .InsertBatchFurnituresGalleryAsync(UserSession.CurrentUserId, furnitures);
        Debug.Log("<color=cyan>Furnitures Gallery initiate successfully</color>");

        List<MagicFormationCircles> magicFormationCircles = await MagicFormationCirclesService.Create()
            .GetMagicFormationCirclesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await MagicFormationCirclesGalleryService.Create()
            .InsertBatchMagicFormationCirclesGalleryAsync(UserSession.CurrentUserId, magicFormationCircles);
        Debug.Log("<color=cyan>Magic Formation Circles Gallery initiate successfully</color>");

        List<MechaBeasts> mechaBeasts = await MechaBeastsService.Create()
            .GetMechaBeastsAsync(Search, Rare, PAGE_SIZE, Offset);
        await MechaBeastsGalleryService.Create()
            .InsertBatchMechaBeastsGalleryAsync(UserSession.CurrentUserId, mechaBeasts);
        Debug.Log("<color=cyan>Mecha Beasts Gallery initiate successfully</color>");

        List<Medals> medals = await MedalsService.Create()
            .GetMedalsAsync(Search, Rare, PAGE_SIZE, Offset);
        await MedalsGalleryService.Create()
            .InsertBatchMedalsGalleryAsync(UserSession.CurrentUserId, medals);
        Debug.Log("<color=cyan>Medals Gallery initiate successfully</color>");

        List<Pets> pets = await PetsService.Create()
            .GetPetsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await PetsGalleryService.Create()
            .InsertBatchPetsGalleryAsync(UserSession.CurrentUserId, pets);
        Debug.Log("<color=cyan>Pets Gallery initiate successfully</color>");

        List<Plants> plants = await PlantsService.Create()
            .GetPlantsAsync(Search, Rare, PAGE_SIZE, Offset);
        await PlantsGalleryService.Create()
            .InsertBatchPlantsGalleryAsync(UserSession.CurrentUserId, plants);
        Debug.Log("<color=cyan>Plants Gallery initiate successfully</color>");

        List<Puppets> puppets = await PuppetsService.Create()
            .GetPuppetsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await PuppetsGalleryService.Create()
            .InsertBatchPuppetsGalleryAsync(UserSession.CurrentUserId, puppets);
        Debug.Log("<color=cyan>Puppets Gallery initiate successfully</color>");

        List<Relics> relics = await RelicsService.Create()
            .GetRelicsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await RelicsGalleryService.Create()
            .InsertBatchRelicsGalleryAsync(UserSession.CurrentUserId, relics);
        Debug.Log("<color=cyan>Relics Gallery initiate successfully</color>");

        List<Robots> robots = await RobotsService.Create()
            .GetRobotsAsync(Search, Rare, PAGE_SIZE, Offset);
        await RobotsGalleryService.Create()
            .InsertBatchRobotsGalleryAsync(UserSession.CurrentUserId, robots);
        Debug.Log("<color=cyan>Robots Gallery initiate successfully</color>");

        List<Runes> runes = await RunesService.Create()
            .GetRunesAsync(Search, Rare, PAGE_SIZE, Offset);
        await RunesGalleryService.Create()
            .InsertBatchRunesGalleryAsync(UserSession.CurrentUserId, runes);
        Debug.Log("<color=cyan>Runes Gallery initiate successfully</color>");

        List<Skills> skills = await SkillsService.Create()
            .GetSkillsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await SkillsGalleryService.Create()
            .InsertBatchSkillsGalleryAsync(UserSession.CurrentUserId, skills);
        Debug.Log("<color=cyan>Skills Gallery initiate successfully</color>");

        List<SpiritBeasts> spiritBeasts = await SpiritBeastsService.Create()
            .GetSpiritBeastsAsync(Search, Rare, PAGE_SIZE, Offset);
        await SpiritBeastsGalleryService.Create()
            .InsertBatchSpiritBeastsGalleryAsync(UserSession.CurrentUserId, spiritBeasts);
        Debug.Log("<color=cyan>Spirit Beasts Gallery initiate successfully</color>");

        List<SpiritCards> spiritCards = await SpiritCardsService.Create()
            .GetSpiritCardsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await SpiritCardsGalleryService.Create()
            .InsertBatchSpiritCardsGalleryAsync(UserSession.CurrentUserId, spiritCards);
        Debug.Log("<color=cyan>Spirit Cards Gallery initiate successfully</color>");

        List<Symbols> symbols = await SymbolsService.Create()
            .GetSymbolsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await SymbolsGalleryService.Create()
            .InsertBatchSymbolsGalleryAsync(UserSession.CurrentUserId, symbols);
        Debug.Log("<color=cyan>Symbols Gallery initiate successfully</color>");

        List<Talismans> talismans = await TalismansService.Create()
            .GetTalismansAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await TalismansGalleryService.Create()
            .InsertBatchTalismansGalleryAsync(UserSession.CurrentUserId, talismans);
        Debug.Log("<color=cyan>Talismans Gallery initiate successfully</color>");

        List<Technologies> technologies = await TechnologiesService.Create()
            .GetTechnologiesAsync(Search, Rare, PAGE_SIZE, Offset);
        await TechnologiesGalleryService.Create()
            .InsertBatchTechnologiesGalleryAsync(UserSession.CurrentUserId, technologies);
        Debug.Log("<color=cyan>Technologies Gallery initiate successfully</color>");

        List<Titles> titles = await TitlesService.Create()
            .GetTitlesAsync(Search, Rare, PAGE_SIZE, Offset);
        await TitlesGalleryService.Create()
            .InsertBatchTitlesGalleryAsync(UserSession.CurrentUserId, titles);
        Debug.Log("<color=cyan>Titles Gallery initiate successfully</color>");

        List<Vehicles> vehicles = await VehiclesService.Create()
            .GetVehiclesAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await VehiclesGalleryService.Create()
            .InsertBatchVehiclesGalleryAsync(UserSession.CurrentUserId, vehicles);
        Debug.Log("<color=cyan>Vehicles Gallery initiate successfully</color>");

        List<Weapons> weapons = await WeaponsService.Create()
            .GetWeaponsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await WeaponsGalleryService.Create()
            .InsertBatchWeaponsGalleryAsync(UserSession.CurrentUserId, weapons);
        Debug.Log("<color=cyan>Weapons Gallery initiate successfully</color>");

        List<Outfits> outfits = await OutfitsService.Create()
            .GetOutfitsAsync(Search, Type, Rare, PAGE_SIZE, Offset);
        await OutfitsGalleryService.Create()
            .InsertBatchOutfitsGalleryAsync(UserSession.CurrentUserId, outfits);
        Debug.Log("<color=cyan>Outfits Gallery initiate successfully</color>");

        List<Items> items = await ItemsService.Create()
            .GetItemsAsync();
        var itemsWithQuantity = items
            .Select(x => (data: x, quantity: 10000000000d))
            .ToList();
        await UserItemsService.Create().InsertOrUpdateUserItemsBatchAsync(UserSession.CurrentUserId, itemsWithQuantity);
        Debug.Log("<color=cyan>Items initiate successfully</color>");
        Debug.Log("<color=yellow>End</color>");
    }

    [ContextMenu("Run Initiate Team Async")]
    public async Task InitiateTeamAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        Debug.Log("<color=yellow>Start</color>");
        await TeamsService.Create().UpdateUserCardHeroesTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Heroes team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardCaptainsTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Captains team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardColonelsTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Colonels team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardGeneralsTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Generals team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardAdmiralsTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Admirals team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardMonstersTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Monsters team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardMilitariesTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Militaries team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardSoldiersTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Soldiers team and position initiate successfully</color>");
        await TeamsService.Create().UpdateUserCardSpellsTeamPositionsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Card Spells team and position initiate successfully</color>");

        Debug.Log("<color=yellow>End</color>");
    }

    [ContextMenu("Run Initiate Skill Async")]
    public async Task InitiateSkillAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        Debug.Log("<color=yellow>Start</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardHeroesAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Heroes initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardCaptainsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Captains initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardColonelsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Colonels initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardGeneralsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Generals initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardAdmiralsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Admirals initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardMonstersAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Monsters initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardMilitariesAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Militaries initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardSoldiersAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Soldiers initiate successfully</color>");
        await UserSkillsService.Create().AssignRandomSkillsToUserCardSpellsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=cyan>Skills for user Card Spells initiate successfully</color>");

        Debug.Log("<color=yellow>End</color>");
    }
    public async Task GetUserSkillsAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        await UserSkillsService.Create().GetUserSkillsAsync(UserSession.CurrentUserId, Search, Type, PAGE_SIZE, Offset, Rare);
    }
    [ContextMenu("Run Items Initiate Async")]
    public async Task InitiateItemsAsync()
    {
        UserSession.CurrentUserId = userId;
        Program.InitializeServices();
        // await PowerManagerService.Create().InsertUserStatsAsync(UserSession.CurrentUserId);
        Debug.Log("<color=yellow>Start</color>");

        List<Items> items = await ItemsService.Create()
            .GetItemsAsync();
        var itemsWithQuantity = items
            .Select(x => (data: x, quantity: 10000000000d))
            .ToList();
        await UserItemsService.Create().InsertOrUpdateUserItemsBatchAsync(UserSession.CurrentUserId, itemsWithQuantity);
        Debug.Log("<color=cyan>Items initiate successfully</color>");
        Debug.Log("<color=yellow>End</color>");
    }
    [ContextMenu("Run Purchase Test Async")]
    public async Task TestPurchase()
    {
        Program.InitializeServices();
        UserSession.CurrentUserId = userId;
        Debug.Log("<color=yellow>Start</color>");
        ShopDetails shopDetails = new ShopDetails
        {
            ShopId = "S16",
            ObjectId = "CH1",
            ObjectType = "CARD_HEROES",
            ObjectQuantity = 1,
            CurrencyId = "CU281",
            Price = 1000,
            StockLimit = -1,
            BuyLimitPerUser = 100,
        };

        ShopDTO shopDTO = new ShopDTO
        {
            ShopId = "S16",
            ShopName = "Card Heroes Shop",
            ShopType = "GENERAL",
            ResetType = "WEEKLY",
            Description = "",
            ShopDetail = shopDetails
        };


        var result = await UserShopPurchaseService.Create().PurchaseObjectFromShop(UserSession.CurrentUserId, shopDTO, 10);
        Debug.Log($"<color=cyan>{result.Message}</color>");
        Debug.Log("<color=yellow>End</color>");
    }
    [ContextMenu("Run Test Async")]
    public async Task TestingAsync()
    {
        Program.InitializeServices();
        UserSession.CurrentUserId = userId;
        ShopRequestDTO shopRequestDTO = new ShopRequestDTO
        {
            ShopId = "S16",
            ShopName = "Card Heroes Shop",
            ShopCodeName = "card_heroes_shop",
            ShopType = AppConstants.Shop.ShopType.GENERAL,
            Limit = PAGE_SIZE,
            Offset = Offset,
            ObjectType = AppConstants.ObjectType.CARD_HEROES
        };
        List<Currencies> currencies = await ShopsService.Create().GetCurrenciesByShopAsync(UserSession.CurrentUserId, shopRequestDTO);
        foreach (var a in currencies)
        {
            Debug.Log(a.Name + ": " + a.Quantity.ToString());
        }
    }
    [ContextMenu("Run Power Async")]
    public async Task TestingPowerAsync()
    {
        Program.InitializeServices();
        UserSession.CurrentUserId = userId;
        await PowerHelper.InitializeGamePowersAsync(userId);

        // 1. Gọi hàm tính toán lại lực chiến (nó sẽ cập nhật trực tiếp vào userPower.Power)
        UserGameDataCache.UserPower.RecalculatePower();

        // 2. In ra giá trị lực chiến sau khi tính
        Debug.Log(UserGameDataCache.UserPower.Power);
    }
}

