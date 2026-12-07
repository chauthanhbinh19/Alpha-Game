using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Nâng sao (Star) cho object: tiêu hao SỐ LƯỢNG (quantity) của chính object đó.
/// Mỗi khi lên 1 sao, số bản sao cần dùng được tính theo GameGrowthConfig (CalculateRequiredQuantity).
/// </summary>
public class StarController : MonoBehaviour
{
    private const string StarObjectColumn = "STAR";
    private const string StarGrowthType = "STAR";

    // Số bản sao luôn giữ lại (bản gốc đang dùng). Đổi thành 0 nếu được phép tiêu hao hết.
    private const long ReservedQuantity = 1;

    private static readonly Dictionary<Type, (string ObjectType, string FeatureCodeName)> StarUpSettingsByStatType =
        new Dictionary<Type, (string ObjectType, string FeatureCodeName)>
    {
        { typeof(Achievements), (AppConstants.ObjectType.ACHIEVEMENTS, AppConstants.Star.CodeName.UPGRADE_ACHIEVEMENTS_STAR) },
        { typeof(Alchemies), (AppConstants.ObjectType.ALCHEMIES, AppConstants.Star.CodeName.UPGRADE_ALCHEMIES_STAR) },
        { typeof(Architectures), (AppConstants.ObjectType.ARCHITECTURES, AppConstants.Star.CodeName.UPGRADE_ARCHITECTURES_STAR) },
        { typeof(Artifacts), (AppConstants.ObjectType.ARTIFACTS, AppConstants.Star.CodeName.UPGRADE_ARTIFACTS_STAR) },
        { typeof(Artworks), (AppConstants.ObjectType.ARTWORKS, AppConstants.Star.CodeName.UPGRADE_ARTWORKS_STAR) },
        { typeof(Avatars), (AppConstants.ObjectType.AVATARS, AppConstants.Star.CodeName.UPGRADE_AVATARS_STAR) },
        { typeof(Badges), (AppConstants.ObjectType.BADGES, AppConstants.Star.CodeName.UPGRADE_BADGES_STAR) },
        { typeof(Beverages), (AppConstants.ObjectType.BEVERAGES, AppConstants.Star.CodeName.UPGRADE_BEVERAGES_STAR) },
        { typeof(Books), (AppConstants.ObjectType.BOOKS, AppConstants.Star.CodeName.UPGRADE_BOOKS_STAR) },
        { typeof(Borders), (AppConstants.ObjectType.BORDERS, AppConstants.Star.CodeName.UPGRADE_BORDERS_STAR) },
        { typeof(Buildings), (AppConstants.ObjectType.BUILDINGS, AppConstants.Star.CodeName.UPGRADE_BUILDINGS_STAR) },
        { typeof(CardAdmirals), (AppConstants.ObjectType.CARD_ADMIRALS, AppConstants.Star.CodeName.UPGRADE_CARD_ADMIRALS_STAR) },
        { typeof(CardCaptains), (AppConstants.ObjectType.CARD_CAPTAINS, AppConstants.Star.CodeName.UPGRADE_CARD_CAPTAINS_STAR) },
        { typeof(CardColonels), (AppConstants.ObjectType.CARD_COLONELS, AppConstants.Star.CodeName.UPGRADE_CARD_COLONELS_STAR) },
        { typeof(CardGenerals), (AppConstants.ObjectType.CARD_GENERALS, AppConstants.Star.CodeName.UPGRADE_CARD_GENERALS_STAR) },
        { typeof(CardHeroes), (AppConstants.ObjectType.CARD_HEROES, AppConstants.Star.CodeName.UPGRADE_CARD_HEROES_STAR) },
        { typeof(CardLives), (AppConstants.ObjectType.CARD_LIVES, AppConstants.Star.CodeName.UPGRADE_CARD_LIVES_STAR) },
        { typeof(CardMilitaries), (AppConstants.ObjectType.CARD_MILITARIES, AppConstants.Star.CodeName.UPGRADE_CARD_MILITARIES_STAR) },
        { typeof(CardMonsters), (AppConstants.ObjectType.CARD_MONSTERS, AppConstants.Star.CodeName.UPGRADE_CARD_MONSTERS_STAR) },
        { typeof(CardSoldiers), (AppConstants.ObjectType.CARD_SOLDIERS, AppConstants.Star.CodeName.UPGRADE_CARD_SOLDIERS_STAR) },
        { typeof(CardSpells), (AppConstants.ObjectType.CARD_SPELLS, AppConstants.Star.CodeName.UPGRADE_CARD_SPELLS_STAR) },
        { typeof(CollaborationEquipments), (AppConstants.ObjectType.COLLABORATION_EQUIPMENTS, AppConstants.Star.CodeName.UPGRADE_COLLABORATION_EQUIPMENTS_STAR) },
        { typeof(Collaborations), (AppConstants.ObjectType.COLLABORATIONS, AppConstants.Star.CodeName.UPGRADE_COLLABORATIONS_STAR) },
        { typeof(Cores), (AppConstants.ObjectType.CORES, AppConstants.Star.CodeName.UPGRADE_CORES_STAR) },
        { typeof(Emojis), (AppConstants.ObjectType.EMOJIS, AppConstants.Star.CodeName.UPGRADE_EMOJIS_STAR) },
        { typeof(Equipments), (AppConstants.ObjectType.EQUIPMENTS, AppConstants.Star.CodeName.UPGRADE_EQUIPMENTS_STAR) },
        { typeof(Fashions), (AppConstants.ObjectType.FASHIONS, AppConstants.Star.CodeName.UPGRADE_FASHIONS_STAR) },
        { typeof(Foods), (AppConstants.ObjectType.FOODS, AppConstants.Star.CodeName.UPGRADE_FOODS_STAR) },
        { typeof(Forges), (AppConstants.ObjectType.FORGES, AppConstants.Star.CodeName.UPGRADE_FORGES_STAR) },
        { typeof(Furnitures), (AppConstants.ObjectType.FURNITURES, AppConstants.Star.CodeName.UPGRADE_FURNITURES_STAR) },
        { typeof(MagicFormationCircles), (AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES, AppConstants.Star.CodeName.UPGRADE_MAGIC_FORMATION_CIRCLES_STAR) },
        { typeof(MechaBeasts), (AppConstants.ObjectType.MECHA_BEASTS, AppConstants.Star.CodeName.UPGRADE_MECHA_BEASTS_STAR) },
        { typeof(Medals), (AppConstants.ObjectType.MEDALS, AppConstants.Star.CodeName.UPGRADE_MEDALS_STAR) },
        { typeof(Pets), (AppConstants.ObjectType.PETS, AppConstants.Star.CodeName.UPGRADE_PETS_STAR) },
        { typeof(Plants), (AppConstants.ObjectType.PLANTS, AppConstants.Star.CodeName.UPGRADE_PLANTS_STAR) },
        { typeof(Puppets), (AppConstants.ObjectType.PUPPETS, AppConstants.Star.CodeName.UPGRADE_PUPPETS_STAR) },
        { typeof(Relics), (AppConstants.ObjectType.RELICS, AppConstants.Star.CodeName.UPGRADE_RELICS_STAR) },
        { typeof(Robots), (AppConstants.ObjectType.ROBOTS, AppConstants.Star.CodeName.UPGRADE_ROBOTS_STAR) },
        { typeof(Runes), (AppConstants.ObjectType.RUNES, AppConstants.Star.CodeName.UPGRADE_RUNES_STAR) },
        { typeof(Skills), (AppConstants.ObjectType.SKILLS, AppConstants.Star.CodeName.UPGRADE_SKILLS_STAR) },
        { typeof(SpiritBeasts), (AppConstants.ObjectType.SPIRIT_BEASTS, AppConstants.Star.CodeName.UPGRADE_SPIRIT_BEASTS_STAR) },
        { typeof(SpiritCards), (AppConstants.ObjectType.SPIRIT_CARDS, AppConstants.Star.CodeName.UPGRADE_SPIRIT_CARDS_STAR) },
        { typeof(Symbols), (AppConstants.ObjectType.SYMBOLS, AppConstants.Star.CodeName.UPGRADE_SYMBOLS_STAR) },
        { typeof(Talismans), (AppConstants.ObjectType.TALISMANS, AppConstants.Star.CodeName.UPGRADE_TALISMANS_STAR) },
        { typeof(Technologies), (AppConstants.ObjectType.TECHNOLOGIES, AppConstants.Star.CodeName.UPGRADE_TECHNOLOGIES_STAR) },
        { typeof(Titles), (AppConstants.ObjectType.TITLES, AppConstants.Star.CodeName.UPGRADE_TITLES_STAR) },
        { typeof(Vehicles), (AppConstants.ObjectType.VEHICLES, AppConstants.Star.CodeName.UPGRADE_VEHICLES_STAR) },
        { typeof(Weapons), (AppConstants.ObjectType.WEAPONS, AppConstants.Star.CodeName.UPGRADE_WEAPONS_STAR) },
        { typeof(Outfits), (AppConstants.ObjectType.OUTFITS, AppConstants.Star.CodeName.UPGRADE_OUTFITS_STAR) }
    };

    public static StarController Instance { get; private set; }
    private Transform MainPanel;
    public GameObject StarPanelPrefab;
    private GameObject StarItemPopupPrefab;

    /// <summary>Kết quả tính toán nâng sao.</summary>
    private sealed class StarUpgradeResult
    {
        public int CurrentStar;
        public int TargetStar;
        public int GainedStars;
        public double TotalRequiredQuantity;
        public bool IsEnough;
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        StarPanelPrefab = UIManager.Instance.Get(PrefabConstants.Progression.STAR_PANEL_PREFAB);
        StarItemPopupPrefab = UIManager.Instance.Get(PrefabConstants.Universe.UNIVERSE_ITEM_POPUP_PREFAB);
    }

    // ==========================================
    // POPUP CHÍNH: STAR
    // ==========================================
    public async Task CreateStarPanelAsync<T>(T stat) where T : IStats
    {
        if (stat == null) return;

        GameObject gameObject = Instantiate(StarPanelPrefab, MainPanel);
        Transform panelTransform = gameObject.transform;

        TextMeshProUGUI currentLevelText = panelTransform.Find("CurrentLevel").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI nextLevelText = panelTransform.Find("NextLevel").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI maxLevelText = panelTransform.Find("MaxLevel")?.GetComponent<TextMeshProUGUI>();
        Slider quantitySlider = panelTransform.Find("QuantitySlider").GetComponent<Slider>();
        TextMeshProUGUI experienceText = panelTransform.Find("ExperienceText")?.GetComponent<TextMeshProUGUI>();

        TMP_InputField levelInputField = panelTransform.Find("ItemUsedQuantityText")?.GetComponent<TMP_InputField>();
        TextMeshProUGUI itemUsedQuantityText = panelTransform.Find("ItemUsedQuantityText")?.GetComponent<TextMeshProUGUI>();

        TextMeshProUGUI notificationText = panelTransform.Find("Notification/ContentText").GetComponent<TextMeshProUGUI>();

        Button increaseOneButton = panelTransform.Find("IncreaseOneButton").GetComponent<Button>();
        Button increaseTenButton = panelTransform.Find("IncreaseTenButton").GetComponent<Button>();
        Button increaseMaxButton = panelTransform.Find("IncreaseMaxButton").GetComponent<Button>();
        Button decreaseOneButton = panelTransform.Find("DecreaseOneButton").GetComponent<Button>();
        Button decreaseTenButton = panelTransform.Find("DecreaseTenButton").GetComponent<Button>();
        Button decreaseMaxButton = panelTransform.Find("DecreaseMaxButton").GetComponent<Button>();
        Button confirmButton = panelTransform.Find("ConfirmButton").GetComponent<Button>();
        Button closeButton = panelTransform.Find("CloseButton").GetComponent<Button>();
        Button openTradingButton = panelTransform.Find("OpenTradingButton")?.GetComponent<Button>();

        Button previewButton = panelTransform.Find("PreviewButton").GetComponent<Button>();
        Transform previewDefaultObj = previewButton.transform.Find("Default");
        Transform previewSelectedObj = previewButton.transform.Find("Selected");

        Transform rightTransform = panelTransform.Find("Right Scroll View/Viewport/Content");

        // ---- Dữ liệu ban đầu ----
        int currentStar = stat.Star;
        double ownedQuantity = Convert.ToDouble(stat.Quantity);

        string objectType = null;
        if (StarUpSettingsByStatType.TryGetValue(stat.GetType(), out var setting))
        {
            objectType = setting.ObjectType;
        }

        if (string.IsNullOrEmpty(objectType))
        {
            Debug.LogError($"[StarController] Chưa cấu hình ObjectType cho {stat.GetType().Name}");
            Destroy(gameObject);
            return;
        }

        GameConfig gameConfig = await GameConfigService.Create().GetGameConfigAsync(objectType, StarObjectColumn);
        List<GameGrowthConfig> growthConfigs = await GameGrowthConfigService.Create().GetConfigAsync(objectType, StarGrowthType, currentStar + 1)
                                               ?? new List<GameGrowthConfig>();
//         Debug.Log($"[Debug GrowthConfigs] objectType='{objectType}', growthType='{StarGrowthType}', currentStar={currentStar}, count={growthConfigs.Count}");

// for (int i = 0; i < growthConfigs.Count; i++)
// {
//     var c = growthConfigs[i];
//     Debug.Log(
//         $"  [{i}] Obj={c.ObjectType} | Growth={c.GrowthType} | Range={c.MinLevel}-{c.MaxLevel} | " +
//         $"Formula={c.FormulaType} | BaseExp={c.BaseExp} | Mult={c.BaseMultiplier} | " +
//         $"Pow={c.PowerFactor} | Lin={c.LinearFactor} | Step={c.StepSize}"
//     );
// }
        double maxStarConfig = 0;
        if (gameConfig == null || !double.TryParse(gameConfig.MaxValue, out maxStarConfig))
        {
            maxStarConfig = currentStar;
        }
        int maxStar = (int)maxStarConfig;

        bool isPreviewSelected = false;

        currentLevelText.text = currentStar.ToString();
        nextLevelText.text = currentStar.ToString();
        if (maxLevelText != null) maxLevelText.text = maxStar.ToString();

        double GetUsableQuantity()
        {
            return Math.Max(0, ownedQuantity - ReservedQuantity);
        }

        int GetAffordableStars()
        {
            return CalculateStarUpgrade(currentStar, maxStar - currentStar, maxStar, growthConfigs, GetUsableQuantity(), ignoreOwned: false).GainedStars;
        }

        double GetRequiredForNextStar()
        {
            if (currentStar >= maxStar) return 0;
            int nextStar = currentStar + 1;
            GameGrowthConfig nextConfig = growthConfigs.FirstOrDefault(c => nextStar >= c.MinLevel && nextStar <= c.MaxLevel);
            return nextConfig != null ? CalculateRequiredQuantity(nextConfig, nextStar) : 1;
        }

        void UpdateSliderRange()
        {
            int maxSteps = isPreviewSelected
                ? Math.Max(0, maxStar - currentStar)
                : Math.Max(0, GetAffordableStars());

            quantitySlider.minValue = 0;
            quantitySlider.maxValue = maxSteps;
            quantitySlider.wholeNumbers = true;
            quantitySlider.SetValueWithoutNotify(0);
        }

        void UpdatePreviewButtonState(bool isSelected)
        {
            if (previewDefaultObj != null) previewDefaultObj.gameObject.SetActive(!isSelected);
            if (previewSelectedObj != null) previewSelectedObj.gameObject.SetActive(isSelected);
        }

        void SetNotification(string messageKey, bool isSuccess)
        {
            notificationText.text = LocalizationManager.Get(messageKey);
            notificationText.color = ColorHelper.HexToColor(isSuccess ? ColorConstants.GREEN_COLOR : ColorConstants.RED_COLOR);
        }

        void SetRequestedText(int requested)
        {
            if (levelInputField != null) levelInputField.SetTextWithoutNotify(requested.ToString());
            else if (itemUsedQuantityText != null) itemUsedQuantityText.text = $"+{requested}";
        }

        void UpdatePreview()
        {
            int requested = (int)quantitySlider.value;
            SetRequestedText(requested);

            if (currentStar >= maxStar)
            {
                SetNotification(MessageConstants.UPGRADE_ALREADY_MAX, false);
                nextLevelText.text = "MAX";
                if (experienceText != null) experienceText.text = "MAX";
                confirmButton.interactable = false;
                RenderRequiredItem(rightTransform, stat, requiredQuantity: 0, ownedQuantity: ownedQuantity, isPreviewMode: isPreviewSelected);
                return;
            }

            if (requested <= 0)
            {
                double nextStarRequired = GetRequiredForNextStar();
                nextLevelText.text = currentStar.ToString();
                if (experienceText != null) experienceText.text = "0";
                confirmButton.interactable = false;
                RenderRequiredItem(rightTransform, stat, requiredQuantity: nextStarRequired, ownedQuantity: ownedQuantity, isPreviewMode: isPreviewSelected);
                SetNotification(MessageConstants.READY_TO_UPGRADE, true);
                return;
            }

            StarUpgradeResult calc = CalculateStarUpgrade(
                currentStar, requested, maxStar, growthConfigs, GetUsableQuantity(), ignoreOwned: isPreviewSelected);

            nextLevelText.text = calc.TargetStar.ToString();
            if (experienceText != null) experienceText.text = $"+{calc.GainedStars} Star";

            RenderRequiredItem(rightTransform, stat, requiredQuantity: calc.TotalRequiredQuantity, ownedQuantity: ownedQuantity, isPreviewMode: isPreviewSelected);

            bool canConfirm = !isPreviewSelected && calc.GainedStars > 0 && calc.IsEnough;
            confirmButton.interactable = canConfirm;

            if (calc.IsEnough)
            {
                SetNotification(MessageConstants.READY_TO_UPGRADE, true);
            }
            else
            {
                SetNotification(MessageConstants.INSUFFICIENT_MATERIALS_OR_ZERO_TRANSACTIONS, false);
            }
        }

        previewButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            isPreviewSelected = !isPreviewSelected;
            UpdatePreviewButtonState(isPreviewSelected);
            UpdateSliderRange();
            UpdatePreview();
        });

        quantitySlider.onValueChanged.AddListener(_ => UpdatePreview());

        increaseOneButton.onClick.AddListener(() => quantitySlider.value = Mathf.Min(quantitySlider.maxValue, quantitySlider.value + 1));
        increaseTenButton.onClick.AddListener(() => quantitySlider.value = Mathf.Min(quantitySlider.maxValue, quantitySlider.value + 10));
        increaseMaxButton.onClick.AddListener(() => quantitySlider.value = quantitySlider.maxValue);
        decreaseOneButton.onClick.AddListener(() => quantitySlider.value = Mathf.Max(0, quantitySlider.value - 1));
        decreaseTenButton.onClick.AddListener(() => quantitySlider.value = Mathf.Max(0, quantitySlider.value - 10));
        decreaseMaxButton.onClick.AddListener(() => quantitySlider.value = 0);

        if (levelInputField != null)
        {
            levelInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
            levelInputField.onEndEdit.AddListener(raw =>
            {
                int.TryParse(raw, out int typed);
                quantitySlider.value = Mathf.Clamp(typed, 0, quantitySlider.maxValue);
                UpdatePreview();
            });
        }

        if (openTradingButton != null)
        {
            openTradingButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                Destroy(gameObject);
            });
        }

        confirmButton.onClick.AddListener(async () =>
        {
            if (isPreviewSelected) return;

            int requested = (int)quantitySlider.value;
            if (requested <= 0) return;

            StarUpgradeResult calc = CalculateStarUpgrade(
                currentStar, requested, maxStar, growthConfigs, GetUsableQuantity(), ignoreOwned: false);

            if (calc.GainedStars <= 0 || !calc.IsEnough)
            {
                SetNotification(MessageConstants.INSUFFICIENT_MATERIALS_OR_ZERO_TRANSACTIONS, false);
                NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.INSUFFICIENT_MATERIALS_OR_ZERO_TRANSACTIONS));
                return;
            }

            confirmButton.interactable = false;
            closeButton.interactable = false;

            int oldStar = stat.Star;
            var oldQuantity = stat.Quantity;

            stat.Star = calc.TargetStar;
            stat.Quantity -= (int)calc.TotalRequiredQuantity;

            DatabaseResponseResultDTO<bool> result = await ExecuteUpgradeStarAsync(UserSession.CurrentUserId, stat);

            if (result != null && result.IsSuccess)
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.LEVEL_UP_SOUND);
                NotificationManager.Instance.ShowSuccessNotification(LocalizationManager.Get(result.Message));
                Destroy(gameObject);
                return;
            }

            stat.Star = oldStar;
            stat.Quantity = oldQuantity;

            NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(result?.Message ?? "Nâng sao thất bại."));
            confirmButton.interactable = true;
            closeButton.interactable = true;
            UpdatePreview();
        });

        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(gameObject);
        });

        UpdatePreviewButtonState(isPreviewSelected);
        UpdateSliderRange();
        UpdatePreview();
    }

    // ==========================================
    // TÍNH TOÁN
    // ==========================================
    private static StarUpgradeResult CalculateStarUpgrade(
        int currentStar,
        int requestedStars,
        int maxStar,
        List<GameGrowthConfig> configs,
        double usableQuantity,
        bool ignoreOwned)
    {
        var result = new StarUpgradeResult
        {
            CurrentStar = currentStar,
            TargetStar = currentStar,
            GainedStars = 0,
            TotalRequiredQuantity = 0,
            IsEnough = true
        };

        if (requestedStars <= 0 || configs == null || configs.Count == 0) return result;

        int limitStar = Math.Min(currentStar + requestedStars, maxStar);

        for (int checkStar = currentStar + 1; checkStar <= limitStar; checkStar++)
        {
            GameGrowthConfig config = configs.FirstOrDefault(c => checkStar >= c.MinLevel && checkStar <= c.MaxLevel);
            if (config == null) break;

            double need = CalculateRequiredQuantity(config, checkStar);

            if (!ignoreOwned && result.TotalRequiredQuantity + need > usableQuantity)
            {
                break;
            }

            result.TotalRequiredQuantity += need;
            result.GainedStars++;
        }

        result.TargetStar = currentStar + result.GainedStars;
        result.IsEnough = result.TotalRequiredQuantity <= usableQuantity;
        return result;
    }

    private static double CalculateRequiredQuantity(GameGrowthConfig config, int targetStar)
    {
        if (config == null) return 1;

        double value;
        switch (config.FormulaType?.ToUpper())
        {
            case "POWER":
                value = config.BaseExp +
                        (Math.Pow(targetStar, config.PowerFactor) * config.BaseMultiplier) +
                        (targetStar * config.LinearFactor);
                break;

            case "ROUND_STEP":
                double raw = config.BaseExp +
                             (Math.Pow(targetStar, config.PowerFactor) * config.BaseMultiplier) +
                             (targetStar * config.LinearFactor);
                int step = config.StepSize > 0 ? config.StepSize : 1;
                value = Math.Round(raw / step) * step;
                break;

            case "EXPONENTIAL":
                value = config.BaseExp * Math.Pow(config.BaseMultiplier, targetStar - 1);
                break;

            default:
                value = config.BaseExp > 0 ? config.BaseExp : 1;
                break;
        }

        return Math.Max(1, Math.Floor(value));
    }

    // ==========================================
    // UI: hiển thị Available (quantity của stat) & Required (theo công thức)
    // ==========================================
    private void RenderRequiredItem(
        Transform container,
        IStats stat,
        double requiredQuantity,
        double ownedQuantity,
        bool isPreviewMode)
    {
        if (container == null || StarItemPopupPrefab == null) return;

        GameObject itemGO;
        if (container.childCount > 0)
        {
            itemGO = container.GetChild(0).gameObject;
            for (int i = container.childCount - 1; i >= 1; i--)
            {
                Destroy(container.GetChild(i).gameObject);
            }
        }
        else
        {
            itemGO = Instantiate(StarItemPopupPrefab, container);
        }

        RawImage image = itemGO.transform.Find("Image")?.GetComponent<RawImage>();
        string imageName = stat.GetType().GetProperty("Image")?.GetValue(stat) as string;
        if (image != null && !string.IsNullOrEmpty(imageName))
        {
            image.texture = TextureHelper.LoadTextureCached(ImageHelper.RemoveImageExtension(imageName));
        }

        double usable = Math.Max(0, ownedQuantity - ReservedQuantity);
        bool hasEnough = isPreviewMode || requiredQuantity <= usable;

        TextMeshProUGUI availableText = itemGO.transform.Find("AvailableText")?.GetComponent<TextMeshProUGUI>();
        if (availableText != null)
        {
            availableText.text = ownedQuantity.ToString("0");
        }

        TextMeshProUGUI requiredText = itemGO.transform.Find("RequiredText")?.GetComponent<TextMeshProUGUI>();
        if (requiredText != null)
        {
            requiredText.text = requiredQuantity.ToString("0");
            requiredText.color = hasEnough ? Color.white : Color.red;
        }

        TextMeshProUGUI quantityText = itemGO.transform.Find("QuantityText")?.GetComponent<TextMeshProUGUI>();
        if (quantityText != null)
        {
            quantityText.text = $"{requiredQuantity:0}/{ownedQuantity:0}";
            quantityText.color = hasEnough ? Color.white : Color.red;
        }
    }

    // ==========================================
    // EXECUTE: lưu Star + Quantity mới theo từng loại
    // ==========================================
    private static async Task<DatabaseResponseResultDTO<bool>> ExecuteUpgradeStarAsync(string userId, IStats stat)
    {
        try
        {
            switch (stat)
            {
                case Achievements achievement:
                    return await UserAchievementsService.Create().UpdateUserAchievementStarAsync(userId, achievement);
                case Alchemies alchemy:
                    return await UserAlchemiesService.Create().UpdateUserAlchemyStarAsync(userId, alchemy);
                case Architectures architecture:
                    return await UserArchitecturesService.Create().UpdateUserArchitectureStarAsync(userId, architecture);
                case Artifacts artifact:
                    return await UserArtifactsService.Create().UpdateUserArtifactStarAsync(userId, artifact);
                case Artworks artwork:
                    return await UserArtworksService.Create().UpdateUserArtworkStarAsync(userId, artwork);
                case Avatars avatar:
                    return await UserAvatarsService.Create().UpdateUserAvatarStarAsync(userId, avatar);
                case Badges badge:
                    return await UserBadgesService.Create().UpdateUserBadgeStarAsync(userId, badge);
                case Beverages beverage:
                    return await UserBeveragesService.Create().UpdateUserBeverageStarAsync(userId, beverage);
                case Books book:
                    return await UserBooksService.Create().UpdateUserBookStarAsync(userId, book);
                case Borders border:
                    return await UserBordersService.Create().UpdateUserBorderStarAsync(userId, border);
                case Buildings building:
                    return await UserBuildingsService.Create().UpdateUserBuildingStarAsync(userId, building);
                case CardAdmirals cardAdmiral:
                    return await UserCardAdmiralsService.Create().UpdateUserCardAdmiralStarAsync(userId, cardAdmiral);
                case CardCaptains cardCaptain:
                    return await UserCardCaptainsService.Create().UpdateUserCardCaptainStarAsync(userId, cardCaptain);
                case CardColonels cardColonel:
                    return await UserCardColonelsService.Create().UpdateUserCardColonelStarAsync(userId, cardColonel);
                case CardGenerals cardGeneral:
                    return await UserCardGeneralsService.Create().UpdateUserCardGeneralStarAsync(userId, cardGeneral);
                case CardHeroes cardHero:
                    return await UserCardHeroesService.Create().UpdateUserCardHeroStarAsync(userId, cardHero);
                case CardLives cardLife:
                    return await UserCardLivesService.Create().UpdateUserCardLifeStarAsync(userId, cardLife);
                case CardMilitaries cardMilitary:
                    return await UserCardMilitariesService.Create().UpdateUserCardMilitaryStarAsync(userId, cardMilitary);
                case CardMonsters cardMonster:
                    return await UserCardMonstersService.Create().UpdateUserCardMonsterStarAsync(userId, cardMonster);
                case CardSoldiers cardSoldier:
                    return await UserCardSoldiersService.Create().UpdateUserCardSoldierStarAsync(userId, cardSoldier);
                case CardSpells cardSpell:
                    return await UserCardSpellsService.Create().UpdateUserCardSpellStarAsync(userId, cardSpell);
                case CollaborationEquipments collaborationEquipment:
                    return await UserCollaborationEquipmentsService.Create().UpdateUserCollaborationEquipmentStarAsync(userId, collaborationEquipment);
                case Collaborations collaboration:
                    return await UserCollaborationsService.Create().UpdateUserCollaborationStarAsync(userId, collaboration);
                case Cores core:
                    return await UserCoresService.Create().UpdateUserCoreStarAsync(userId, core);
                case Emojis emoji:
                    return await UserEmojisService.Create().UpdateUserEmojiStarAsync(userId, emoji);
                case Equipments equipment:
                    return await UserEquipmentsService.Create().UpdateUserEquipmentStarAsync(userId, equipment);
                case Fashions fashion:
                    return await UserFashionsService.Create().UpdateUserFashionStarAsync(userId, fashion);
                case Foods food:
                    return await UserFoodsService.Create().UpdateUserFoodStarAsync(userId, food);
                case Forges forge:
                    return await UserForgesService.Create().UpdateUserForgeStarAsync(userId, forge);
                case Furnitures furniture:
                    return await UserFurnituresService.Create().UpdateUserFurnitureStarAsync(userId, furniture);
                case MagicFormationCircles magicFormationCircle:
                    return await UserMagicFormationCirclesService.Create().UpdateUserMagicFormationCircleStarAsync(userId, magicFormationCircle);
                case MechaBeasts mechaBeast:
                    return await UserMechaBeastsService.Create().UpdateUserMechaBeastStarAsync(userId, mechaBeast);
                case Medals medal:
                    return await UserMedalsService.Create().UpdateUserMedalStarAsync(userId, medal);
                case Pets pet:
                    return await UserPetsService.Create().UpdateUserPetStarAsync(userId, pet);
                case Plants plant:
                    return await UserPlantsService.Create().UpdateUserPlantStarAsync(userId, plant);
                case Puppets puppet:
                    return await UserPuppetsService.Create().UpdateUserPuppetStarAsync(userId, puppet);
                case Relics relic:
                    return await UserRelicsService.Create().UpdateUserRelicStarAsync(userId, relic);
                case Robots robot:
                    return await UserRobotsService.Create().UpdateUserRobotStarAsync(userId, robot);
                case Runes rune:
                    return await UserRunesService.Create().UpdateUserRuneStarAsync(userId, rune);
                case Skills skill:
                    return await UserSkillsService.Create().UpdateUserSkillStarAsync(userId, skill);
                case SpiritBeasts spiritBeast:
                    return await UserSpiritBeastsService.Create().UpdateUserSpiritBeastStarAsync(userId, spiritBeast);
                case SpiritCards spiritCard:
                    return await UserSpiritCardsService.Create().UpdateUserSpiritCardStarAsync(userId, spiritCard);
                case Symbols symbol:
                    return await UserSymbolsService.Create().UpdateUserSymbolStarAsync(userId, symbol);
                case Talismans talisman:
                    return await UserTalismansService.Create().UpdateUserTalismanStarAsync(userId, talisman);
                case Technologies technology:
                    return await UserTechnologiesService.Create().UpdateUserTechnologyStarAsync(userId, technology);
                case Titles title:
                    return await UserTitlesService.Create().UpdateUserTitleStarAsync(userId, title);
                case Vehicles vehicle:
                    return await UserVehiclesService.Create().UpdateUserVehicleStarAsync(userId, vehicle);
                case Weapons weapon:
                    return await UserWeaponsService.Create().UpdateUserWeaponStarAsync(userId, weapon);
                case Outfits outfit:
                    return await UserOutfitsService.Create().UpdateUserOutfitStarAsync(userId, outfit);
                default:
                    Debug.LogError($"[StarController] Chưa hỗ trợ nâng sao cho {stat?.GetType().Name}");
                    return null;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError($"[StarController] ExecuteUpgradeStarAsync: {ex.Message}");
            return null;
        }
    }
}