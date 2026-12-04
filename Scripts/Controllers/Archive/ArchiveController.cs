using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArchiveController : MonoBehaviour
{
    public static ArchiveController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject ArchivePanelPrefab;
    private GameObject ArchiveButtonPrefab;
    private GameObject PopupArchivePanelPrefab;
    private GameObject PopupArchiveQuantityPanelPrefab;
    private GameObject PopupArchiveButtonPrefab;
    private GameObject MainArchivePanelPrefab;
    private GameObject ArchiveItemPrefab;
    private GameObject ArchiveItemPopupPrefab;
    private Transform Content;
    private const int ITEMS_PER_PAGE = 50;
    private int CurrentPage = 0;
    private List<KeyValuePair<string, FeatureArchiveDTO>> FeatureList;
    private PaginationManager PaginationManager;
    private string Type = "";
    private string BackgroundImage = "";
    private string MainImage = "";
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
        ArchivePanelPrefab = UIManager.Instance.Get(PrefabConstants.Archive.ARCHIVE_PANEL_PREFAB);
        ArchiveButtonPrefab = UIManager.Instance.Get(PrefabConstants.Archive.ARCHIVE_BUTTON_PREFAB);
        PopupArchivePanelPrefab = UIManager.Instance.Get(PrefabConstants.Archive.POPUP_ARCHIVE_PANEL_PREFAB);
        PopupArchiveQuantityPanelPrefab = UIManager.Instance.Get(PrefabConstants.Archive.POPUP_ARCHIVE_QUANTITY_PANEL_PREFAB);
        PopupArchiveButtonPrefab = UIManager.Instance.Get(PrefabConstants.Archive.POPUP_ARCHIVE_BUTTON_PREFAB);
        MainArchivePanelPrefab = UIManager.Instance.Get(PrefabConstants.Archive.MAIN_ARCHIVE_PANEL_PREFAB);
        ArchiveItemPrefab = UIManager.Instance.Get(PrefabConstants.Archive.ARCHIVE_ITEM_PREFAB);
        ArchiveItemPopupPrefab = UIManager.Instance.Get(PrefabConstants.Archive.ARCHIVE_ITEM_POPUP_PREFAB);
    }

    public async Task GetArchiveAsync(string type)
    {
        switch (type)
        {
            case AppConstants.Archive.ARCHIVE_I:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_I_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_I_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_II:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_II_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_II_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_III:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_III_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_III_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_IV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_IV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_IV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_V:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_V_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_V_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_VI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_VI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_VI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_VII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_VII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_VII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_VIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_VIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_VIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_IX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_IX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_IX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_X:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_X_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_X_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XIV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XIV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XIV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XVI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XVI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XVI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XVII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XVII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XVII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XVIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XVIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XVIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XIX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XIX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XIX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXIV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXIV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXIV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXVI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXVI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXVI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXVII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXVII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXVII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXVIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXVIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXVIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXIX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXIX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXIX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXIV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXIV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXIV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXV:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXV_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXV_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXVI:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXVI_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXVI_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXVII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXVII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXVII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXVIII:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXVIII_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXVIII_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            case AppConstants.Archive.ARCHIVE_XXXIX:
                Type = type;
                BackgroundImage = ImageConstants.Archive.ARCHIVE_XXXIX_BACKGROUND_URL;
                MainImage = ImageConstants.Archive.ARCHIVE_XXXIX_MAIN_IMAGE_URL;
                await CreateArchiveControllerAsync();
                break;
            // case AppConstants.Archive.ARCHIVE_X:
            //     Type = type;
            //    Image = ImageConstants.Archive.ARCHIVE_I_BACKGROUND_URL;
            //     await CreateArchiveControllerAsync();
            //     break;
            default:
                break;
        }
    }

    public async Task CreateArchiveControllerAsync()
    {
        GameObject currentObject = Instantiate(PopupArchivePanelPrefab, MainPanel);
        Transform transform = currentObject.transform;
        Content = transform.Find("Scroll View/Viewport/Content");
        Button closeButton = transform.Find("CloseButton").GetComponent<Button>();
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(currentObject);
        });
        Button homeButton = transform.Find("HomeButton").GetComponent<Button>();
        homeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            ButtonEvent.Instance.Close(MainPanel);

        });
        Dictionary<string, FeatureArchiveDTO> uniqueTypes = new Dictionary<string, FeatureArchiveDTO>();
        uniqueTypes = await FeaturesService.Create().GetArchiveFeaturesByTypeAsync(AppConstants.Archive.ARCHIVE_III);
        uniqueTypes = uniqueTypes
            .OrderBy(kvp =>
            {
                var match = Regex.Match(kvp.Value.FeatureName, @"\d+$");
                return match.Success ? int.Parse(match.Value) : 0;
            })
            .ToDictionary(kvp => kvp.Key, kvp => kvp.Value);
        FeatureList = uniqueTypes.ToList();
        CurrentPage = 0;
        SetupPagination(currentObject);
        RenderPage();
    }

    private void RenderPage()
    {
        // 1. Dọn dẹp các Prefab UI cũ ở trang trước
        foreach (Transform child in Content)
            Destroy(child.gameObject);

        if (FeatureList == null || FeatureList.Count == 0) return;

        // 2. Tính toán dải Index phân trang Client-side
        int start = CurrentPage * ITEMS_PER_PAGE;
        int end = Mathf.Min(start + ITEMS_PER_PAGE, FeatureList.Count);

        int userLevel = UserSession.CurrentUserLevel; // Cache level để tránh gọi Property nhiều lần trong vòng lặp

        for (int i = start; i < end; i++)
        {
            var kvp = FeatureList[i];

            // Tạo bản copy của giá trị để tránh lỗi bộ nhớ Closure trong Lambda Listener
            string currentSubtype = kvp.Key;
            int currentRequiredLevel = kvp.Value.RequiredLevel;
            string currentFeatureId = kvp.Value.Id;
            int displayIndex = i + 1;
            bool isLocked = currentRequiredLevel > userLevel;

            // Sinh đối tượng Prefab nút bấm
            GameObject button = Instantiate(PopupArchiveButtonPrefab, Content);
            Transform btnTransform = button.transform; // Cache transform của button

            // 3. Tối ưu tìm kiếm và gán Text (Dùng chuỗi format thay vì Replace trùng lặp)
            string processedText = currentSubtype.Replace("_", " ");

            TextMeshProUGUI buttonText = btnTransform.Find("ContentText")?.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText != null) buttonText.text = processedText;

            TextMeshProUGUI buttonText2 = btnTransform.Find("MainTitleText")?.GetComponentInChildren<TextMeshProUGUI>();
            if (buttonText2 != null) buttonText2.text = processedText;

            TextMeshProUGUI quantityText = btnTransform.Find("QuantityText")?.GetComponentInChildren<TextMeshProUGUI>();
            if (quantityText != null) quantityText.text = displayIndex.ToString();

            // 4. Xử lý trạng thái khóa/mở khóa cấp độ
            Transform warningLevel = btnTransform.Find("WarningLevel");
            if (warningLevel != null)
            {
                warningLevel.gameObject.SetActive(isLocked);
                if (isLocked)
                {
                    TextMeshProUGUI levelText = warningLevel.Find("LevelText")?.GetComponent<TextMeshProUGUI>();
                    if (levelText != null) levelText.text = currentRequiredLevel.ToString();
                }
            }

            // 5. Gán sự kiện click chuột an toàn (Safe Event Binding)
            Button btn = button.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners(); // Đảm bảo sạch listener
                btn.onClick.AddListener(async () =>
                {
                    if (isLocked)
                    {
                        AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                        return;
                    }

                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    await CreateMainArchivePanelAsync(currentFeatureId, currentSubtype);
                });
            }
        }
    }

    private void SetupPagination(GameObject currentObject)
    {
        PaginationManager = currentObject.transform.Find("PaginationPanelPrefab")?.GetComponent<PaginationManager>();

        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged -= OnPageSelected;
            PaginationManager.OnPageChanged += OnPageSelected;

            // Vẽ dải nút số phân trang trên UI
            PaginationManager.InitPagination(FeatureList.Count, ITEMS_PER_PAGE, CurrentPage + 1);

            // QUAN TRỌNG: Vẽ luôn dữ liệu trang hiện tại lên khung Content khi vừa setup xong
            RenderPage();
        }
        else
        {
            Debug.LogError("Không tìm thấy component PaginationManager trong 'Pagination'!");
        }
    }

    private void OnPageSelected(int pageNumber)
    {
        CurrentPage = pageNumber - 1;
        RenderPage();
    }

    private void ResetOrUpdatePagination()
    {
        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged -= OnPageSelected;

            CurrentPage = 0;

            PaginationManager.InitPagination(FeatureList.Count, ITEMS_PER_PAGE, 1);

            // Vẽ lại dữ liệu của Trang 1 sau khi thực hiện filter/search thành công
            RenderPage();

            PaginationManager.OnPageChanged += OnPageSelected;
        }
    }

    public async Task CreateMainArchivePanelAsync(string featureId, string featureName)
    {
        GameObject currentObject = Instantiate(MainArchivePanelPrefab, MainPanel);
        Transform transform = currentObject.transform;

        Button upgradeLevelButton = transform.Find("UpgradeLevelButton").GetComponent<Button>();
        Transform leftSideContent = transform.Find("LeftSideContent");
        Transform rightSideContent = transform.Find("RightSideContent");
        TextMeshProUGUI levelText = transform.Find("LevelText").GetComponent<TextMeshProUGUI>();
        Button closeButton = transform.Find("CloseButton").GetComponent<Button>();

        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(currentObject);
        });

        Button homeButton = transform.Find("HomeButton").GetComponent<Button>();
        homeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            ButtonEvent.Instance.Close(MainPanel);
        });

        RawImage mapImage = transform.Find("MapImage").GetComponent<RawImage>();
        Texture mapTexture = TextureHelper.LoadTexture2DCached("UI/Background2/Chapter_14");
        mapImage.texture = mapTexture;

        RawImage rankImage = transform.Find("GroupBackground/RankImage").GetComponent<RawImage>();
        Texture rankTexture = TextureHelper.LoadTexture2DCached($"UI/Rank_Research/{Type}");
        rankImage.texture = rankTexture;

        RawImage background = transform.Find("Background").GetComponent<RawImage>();
        background.texture = TextureHelper.LoadTexture2DCached(BackgroundImage);

        RawImage mainImage = transform.Find("MainImage").GetComponent<RawImage>();
        mainImage.texture = TextureHelper.LoadTexture2DCached(MainImage);

        AnimationController.Instance.CreateArchiveAnimation(currentObject);

        Archives archive = await ArchivesService.Create().GetArchiveByIdAsync(featureId);
        UserArchives userArchive = await UserArchivesService.Create().GetUserArchivesAsync(UserSession.CurrentUserId, featureId);

        int currentLevel = userArchive?.Level ?? 0;
        RecipeResponseDTO recipeData = await RecipeService.Create().GetRecipeItemsAsync(featureName, currentLevel + 1, UserSession.CurrentUserId);

        if (recipeData == null || recipeData.Recipes == null || recipeData.Recipes.Count == 0)
            return;

        void RenderMainRecipes(List<RecipeItemDTO> recipes)
        {
            foreach (Transform child in leftSideContent) Destroy(child.gameObject);
            foreach (Transform child in rightSideContent) Destroy(child.gameObject);

            var allDetails = recipes.SelectMany(r => r.RecipeItemDetails).ToList();
            int total = allDetails.Count;
            int leftCount = Mathf.CeilToInt(total / 2f);

            for (int i = 0; i < total; i++)
            {
                Transform parent = (i < leftCount) ? leftSideContent : rightSideContent;
                GameObject itemGO = Instantiate(ArchiveItemPrefab, parent);
                SetupArchiveItemUI(itemGO, allDetails[i], recipeData.UserInventory);
            }
        }

        RenderMainRecipes(recipeData.Recipes);
        levelText.text = currentLevel.ToString();

        async Task RefreshPanelAsync()
        {
            userArchive = await UserArchivesService.Create().GetUserArchivesAsync(UserSession.CurrentUserId, featureId);
            currentLevel = userArchive?.Level ?? 0;
            levelText.text = currentLevel.ToString();

            recipeData = await RecipeService.Create().GetRecipeItemsAsync(featureName, currentLevel + 1, UserSession.CurrentUserId);
            if (recipeData != null && recipeData.Recipes != null)
            {
                RenderMainRecipes(recipeData.Recipes);
            }
        }

        // Popup Nâng Cấp Số Lượng
        async void CreatePopupUpgradePanelAsync()
        {
            GameObject gameObject = Instantiate(PopupArchiveQuantityPanelPrefab, MainPanel);
            Transform panelTransform = gameObject.transform;

            TextMeshProUGUI currentLevelText = panelTransform.Find("CurrentLevel").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI nextLevelText = panelTransform.Find("NextLevel").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI maxLevelText = panelTransform.Find("MaxLevel").GetComponent<TextMeshProUGUI>();
            Slider quantitySlider = panelTransform.Find("QuantitySlider").GetComponent<Slider>();

            TMP_InputField levelInputField = panelTransform.Find("ItemUsedQuantityText")?.GetComponent<TMP_InputField>();
            TextMeshProUGUI itemUsedQuantityText = panelTransform.Find("ItemUsedQuantityText")?.GetComponent<TextMeshProUGUI>();

            TextMeshProUGUI notificationText = panelTransform.Find("Notification/ContentText").GetComponent<TextMeshProUGUI>();
            RawImage notificationIconImage = panelTransform.Find("Notification/IconImage")?.GetComponent<RawImage>();

            Button increaseOneButton = panelTransform.Find("IncreaseOneButton").GetComponent<Button>();
            Button increaseTenButton = panelTransform.Find("IncreaseTenButton").GetComponent<Button>();
            Button increaseMaxButton = panelTransform.Find("IncreaseMaxButton").GetComponent<Button>();
            Button decreaseOneButton = panelTransform.Find("DecreaseOneButton").GetComponent<Button>();
            Button decreaseTenButton = panelTransform.Find("DecreaseTenButton").GetComponent<Button>();
            Button decreaseMaxButton = panelTransform.Find("DecreaseMaxButton").GetComponent<Button>();
            Button confirmButton = panelTransform.Find("ConfirmButton").GetComponent<Button>();
            Button closeButton = panelTransform.Find("CloseButton").GetComponent<Button>();
            Button previewButton = panelTransform.Find("PreviewButton").GetComponent<Button>();
            Transform previewDefaultObj = previewButton.transform.Find("Default");
            Transform previewSelectedObj = previewButton.transform.Find("Selected");

            Transform currentStatsContent = panelTransform.Find("Scroll View/Viewport/Content/CurrentStats");
            Transform nextStatsContent = panelTransform.Find("Scroll View/Viewport/Content/NextStats");
            Transform rightTransform = panelTransform.Find("Right Scroll View/Viewport/Content");

            Transform leftScrollViewTransform = panelTransform.Find("Scroll View");
            Transform rightScrollViewTransform = panelTransform.Find("Right Scroll View");

            Image leftScrollViewBg = leftScrollViewTransform.GetComponent<Image>() ?? leftScrollViewTransform.Find("Viewport")?.GetComponent<Image>();
            Image rightScrollViewBg = rightScrollViewTransform.GetComponent<Image>() ?? rightScrollViewTransform.Find("Viewport")?.GetComponent<Image>();

            int popupCurrentLevel = currentLevel;

            // Fetch DTO Recipe duy nhất 1 lần
            RecipeResponseDTO popupRecipeData = await RecipeService.Create().GetRecipeItemsAsync(featureName, popupCurrentLevel + 1, UserSession.CurrentUserId);

            // Max level của Recipe dùng làm maxValue cho Slider
            double recipeMaxLevel = popupRecipeData?.Recipes != null && popupRecipeData.Recipes.Count > 0
                ? popupRecipeData.Recipes.Max(r => r.MaxLevel)
                : popupCurrentLevel;

            // Max level của Archive hiển thị lên UI
            double archiveMaxLevel = archive != null ? archive.MaxLevel : recipeMaxLevel;

            double maxSliderValue = Math.Max(0.0, recipeMaxLevel - popupCurrentLevel);

            currentLevelText.text = popupCurrentLevel.ToString();
            nextLevelText.text = popupCurrentLevel.ToString();
            if (maxLevelText != null) maxLevelText.text = archiveMaxLevel.ToString(); // YÊU CẦU 1: Lấy từ archive.MaxLevel

            if (userArchive != null)
            {
                StatsManager.Instance.CreateStatsManager(userArchive, currentStatsContent);
                StatsManager.Instance.CreateStatsManager(userArchive, nextStatsContent);
            }

            // Slider maxValue cấu hình theo Recipe
            quantitySlider.minValue = 0;
            quantitySlider.maxValue = (float)maxSliderValue; // YÊU CẦU 1: maxValue = recipe.MaxLevel - currentLevel
            quantitySlider.wholeNumbers = true;
            quantitySlider.value = 0;

            bool isPreviewSelected = false;

            Button[] adjustmentButtons = new Button[]
            {
                increaseOneButton, increaseTenButton, increaseMaxButton,
                decreaseOneButton, decreaseTenButton, decreaseMaxButton
            };

            // Hàm cập nhật trạng thái hiển thị của Default và Selected
            void UpdatePreviewButtonState(bool isSelected)
            {
                if (previewDefaultObj != null) previewDefaultObj.gameObject.SetActive(!isSelected);
                if (previewSelectedObj != null) previewSelectedObj.gameObject.SetActive(isSelected);
            }

            void UpdateSliderButtonsUI(bool isSelected)
            {
                Color targetBgColor = ColorHelper.HexToColor(isSelected ? ColorConstants.YELLOW_COLOR : ColorConstants.RED_COLOR);
                Color targetTextColor = ColorHelper.HexToColor(isSelected ? ColorConstants.BLACK_COLOR : ColorConstants.WHITE_COLOR);

                Image previewBtnImg = previewButton.GetComponent<Image>();
                if (previewBtnImg != null) previewBtnImg.color = targetBgColor;

                Color sidebarColor = new Color(targetBgColor.r, targetBgColor.g, targetBgColor.b, 0.35f);
                if (leftScrollViewBg != null) leftScrollViewBg.color = sidebarColor;
                if (rightScrollViewBg != null) rightScrollViewBg.color = sidebarColor;

                UpdateScrollbarHandleColor(leftScrollViewTransform, targetBgColor);
                UpdateScrollbarHandleColor(rightScrollViewTransform, targetBgColor);

                if (quantitySlider.fillRect != null)
                {
                    Image fillImage = quantitySlider.fillRect.GetComponent<Image>();
                    if (fillImage != null) fillImage.color = targetBgColor;
                }
                if (quantitySlider.handleRect != null)
                {
                    Image handleImage = quantitySlider.handleRect.GetComponent<Image>();
                    if (handleImage != null) handleImage.color = targetBgColor;
                }

                foreach (var btn in adjustmentButtons)
                {
                    if (btn == null) continue;

                    Image btnImage = btn.GetComponent<Image>();
                    if (btnImage != null) btnImage.color = targetBgColor;

                    TextMeshProUGUI btnText = btn.GetComponentInChildren<TextMeshProUGUI>();
                    if (btnText != null) btnText.color = targetTextColor;
                }
            }

            void SetPreviewNotification(string value, bool isSuccess)
            {
                notificationText.text = LocalizationManager.Get(value);

                string colorHex = isSuccess ? ColorConstants.GREEN_COLOR : ColorConstants.RED_COLOR;
                string iconPath = isSuccess ? ImageConstants.status.CONFIRM_URL : ImageConstants.status.CANCEL_URL;

                Color statusColor = ColorHelper.HexToColor(colorHex);
                notificationText.color = statusColor;

                if (notificationIconImage != null)
                {
                    Texture iconTex = TextureHelper.LoadTexture2DCached(ImageHelper.RemoveImageExtension(iconPath));
                    if (iconTex != null)
                    {
                        notificationIconImage.texture = iconTex;
                        notificationIconImage.color = statusColor;
                        notificationIconImage.gameObject.SetActive(true);
                    }
                }
            }

            void UpdateLevelDisplay(int levelValue)
            {
                string formattedText = $"+{levelValue}";
                if (levelInputField != null)
                {
                    levelInputField.text = levelValue.ToString();
                }
                else if (itemUsedQuantityText != null)
                {
                    itemUsedQuantityText.text = formattedText;
                }
            }

            void UpdatePreview()
            {
                int requested = (int)quantitySlider.value;

                if (popupCurrentLevel >= archiveMaxLevel)
                {
                    var backgroundImage = confirmButton.transform.Find("Background2")?.GetComponent<RawImage>();
                    if (backgroundImage != null)
                        backgroundImage.color = ColorHelper.HexToColor(ColorConstants.GRAY_COLOR);

                    SetPreviewNotification(MessageConstants.UPGRADE_ALREADY_MAX, false);
                    nextLevelText.text = "MAX";
                    confirmButton.interactable = false;
                    UpdateLevelDisplay(0);

                    if (userArchive != null)
                        StatsManager.Instance.CreateStatsManager(userArchive, nextStatsContent);

                    return;
                }

                if (requested <= 0)
                {
                    nextLevelText.text = popupCurrentLevel.ToString();
                    confirmButton.interactable = false;
                    UpdateLevelDisplay(0);

                    if (userArchive != null)
                        StatsManager.Instance.CreateStatsManager(userArchive, nextStatsContent);

                    foreach (Transform child in rightTransform) Destroy(child.gameObject);
                    SetPreviewNotification(MessageConstants.READY_TO_UPGRADE, true);
                    return;
                }

                // YÊU CẦU 2: Tính toán bằng PreviewUpgrade (Tăng đúng 'requested' level không bị khống chế)
                RecipePreviewResultDTO preview = RecipeCalculator.PreviewUpgrade(
                    popupRecipeData,
                    popupCurrentLevel,
                    numberOfLevel: requested
                );

                nextLevelText.text = preview.TargetLevel.ToString();

                if (isPreviewSelected)
                {
                    confirmButton.interactable = false;
                }
                else
                {
                    confirmButton.interactable = preview.CanAffordAll && preview.GainedLevels > 0;
                }

                int displayGained = preview.GainedLevels > 0 ? preview.GainedLevels : requested;

                if (displayGained > 0 && userArchive != null)
                {
                    UserArchives previewArchive = userArchive.CloneUserArchive(userArchive);
                    EnhanceHelper.EnhanceArchives(previewArchive, displayGained, archive.BaseMultiplier);
                    StatsManager.Instance.CreateStatsManager(previewArchive, nextStatsContent);
                }
                else if (userArchive != null)
                {
                    StatsManager.Instance.CreateStatsManager(userArchive, nextStatsContent);
                }

                // Cập nhật Slots Nguyên Liệu
                var materials = preview.RequiredMaterials ?? new List<RecipePreviewDetailDTO>();
                int existingChildCount = rightTransform.childCount;
                int neededChildCount = materials.Count;

                for (int i = existingChildCount - 1; i >= neededChildCount; i--)
                {
                    Destroy(rightTransform.GetChild(i).gameObject);
                }

                for (int i = 0; i < neededChildCount; i++)
                {
                    GameObject itemGO = (i < existingChildCount)
                        ? rightTransform.GetChild(i).gameObject
                        : Instantiate(ArchiveItemPopupPrefab, rightTransform);

                    SetupArchiveItemUI2(itemGO, materials[i]);
                }

                UpdateLevelDisplay(displayGained);

                if (preview.CanAffordAll)
                {
                    SetPreviewNotification(MessageConstants.READY_TO_UPGRADE, true);
                }
                else
                {
                    SetPreviewNotification(MessageConstants.NOT_ENOUGH_MATERIALS, false);
                    confirmButton.interactable = false;
                }
            }

            if (levelInputField != null)
            {
                levelInputField.onEndEdit.AddListener(inputValue =>
                {
                    ValidateAndApplyInputValue(inputValue, maxSliderValue, levelInputField, quantitySlider, UpdatePreview);
                });
            }

            // Gán trạng thái ban đầu: Mặc định bật Default, tắt Selected
            UpdatePreviewButtonState(false);

            // Click Preview Toggle -> Reset Slider về 0
            previewButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                isPreviewSelected = !isPreviewSelected;

                // Cập nhật hiển thị Active qua lại giữa Default và Selected
                UpdatePreviewButtonState(isPreviewSelected);

                UpdateSliderButtonsUI(isPreviewSelected);

                quantitySlider.SetValueWithoutNotify(0);
                UpdatePreview();
            });

            quantitySlider.onValueChanged.AddListener(_ => UpdatePreview());

            increaseOneButton.onClick.AddListener(() =>
            {
                quantitySlider.value = Mathf.Min(quantitySlider.maxValue, quantitySlider.value + 1);
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            });
            increaseTenButton.onClick.AddListener(() =>
            {
                quantitySlider.value = Mathf.Min(quantitySlider.maxValue, quantitySlider.value + 10);
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            });

            // YÊU CẦU 2: Bấm Max Button
            increaseMaxButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                if (isPreviewSelected)
                {
                    // Ở Preview Mode, bấm MAX sẽ đẩy Slider lên max của Recipe
                    quantitySlider.value = quantitySlider.maxValue;
                }
                else
                {
                    // Ở Default Mode, bấm MAX sẽ nhảy đúng cấp tối đa mà kho đồ chi trả được
                    RecipePreviewResultDTO maxAffordable = RecipeCalculator.PreviewMaxUpgrade(popupRecipeData, popupCurrentLevel);
                    quantitySlider.value = Mathf.Clamp(maxAffordable.GainedLevels, 0, quantitySlider.maxValue);
                }
            });

            decreaseOneButton.onClick.AddListener(() =>
            {
                quantitySlider.value = Mathf.Max(0, quantitySlider.value - 1);
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            });
            decreaseTenButton.onClick.AddListener(() =>
            {
                quantitySlider.value = Mathf.Max(0, quantitySlider.value - 10);
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            });
            decreaseMaxButton.onClick.AddListener(() =>
            {
                quantitySlider.value = 0;
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            });

            UpdateSliderButtonsUI(false);
            UpdatePreview();

            // Click Confirm
            confirmButton.onClick.AddListener(async () =>
            {
                if (isPreviewSelected)
                {
                    SetPreviewNotification(MessageConstants.CANNOT_CONFIRM_IN_PREVIEW_MODE, false);
                    NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.CANNOT_CONFIRM_IN_PREVIEW_MODE));
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                    return;
                }

                if (popupCurrentLevel >= archiveMaxLevel)
                {
                    SetPreviewNotification(MessageConstants.UPGRADE_ALREADY_MAX, false);
                    NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.UPGRADE_ALREADY_MAX));
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                    return;
                }

                if ((int)quantitySlider.value <= 0)
                {
                    SetPreviewNotification(MessageConstants.INVALID_UPGRADE_QUANTITY, false); // Hoặc constant message tương ứng của bạn
                    NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.INVALID_UPGRADE_QUANTITY));
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                    return;
                }

                confirmButton.interactable = false;
                closeButton.interactable = false;

                int requested = (int)quantitySlider.value;
                RecipeCalculateDTO calcResult = RecipeCalculator.CalculateUpgradeByLevels(popupRecipeData, popupCurrentLevel, requested);

                if (calcResult.GainedLevels <= 0)
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.ALERT_SOUND);
                    NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS));
                    confirmButton.interactable = true;
                    closeButton.interactable = true;
                    return;
                }

                UserArchives updatedArchive = userArchive.CloneUserArchive(userArchive);
                EnhanceHelper.EnhanceArchives(updatedArchive, calcResult.GainedLevels, archive.BaseMultiplier);

                var insertOrUpdateResult = await UserArchivesService.Create().InsertOrUpdateUserArchivesAsync(
                    UserSession.CurrentUserId,
                    updatedArchive,
                    featureId,
                    calcResult.TotalDeductions
                );

                // 3 biến điều kiện trả về
                bool isUpgradeSuccess = insertOrUpdateResult != null
                                        && insertOrUpdateResult.Data
                                        && (insertOrUpdateResult.OperationType == DatabaseOperationType.Updated || insertOrUpdateResult.OperationType == DatabaseOperationType.Inserted);

                bool isUpgradeNoChange = insertOrUpdateResult != null
                                         && insertOrUpdateResult.Data
                                         && insertOrUpdateResult.OperationType == DatabaseOperationType.None;

                bool isUpgradeFailed = insertOrUpdateResult == null || !insertOrUpdateResult.Data;

                // 1. Thành công -> Show notification, đóng popup, refresh và return luôn
                if (isUpgradeSuccess)
                {
                    userArchive = updatedArchive;
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.LEVEL_UP_SOUND);

                    if (insertOrUpdateResult.IsChangePower)
                    {
                        PowerResultDTO result = await PowerHelper.RefreshAndSyncTotalPowerAsync(
                            AppConstants.Power.ARCHIVE,
                            PowerHelper.GetSumUserArchivePowersAsync
                        );

                        if (result.HasChanged)
                        {
                            double diff = result.Difference;
                            int status = diff > 0 ? 1 : (diff < 0 ? -1 : 0);
                            double deltaPower = Math.Abs(diff);

                            PowerController.Instance.ShowPower(result.CurrentPower, deltaPower, status);
                        }
                    }

                    NotificationManager.Instance.ShowSuccessNotification(LocalizationManager.Get(MessageConstants.UPGRADED_SUCCESSFULLY));
                    Destroy(gameObject);
                    await RefreshPanelAsync();
                    return;
                }

                // 2. Không có thay đổi -> Show notification, mở lại nút và return luôn
                if (isUpgradeNoChange)
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.ALERT_SOUND);
                    string noChangeMsg = LocalizationManager.Get(MessageConstants.UPGRADE_ALREADY_MAX);
                    SetPreviewNotification(MessageConstants.UPGRADE_ALREADY_MAX, false);
                    NotificationManager.Instance.ShowWarningNotification(noChangeMsg);

                    confirmButton.interactable = true;
                    closeButton.interactable = true;
                    return;
                }

                // 3. Thất bại / Lỗi -> Show notification, mở lại nút và return luôn
                if (isUpgradeFailed)
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.REJECT_SOUND);
                    string errorMsg = !string.IsNullOrEmpty(insertOrUpdateResult?.Message)
                        ? insertOrUpdateResult.Message
                        : LocalizationManager.Get(MessageConstants.NOT_ENOUGH_MATERIALS);

                    SetPreviewNotification(errorMsg, false);
                    NotificationManager.Instance.ShowErrorNotification(errorMsg);

                    confirmButton.interactable = true;
                    closeButton.interactable = true;
                    return;
                }
            });

            closeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                Destroy(gameObject);
            });
        }

        upgradeLevelButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            CreatePopupUpgradePanelAsync();
        });
    }

    private void SetupArchiveItemUI(GameObject itemGO, RecipeItemDetailDTO detail, Dictionary<string, double> userInventory)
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

    private void SetupArchiveItemUI2(GameObject itemGO, RecipePreviewDetailDTO data)
    {
        TextMeshProUGUI requiredText = itemGO.transform.Find("RequiredText")?.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI ownedText = itemGO.transform.Find("AvailableText")?.GetComponent<TextMeshProUGUI>();
        RawImage image = itemGO.transform.Find("Image")?.GetComponent<RawImage>();

        bool isEnough = data.CurrentUserQuantity >= data.TotalRequiredQuantity;
        Color statusColor = ColorHelper.HexToColor(isEnough ? ColorConstants.GREEN_COLOR : ColorConstants.RED_COLOR);

        if (requiredText != null)
        {
            requiredText.text = data.TotalRequiredQuantity.ToString();
            requiredText.color = statusColor;
        }

        if (ownedText != null)
        {
            ownedText.text = data.CurrentUserQuantity.ToString();
            ownedText.color = statusColor;
        }

        if (image != null && !string.IsNullOrEmpty(data.ObjectImage))
        {
            Texture texture = TextureHelper.LoadTexture2DCached(ImageHelper.RemoveImageExtension(data.ObjectImage));
            if (texture != null)
                image.texture = texture;
        }
    }

    private void UpdateScrollbarHandleColor(Transform scrollViewTransform, Color color)
    {
        if (scrollViewTransform == null) return;

        Scrollbar scrollbar = scrollViewTransform.GetComponentInChildren<Scrollbar>();
        if (scrollbar == null) return;

        if (scrollbar.handleRect != null)
        {
            Image handleImage = scrollbar.handleRect.GetComponent<Image>();
            if (handleImage != null)
            {
                handleImage.color = color;
            }
        }
        else if (scrollbar.targetGraphic != null)
        {
            scrollbar.targetGraphic.color = color;
        }
    }
    private void ValidateAndApplyInputValue(string inputValue, double maxSliderValue, TMP_InputField levelInputField, Slider quantitySlider, Action onValidValueApplied)
    {
        double clampedLevel = double.TryParse(inputValue, NumberStyles.Any, CultureInfo.InvariantCulture, out double val)
            ? Math.Max(0.0, Math.Min(val, maxSliderValue))
            : 0.0;

        if (levelInputField != null)
        {
            levelInputField.text = clampedLevel.ToString("0", CultureInfo.InvariantCulture);
        }

        if (quantitySlider != null)
        {
            quantitySlider.SetValueWithoutNotify((float)clampedLevel);
        }

        onValidValueApplied?.Invoke();
    }
}