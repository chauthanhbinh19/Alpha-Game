using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RealmBranchController : MonoBehaviour
{
    public static RealmBranchController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject RealmBranchPanelPrefab;
    private GameObject RealmBranchButtonPrefab;
    // private GameObject PopupResearchPanelPrefab;
    // private GameObject PopupResearchQuantityPanelPrefab;
    // private GameObject PopupResearchButtonPrefab;
    // private GameObject MainResearchPanelPrefab;
    // private GameObject ResearchItemPrefab;
    // private GameObject ResearchItemPopupPrefab;
    private Transform ContentPanel;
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
    void Start()
    {
        Initialize();
    }
    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        RealmBranchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_BRANCH_PANEL_PREFAB);
        RealmBranchButtonPrefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_BRANCH_BUTTON_PREFAB);
        // PopupResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_PANEL_PREFAB);
        // PopupResearchQuantityPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_QUANTITY_PANEL_PREFAB);
        // PopupResearchButtonPrefab = UIManager.Instance.Get(PrefabConstants.Research.POPUP_RESEARCH_BUTTON_PREFAB);
        // MainResearchPanelPrefab = UIManager.Instance.Get(PrefabConstants.Research.MAIN_RESEARCH_PANEL_PREFAB);
        // ResearchItemPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_PREFAB);
        // ResearchItemPopupPrefab = UIManager.Instance.Get(PrefabConstants.Research.RESEARCH_ITEM_POPUP_PREFAB);
    }
    private static readonly Dictionary<string, Func<string, CancellationToken, Task<List<UserRealms>>>> _realmHandlers =
    new(StringComparer.OrdinalIgnoreCase)
    {
        { AppConstants.ObjectType.ACHIEVEMENTS, (userId, ct) => UserRealmsService.Create().GetAllAchievementsAsync(userId, ct) },
        { AppConstants.ObjectType.ALCHEMIES, (userId, ct) => UserRealmsService.Create().GetAllAlchemiesAsync(userId, ct) },
        { AppConstants.ObjectType.ARCHITECTURES, (userId, ct) => UserRealmsService.Create().GetAllArchitecturesAsync(userId, ct) },
        { AppConstants.ObjectType.ARTIFACTS, (userId, ct) => UserRealmsService.Create().GetAllArtifactsAsync(userId, ct) },
        { AppConstants.ObjectType.ARTWORKS, (userId, ct) => UserRealmsService.Create().GetAllArtworksAsync(userId, ct) },
        { AppConstants.ObjectType.AVATARS, (userId, ct) => UserRealmsService.Create().GetAllAvatarsAsync(userId, ct) },
        { AppConstants.ObjectType.BADGES, (userId, ct) => UserRealmsService.Create().GetAllBadgesAsync(userId, ct) },
        { AppConstants.ObjectType.BEVERAGES, (userId, ct) => UserRealmsService.Create().GetAllBeveragesAsync(userId, ct) },
        { AppConstants.ObjectType.BOOKS, (userId, ct) => UserRealmsService.Create().GetAllBooksAsync(userId, ct) },
        { AppConstants.ObjectType.BORDERS, (userId, ct) => UserRealmsService.Create().GetAllBordersAsync(userId, ct) },
        { AppConstants.ObjectType.BUILDINGS, (userId, ct) => UserRealmsService.Create().GetAllBuildingsAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_ADMIRALS, (userId, ct) => UserRealmsService.Create().GetAllCardAdmiralsAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_CAPTAINS, (userId, ct) => UserRealmsService.Create().GetAllCardCaptainsAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_COLONELS, (userId, ct) => UserRealmsService.Create().GetAllCardColonelsAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_GENERALS, (userId, ct) => UserRealmsService.Create().GetAllCardGeneralsAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_HEROES, (userId, ct) => UserRealmsService.Create().GetAllCardHeroesAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_LIVES, (userId, ct) => UserRealmsService.Create().GetAllCardLivesAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_MILITARIES, (userId, ct) => UserRealmsService.Create().GetAllCardMilitariesAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_MONSTERS, (userId, ct) => UserRealmsService.Create().GetAllCardMonstersAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_SOLDIERS, (userId, ct) => UserRealmsService.Create().GetAllCardSoldiersAsync(userId, ct) },
        { AppConstants.ObjectType.CARD_SPELLS, (userId, ct) => UserRealmsService.Create().GetAllCardSpellsAsync(userId, ct) },
        { AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, (userId, ct) => UserRealmsService.Create().GetAllCollaborationEquipmentsAsync(userId, ct) },
        { AppConstants.ObjectType.COLLABORATIONS, (userId, ct) => UserRealmsService.Create().GetAllCollaborationsAsync(userId, ct) },
        { AppConstants.ObjectType.CORES, (userId, ct) => UserRealmsService.Create().GetAllCoresAsync(userId, ct) },
        { AppConstants.ObjectType.EMOJIS, (userId, ct) => UserRealmsService.Create().GetAllEmojisAsync(userId, ct) },
        { AppConstants.ObjectType.EQUIPMENTS, (userId, ct) => UserRealmsService.Create().GetAllEquipmentsAsync(userId, ct) },
        { AppConstants.ObjectType.FASHIONS, (userId, ct) => UserRealmsService.Create().GetAllFashionsAsync(userId, ct) },
        { AppConstants.ObjectType.FOODS, (userId, ct) => UserRealmsService.Create().GetAllFoodsAsync(userId, ct) },
        { AppConstants.ObjectType.FORGES, (userId, ct) => UserRealmsService.Create().GetAllForgesAsync(userId, ct) },
        { AppConstants.ObjectType.FURNITURES, (userId, ct) => UserRealmsService.Create().GetAllFurnituresAsync(userId, ct) },
        { AppConstants.ObjectType.ITEMS, (userId, ct) => UserRealmsService.Create().GetAllItemsAsync(userId, ct) },
        { AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, (userId, ct) => UserRealmsService.Create().GetAllMagicFormationCirclesAsync(userId, ct) },
        { AppConstants.ObjectType.MECHA_BEASTS, (userId, ct) => UserRealmsService.Create().GetAllMechaBeastsAsync(userId, ct) },
        { AppConstants.ObjectType.MEDALS, (userId, ct) => UserRealmsService.Create().GetAllMedalsAsync(userId, ct) },
        { AppConstants.ObjectType.OUTFITS, (userId, ct) => UserRealmsService.Create().GetAllOutfitsAsync(userId, ct) },
        { AppConstants.ObjectType.PETS, (userId, ct) => UserRealmsService.Create().GetAllPetsAsync(userId, ct) },
        { AppConstants.ObjectType.PLANTS, (userId, ct) => UserRealmsService.Create().GetAllPlantsAsync(userId, ct) },
        { AppConstants.ObjectType.PUPPETS, (userId, ct) => UserRealmsService.Create().GetAllPuppetsAsync(userId, ct) },
        { AppConstants.ObjectType.RELICS, (userId, ct) => UserRealmsService.Create().GetAllRelicsAsync(userId, ct) },
        { AppConstants.ObjectType.ROBOTS, (userId, ct) => UserRealmsService.Create().GetAllRobotsAsync(userId, ct) },
        { AppConstants.ObjectType.RUNES, (userId, ct) => UserRealmsService.Create().GetAllRunesAsync(userId, ct) },
        { AppConstants.ObjectType.SKILLS, (userId, ct) => UserRealmsService.Create().GetAllSkillsAsync(userId, ct) },
        { AppConstants.ObjectType.SPIRIT_BEASTS, (userId, ct) => UserRealmsService.Create().GetAllSpiritBeastsAsync(userId, ct) },
        { AppConstants.ObjectType.SPIRIT_CARDS, (userId, ct) => UserRealmsService.Create().GetAllSpiritCardsAsync(userId, ct) },
        { AppConstants.ObjectType.SYMBOLS, (userId, ct) => UserRealmsService.Create().GetAllSymbolsAsync(userId, ct) },
        { AppConstants.ObjectType.TALISMANS, (userId, ct) => UserRealmsService.Create().GetAllTalismansAsync(userId, ct) },
        { AppConstants.ObjectType.TECHNOLOGIES, (userId, ct) => UserRealmsService.Create().GetAllTechnologiesAsync(userId, ct) },
        { AppConstants.ObjectType.TITLES, (userId, ct) => UserRealmsService.Create().GetAllTitlesAsync(userId, ct) },
        { AppConstants.ObjectType.VEHICLES, (userId, ct) => UserRealmsService.Create().GetAllVehiclesAsync(userId, ct) },
        { AppConstants.ObjectType.WEAPONS, (userId, ct) => UserRealmsService.Create().GetAllWeaponsAsync(userId, ct) },
    };

    public async Task CreateRealmBranchPanelAsync(string objectType, IStats stat, string realmType = null, string realmPathCodeName = null)
    {
        GameObject currentObject = Instantiate(RealmBranchPanelPrefab, MainPanel);
        Transform transform = currentObject.transform;
        ContentPanel = transform.Find("Scroll View/Viewport/Content");
        Button CloseButton = transform.Find("CloseButton").GetComponent<Button>();
        CloseButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(currentObject);
        });
        Button HomeButton = transform.Find("HomeButton").GetComponent<Button>();
        HomeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            ButtonEvent.Instance.Close(MainPanel);
        });

        // 1. Lấy tập Id của các RealmPath khớp CodeName
        var matchingPathIds = UserGameDataCache.RealmPath
            .Where(p => p.CodeName == realmPathCodeName) // hoặc StringComparer.OrdinalIgnoreCase nếu cần
            .Select(p => p.Id)
            .ToHashSet();

        // 2. Lấy tập BranchId từ bảng quan hệ
        var matchingBranchIds = UserGameDataCache.RealmPathBranch
            .Where(pb => matchingPathIds.Contains(pb.RealmPathId))
            .Select(pb => pb.RealmBranchId)
            .ToHashSet();

        // 3. Lọc RealmBranch (tránh trùng lặp nếu có nhiều liên kết)
        List<RealmBranch> filteredBranches = UserGameDataCache.RealmBranch
            .Where(b => matchingBranchIds.Contains(b.Id))
            .ToList();

        if (!_realmHandlers.TryGetValue(objectType, out var handler))
            // return Debug.Log($"Unsupported ObjectType: {objectType}");
            return;

        // List<UserRealms> data = await handler(UserSession.CurrentUserId, default);
        // List<UserRealms> filteredPaths = data
        //     .Where(b => matchingPathIds.Contains(b.Id))
        //     .ToList();

        foreach (var realmPath in filteredBranches)
        {
            GameObject realmObject = Instantiate(RealmBranchButtonPrefab, ContentPanel);

            TextMeshProUGUI titleText = realmObject.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
            titleText.text = realmPath.DisplayName;

            TextMeshProUGUI orderIndexText = realmObject.transform.Find("OrderIndexText").GetComponent<TextMeshProUGUI>();
            orderIndexText.text = realmPath.OrderIndex.ToString();

            Transform group = realmObject.transform.Find("TypeGroup");
            Image vitalStatusImage = group.Find("VitalStatus").GetComponent<Image>();
            Image spiritStatusImage = group.Find("SpiritStatus").GetComponent<Image>();
            Image arcaneStatusImage = group.Find("ArcaneStatus").GetComponent<Image>();

            if (realmType.Equals(AppConstants.Realm.Type.VITAL))
            {
                vitalStatusImage.gameObject.SetActive(true);
                spiritStatusImage.gameObject.SetActive(false);
                arcaneStatusImage.gameObject.SetActive(false);
            }
            else if (realmType.Equals(AppConstants.Realm.Type.SPIRIT))
            {
                vitalStatusImage.gameObject.SetActive(false);
                spiritStatusImage.gameObject.SetActive(true);
                arcaneStatusImage.gameObject.SetActive(false);
            }
            else if (realmType.Equals(AppConstants.Realm.Type.ARCANE))
            {
                vitalStatusImage.gameObject.SetActive(false);
                spiritStatusImage.gameObject.SetActive(false);
                arcaneStatusImage.gameObject.SetActive(true);
            }

            Button button = realmObject.transform.GetComponent<Button>();
            button.onClick.AddListener(() =>
            {

            });
        }
    }
}