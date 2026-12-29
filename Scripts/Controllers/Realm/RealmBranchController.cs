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
    private GameObject RealmItem1Prefab;
    private GameObject PopupRealmQuantityPanelPrefab;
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
        RealmItem1Prefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_ITEM_1_PREFAB);
        PopupRealmQuantityPanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.POPUP_REALM_QUANTITY_PANEL_PREFAB);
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

    // Dùng chung cho RealmStepAscensionMajorController
    public static Task<List<UserRealms>> GetUserRealmsAsync(string objectType, string userId)
        => _realmHandlers.TryGetValue(objectType, out var handler)
            ? handler(userId, default)
            : Task.FromResult(new List<UserRealms>());

    public async Task CreateRealmBranchPanelAsync(string objectType, IStats stat, string realmType = null, string realmPathCodeName = null)
    {
        // Kiểm tra trước khi tạo panel để không để lại panel rỗng
        if (string.IsNullOrEmpty(objectType) || !_realmHandlers.TryGetValue(objectType, out var handler))
        {
            Debug.LogWarning($"Unsupported ObjectType: {objectType}");
            return;
        }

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

        await RenderBranchesAsync(ContentPanel, handler, objectType, stat, realmType, realmPathCodeName);
    }

    private async Task RenderBranchesAsync(
        Transform content,
        Func<string, CancellationToken, Task<List<UserRealms>>> handler,
        string objectType,
        IStats stat,
        string realmType,
        string realmPathCodeName)
    {
        // 1. Lấy tập Id của các RealmPath khớp CodeName
        var matchingPathIds = UserGameDataCache.RealmPath
            .Where(p => string.Equals(p.CodeName, realmPathCodeName, StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Id)
            .ToHashSet();

        // 2. Lấy tập BranchId từ bảng quan hệ
        var matchingBranchIds = UserGameDataCache.RealmPathBranch
            .Where(pb => matchingPathIds.Contains(pb.RealmPathId))
            .Select(pb => pb.RealmBranchId)
            .ToHashSet();

        // 3. Lọc RealmBranch (tránh trùng lặp) và sắp xếp cố định
        List<RealmBranch> filteredBranches = UserGameDataCache.RealmBranch
            .Where(b => matchingBranchIds.Contains(b.Id))
            .GroupBy(b => b.Id)
            .Select(g => g.First())
            .OrderBy(b => b.OrderIndex)
            .ThenBy(b => b.Id)
            .ToList();

        List<UserRealms> data = await handler(UserSession.CurrentUserId, default) ?? new List<UserRealms>();

        // Panel có thể đã bị đóng trong lúc chờ dữ liệu
        if (content == null) return;

        // Xóa các nút cũ (dùng khi refresh sau khi mở khóa)
        foreach (Transform child in content) Destroy(child.gameObject);

        uint pathId = matchingPathIds.FirstOrDefault();

        // Path user đang chọn cho vật phẩm này theo realmType (0 = chưa chọn)
        string objectId = GetObjectId(stat);
        uint currentPathId = data
            .Where(u => u.ObjectId == objectId)
            .Select(u => GetPathIdByType(u, realmType))
            .FirstOrDefault(id => id != 0);

        // Nhánh đang chọn (0 = chưa chọn). Mỗi vật phẩm chỉ giữ 1 nhánh cho mỗi realmType
        uint currentBranchId = data
            .Where(u => u.ObjectId == objectId)
            .Select(u => GetBranchIdByType(u, realmType))
            .FirstOrDefault(id => id != 0);

        // 4. Lọc UserRealms của đúng đối tượng, rồi theo PathIds tương ứng với realmType
        List<UserRealms> filteredUserRealms = data
            .Where(u => u.ObjectId == objectId)
            .Where(u => IsPathMatchedByType(u, realmType, matchingPathIds))
            .ToList();

        // 5. Tập BranchId đã mở khóa của user theo realmType
        HashSet<uint> unlockedBranchIds = filteredUserRealms
            .Select(u => GetBranchIdByType(u, realmType))
            .Where(branchId => branchId != 0)
            .ToHashSet();

        foreach (var branch in filteredBranches)
        {
            GameObject realmObject = Instantiate(RealmBranchButtonPrefab, content);

            TextMeshProUGUI titleText = realmObject.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
            titleText.text = branch.DisplayName;

            TextMeshProUGUI orderIndexText = realmObject.transform.Find("OrderIndexText").GetComponent<TextMeshProUGUI>();
            orderIndexText.text = branch.OrderIndex.ToString();

            Transform group = realmObject.transform.Find("TypeGroup");
            Image vitalStatusImage = group.Find("VitalStatus").GetComponent<Image>();
            Image spiritStatusImage = group.Find("SpiritStatus").GetComponent<Image>();
            Image arcaneStatusImage = group.Find("ArcaneStatus").GetComponent<Image>();

            bool isVital = string.Equals(realmType, AppConstants.Realm.Type.VITAL, StringComparison.Ordinal);
            bool isSpirit = string.Equals(realmType, AppConstants.Realm.Type.SPIRIT, StringComparison.Ordinal);
            bool isArcane = string.Equals(realmType, AppConstants.Realm.Type.ARCANE, StringComparison.Ordinal);

            vitalStatusImage.gameObject.SetActive(isVital);
            spiritStatusImage.gameObject.SetActive(isSpirit);
            arcaneStatusImage.gameObject.SetActive(isArcane);

            // Kiểm tra branch có trong UserRealms theo realmType không
            bool isUnlocked = unlockedBranchIds.Contains(branch.Id);

            Transform lockTransform = realmObject.transform.Find("Lock");
            if (lockTransform != null)
                lockTransform.gameObject.SetActive(!isUnlocked);

            RealmBranch currentBranch = branch;

            // Popup chỉ hiện khi vật phẩm chưa có Branch cho realmType này
            Button button = realmObject.transform.GetComponent<Button>();
            button.interactable = true;
            button.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                // Điều kiện 1: nhánh đã mở thì không mua lại, mở panel Step - Ascension - Major
                if (isUnlocked)
                {
                    await RealmStepAscensionMajorController.Instance.CreateRealmStepAscensionMajorPanelAsync(
                        objectType, stat, realmType, realmPathCodeName, currentBranch.CodeName);
                    return;
                }

                // Điều kiện 2: đang theo Path khác
                if (currentPathId != 0 && currentPathId != pathId)
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.ALERT_SOUND);
                    NotificationManager.Instance.ShowWarningNotification("Bạn đã chọn một Realm Path khác.");
                    return;
                }

                // Điều kiện 3: đã có Branch thì không hiện popup nữa
                if (currentBranchId != 0) return;

                // Chưa có Branch: mở popup để ghi Path + Branch cùng lúc
                await CreatePopupUpgradePanelAsync(
                    objectType, stat, realmType, realmPathCodeName, pathId, currentBranch,
                    () => RenderBranchesAsync(content, handler, objectType, stat, realmType, realmPathCodeName));
            });
        }
    }

    private static bool IsPathMatchedByType(UserRealms userRealm, string realmType, HashSet<uint> matchingPathIds)
    {
        if (string.Equals(realmType, AppConstants.Realm.Type.VITAL, StringComparison.Ordinal))
            return matchingPathIds.Contains(userRealm.VRealmPathId);

        if (string.Equals(realmType, AppConstants.Realm.Type.SPIRIT, StringComparison.Ordinal))
            return matchingPathIds.Contains(userRealm.SRealmPathId);

        if (string.Equals(realmType, AppConstants.Realm.Type.ARCANE, StringComparison.Ordinal))
            return matchingPathIds.Contains(userRealm.ARealmPathId);

        return matchingPathIds.Contains(userRealm.VRealmPathId)
            || matchingPathIds.Contains(userRealm.SRealmPathId)
            || matchingPathIds.Contains(userRealm.ARealmPathId);
    }

    private static uint GetPathIdByType(UserRealms userRealm, string realmType)
    {
        if (string.Equals(realmType, AppConstants.Realm.Type.VITAL, StringComparison.Ordinal))
            return userRealm.VRealmPathId;

        if (string.Equals(realmType, AppConstants.Realm.Type.SPIRIT, StringComparison.Ordinal))
            return userRealm.SRealmPathId;

        if (string.Equals(realmType, AppConstants.Realm.Type.ARCANE, StringComparison.Ordinal))
            return userRealm.ARealmPathId;

        return 0;
    }

    private static uint GetBranchIdByType(UserRealms userRealm, string realmType)
    {
        if (string.Equals(realmType, AppConstants.Realm.Type.VITAL, StringComparison.Ordinal))
            return userRealm.VRealmBranchId;

        if (string.Equals(realmType, AppConstants.Realm.Type.SPIRIT, StringComparison.Ordinal))
            return userRealm.SRealmBranchId;

        if (string.Equals(realmType, AppConstants.Realm.Type.ARCANE, StringComparison.Ordinal))
            return userRealm.ARealmBranchId;

        return 0;
    }

    public async Task CreatePopupUpgradePanelAsync(
        string objectType,
        IStats stat,
        string realmType,
        string realmPathCodeName,
        uint realmPathId,
        RealmBranch branch,
        Func<Task> onUnlocked)
    {
        // Phải biết v/s/a thì mới ghi được đúng cột
        if (realmType != AppConstants.Realm.Type.VITAL
            && realmType != AppConstants.Realm.Type.SPIRIT
            && realmType != AppConstants.Realm.Type.ARCANE)
        {
            Debug.LogWarning($"RealmType không hợp lệ: {realmType}");
            return;
        }

        GameObject popup = Instantiate(PopupRealmQuantityPanelPrefab, MainPanel);
        Transform panelTransform = popup.transform;
        Transform scrollViewTransform = panelTransform.Find("Scroll View/Viewport/Content");
        Button confirmButton = panelTransform.Find("ConfirmButton").GetComponent<Button>();
        Button closeButton = panelTransform.Find("CloseButton").GetComponent<Button>();

        // Gắn nút đóng trước khi await để luôn thoát được popup
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(popup);
        });
        confirmButton.interactable = false;

        string objectId = GetObjectId(stat);
        if (string.IsNullOrEmpty(objectId) || realmPathId == 0)
        {
            Debug.LogWarning($"Thiếu objectId hoặc RealmPath: {objectType} / {realmPathCodeName}");
            return;
        }

        // Mở khóa nhánh là đi từ cấp 0 lên cấp 1, không phụ thuộc cấp của tài khoản
        const int currentLevel = 0;

        string recipeCodeName = FindRecipe(objectType, realmPathCodeName, branch.CodeName);
        if (recipeCodeName == null)
        {
            Debug.LogWarning($"Không có công thức: {objectType} / {realmPathCodeName} / {branch.CodeName}");
            return;
        }
        
        RecipeResponseDTO recipeData = await RecipeService.Create().GetRecipeItemsByRecipeCodeNameAsync(recipeCodeName, currentLevel + 1, UserSession.CurrentUserId);

        if (popup == null) return;

        if (recipeData?.Recipes == null || recipeData.Recipes.Count == 0)
        {
            Debug.LogWarning($"Không tìm thấy dữ liệu công thức: {recipeCodeName}");
            return;
        }

        // Số lượng = recipe * path.ExpMultiplier * branch.ExpMultiplier (bỏ phần thập phân)
        var path = UserGameDataCache.RealmPath.FirstOrDefault(p => p.Id == realmPathId);
        if (path == null)
        {
            Debug.LogWarning($"Không tìm thấy RealmPath: {realmPathId}");
            return;
        }
        double quantityMultiplier = Convert.ToDouble(path.ExpMultiplier) * Convert.ToDouble(branch.ExpMultiplier);

        // Recipe tính số lượng gốc (PreviewUpgrade không dừng khi thiếu), sau đó mới nhân hệ số ở đây
        RecipePreviewResultDTO preview = RecipeCalculator.PreviewUpgrade(recipeData, currentLevel, 1);
        double Scale(double quantity) => Math.Floor(quantity * quantityMultiplier + 1e-6); // bỏ phần thập phân

        List<RecipeItemDetailDTO> materials = preview.RequiredMaterials
            .Select(m => new RecipeItemDetailDTO
            {
                ObjectId = m.ObjectId,
                ObjectType = m.ObjectType,
                ObjectImage = m.ObjectImage,
                RequiredQuantity = Scale(m.TotalRequiredQuantity)
            })
            .ToList();

        // Kiểm tra đủ nguyên liệu theo số lượng ĐÃ nhân
        bool canUnlock = preview.GainedLevels > 0
            && preview.RequiredMaterials.All(m => m.CurrentUserQuantity >= Scale(m.TotalRequiredQuantity));

        foreach (Transform child in scrollViewTransform) Destroy(child.gameObject);
        foreach (var detail in materials)
        {
            GameObject itemGO = Instantiate(RealmItem1Prefab, scrollViewTransform);
            SetupUniverseItemUI(itemGO, detail, recipeData.UserInventory);
        }

        confirmButton.interactable = canUnlock;

        confirmButton.onClick.AddListener(async () =>
        {
            if (!canUnlock)
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS));
                return;
            }

            confirmButton.interactable = false;
            closeButton.interactable = false;
            bool unlocked = false;
             
            try
            {
                // Insert/update CẢ path_id và branch_id, trừ nguyên liệu trong cùng một transaction
                var saveResult = await UserRealmsService.Create().InsertOrUpdateAsync(
                    UserSession.CurrentUserId,
                    objectType,
                    objectId,
                    realmType,
                    realmPathId,
                    branch.Id,
                    0, // stepId: chưa mở
                    0, // ascensionId: chưa mở
                    0, // majorId: chưa mở
                    materials
                );

                if (saveResult != null && saveResult.Data)
                {
                    if (saveResult.OperationType == DatabaseOperationType.Updated
                        || saveResult.OperationType == DatabaseOperationType.Inserted)
                    {
                        unlocked = true;
                    }
                    else
                    {
                        AudioManager.Instance.PlaySFX(AudioConstants.SFX.ALERT_SOUND);
                        NotificationManager.Instance.ShowWarningNotification(LocalizationManager.Get(MessageConstants.UPGRADE_ALREADY_MAX));
                    }
                }
                else
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                    NotificationManager.Instance.ShowErrorNotification(
                        !string.IsNullOrEmpty(saveResult?.Message)
                            ? saveResult.Message
                            : LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS));
                }
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                NotificationManager.Instance.ShowErrorNotification(ex.Message);
            }

            if (unlocked)
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.LEVEL_UP_SOUND);
                NotificationManager.Instance.ShowSuccessNotification(LocalizationManager.Get(MessageConstants.UPGRADED_SUCCESSFULLY));
                // TODO: nếu mở nhánh làm đổi lực chiến, đồng bộ Power như UniverseController
                Destroy(popup);
                if (onUnlocked != null) await onUnlocked();
                return;
            }

            if (popup != null)
            {
                confirmButton.interactable = true;
                closeButton.interactable = true;
            }
        });
    }

    // Kiểm tra lại: giả định IStats có thuộc tính Id (kiểu string)
    private static string GetObjectId(IStats stat) => stat?.Id;

    public string FindRecipe(string objectType, string pathCode, string branchCode)
    {
        return RealmPathBranchRecipeResolver.TryGetRecipe(
            objectType, pathCode, branchCode, out var recipe)
            ? recipe
            : null;
    }

    public void SetupUniverseItemUI(GameObject itemGO, RecipeItemDetailDTO detail, Dictionary<string, double> userInventory)
    {
        TextMeshProUGUI requiredText = itemGO.transform.Find("RequiredText")?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI ownedText = itemGO.transform.Find("AvailableText")?.GetComponent<TextMeshProUGUI>();
        RawImage image = itemGO.transform.Find("Image")?.GetComponent<RawImage>();

        double ownedQty = 0;
        if (userInventory != null)
        {
            if (userInventory.TryGetValue(detail.ObjectId, out var qty) ||
                userInventory.TryGetValue($"{detail.ObjectType}_{detail.ObjectId}", out qty))
            {
                ownedQty = qty;
            }
        }

        bool isEnough = ownedQty >= detail.RequiredQuantity;
        Color statusColor = ColorHelper.HexToColor(isEnough ? ColorConstants.GREEN_COLOR : ColorConstants.RED_COLOR);

        if (requiredText != null)
        {
            requiredText.text = detail.RequiredQuantity.ToString();
            requiredText.color = statusColor;
        }

        if (ownedText != null)
        {
            ownedText.text = ownedQty.ToString();
            ownedText.color = statusColor;
        }

        if (image != null && !string.IsNullOrEmpty(detail.ObjectImage))
        {
            Texture texture = TextureHelper.LoadTexture2DCached(ImageHelper.RemoveImageExtension(detail.ObjectImage));
            if (texture != null)
                image.texture = texture;
        }
    }
}