using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RealmStepAscensionMajorController : MonoBehaviour
{
    public static RealmStepAscensionMajorController Instance { get; private set; }

    private enum RealmTier { Step, Ascension, Major }

    private Transform MainPanel;
    private GameObject PopupRealmStepAscensionMajorPanelPrefab;
    private GameObject RealmItem2Prefab;

    // Trạng thái của một panel đang mở
    private class PanelState
    {
        public GameObject root;
        public string objectType, objectId, realmType;
        public RealmPath path;
        public RealmBranch branch;

        public Button confirmButton, closeButton;
        public TMP_Text message;
        public TMP_FontAsset font;
        public readonly Dictionary<RealmTier, Transform> panels = new Dictionary<RealmTier, Transform>();

        public RealmTier tier = RealmTier.Major; // ReloadAsync chọn lại theo tiến độ
        public int selectedLevel;
        public bool busy;

        // Danh sách theo quan hệ, đã sắp theo OrderIndex
        public List<RealmStep> steps;
        public List<RealmAscension> ascensions;
        public List<RealmMajor> majors;

        // Vị trí hiện tại (1-based). Step, Ascension mặc định 1; Major 0 = chưa có
        public int stepLevel, ascensionLevel, majorLevel;

        public readonly Dictionary<RealmTier, RecipeResponseDTO> recipes = new Dictionary<RealmTier, RecipeResponseDTO>();
        public List<RecipeItemDetailDTO> materials = new List<RecipeItemDetailDTO>();

        // Right Scroll View: tái sử dụng ô, GridLayout trong prefab vẫn tự xếp
        public RecyclingScrollList materialList;
        public LevelSelectionGrid grid;
    }

    // Phần giữa của RecipeType, khớp với @recipeType trong file seed
    private static readonly Dictionary<string, string> RecipeCategories =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        { AppConstants.ObjectType.ACHIEVEMENTS, "Achievement" },
        { AppConstants.ObjectType.CARD_HEROES, "Card Hero" },
        { AppConstants.ObjectType.BOOKS, "Book" },
        { AppConstants.ObjectType.PETS, "Pet" },
        { AppConstants.ObjectType.CARD_CAPTAINS, "Card Captain" },
        { AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, "Collaboration Equipment" },
        { AppConstants.ObjectType.CARD_MILITARIES, "Card Military" },
        { AppConstants.ObjectType.CARD_SPELLS, "Card Spell" },
        { AppConstants.ObjectType.COLLABORATIONS, "Collaboration" },
        { AppConstants.ObjectType.CARD_MONSTERS, "Card Monster" },
        { AppConstants.ObjectType.EQUIPMENTS, "Equipment" },
        { AppConstants.ObjectType.MEDALS, "Medal" },
        { AppConstants.ObjectType.SKILLS, "Skill" },
        { AppConstants.ObjectType.SYMBOLS, "Symbol" },
        { AppConstants.ObjectType.TITLES, "Title" },
        { AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, "Magic Formation Circle" },
        { AppConstants.ObjectType.RELICS, "Relic" },
        { AppConstants.ObjectType.CARD_COLONELS, "Card Colonel" },
        { AppConstants.ObjectType.CARD_GENERALS, "Card General" },
        { AppConstants.ObjectType.CARD_ADMIRALS, "Card Admiral" },
        { AppConstants.ObjectType.CARD_SOLDIERS, "Card Soldier" },
        { AppConstants.ObjectType.BORDERS, "Border" },
        { AppConstants.ObjectType.TALISMANS, "Talisman" },
        { AppConstants.ObjectType.PUPPETS, "Puppet" },
        { AppConstants.ObjectType.ALCHEMIES, "Alchemy" },
        { AppConstants.ObjectType.FORGES, "Forge" },
        { AppConstants.ObjectType.CARD_LIVES, "Card Life" },
        { AppConstants.ObjectType.ARTWORKS, "Artwork" },
        { AppConstants.ObjectType.SPIRIT_BEASTS, "Spirit Beast" },
        { AppConstants.ObjectType.AVATARS, "Avatar" },
        { AppConstants.ObjectType.SPIRIT_CARDS, "Spirit Card" },
        { AppConstants.ObjectType.ARTIFACTS, "Artifact" },
        { AppConstants.ObjectType.ARCHITECTURES, "Architecture" },
        { AppConstants.ObjectType.TECHNOLOGIES, "Technology" },
        { AppConstants.ObjectType.VEHICLES, "Vehicle" },
        { AppConstants.ObjectType.CORES, "Core" },
        { AppConstants.ObjectType.WEAPONS, "Weapon" },
        { AppConstants.ObjectType.ROBOTS, "Robot" },
        { AppConstants.ObjectType.BADGES, "Badge" },
        { AppConstants.ObjectType.MECHA_BEASTS, "Mecha Beast" },
        { AppConstants.ObjectType.RUNES, "Rune" },
        { AppConstants.ObjectType.FURNITURES, "Furniture" },
        { AppConstants.ObjectType.FOODS, "Food" },
        { AppConstants.ObjectType.BEVERAGES, "Beverage" },
        { AppConstants.ObjectType.BUILDINGS, "Building" },
        { AppConstants.ObjectType.PLANTS, "Plant" },
        { AppConstants.ObjectType.FASHIONS, "Fashion" },
        { AppConstants.ObjectType.EMOJIS, "Emoji" },
        { AppConstants.ObjectType.OUTFITS, "Outfit" },
    };

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start() => Initialize();

    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        PopupRealmStepAscensionMajorPanelPrefab = UIManager.Instance.Get(PrefabConstants.Realm.POPUP_REALM_STEP_ASCENSION_MAJOR_PANEL_PREFAB);
        RealmItem2Prefab = UIManager.Instance.Get(PrefabConstants.Realm.REALM_ITEM_2_PREFAB);
    }

    public async Task CreateRealmStepAscensionMajorPanelAsync(string objectType, IStats stat, string realmType = null, string realmPathCodeName = null, string realmBranchCodeName = null)
    {
        string objectId = stat?.Id;
        RealmPath path = UserGameDataCache.RealmPath.FirstOrDefault(
            p => string.Equals(p.CodeName, realmPathCodeName, StringComparison.OrdinalIgnoreCase));
        RealmBranch branch = UserGameDataCache.RealmBranch.FirstOrDefault(
            b => string.Equals(b.CodeName, realmBranchCodeName, StringComparison.OrdinalIgnoreCase));

        bool validType = realmType == AppConstants.Realm.Type.VITAL
            || realmType == AppConstants.Realm.Type.SPIRIT
            || realmType == AppConstants.Realm.Type.ARCANE;

        if (string.IsNullOrEmpty(objectId) || path == null || branch == null || !validType
            || objectType == null || !RecipeCategories.ContainsKey(objectType))
        {
            Debug.LogWarning($"Thiếu dữ liệu: {objectType} / {objectId} / {realmType} / {realmPathCodeName} / {realmBranchCodeName}");
            return;
        }

        var state = new PanelState
        {
            root = Instantiate(PopupRealmStepAscensionMajorPanelPrefab, MainPanel),
            objectType = objectType,
            objectId = objectId,
            realmType = realmType,
            path = path,
            branch = branch
        };

        BindUI(state);
        await ReloadAsync(state);
    }

    private void BindUI(PanelState state)
    {
        Transform root = state.root.transform;

        state.closeButton = root.Find("CloseButton").GetComponent<Button>();
        state.closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(state.root);
        });

        Transform homeTransform = root.Find("HomeButton");
        if (homeTransform != null && homeTransform.TryGetComponent(out Button homeButton))
        {
            homeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                ButtonEvent.Instance.Close(MainPanel);
            });
        }

        state.confirmButton = root.Find("ConfirmButton").GetComponent<Button>();
        state.confirmButton.interactable = false;
        state.confirmButton.onClick.AddListener(async () => await ConfirmAsync(state));

        Transform scrollTransform = root.Find("Right Scroll View");
        if (scrollTransform != null && scrollTransform.TryGetComponent(out ScrollRect scroll) && scroll.content != null)
        {
            foreach (Transform child in scroll.content) Destroy(child.gameObject); // bỏ ô mẫu trong prefab

            if (!scroll.TryGetComponent(out RecyclingScrollList list))
                list = scroll.gameObject.AddComponent<RecyclingScrollList>();
            list.Initialize(scroll, RealmItem2Prefab);
            state.materialList = list;
        }
        else
        {
            Debug.LogError("Không thấy ScrollRect (có Content) ở: Right Scroll View");
        }

        Transform notification = FindDeep(root, "Notification");
        if (notification != null) state.message = notification.GetComponentInChildren<TMP_Text>(true);

        Transform title = FindDeep(root, "TitleText");
        if (title != null && title.TryGetComponent(out TMP_Text titleText)) state.font = titleText.font;

        state.panels[RealmTier.Step] = FindPanel(root, "RealmStepPanel");
        state.panels[RealmTier.Ascension] = FindPanel(root, "RealmAscensionPanel");
        state.panels[RealmTier.Major] = FindPanel(root, "RealmMajorPanel");

        BindTab(state, FindTabButton(root, "RealmStepButton", 0), RealmTier.Step);
        BindTab(state, FindTabButton(root, "RealmAscensionButton", 1), RealmTier.Ascension);
        BindTab(state, FindTabButton(root, "RealmMajorButton", 2), RealmTier.Major);

        BindArrow(state, root.Find("PreviousButton"), -1);
        BindArrow(state, root.Find("NextButton"), 1);
    }

    // Tìm theo tên ở mọi cấp con
    private static Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name) return child;
            Transform found = FindDeep(child, name);
            if (found != null) return found;
        }
        return null;
    }

    private static Transform FindPanel(Transform root, string name)
    {
        Transform panel = FindDeep(root, name);
        if (panel == null) Debug.LogError($"Không thấy panel: {name}");
        return panel;
    }

    // Ưu tiên theo tên; không thấy thì lấy Button thứ index trong StatusGroup
    private static Button FindTabButton(Transform root, string name, int index)
    {
        Transform target = FindDeep(root, name);
        if (target != null)
        {
            Button button = target.GetComponentInChildren<Button>(true);
            return button != null ? button : target.gameObject.AddComponent<Button>();
        }

        Transform group = FindDeep(root, "StatusGroup");
        if (group == null)
        {
            Debug.LogError("Không thấy StatusGroup trong prefab.");
            return null;
        }

        Button[] buttons = group.GetComponentsInChildren<Button>(true);
        if (buttons.Length > index) return buttons[index];

        string names = string.Join(", ", group.Cast<Transform>().Select(x => x.name));
        Debug.LogError($"Không thấy {name}. Các object trong StatusGroup: {names}");
        return null;
    }

    private void BindTab(PanelState state, Button button, RealmTier tier)
    {
        if (button == null) return;

        button.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            if (!state.busy && state.steps != null) ShowTier(state, tier);
        });
    }

    // Mũi tên trái/phải: chuyển qua lại Step - Ascension - Major
    private void BindArrow(PanelState state, Transform buttonTransform, int direction)
    {
        if (buttonTransform == null || !buttonTransform.TryGetComponent(out Button button)) return;

        button.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            if (!state.busy && state.steps != null) ShowTier(state, (RealmTier)(((int)state.tier + direction + 3) % 3));
        });
    }

    // Tải lại tiến độ user + công thức (kho đồ), rồi mở tab cần nâng tiếp
    private async Task ReloadAsync(PanelState state)
    {
        state.busy = true;
        state.confirmButton.interactable = false;

        try
        {
            List<UserRealms> data = await RealmBranchController.GetUserRealmsAsync(state.objectType, UserSession.CurrentUserId);
            if (state.root == null) return;

            // Một vật phẩm có thể có nhiều dòng: lấy đúng dòng chứa cặp Path/Branch của realm đang mở
            LoadProgress(state, data?.FirstOrDefault(u => u.ObjectId == state.objectId && HasPair(state, u)));

            foreach (RealmTier tier in Enum.GetValues(typeof(RealmTier)))
            {
                string recipeType = $"Realm {tier} {RecipeCategories[state.objectType]} Recipe";
                state.recipes[tier] = await RecipeService.Create()
                    .GetRecipeItemsByRecipeTypeAsync(recipeType, 1, UserSession.CurrentUserId);
                if (state.root == null) return;
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            NotificationManager.Instance.ShowErrorNotification(ex.Message);
            return;
        }
        finally
        {
            state.busy = false;
        }

        ShowTier(state, NextTier(state));
    }

    // Major chưa max -> Major; Major max -> Ascension; Ascension cũng max -> Step
    private static RealmTier NextTier(PanelState state)
    {
        bool majorsFull = state.majors.Count > 0 && state.majorLevel >= state.majors.Count;
        if (!majorsFull) return RealmTier.Major;

        bool ascensionsFull = state.ascensions.Count > 0 && state.ascensionLevel >= state.ascensions.Count;
        return ascensionsFull ? RealmTier.Step : RealmTier.Ascension;
    }

    private static bool HasPair(PanelState state, UserRealms u)
    {
        if (state.realmType == AppConstants.Realm.Type.VITAL)
            return u.VRealmPathId == state.path.Id && u.VRealmBranchId == state.branch.Id;
        if (state.realmType == AppConstants.Realm.Type.SPIRIT)
            return u.SRealmPathId == state.path.Id && u.SRealmBranchId == state.branch.Id;
        return u.ARealmPathId == state.path.Id && u.ARealmBranchId == state.branch.Id;
    }

    // Step -> Ascension -> Major theo các bảng quan hệ
    private void LoadProgress(PanelState state, UserRealms userRealm)
    {
        uint stepId = 0, ascensionId = 0, majorId = 0;
        if (userRealm != null)
        {
            if (state.realmType == AppConstants.Realm.Type.VITAL)
            {
                stepId = userRealm.VRealmStepId;
                ascensionId = userRealm.VRealmAscensionId;
                majorId = userRealm.VRealmMajorId;
            }
            else if (state.realmType == AppConstants.Realm.Type.SPIRIT)
            {
                stepId = userRealm.SRealmStepId;
                ascensionId = userRealm.SRealmAscensionId;
                majorId = userRealm.SRealmMajorId;
            }
            else
            {
                stepId = userRealm.ARealmStepId;
                ascensionId = userRealm.ARealmAscensionId;
                majorId = userRealm.ARealmMajorId;
            }
        }

        var stepIds = UserGameDataCache.RealmBranchStep
            .Where(x => x.RealmBranchId == state.branch.Id)
            .Select(x => x.RealmStepId).ToHashSet();
        state.steps = UserGameDataCache.RealmStep
            .Where(x => stepIds.Contains(x.Id)).OrderBy(x => x.OrderIndex).ToList();

        // FindIndex: không tìm thấy = -1
        int stepIndex = state.steps.FindIndex(x => x.Id == stepId);
        state.stepLevel = Math.Max(0, stepIndex) + 1;
        state.ascensions = state.steps.Count > 0
            ? AscensionsOf(state.steps[state.stepLevel - 1].Id)
            : new List<RealmAscension>();

        int ascensionIndex = state.ascensions.FindIndex(x => x.Id == ascensionId);
        state.ascensionLevel = Math.Max(0, ascensionIndex) + 1;

        state.majors = state.ascensions.Count > 0
            ? MajorsOf(state.ascensions[state.ascensionLevel - 1].Id)
            : new List<RealmMajor>();

        state.majorLevel = state.majors.FindIndex(x => x.Id == majorId) + 1;
    }

    private static List<RealmAscension> AscensionsOf(uint stepId)
    {
        var ids = UserGameDataCache.RealmStepAscension
            .Where(x => x.RealmStepId == stepId)
            .Select(x => x.RealmAscensionId).ToHashSet();
        return UserGameDataCache.RealmAscension
            .Where(x => ids.Contains(x.Id)).OrderBy(x => x.OrderIndex).ToList();
    }

    private static List<RealmMajor> MajorsOf(uint ascensionId)
    {
        var ids = UserGameDataCache.RealmAscensionMajor
            .Where(x => x.RealmAscensionId == ascensionId)
            .Select(x => x.RealmMajorId).ToHashSet();
        return UserGameDataCache.RealmMajor
            .Where(x => ids.Contains(x.Id)).OrderBy(x => x.OrderIndex).ToList();
    }

    private static int CountOf(PanelState state, RealmTier tier)
        => tier == RealmTier.Step ? state.steps.Count
         : tier == RealmTier.Ascension ? state.ascensions.Count
         : state.majors.Count;

    private static int LevelOf(PanelState state, RealmTier tier)
        => tier == RealmTier.Step ? state.stepLevel
         : tier == RealmTier.Ascension ? state.ascensionLevel
         : state.majorLevel;

    private void ShowTier(PanelState state, RealmTier tier)
    {
        state.tier = tier;
        state.selectedLevel = 0;

        foreach (var pair in state.panels)
            if (pair.Value != null) pair.Value.gameObject.SetActive(pair.Key == tier);

        ClearMaterials(state);
        SetMessage(state, string.Empty);
        CreateGrid(state, tier);
    }

    private void CreateGrid(PanelState state, RealmTier tier)
    {
        Transform panel = state.panels[tier];
        if (panel == null) return;

        int count = CountOf(state, tier);
        if (count == 0)
        {
            SetMessage(state, "Không có dữ liệu quan hệ cho cấp này.");
            return;
        }

        // Dùng LevelGrid có sẵn trong prefab; chỉ tạo mới khi panel không có
        Transform gridTransform = FindDeep(panel, "LevelGrid");
        if (gridTransform == null)
        {
            var go = new GameObject("LevelGrid", typeof(RectTransform));
            go.layer = panel.gameObject.layer;
            gridTransform = go.transform;
            gridTransform.SetParent(panel, false);

            var newRect = (RectTransform)gridTransform;
            newRect.anchorMin = Vector2.zero;
            newRect.anchorMax = Vector2.one;
            newRect.offsetMin = newRect.offsetMax = Vector2.zero;
        }

        // Đọc kích thước của chính LevelGrid (trước khi Build vì Build ghi lại sizeDelta)
        var gridRect = (RectTransform)gridTransform;
        Canvas.ForceUpdateCanvases();
        Rect rect = gridRect.rect;

        if (!gridTransform.TryGetComponent(out LevelSelectionGrid grid))
            grid = gridTransform.gameObject.AddComponent<LevelSelectionGrid>();

        // Gán mỗi lần, để giá trị cũ đã lưu trong prefab không ghi đè
        grid.constraint = LevelSelectionGrid.GridConstraint.FixedColumnCount;
        grid.constraintCount = 8;
        grid.scrollDirection = LevelSelectionGrid.ScrollDirection.Vertical;
        grid.minCellSize = 70f;
        grid.maxCellSize = 140f;
        grid.gap = 14f;
        grid.padding = 20f;
        grid.cornerRadius = 10;
        if (state.font != null) grid.font = state.font;

        grid.width = rect.width;
        grid.viewHeight = rect.height;
        grid.levelCount = Math.Min(count, LevelSelectionGrid.MaxLevels);
        grid.SetCurrentLevel(grid.levelCount); // xóa vùng chọn đỏ cũ
        grid.currentLevel = LevelOf(state, tier);

        // text: tên của từng bậc; ô hiện tại để trống để grid hiện "CURRENT"
        List<(int number, string name)> cellData = CellDataOf(state, tier);
        int current = LevelOf(state, tier);
        grid.customTitles = cellData
            .Select((data, i) => i + 1 == current ? string.Empty : ShortName(data.name))
            .ToList();

        state.grid = grid;
        grid.onSelected.RemoveAllListeners();
        grid.onSelected.AddListener(level => OnLevelSelected(state, level));
        grid.Build();

        // number: gán sau khi grid đã Build() xong
        StartCoroutine(SetNumbers(grid, cellData.Select(data => data.number).ToList()));
    }

    private static List<(int number, string name)> CellDataOf(PanelState state, RealmTier tier)
    {
        if (tier == RealmTier.Step)
            return state.steps.Select(x => ((int)x.OrderIndex, x.DisplayName)).ToList();
        if (tier == RealmTier.Ascension)
            return state.ascensions.Select(x => ((int)x.OrderIndex, x.DisplayName)).ToList();
        return state.majors.Select(x => ((int)x.OrderIndex, x.DisplayName)).ToList();
    }

    // "Lumlia (Perceiver)" -> "Lumlia"
    private static string ShortName(string name)
    {
        if (string.IsNullOrEmpty(name)) return string.Empty;
        int bracket = name.IndexOf(" (", StringComparison.Ordinal);
        return bracket > 0 ? name.Substring(0, bracket) : name;
    }

    private IEnumerator SetNumbers(LevelSelectionGrid grid, List<int> numbers)
    {
        // Chờ Start() của grid chạy xong (nó Build lại), rồi mới gán số
        yield return null;
        yield return null;
        if (grid == null) yield break;

        for (int i = 0; i < numbers.Count; i++)
        {
            LevelButton button = grid.GetButton(i + 1);
            if (button != null) button.numberText.text = numbers[i].ToString();
        }
    }

    private void OnLevelSelected(PanelState state, int level)
    {
        if (state.busy) return;

        AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
        ClearMaterials(state);
        SetMessage(state, string.Empty);

        int current = LevelOf(state, state.tier);
        if (level <= current) return;

        state.selectedLevel = level;
        if (!TryBuildMaterials(state, out string error))
        {
            SetMessage(state, error);
            return;
        }

        Dictionary<string, double> inventory = InventoryOf(state);
        List<RecipeItemDetailDTO> materials = state.materials;

        ShowMaterials(state, materials, inventory);

        // Thiếu nguyên liệu chỉ tô đỏ ở ô, bấm Confirm mới cảnh báo
        state.confirmButton.interactable = true;
    }

    // Nguyên liệu = mọi chặng phải đi qua từ vị trí hiện tại đến bậc được chọn
    private bool TryBuildMaterials(PanelState state, out string error)
    {
        error = null;
        var total = new Dictionary<string, RecipeItemDetailDTO>();
        double baseMultiplier = Convert.ToDouble(state.path.ExpMultiplier) * Convert.ToDouble(state.branch.ExpMultiplier);
        string failure = null;

        // Cộng công thức của một bậc vào tổng
        bool Add(RealmTier tier, string realmCodeName, double tierMultiplier)
        {
            string codeName;
            bool found =
                tier == RealmTier.Step ? RealmRecipeResolver.TryGetStepRecipe(state.objectType, realmCodeName, out codeName)
                : tier == RealmTier.Ascension ? RealmRecipeResolver.TryGetAscensionRecipe(state.objectType, realmCodeName, out codeName)
                : RealmRecipeResolver.TryGetMajorRecipe(state.objectType, realmCodeName, out codeName);

            var recipe = found
                ? state.recipes[tier]?.Recipes?.FirstOrDefault(r => string.Equals(r.CodeName, codeName, StringComparison.OrdinalIgnoreCase))
                : null;

            if (recipe?.RecipeItemDetails == null || recipe.RecipeItemDetails.Count == 0)
            {
                failure = $"Thiếu công thức: {codeName ?? realmCodeName}";
                return false;
            }

            foreach (var detail in recipe.RecipeItemDetails)
            {
                string key = $"{detail.ObjectType}_{detail.ObjectId}"; // trùng item thì cộng dồn
                if (!total.TryGetValue(key, out var sum))
                {
                    sum = new RecipeItemDetailDTO
                    {
                        ObjectId = detail.ObjectId,
                        ObjectType = detail.ObjectType,
                        ObjectImage = detail.ObjectImage,
                        RequiredQuantity = 0
                    };
                    total.Add(key, sum);
                }

                sum.RequiredQuantity += Math.Floor(detail.RequiredQuantity * baseMultiplier * tierMultiplier + 1e-6);
            }
            return true;
        }

        // Major từ (done + 1) đến target
        bool AddMajors(List<RealmMajor> majors, int done, int target)
        {
            if (majors.Count == 0)
            {
                failure = "Không có dữ liệu Major.";
                return false;
            }
            for (int i = done; i < target; i++)
                if (!Add(RealmTier.Major, majors[i].CodeName, Convert.ToDouble(majors[i].ExpMultiplier))) return false;
            return true;
        }

        // Lên tới Ascension thứ target: đủ Major của Ascension đang đứng rồi mới trả phí lên bậc kế
        bool AddAscensions(List<RealmAscension> ascensions, int level, int majorsDone, int target)
        {
            for (int next = level + 1; next <= target; next++)
            {
                var majors = MajorsOf(ascensions[next - 2].Id);
                if (!AddMajors(majors, majorsDone, majors.Count)) return false;
                if (!Add(RealmTier.Ascension, ascensions[next - 1].CodeName, Convert.ToDouble(ascensions[next - 1].ExpMultiplier))) return false;
                majorsDone = 0;
            }
            return true;
        }

        // Lên tới Step thứ target: mỗi Step phải đủ mọi Ascension và Major của nó
        bool AddSteps(int target)
        {
            int ascensionLevel = state.ascensionLevel;
            int majorsDone = state.majorLevel;

            for (int next = state.stepLevel + 1; next <= target; next++)
            {
                var ascensions = AscensionsOf(state.steps[next - 2].Id);
                if (ascensions.Count == 0)
                {
                    failure = "Không có dữ liệu Ascension.";
                    return false;
                }

                if (!AddAscensions(ascensions, ascensionLevel, majorsDone, ascensions.Count)) return false;

                // Major của Ascension cuối (nếu đang đứng sẵn ở đó thì trừ phần đã có)
                var lastMajors = MajorsOf(ascensions[ascensions.Count - 1].Id);
                int done = ascensionLevel == ascensions.Count ? majorsDone : 0;
                if (!AddMajors(lastMajors, done, lastMajors.Count)) return false;

                if (!Add(RealmTier.Step, state.steps[next - 1].CodeName, Convert.ToDouble(state.steps[next - 1].ExpMultiplier))) return false;

                // Step mới bắt đầu lại từ Ascension 1, chưa có Major
                ascensionLevel = 1;
                majorsDone = 0;
            }
            return true;
        }

        bool ok =
            state.tier == RealmTier.Major ? AddMajors(state.majors, state.majorLevel, state.selectedLevel)
            : state.tier == RealmTier.Ascension ? AddAscensions(state.ascensions, state.ascensionLevel, state.majorLevel, state.selectedLevel)
            : AddSteps(state.selectedLevel);

        if (!ok)
        {
            error = failure;
            return false;
        }

        state.materials = total.Values.ToList();
        return true;
    }

    // Gộp kho đồ của cả 3 loại công thức, vì tổng nguyên liệu có thể gồm item của nhiều loại
    private static Dictionary<string, double> InventoryOf(PanelState state)
    {
        var inventory = new Dictionary<string, double>();
        foreach (var response in state.recipes.Values)
        {
            if (response?.UserInventory == null) continue;
            foreach (var pair in response.UserInventory) inventory[pair.Key] = pair.Value;
        }
        return inventory;
    }

    private static double OwnedQuantity(Dictionary<string, double> inventory, RecipeItemDetailDTO detail)
    {
        if (inventory.TryGetValue(detail.ObjectId, out var quantity)
            || inventory.TryGetValue($"{detail.ObjectType}_{detail.ObjectId}", out quantity))
            return quantity;
        return 0;
    }

    private async Task ConfirmAsync(PanelState state)
    {
        if (state.busy || state.selectedLevel == 0 || state.materials.Count == 0) return;

        Dictionary<string, double> inventory = InventoryOf(state);
        if (state.materials.Any(detail => OwnedQuantity(inventory, detail) < detail.RequiredQuantity))
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.ALERT_SOUND);
            NotificationManager.Instance.ShowWarningNotification(LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS));
            return;
        }

        state.busy = true;
        state.confirmButton.interactable = false;
        state.closeButton.interactable = false;
        bool saved = false;

        try
        {
            RealmStep step = state.steps[state.stepLevel - 1];
            RealmAscension ascension = state.ascensions[state.ascensionLevel - 1];

            uint stepId = step.Id;
            uint ascensionId = ascension.Id;
            uint majorId = state.majorLevel > 0 ? state.majors[state.majorLevel - 1].Id : 0;

            if (state.tier == RealmTier.Major)
            {
                majorId = state.majors[state.selectedLevel - 1].Id;
            }
            else if (state.tier == RealmTier.Ascension)
            {
                ascensionId = state.ascensions[state.selectedLevel - 1].Id;
                majorId = 0; // Ascension mới bắt đầu lại Major
            }
            else
            {
                stepId = state.steps[state.selectedLevel - 1].Id;
                ascensionId = AscensionsOf(stepId).Select(x => x.Id).FirstOrDefault();
                majorId = 0; // Step mới bắt đầu lại từ Ascension 1
            }

            var result = await UserRealmsService.Create().InsertOrUpdateAsync(
                UserSession.CurrentUserId,
                state.objectType,
                state.objectId,
                state.realmType,
                state.path.Id,
                state.branch.Id,
                stepId,
                ascensionId,
                majorId,
                state.materials);

            saved = result != null && result.Data
                && (result.OperationType == DatabaseOperationType.Updated
                    || result.OperationType == DatabaseOperationType.Inserted);

            if (!saved)
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                NotificationManager.Instance.ShowErrorNotification(
                    !string.IsNullOrEmpty(result?.Message)
                        ? result.Message
                        : LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS));
            }
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
            NotificationManager.Instance.ShowErrorNotification(ex.Message);
        }
        finally
        {
            state.busy = false;
        }

        if (state.root == null) return;
        state.closeButton.interactable = true;

        if (saved)
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.LEVEL_UP_SOUND);
            NotificationManager.Instance.ShowSuccessNotification(LocalizationManager.Get(MessageConstants.UPGRADED_SUCCESSFULLY));
            await ReloadAsync(state);
        }
        else
        {
            state.confirmButton.interactable = true;
        }
    }

    private void ShowMaterials(PanelState state, List<RecipeItemDetailDTO> materials, Dictionary<string, double> inventory)
    {
        if (state.materialList == null) return;

        // Ô được dùng lại nên phải trả ảnh về mặc định, tránh còn ảnh của item trước
        Texture defaultTexture = RealmItem2Prefab.transform.Find("Image")?.GetComponent<RawImage>()?.texture;

        state.materialList.Show(materials.Count, (itemGO, index) =>
        {
            RawImage image = itemGO.transform.Find("Image")?.GetComponent<RawImage>();
            if (image != null) image.texture = defaultTexture;

            RealmBranchController.Instance.SetupUniverseItemUI(itemGO, materials[index], inventory);
        });
    }

    private static void ClearMaterials(PanelState state)
    {
        state.materials = new List<RecipeItemDetailDTO>();
        state.confirmButton.interactable = false;
        if (state.materialList != null) state.materialList.Clear();
    }

    private static void SetMessage(PanelState state, string text)
    {
        if (state.message != null) state.message.text = text;
    }
}