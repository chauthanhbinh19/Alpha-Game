using UnityEngine;
using TMPro;
using System.Threading.Tasks;
public class HomeManager : MonoBehaviour
{
    public static HomeManager Instance { get; private set; }
    private GameObject HomePanelPrefab;
    private Transform MainPanel;
    private string Search = "";
    private string Type = AppConstants.Type.ALL;
    private string Rare = AppConstants.Rare.ALL;
    private void Awake()
    {
        // Ensure there's only one instance of PanelManager
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject); // Keep this object across scenes
        }
        else
        {
            Destroy(gameObject); // Destroy duplicate instances
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Initialize();
    }
    public void Initialize()
    {
        HomePanelPrefab = UIManager.Instance.Get(PrefabConstants.General.HOME_PANEL_PREFAB);
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
    }
    public async Task CreateHomePanelAsync()
    {
        GameObject currentObject = Instantiate(HomePanelPrefab, MainPanel);

        Transform achivementTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/AchievementPanel");
        TextMeshProUGUI achievementTitleText = achivementTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI achievementQuantityText = achivementTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userAchievementCount = await UserAchievementsService.Create().GetUserAchievementsCountAsync(UserSession.CurrentUserId, Search, Rare);
        achievementTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ACHIEVEMENT);
        achievementQuantityText.text = userAchievementCount.ToString();
        
        Transform alchemyTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/AlchemyPanel");
        TextMeshProUGUI alchemyTitleText = alchemyTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI alchemyQuantityText = alchemyTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userAlchemyCount = await UserAlchemiesService.Create().GetUserAlchemiesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        alchemyTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ALCHEMY);
        alchemyQuantityText.text = userAlchemyCount.ToString();

        Transform architectureTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/ArchitecturePanel");
        TextMeshProUGUI architectureTitleText = architectureTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI architectureQuantityText = architectureTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userArchitectureCount = await UserArchitecturesService.Create().GetUserArchitecturesCountAsync(UserSession.CurrentUserId, Search, Rare);
        architectureTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ARCHITECTURE);
        architectureQuantityText.text = userArchitectureCount.ToString();

        Transform artworkTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/ArtworkPanel");
        TextMeshProUGUI artworkTitleText = artworkTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI artworkQuantityText = artworkTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userArtworkCount = await UserArtworksService.Create().GetUserArtworksCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        artworkTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ARTWORK);
        artworkQuantityText.text = userArtworkCount.ToString();

        Transform avatarTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/AvatarPanel");
        TextMeshProUGUI avatarTitleText = avatarTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI avatarQuantityText = avatarTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userAvatarCount = await UserAvatarsService.Create().GetUserAvatarsCountAsync(UserSession.CurrentUserId, Search, Rare);
        avatarTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.AVATAR);
        avatarQuantityText.text = userAvatarCount.ToString();

        Transform badgeTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/BadgePanel");
        TextMeshProUGUI badgeTitleText = badgeTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI badgeQuantityText = badgeTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userBadgeCount = await UserBadgesService.Create().GetUserBadgesCountAsync(UserSession.CurrentUserId, Search, Rare);
        badgeTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.BADGE);
        badgeQuantityText.text = userBadgeCount.ToString();

        Transform beverageTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/BeveragePanel");
        TextMeshProUGUI beverageTitleText = beverageTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI beverageQuantityText = beverageTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userBeverageCount = await UserBeveragesService.Create().GetUserBeveragesCountAsync(UserSession.CurrentUserId, Search, Rare);
        beverageTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.BEVERAGE);
        beverageQuantityText.text = userBeverageCount.ToString();

        Transform bookTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/BookPanel");
        TextMeshProUGUI bookTitleText = bookTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI bookQuantityText = bookTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userBookCount = await UserBooksService.Create().GetUserBooksCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        bookTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.BOOK);
        bookQuantityText.text = userBookCount.ToString();

        Transform borderTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/BorderPanel");
        TextMeshProUGUI borderTitleText = borderTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI borderQuantityText = borderTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userBorderCount = await UserBordersService.Create().GetUserBordersCountAsync(UserSession.CurrentUserId, Search, Rare);
        borderTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.BORDER);
        borderQuantityText.text = userBorderCount.ToString();

        Transform buildingTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/BuildingPanel");
        TextMeshProUGUI buildingTitleText = buildingTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI buildingQuantityText = buildingTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userBuildingCount = await UserBuildingsService.Create().GetUserBuildingsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        buildingTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.BUILDING);
        buildingQuantityText.text = userBuildingCount.ToString();

        Transform cardAdmiralTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardAdmiralPanel");
        TextMeshProUGUI cardAdmiralTitleText = cardAdmiralTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardAdmiralQuantityText = cardAdmiralTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardAdmiralCount = await UserCardAdmiralsService.Create().GetUserCardAdmiralsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardAdmiralTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_ADMIRAL);
        cardAdmiralQuantityText.text = userCardAdmiralCount.ToString();

        Transform cardCaptainTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardCaptainPanel");
        TextMeshProUGUI cardCaptainTitleText = cardCaptainTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardCaptainQuantityText = cardCaptainTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardCaptainCount = await UserCardCaptainsService.Create().GetUserCardCaptainsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardCaptainTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_CAPTAIN);
        cardCaptainQuantityText.text = userCardCaptainCount.ToString();

        Transform cardColonelTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardColonelPanel");
        TextMeshProUGUI cardColonelTitleText = cardColonelTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardColonelQuantityText = cardColonelTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardColonelCount = await UserCardColonelsService.Create().GetUserCardColonelsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardColonelTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_COLONEL);
        cardColonelQuantityText.text = userCardColonelCount.ToString();

        Transform cardGeneralTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardGeneralPanel");
        TextMeshProUGUI cardGeneralTitleText = cardGeneralTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardGeneralQuantityText = cardGeneralTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardGeneralCount = await UserCardGeneralsService.Create().GetUserCardGeneralsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardGeneralTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_GENERAL);
        cardGeneralQuantityText.text = userCardGeneralCount.ToString();

        Transform cardHeroTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardHeroPanel");
        TextMeshProUGUI cardHeroTitleText = cardHeroTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardHeroQuantityText = cardHeroTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardHeroCount = await UserCardHeroesService.Create().GetUserCardHeroesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardHeroTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_HERO);
        cardHeroQuantityText.text = userCardHeroCount.ToString();
        
        Transform cardLifeTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardLifePanel");
        TextMeshProUGUI cardLifeTitleText = cardLifeTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardLifeQuantityText = cardLifeTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardLifeCount = await UserCardLivesService.Create().GetUserCardLivesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardLifeTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_LIFE);
        cardLifeQuantityText.text = userCardLifeCount.ToString();

        Transform cardMilitaryTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardMilitaryPanel");
        TextMeshProUGUI cardMilitaryTitleText = cardMilitaryTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardMilitaryQuantityText = cardMilitaryTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardMilitaryCount = await UserCardMilitariesService.Create().GetUserCardMilitariesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardMilitaryTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_MILITARY);
        cardMilitaryQuantityText.text = userCardMilitaryCount.ToString();

        Transform cardMonsterTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardMonsterPanel");
        TextMeshProUGUI cardMonsterTitleText = cardMonsterTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardMonsterQuantityText = cardMonsterTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardMonsterCount = await UserCardMonstersService.Create().GetUserCardMonstersCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardMonsterTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_MONSTER);
        cardMonsterQuantityText.text = userCardMonsterCount.ToString();

        Transform cardSpellTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CardSpellPanel");
        TextMeshProUGUI cardSpellTitleText = cardSpellTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI cardSpellQuantityText = cardSpellTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCardSpellCount = await UserCardSpellsService.Create().GetUserCardSpellsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        cardSpellTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CARD_SPELL);
        cardSpellQuantityText.text = userCardSpellCount.ToString();

        Transform artifactTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/ArtifactPanel");
        TextMeshProUGUI artifactTitleText = artifactTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI artifactQuantityText = artifactTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userArtifactCount = await UserArtifactsService.Create().GetUserArtifactsCountAsync(UserSession.CurrentUserId, Search, Rare);
        artifactTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ARTIFACT);
        artifactQuantityText.text = userArtifactCount.ToString();

        Transform collaborationEquipmentTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CollaborationEquipmentPanel");
        TextMeshProUGUI collaborationEquipmentTitleText = collaborationEquipmentTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI collaborationEquipmentQuantityText = collaborationEquipmentTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCollaborationEquipmentCount = await UserCollaborationEquipmentsService.Create().GetUserCollaborationEquipmentsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        collaborationEquipmentTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.COLLABORATION_EQUIPMENT);
        collaborationEquipmentQuantityText.text = userCollaborationEquipmentCount.ToString();

        Transform collaborationTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CollaborationPanel");
        TextMeshProUGUI collaborationTitleText = collaborationTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI collaborationQuantityText = collaborationTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCollaborationCount = await UserCollaborationsService.Create().GetUserCollaborationsCountAsync(UserSession.CurrentUserId, Search, Rare);
        collaborationTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.COLLABORATION);
        collaborationQuantityText.text = userCollaborationCount.ToString();

        Transform coreTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/CorePanel");
        TextMeshProUGUI coreTitleText = coreTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI coreQuantityText = coreTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userCoreCount = await UserCoresService.Create().GetUserCoresCountAsync(UserSession.CurrentUserId, Search, Rare);
        coreTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.CORE);
        coreQuantityText.text = userCoreCount.ToString();

        Transform equipmentTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/EquipmentPanel");
        TextMeshProUGUI equipmentTitleText = equipmentTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI equipmentQuantityText = equipmentTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userEquipmentCount = await UserEquipmentsService.Create().GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        equipmentTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.EQUIPMENT);
        equipmentQuantityText.text = userEquipmentCount.ToString();

        Transform fashionTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/FashionPanel");
        TextMeshProUGUI fashionTitleText = fashionTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI fashionQuantityText = fashionTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userFashionCount = await UserFashionsService.Create().GetUserFashionsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        fashionTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.FASHION);
        fashionQuantityText.text = userFashionCount.ToString();

        Transform foodTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/FoodPanel");
        TextMeshProUGUI foodTitleText = foodTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI foodQuantityText = foodTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userFoodCount = await UserFoodsService.Create().GetUserFoodsCountAsync(UserSession.CurrentUserId, Search, Rare);
        foodTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.FOOD);
        foodQuantityText.text = userFoodCount.ToString();

        Transform forgeTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/ForgePanel");
        TextMeshProUGUI forgeTitleText = forgeTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI forgeQuantityText = forgeTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userForgeCount = await UserForgesService.Create().GetUserForgesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        forgeTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.FORGE);
        forgeQuantityText.text = userForgeCount.ToString();

        Transform furnitureTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/FurniturePanel");
        TextMeshProUGUI furnitureTitleText = furnitureTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI furnitureQuantityText = furnitureTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userFurnitureCount = await UserFurnituresService.Create().GetUserFurnituresCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        furnitureTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.FURNITURE);
        furnitureQuantityText.text = userFurnitureCount.ToString();

        Transform itemTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/ItemPanel");
        TextMeshProUGUI itemTitleText = itemTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI itemQuantityText = itemTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userItemCount = await UserItemsService.Create().GetUserItemsCountAsync(UserSession.CurrentUserId, Search, Type);
        itemTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ITEM);
        itemQuantityText.text = userItemCount.ToString();

        Transform magicFormationCircleTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/MagicFormationCirclePanel");
        TextMeshProUGUI magicFormationCircleTitleText = magicFormationCircleTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI magicFormationCircleQuantityText = magicFormationCircleTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userMagicFormationCircleCount = await UserMagicFormationCirclesService.Create().GetUserMagicFormationCirclesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        magicFormationCircleTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.MAGIC_FORMATION_CIRCLE);
        magicFormationCircleQuantityText.text = userMagicFormationCircleCount.ToString();

        Transform mechaBeastTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/MechaBeastPanel");
        TextMeshProUGUI mechaBeastTitleText = mechaBeastTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI mechaBeastQuantityText = mechaBeastTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userMechaBeastCount = await UserMagicFormationCirclesService.Create().GetUserMagicFormationCirclesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        mechaBeastTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.MECHA_BEAST);
        mechaBeastQuantityText.text = userMechaBeastCount.ToString();

        Transform medalTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/MedalPanel");
        TextMeshProUGUI medalTitleText = medalTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI medalQuantityText = medalTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userMedalCount = await UserMedalsService.Create().GetUserMedalsCountAsync(UserSession.CurrentUserId, Search, Rare);
        medalTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.MEDAL);
        medalQuantityText.text = userMedalCount.ToString();

        Transform petTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/PetPanel");
        TextMeshProUGUI petTitleText = petTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI petQuantityText = petTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userPetCount = await UserPetsService.Create().GetUserPetsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        petTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.PET);
        petQuantityText.text = userPetCount.ToString();

        Transform plantTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/PlantPanel");
        TextMeshProUGUI plantTitleText = plantTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI plantQuantityText = plantTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userPlantCount = await UserPlantsService.Create().GetUserPlantsCountAsync(UserSession.CurrentUserId, Search, Rare);
        plantTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.PLANT);
        plantQuantityText.text = userPlantCount.ToString();

        Transform puppetTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/PuppetPanel");
        TextMeshProUGUI puppetTitleText = puppetTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI puppetQuantityText = puppetTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userPuppetCount = await UserPuppetsService.Create().GetUserPuppetsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        puppetTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.PUPPET);
        puppetQuantityText.text = userPuppetCount.ToString();

        Transform relicTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/RelicPanel");
        TextMeshProUGUI relicTitleText = relicTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI relicQuantityText = relicTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userRelicCount = await UserRelicsService.Create().GetUserRelicsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        relicTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.RELIC);
        relicQuantityText.text = userRelicCount.ToString();

        Transform robotTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/RobotPanel");
        TextMeshProUGUI robotTitleText = robotTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI robotQuantityText = robotTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userRobotCount = await UserRobotsService.Create().GetUserRobotsCountAsync(UserSession.CurrentUserId, Search, Rare);
        robotTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.ROBOT);
        robotQuantityText.text = userRobotCount.ToString();

        Transform runeTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/RunePanel");
        TextMeshProUGUI runeTitleText = runeTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI runeQuantityText = runeTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userRuneCount = await UserRunesService.Create().GetUserRunesCountAsync(UserSession.CurrentUserId, Search, Rare);
        runeTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.RUNE);
        runeQuantityText.text = userRuneCount.ToString();

        Transform skillTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/SkillPanel");
        TextMeshProUGUI skillTitleText = skillTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI skillQuantityText = skillTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userSkillCount = await UserSkillsService.Create().GetUserSkillsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        skillTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.SKILL);
        skillQuantityText.text = userSkillCount.ToString();

        Transform spiritBeastTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/SpiritBeastPanel");
        TextMeshProUGUI spiritBeastTitleText = spiritBeastTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI spiritBeastQuantityText = spiritBeastTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userSpiritBeastCount = await UserSpiritBeastsService.Create().GetUserSpiritBeastsCountAsync(UserSession.CurrentUserId, Search, Rare);
        spiritBeastTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.SPIRIT_BEAST);
        spiritBeastQuantityText.text = userSpiritBeastCount.ToString();

        Transform spiritCardTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/SpiritCardPanel");
        TextMeshProUGUI spiritCardTitleText = spiritCardTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI spiritCardQuantityText = spiritCardTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userSpiritCardCount = await UserSpiritCardsService.Create().GetUserSpiritCardCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        spiritCardTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.SPIRIT_CARD);
        spiritCardQuantityText.text = userSpiritCardCount.ToString();

        Transform symbolTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/SymbolPanel");
        TextMeshProUGUI symbolTitleText = symbolTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI symbolQuantityText = symbolTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userSymbolCount = await UserSymbolsService.Create().GetUserSymbolsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        symbolTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.SYMBOL);
        symbolQuantityText.text = userSymbolCount.ToString();

        Transform talismanTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/TalismanPanel");
        TextMeshProUGUI talismanTitleText = talismanTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI talismanQuantityText = talismanTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userTalismanCount = await UserTalismansService.Create().GetUserTalismansCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        talismanTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.TALISMAN);
        talismanQuantityText.text = userTalismanCount.ToString();

        Transform technologyTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/TechnologyPanel");
        TextMeshProUGUI technologyTitleText = technologyTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI technologyQuantityText = technologyTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userTechnologyCount = await UserTechnologiesService.Create().GetUserTechnologiesCountAsync(UserSession.CurrentUserId, Search, Rare);
        technologyTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.TECHNOLOGY);
        technologyQuantityText.text = userTechnologyCount.ToString();

        Transform titleTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/TitlePanel");
        TextMeshProUGUI titleTitleText = titleTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI titleQuantityText = titleTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userTitleCount = await UserTitlesService.Create().GetUserTitlesCountAsync(UserSession.CurrentUserId, Search, Rare);
        titleTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.TITLE);
        titleQuantityText.text = userTitleCount.ToString();

        Transform vehicleTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/VehiclePanel");
        TextMeshProUGUI vehicleTitleText = vehicleTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI vehicleQuantityText = vehicleTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userVehicleCount = await UserVehiclesService.Create().GetUserVehiclesCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        vehicleTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.VEHICLE);
        vehicleQuantityText.text = userVehicleCount.ToString();

        Transform weaponTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/WeaponPanel");
        TextMeshProUGUI weaponTitleText = weaponTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI weaponQuantityText = weaponTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userWeaponCount = await UserWeaponsService.Create().GetUserWeaponsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
        weaponTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.WEAPON);
        weaponQuantityText.text = userWeaponCount.ToString();

        Transform emojiTransform = currentObject.transform.Find("Scroll View/Viewport/Content/DataPanel/EmojiPanel");
        TextMeshProUGUI emojiTitleText = emojiTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI emojiQuantityText = emojiTransform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        int userEmojiCount = await UserEmojisService.Create().GetUserEmojisCountAsync(UserSession.CurrentUserId, Search, Rare);
        emojiTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.EMOJI);
        emojiQuantityText.text = userEmojiCount.ToString();
    }
}