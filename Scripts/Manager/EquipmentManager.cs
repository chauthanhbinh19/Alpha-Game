using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;
using UnityEngine.EventSystems;
using System.Threading.Tasks;

public class EquipmentManager : MonoBehaviour
{
    private GameObject ItemButtonPrefab;
    private GameObject EquipmentMenuPanel;
    private Transform MainPanel;
    // private Transform EquipmentMenuPanel;
    private GameObject ItemsPrefab;
    private GameObject EquipmentPanelPrefab;
    // public Transform content;
    private GameObject MainMenuPanelPrefab;
    private Transform MainMenuContent;
    private GameObject MainMenuShopPanelPrefab;
    private Transform MainMenuShopContent;
    private GameObject MainMenuEnhancementPanelPrefab;
    private Transform MainMenuEnhancementContent;
    private GameObject MainMenuCampaignPanel;
    private GameObject EquipmentsPrefab;
    private GameObject EquipmentShopPrefab;
    private GameObject EquipmentPrefab;
    private Transform PopupPanel;
    private GameObject QuantityPopupPrefab;
    private Transform TempContent;
    private GameObject CampaignPrefab;
    private GameObject CampaignDetailPrefab;
    private GameObject CardsPrefab;
    private GameObject ReceivedNotificationPanelPrefab;
    private GameObject ItemPopupPrefab;
    private PaginationManager PaginationManager;
    private int Offset = 0;
    private int CurrentPage = 1;
    private int TotalPage;
    private int TotalItems;
    private const int PAGE_SIZE = 100;
    private int Count = 1;
    private string Search = "";
    private string Status;
    private string Type;
    private string Rare = AppConstants.Rare.ALL;
    private GameObject CurrentObject;
    public static EquipmentManager Instance { get; private set; }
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
        ItemButtonPrefab = UIManager.Instance.Get("ItemButtonPrefab");
    }
    public async Task CreateEquipmentsButtonAsync(Transform tempEquipmentMenuPanel)
    {
        Texture2D itemBackground = TextureHelper.LoadTexture2DCached(ImageConstants.Badge.BADGE_EQUIPMENT_URL);
        //Equipment menu
        var equipment = EquipmentsService.Create();
        List<string> uniqueTypes = await equipment.GetUniqueEquipmentsTypesAsync();
        if (uniqueTypes.Count > 0)
        {
            for (int i = 0; i < uniqueTypes.Count; i++)
            {
                string subtype = uniqueTypes[i];
                CreateEquipmentButtonUI(subtype, itemBackground, TextureHelper.LoadTexture2DCached($"UI/Button/Equipments/{subtype}"), tempEquipmentMenuPanel);
            }
        }
        FindAnyObjectByType<EquipmentManager>().CreateEquipments(tempEquipmentMenuPanel);
        tempEquipmentMenuPanel.gameObject.AddComponent<StaggeredSlideAnimation>();
    }
    private void CreateEquipmentButtonUI(string itemName, Texture2D itemBackground, Texture2D itemImage, Transform panel)
    {
        // Tạo button từ prefab
        GameObject newButton = Instantiate(ItemButtonPrefab, panel);
        newButton.name = itemName;

        // Gán màu cho itemBackground
        RawImage background = newButton.transform.Find("ItemBackground").GetComponent<RawImage>();
        if (background != null && itemBackground != null)
        {
            background.texture = itemBackground;
        }

        // Gán hình ảnh cho itemImage
        RawImage image = newButton.transform.Find("ItemImage").GetComponent<RawImage>();
        if (image != null && itemImage != null)
        {
            image.texture = itemImage;
        }

        // Gán tên cho itemName
        TextMeshProUGUI nameText = newButton.transform.Find("ItemName").GetComponent<TextMeshProUGUI>();
        if (nameText != null)
        {
            nameText.text = LocalizationManager.Get(itemName.Replace("_", ""));
        }
    }
    public void CreateEquipments(Transform tempEquipmentMenuPanel)
    {
        // type = AppConstants.Type.ALL;
        EquipmentMenuPanel = tempEquipmentMenuPanel.gameObject;
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        ItemsPrefab = UIManager.Instance.Get(PrefabConstants.Component.ITEM_PREFAB);
        MainMenuPanelPrefab = UIManager.Instance.Get(PrefabConstants.General.MAIN_MENU_PANEL_PREFAB);
        MainMenuShopPanelPrefab = UIManager.Instance.Get(PrefabConstants.General.MAIN_MENU_SHOP_PANEL_PREFAB);
        MainMenuEnhancementPanelPrefab = UIManager.Instance.Get(PrefabConstants.General.MAIN_MENU_ENHANCEMENT_PANEL_PREFAB);
        MainMenuCampaignPanel = UIManager.Instance.Get(PrefabConstants.General.MAIN_MENU_CAMPAIGN_PANEL);
        PopupPanel = UIManager.Instance.GetTransform(AppConstants.Transform.POPUP_PANEL);
        QuantityPopupPrefab = UIManager.Instance.Get(PrefabConstants.Shop.QUANTITY_POPUP_PREFAB);
        EquipmentsPrefab = UIManager.Instance.Get("equipmentsPrefab");
        EquipmentShopPrefab = UIManager.Instance.Get(PrefabConstants.Equipment.EQUIPMENT_SHOP_PREFAB);
        EquipmentPrefab = UIManager.Instance.Get(PrefabConstants.Equipment.EQUIPMENT_PREFAB);
        // EquipmentMenuPanel = UIManager.Instance.GetTransform("equipmentMenuPanel");
        EquipmentPanelPrefab = UIManager.Instance.Get(PrefabConstants.Equipment.EQUIPMENT_PANEL_PREFAB);
        CampaignPrefab = UIManager.Instance.Get("CampaignPrefab");
        CampaignDetailPrefab = UIManager.Instance.Get("CampaignDetailPrefab");
        CardsPrefab = UIManager.Instance.Get("CardsPrefab");
        ReceivedNotificationPanelPrefab = UIManager.Instance.Get("ReceivedNotificationPanelPrefab");
        ItemPopupPrefab = UIManager.Instance.Get("ItemPopupPrefab");

        MainMenuContent = MainMenuPanelPrefab.transform.Find("DictionaryCards/Scroll View/Viewport/MainMenuContentPanel").GetComponent<Transform>();
        MainMenuShopContent = MainMenuShopPanelPrefab.transform.Find("DictionaryCards/Scroll View/Viewport/Content").GetComponent<Transform>();
        MainMenuEnhancementContent = MainMenuEnhancementPanelPrefab.transform.Find("DictionaryCards/Scroll View/Viewport/MainMenuEnhancementContentPanel").GetComponent<Transform>();
        // Lấy tất cả các button con trong equipmentMenuPanel
        Button[] buttons = EquipmentMenuPanel.GetComponentsInChildren<Button>();
        foreach (Button button in buttons)
        {
            string buttonName = button.name; // Lưu lại giá trị cục bộ để tránh lỗi closure
            int localCount = Count;
            button.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                OnButtonClick(buttonName, localCount);
            });
            Count = Count + 1;
        }
    }
    public void OnButtonClick(string type, int count)
    {
        GameObject equipmentObject = Instantiate(EquipmentPanelPrefab, MainPanel);

        TextMeshProUGUI Title = equipmentObject.transform.Find("Title").GetComponent<TextMeshProUGUI>();
        Title.text = LocalizationManager.Get(type);

        RawImage Image = equipmentObject.transform.Find("Background").GetComponent<RawImage>();
        string image = "Background_V1_" + count;
        Texture texture = TextureHelper.LoadTextureCached($"UI/Background1/{image}");
        Image.texture = texture;
        Button closeButton = equipmentObject.transform.Find("CloseButton").GetComponent<Button>();
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            OnClose();
        });
        Button homeButton = equipmentObject.transform.Find("HomeButton").GetComponent<Button>();
        homeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Close(MainPanel);
        });

        Transform gridLayout = equipmentObject.transform.Find("GridLayout");
        if (gridLayout != null)
        {
            Button bagButton = gridLayout.transform.Find("Bag").GetComponent<Button>();
            bagButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                Type = type;
                Status = "BAG";
                await GetBagAsync(type);
            });
            Button shopButton = gridLayout.transform.Find("Shop").GetComponent<Button>();
            shopButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                Type = type;
                Status = "SHOP";
                await GetShopAsync(type);
            });
            Button enhancementButton = gridLayout.transform.Find("Enhancement").GetComponent<Button>();
            enhancementButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                Type = type;
                await GetEnhancementAsync(type);
            });
            Button missionButton = gridLayout.transform.Find("Mission").GetComponent<Button>();
            Button campaignButton = gridLayout.transform.Find("Campaign").GetComponent<Button>();
            campaignButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                // await GetCampaignAsync(type);
            });
        }
        gridLayout.gameObject.AddComponent<SlideTopToBottomAnimation>();
    }
    public void Close(Transform content)
    {
        Count = 1;
        foreach (Transform child in content)
        {
            Destroy(child.gameObject);
        }
    }
    public void OnClose()
    {
        // equipmentsPrefab.SetActive(false);
        foreach (Transform child in MainPanel)
        {
            Destroy(child.gameObject);
        }
    }
    public void ClosePanel(Transform content, GameObject panel)
    {
        Close(content);
        Offset = 0;
        CurrentPage = 1;
        panel.SetActive(false);
    }
    private void CreateEquipmentsBag(List<Equipments> equipments, string type)
    {
        foreach (var equipment in equipments)
        {
            GameObject equipmentObject = Instantiate(EquipmentPrefab, TempContent);

            TextMeshProUGUI titleText = equipmentObject.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();
            titleText.text = equipment.Name.Replace("_", " ");

            TextMeshProUGUI powerText = equipmentObject.transform.Find("PowerText").GetComponent<TextMeshProUGUI>();
            powerText.text = equipment.Power.ToString();

            RawImage backgroundImage = equipmentObject.transform.Find("Background").GetComponent<RawImage>();
            Texture backgroundTexture = TextureHelper.LoadTextureCached($"{EquipmentHelper.BackgroundImageForEquipment(type)}");
            backgroundImage.texture = backgroundTexture;

            RawImage image = equipmentObject.transform.Find("MainImage").GetComponent<RawImage>();
            Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(equipment.Image)}");
            image.texture = texture;
            // cardImage.SetNativeSize();
            // cardImage.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);

            RawImage borderImage = equipmentObject.transform.Find("FrameImage").GetComponent<RawImage>();
            Texture frameTexture = TextureHelper.LoadTextureCached($"{EquipmentHelper.FrameImageForEquipment(type)}");
            borderImage.texture = frameTexture;
            // Lấy EventTrigger của RawImage
            EventTrigger eventTrigger = borderImage.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = borderImage.gameObject.AddComponent<EventTrigger>(); // Nếu chưa có thì thêm EventTrigger
            }

            // Gán sự kiện click
            // ButtonEvent.Instance.AddClickListener(eventTrigger, () => FindObjectOfType<MainMenuDetailsManager>().PopupDetails(equipment, MainPanel));
            // Thêm sự kiện Scroll để chuyển tiếp sự kiện cuộn
            EventTrigger.Entry scrollEntry = new EventTrigger.Entry { eventID = EventTriggerType.Scroll };
            scrollEntry.callback.AddListener((eventData) =>
            {
                var scrollRect = TempContent.GetComponentInParent<ScrollRect>();
                if (scrollRect != null)
                {
                    scrollRect.OnScroll((PointerEventData)eventData);
                }
            });
            eventTrigger.triggers.Add(scrollEntry);

            RawImage rareImage = equipmentObject.transform.Find("Rare").GetComponent<RawImage>();
            Texture rareTexture = TextureHelper.LoadTextureCached($"UI/UI/{equipment.Rarity}");
            rareImage.texture = rareTexture;
        }
        TempContent.gameObject.AddComponent<StaggeredSlideAnimation>();
    }
    private void CreateEquipmentsShop(List<Equipments> equipments, string type)
    {
        foreach (var equipment in equipments)
        {
            GameObject equipmentObject = Instantiate(EquipmentShopPrefab, TempContent);

            TextMeshProUGUI titleText = equipmentObject.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            titleText.text = equipment.Name.Replace("_", " ");

            RawImage image = equipmentObject.transform.Find("Image").GetComponent<RawImage>();
            Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(equipment.Image)}");
            image.texture = texture;
            // RawImage rareImage = equipmentObject.transform.Find("Rare").GetComponent<RawImage>();
            // Texture rareTexture = TextureHelper.LoadTextureCached($"UI/UI/{equipment.rare}");
            // rareImage.texture = rareTexture;

            RawImage currencyImage = equipmentObject.transform.Find("CurrencyImage").GetComponent<RawImage>();
            Texture currencyTexture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(equipment.CurrencyImage)}");
            currencyImage.texture = currencyTexture;

            TextMeshProUGUI currencyTitleText = equipmentObject.transform.Find("CurrencyText").GetComponent<TextMeshProUGUI>();
            currencyTitleText.text = equipment.Price.ToString().Replace("_", " ");

            Button buyButton = equipmentObject.transform.Find("Buy").GetComponent<Button>();
            TextMeshProUGUI buttonText = buyButton.GetComponentInChildren<TextMeshProUGUI>();
            buttonText.text = LocalizationManager.Get(AppDisplayConstants.Title.BUY);
            buyButton.onClick.AddListener(async () =>
            {
                await GetQuantityAsync(type, equipment);
            });
        }
        // GridLayoutGroup gridLayout = MainMenuContent.GetComponent<GridLayoutGroup>();
        // if (gridLayout != null)
        // {
        //     gridLayout.cellSize = new Vector2(110, 130);
        // }
        TempContent.gameObject.AddComponent<StaggeredSlideAnimation>();
    }
    private void CreateEquipmentsEnhancement(List<Equipments> equipments)
    {
        foreach (var equipment in equipments)
        {
            GameObject equipmentObject = Instantiate(EquipmentsPrefab, MainMenuEnhancementContent);

            Text titleText = equipmentObject.transform.Find("Title").GetComponent<Text>();
            titleText.text = equipment.Name.Replace("_", " ");

            RawImage image = equipmentObject.transform.Find("Image").GetComponent<RawImage>();
            Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(equipment.Image)}");
            image.texture = texture;
            // cardImage.SetNativeSize();
            // cardImage.transform.localScale = new Vector3(0.35f, 0.35f, 0.35f);

            RawImage rareImage = equipmentObject.transform.Find("Rare").GetComponent<RawImage>();
            Texture rareTexture = TextureHelper.LoadTextureCached($"UI/UI/{equipment.Rarity}");
            rareImage.texture = rareTexture;
        }
        GridLayoutGroup gridLayout = MainMenuContent.GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.cellSize = new Vector2(110, 130);
        }
    }
    private void CreateEquipmentsCampaign(Campaigns campaigns)
    {
        float xOffset = -650; // Khoảng cách cố định giữa các equipmentObject trên trục X
        float yAmplitude = 100; // Biên độ dao động trên trục Y
        float yFrequency = Mathf.PI / 6; // Tần số dao động trên trục Y

        int index = 0; // Dùng để tính toán vị trí dựa trên chỉ s
        foreach (var campaignDetail in campaigns.CampaignDetails)
        {
            GameObject equipmentObject = Instantiate(CampaignPrefab, TempContent);

            TextMeshProUGUI titleText = equipmentObject.transform.Find("NameText").GetComponent<TextMeshProUGUI>();
            titleText.text = campaignDetail.Name.Replace("_", " ");

            // RawImage Image = equipmentObject.transform.Find("Image").GetComponent<RawImage>();
            // string fileNameWithoutExtension = equipment.image.Replace(".png", "");
            // fileNameWithoutExtension = fileNameWithoutExtension.Replace(".jpg", "");
            // Texture texture = TextureHelper.LoadTextureCached($"{fileNameWithoutExtension}");
            // Image.texture = texture;
            // Tính toán vị trí cho equipmentObject
            RectTransform equipmentRect = equipmentObject.GetComponent<RectTransform>();
            float x = xOffset + 140 * index; // Khoảng cách cố định giữa các equipmentObject trên trục X
            float y = Mathf.Sin(index * yFrequency) * yAmplitude; // Dao động theo hàm sin trên trục Y
            equipmentRect.anchoredPosition = new Vector2(x, y);

            if (campaignDetail.Equals("available"))
            {
                Transform starGroup = equipmentObject.transform.Find("StarGroup");
                Texture texture = TextureHelper.LoadTextureCached("UI/UI/BlueStar");

                // Xóa các ngôi sao hiện có trong StarGroup để tránh trùng lặp
                foreach (Transform child in starGroup)
                {
                    GameObject.Destroy(child.gameObject);
                }

                // Tạo các ngôi sao dựa trên số lượng sao
                int starCount = campaignDetail.Stars; // Số lượng sao, ví dụ: 1, 2, ..., 5
                for (int i = 0; i < starCount; i++)
                {
                    GameObject star = new GameObject("Star"); // Tạo đối tượng GameObject mới
                    star.transform.SetParent(starGroup, false); // Đặt làm con của StarGroup

                    RawImage rawImage = star.AddComponent<RawImage>(); // Thêm RawImage
                    rawImage.texture = texture; // Gán texture ngôi sao
                    rawImage.rectTransform.sizeDelta = new Vector2(50, 50); // Kích thước ngôi sao
                    rawImage.rectTransform.anchoredPosition = new Vector2(i * 60, 0); // Vị trí sao (cách đều nhau)
                }
            }
            RawImage FlagImage = equipmentObject.transform.Find("FlagImage").GetComponent<RawImage>();
            // Lấy EventTrigger của RawImage
            EventTrigger eventTrigger = FlagImage.gameObject.GetComponent<EventTrigger>();
            if (eventTrigger == null)
            {
                eventTrigger = FlagImage.gameObject.AddComponent<EventTrigger>(); // Nếu chưa có thì thêm EventTrigger
            }
            // Gán sự kiện click
            ButtonEvent.Instance.AddClickListener(eventTrigger, () => PopupCampaignDetail(campaignDetail));
            index++; // Tăng chỉ số cho lần lặp tiếp theo
        }
        // GridLayoutGroup gridLayout = tempContent.GetComponent<GridLayoutGroup>();
        // if (gridLayout != null)
        // {
        //     gridLayout.cellSize = new Vector2(110, 130);
        // }
    }
    public async Task GetBagAsync(string type)
    {
        CurrentObject = Instantiate(MainMenuPanelPrefab, MainPanel);
        int totalRecord = 0;
        var userEquipmentsService = UserEquipmentsService.Create();
        List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, type, PAGE_SIZE, Offset, Rare);
        TempContent = CurrentObject.transform.Find("DictionaryCards/Scroll View/Viewport/MainMenuContentPanel");
        CreateEquipmentsBag(equipments, type);

        totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, type, Rare);
        TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);

        Transform DictionaryPanel = CurrentObject.transform.Find("DictionaryCards");
        if (DictionaryPanel != null)
        {
            Text titleText = DictionaryPanel.transform.Find("Title").GetComponent<Text>();
            titleText.text = LocalizationManager.Get("bag");
            Transform content = DictionaryPanel.Find("Scroll View/Viewport/MainMenuContentPanel");
            Button closeButton = DictionaryPanel.transform.Find("CloseButton").GetComponent<Button>();
            closeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                Offset = 0;
                CurrentPage = 1;
                Destroy(CurrentObject);
            });
            Button homeButton = DictionaryPanel.transform.Find("HomeButton").GetComponent<Button>();
            homeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                Close(MainPanel);
            });

            GridLayoutGroup gridLayout = content.GetComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(200, 300);
        }

        Transform button = CurrentObject.transform.Find("Pagination");
        if (button != null)
        {
            Transform content = DictionaryPanel.Find("Scroll View/Viewport/MainMenuContentPanel");
            TextMeshProUGUI pageText = button.transform.Find("Page").GetComponent<TextMeshProUGUI>();
            pageText.text = CurrentPage.ToString() + "/" + TotalPage.ToString();
            Button nextButton = button.transform.Find("Next").GetComponent<Button>();
            nextButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                _ = ChangeNextPageAsync(1, pageText, content, type);
            });
            Button previousButton = button.transform.Find("Previous").GetComponent<Button>();
            previousButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
                _ = ChangePreviousPageAsync(1, pageText, content, type);
            });
        }

    }
    public async Task GetShopAsync(string type)
    {
        CurrentObject = Instantiate(MainMenuShopPanelPrefab, MainPanel);
        int totalRecord = 0;
        var equipmentsService = EquipmentsService.Create();
        List<Equipments> equipments = await equipmentsService.GetEquipmentsWithCurrencyAsync(type, PAGE_SIZE, Offset);
        TempContent = CurrentObject.transform.Find("DictionaryCards/Scroll View/Viewport/Content");
        CreateEquipmentsShop(equipments, type);

        totalRecord = await equipmentsService.GetEquipmentsCountAsync(Search, type, Rare);
        TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);

        Transform DictionaryPanel = CurrentObject.transform.Find("DictionaryCards");
        if (DictionaryPanel != null)
        {
            TextMeshProUGUI titleText = DictionaryPanel.transform.Find("Title").GetComponent<TextMeshProUGUI>();
            titleText.text = LocalizationManager.Get(AppDisplayConstants.Title.SHOP);
            Transform content = DictionaryPanel.Find("Scroll View/Viewport/Content");
            Button closeButton = DictionaryPanel.transform.Find("CloseButton").GetComponent<Button>();
            closeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                Offset = 0;
                CurrentPage = 1;
                Destroy(CurrentObject);
            });
            Button homeButton = DictionaryPanel.transform.Find("HomeButton").GetComponent<Button>();
            homeButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                Close(MainPanel);
            });
        }

        PaginationManager = CurrentObject.transform.Find("PaginationPanelPrefab").GetComponent<PaginationManager>();
        await LoadCurrentPageAsync();

        Transform CurrencyPanel = CurrentObject.transform.Find("DictionaryCards/Currency");
        await FindObjectOfType<CurrenciesManager>().GetEquipmentsCurrencyAsync(type, CurrencyPanel);
    }
    public async Task GetEnhancementAsync(string type)
    {
        CurrentObject = Instantiate(MainMenuEnhancementPanelPrefab, MainPanel);
        int totalRecord = 0;
        var userEquipmentsService = UserEquipmentsService.Create();
        List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, type, PAGE_SIZE, Offset, Rare);
        TempContent = CurrentObject.transform.Find("DictionaryCards/Scroll View/Viewport/MainMenuEnhancementContentPanel");
        CreateEquipmentsEnhancement(equipments);

        totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, type, Rare);
        TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);

        Transform DictionaryPanel = CurrentObject.transform.Find("DictionaryCards");
        if (DictionaryPanel != null)
        {
            Text titleText = DictionaryPanel.transform.Find("Title").GetComponent<Text>();
            titleText.text = LocalizationManager.Get("enhancement");
            Transform content = DictionaryPanel.Find("Scroll View/Viewport/MainMenuEnhancementContentPanel");
            Button closeButton = DictionaryPanel.transform.Find("CloseButton").GetComponent<Button>();
            closeButton.onClick.AddListener(() => Destroy(CurrentObject));
            Button homeButton = DictionaryPanel.transform.Find("HomeButton").GetComponent<Button>();
            homeButton.onClick.AddListener(() => Close(MainPanel));
        }

        Transform button = CurrentObject.transform.Find("Pagination");
        if (button != null)
        {
            Transform content = DictionaryPanel.Find("Scroll View/Viewport/MainMenuEnhancementContentPanel");
            TextMeshProUGUI pageText = button.transform.Find("Page").GetComponent<TextMeshProUGUI>();
            pageText.text = CurrentPage.ToString() + "/" + TotalPage.ToString();
            Button nextButton = button.transform.Find("Next").GetComponent<Button>();
            nextButton.onClick.AddListener(() => _ = ChangeNextPageAsync(3, pageText, content, type));
            Button previousButton = button.transform.Find("Previous").GetComponent<Button>();
            previousButton.onClick.AddListener(() => _ = ChangePreviousPageAsync(3, pageText, content, type));
        }
    }
    // public async Task GetCampaignAsync(string type)
    // {
    //     currentObject = Instantiate(MainMenuCampaignPanel, MainPanel);
    //     // int totalRecord = 0;
    //     UserCampaign userCampaign = new UserCampaign();
    //     Campaigns userCampaigns = userCampaign.GetCampaignsForUser("Chapter 1", type);
    //     tempContent = currentObject.transform.Find("DictionaryCards/CampaignGroup");
    //     CreateEquipmentsCampaign(userCampaigns);

    //     // totalRecord = equipmentsManager.GetUserEquipmentsCount(type);
    //     // totalPage = CalculateTotalPages(totalRecord, pageSize);

    //     Transform DictionaryPanel = currentObject.transform.Find("DictionaryCards");
    //     if (DictionaryPanel != null)
    //     {
    //         Text Title = DictionaryPanel.transform.Find("Title").GetComponent<Text>();
    //         Title.text = LocalizationManager.Get("campaign");
    //         TextMeshProUGUI chapter = DictionaryPanel.transform.Find("CampaignTitleText").GetComponent<TextMeshProUGUI>();
    //         chapter.text = userCampaigns.Chapter.Replace("_", " ");
    //         Transform content = DictionaryPanel.Find("Scroll View/Viewport/MainMenuCampaignContentPanel");
    //         Button CloseButton = DictionaryPanel.transform.Find("CloseButton").GetComponent<Button>();
    //         CloseButton.onClick.AddListener(() => Destroy(currentObject));
    //         Button HomeButton = DictionaryPanel.transform.Find("HomeButton").GetComponent<Button>();
    //         HomeButton.onClick.AddListener(() => Close(MainPanel));
    //     }

    //     // Transform button = MainMenuShopPanel.transform.Find("Pagination");
    //     // if (button != null)
    //     // {
    //     //     Transform content = DictionaryPanel.Find("Scroll View/Viewport/Content");
    //     //     Text PageText = button.transform.Find("Page").GetComponent<Text>();
    //     //     PageText.text = currentPage.ToString() + "/" + totalPage.ToString();
    //     //     Button NextButton = button.transform.Find("Next").GetComponent<Button>();
    //     //     NextButton.onClick.AddListener(() => ChangeNextPage(3, PageText, content,type));
    //     //     Button PreviousButton = button.transform.Find("Previous").GetComponent<Button>();
    //     //     PreviousButton.onClick.AddListener(() => ChangePreviousPage(3, PageText, content,type));
    //     // }
    //     Transform CurrencyPanel = currentObject.transform.Find("DictionaryCards/Currency");
    //     var currencyService = UserCurrencyService.Create();
    //     List<Currencies> currencies = new List<Currencies>();
    //     currencies = await currencyService.GetUserCurrencyAsync(UserSession.CurrentUserId);
    //     FindObjectOfType<CurrenciesManager>().GetMainCurrency(currencies, CurrencyPanel);
    // }
    public async Task LoadCurrentPageAsync()
    {
        int totalRecord = 0;
        if (Status.Equals("BAG"))
        {
            var userEquipmentsService = UserEquipmentsService.Create();
            totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, Type, Rare);
            List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, Type, PAGE_SIZE, Offset, Rare);
            CreateEquipmentsBag(equipments, Type);
        }
        else if (Status.Equals("SHOP"))
        {
            var equipmentsService = EquipmentsService.Create();
            totalRecord = await equipmentsService.GetEquipmentsCountAsync(Search, Type, Rare);
            List<Equipments> equipments = await equipmentsService.GetEquipmentsWithCurrencyAsync(Type, PAGE_SIZE, Offset);
            CreateEquipmentsShop(equipments, Type);
        }

        TotalItems = totalRecord;

        if (PaginationManager != null)
        {
            // Tạm thời gỡ sự kiện để việc Init không kích hoạt ngược lại hàm Load lần nữa
            PaginationManager.OnPageChanged -= OnPageSelected;

            // Vẽ lại dải nút số dựa trên TotalItems mới sau khi đã Lọc/Search
            // Luôn ép về Trang 1 vì mỗi lần Search/Filter là tính lại từ đầu
            PaginationManager.InitPagination(TotalItems, PAGE_SIZE, CurrentPage);

            // Đăng ký lại sự kiện sau khi Init đã hoàn tất sạch sẽ
            PaginationManager.OnPageChanged += OnPageSelected;
        }
    }
    public async Task ChangeNextPageAsync(int status, TextMeshProUGUI PageText, Transform content, string subType)
    {
        if (CurrentPage < TotalPage)
        {
            Close(content);
            int totalRecord = 0;

            if (status == 1)
            {
                var userEquipmentsService = UserEquipmentsService.Create();
                totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage + 1;
                Offset = Offset + PAGE_SIZE;
                List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, subType, PAGE_SIZE, Offset, Rare);
                CreateEquipmentsBag(equipments, subType);
            }
            else if (status == 2)
            {
                var equipmentsService = EquipmentsService.Create();
                totalRecord = await equipmentsService.GetEquipmentsCountAsync(Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage + 1;
                Offset = Offset + PAGE_SIZE;
                List<Equipments> equipments = await equipmentsService.GetEquipmentsWithCurrencyAsync(subType, PAGE_SIZE, Offset);
                CreateEquipmentsShop(equipments, subType);
            }
            else if (status == 3)
            {
                var userEquipmentsService = UserEquipmentsService.Create();
                totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage + 1;
                Offset = Offset + PAGE_SIZE;
                List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, subType, PAGE_SIZE, Offset, Rare);
                CreateEquipmentsEnhancement(equipments);
            }

            PageText.text = CurrentPage.ToString() + "/" + TotalPage.ToString();

        }
    }
    public async Task ChangePreviousPageAsync(int status, TextMeshProUGUI PageText, Transform content, string subType)
    {
        if (CurrentPage > 1)
        {
            Close(content);
            int totalRecord = 0;

            if (status == 1)
            {
                var userEquipmentsService = UserEquipmentsService.Create();
                totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage - 1;
                Offset = Offset - PAGE_SIZE;
                List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, subType, PAGE_SIZE, Offset, Rare);
                CreateEquipmentsBag(equipments, subType);
            }
            else if (status == 2)
            {
                var equipmentsService = EquipmentsService.Create();
                totalRecord = await equipmentsService.GetEquipmentsCountAsync(Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage - 1;
                Offset = Offset - PAGE_SIZE;
                List<Equipments> equipments = await equipmentsService.GetEquipmentsWithCurrencyAsync(subType, PAGE_SIZE, Offset);
                CreateEquipmentsShop(equipments, subType);
            }
            else if (status == 3)
            {
                var userEquipmentsService = UserEquipmentsService.Create();
                totalRecord = await userEquipmentsService.GetUserEquipmentsCountAsync(UserSession.CurrentUserId, Search, subType, Rare);
                TotalPage = PageHelper.CalculateTotalPages(totalRecord, PAGE_SIZE);
                CurrentPage = CurrentPage - 1;
                Offset = Offset - PAGE_SIZE;
                List<Equipments> equipments = await userEquipmentsService.GetUserEquipmentsAsync(UserSession.CurrentUserId, Search, subType, PAGE_SIZE, Offset, Rare);
                CreateEquipmentsShop(equipments, subType);
            }

            PageText.text = CurrentPage.ToString() + "/" + TotalPage.ToString();

        }
    }
    public async Task GetQuantityAsync(string type, Equipments equipments)
    {
        GameObject quantityObject = Instantiate(QuantityPopupPrefab, PopupPanel);

        Button increaseButton = quantityObject.transform.Find("IncreaseButton").GetComponent<Button>();
        Button decreaseButton = quantityObject.transform.Find("DecreaseButton").GetComponent<Button>();
        Button increase10Button = quantityObject.transform.Find("Increase10Button").GetComponent<Button>();
        Button decrease10Button = quantityObject.transform.Find("Decrease10Button").GetComponent<Button>();
        Button maxButton = quantityObject.transform.Find("MaxButton").GetComponent<Button>();
        Button minButton = quantityObject.transform.Find("MinButton").GetComponent<Button>();
        Button closeButton = quantityObject.transform.Find("CloseButton").GetComponent<Button>();
        Button confirmButton = quantityObject.transform.Find("Buy").GetComponent<Button>();
        TextMeshProUGUI quantityText = quantityObject.transform.Find("QuantityText").GetComponent<TextMeshProUGUI>();
        RawImage currencyImage = quantityObject.transform.Find("Price/CurrencyImage").GetComponent<RawImage>();
        TextMeshProUGUI priceText = quantityObject.transform.Find("Price/PriceText").GetComponent<TextMeshProUGUI>();
        RawImage equipmentImage = quantityObject.transform.Find("Image").GetComponent<RawImage>();

        var userEquipmentsService = UserEquipmentsService.Create();
        var equipmentsGalleryService = EquipmentsGalleryService.Create();
        var userCurrencyService = UserCurrenciesService.Create();
        Currencies currency = await userCurrencyService.GetUserEquipmentsPriceAsync(type, equipments.Id);
        string fileNameWithoutExtension = ImageHelper.RemoveImageExtension(currency.Image); ;
        Texture currencyTexture = TextureHelper.LoadTextureCached($"{fileNameWithoutExtension}");
        currencyImage.texture = currencyTexture;

        fileNameWithoutExtension = ImageHelper.RemoveImageExtension(equipments.Image);
        Texture equipmentTexture = TextureHelper.LoadTextureCached($"{fileNameWithoutExtension}");
        equipmentImage.texture = equipmentTexture;

        currency = await userCurrencyService.GetEquipmentsPriceAsync(type, equipments.Id);
        priceText.text = currency.Quantity.ToString();
        double originPrice = currency.Quantity;
        increaseButton.onClick.AddListener(() =>
        {
            int currentQuantity = int.Parse(quantityText.text);
            double price = double.Parse(priceText.text);
            currentQuantity++;
            price = originPrice * currentQuantity;
            quantityText.text = currentQuantity.ToString();
            priceText.text = price.ToString();
        });
        decreaseButton.onClick.AddListener(() =>
        {
            int currentQuantity = int.Parse(quantityText.text);
            double price = double.Parse(priceText.text);
            if (currentQuantity > 1)
            {
                currentQuantity--;
                price = originPrice * currentQuantity;
                quantityText.text = currentQuantity.ToString();
                priceText.text = price.ToString();
            }
        });
        increase10Button.onClick.AddListener(() =>
        {
            int currentQuantity = int.Parse(quantityText.text);
            double price = double.Parse(priceText.text);
            currentQuantity = currentQuantity + 10;
            price = originPrice * currentQuantity;
            quantityText.text = currentQuantity.ToString();
            priceText.text = price.ToString();
        });
        decrease10Button.onClick.AddListener(() =>
        {
            int currentQuantity = int.Parse(quantityText.text);
            double price = double.Parse(priceText.text);
            if (currentQuantity > 10)
            {
                currentQuantity = currentQuantity - 10;
                price = originPrice * currentQuantity;
                quantityText.text = currentQuantity.ToString();
                priceText.text = price.ToString();
            }
        });
        maxButton.onClick.AddListener(async () =>
        {
            var userCurrencyService = UserCurrenciesService.Create();
            List<Currencies> userCurrency = await userCurrencyService.GetEquipmentsCurrencyAsync(type);
            Currencies equipmentPrice = await userCurrencyService.GetEquipmentsPriceAsync(type, equipments.Id);
            double price = double.Parse(priceText.text);
            foreach (var user in userCurrency)
            {
                if (user.Id == equipmentPrice.Id)
                {
                    int max = (int)(user.Quantity / equipmentPrice.Quantity);
                    price = originPrice * max;
                    quantityText.text = max.ToString();
                    priceText.text = price.ToString();
                    break;
                }
            }
        });
        minButton.onClick.AddListener(() =>
        {
            quantityText.text = "1";
            double price = double.Parse(priceText.text);
            price = originPrice * 1;
            priceText.text = price.ToString();
        });
        closeButton.onClick.AddListener(() => Close(PopupPanel));
        confirmButton.onClick.AddListener(async () =>
        {
            int quantity = int.Parse(quantityText.text);
            double totalCost = originPrice * quantity;

            List<Currencies> userCurrency = await userCurrencyService.GetEquipmentsCurrencyAsync(type);
            bool hasEnough = false;
            foreach (var uc in userCurrency)
            {
                if (uc.Id == currency.Id && uc.Quantity >= totalCost)
                {
                    hasEnough = true;
                    break;
                }
            }

            if (!hasEnough)
            {
                NotificationManager.Instance.ShowErrorNotification("Not enough currency!");
                return;
            }

            equipments.Quantity = equipments.Quantity + quantity;

            var result = await userEquipmentsService.InsertOrUpdateUserEquipmentAsync(UserSession.CurrentUserId, equipments);
            if (result.Data || result.OperationType != DatabaseOperationType.None || result.OperationType != DatabaseOperationType.Failed)
            {
                await UserEquipmentsService.Create().UpdateUserCurrencyAsync(UserSession.CurrentUserId, currency.Id, totalCost);
                Transform CurrencyPanel = CurrentObject.transform.Find("DictionaryCards/Currency");
                Close(CurrencyPanel);
                await FindObjectOfType<CurrenciesManager>().GetEquipmentsCurrencyAsync(type, CurrencyPanel);
                Close(PopupPanel);
                // FindObjectOfType<NotificationManager>().ShowNotification("Purchase Successful!");
                GameObject receivedNotificationObject = Instantiate(ReceivedNotificationPanelPrefab, PopupPanel);

                Transform itemContent = receivedNotificationObject.transform.Find("Scroll View/Viewport/Content");
                GameObject itemObject = Instantiate(ItemPopupPrefab, itemContent);

                TextMeshProUGUI messageText = receivedNotificationObject.transform.Find("MessageText").GetComponent<TextMeshProUGUI>();

                if (result.OperationType == DatabaseOperationType.Inserted)
                {
                    messageText.text = LocalizationManager.Get(MessageConstants.INSERT_ITEM_INTO_INVENTORY);
                }
                else
                {
                    messageText.text = LocalizationManager.Get(MessageConstants.UPDATE_ITEM_QUANTITY_IN_INVENTORY);
                }

                Button closeButton = receivedNotificationObject.transform.Find("CloseButton").GetComponent<Button>();

                closeButton.onClick.AddListener(() =>
                {
                    Destroy(receivedNotificationObject);
                });

                RawImage eImage = itemObject.transform.Find("ItemImage").GetComponent<RawImage>();
                fileNameWithoutExtension = ImageHelper.RemoveImageExtension(equipments.Image);
                Texture equipmentTexture = TextureHelper.LoadTextureCached($"{fileNameWithoutExtension}");
                eImage.texture = equipmentTexture;

                TextMeshProUGUI eQuantity = itemObject.transform.Find("Quantity").GetComponent<TextMeshProUGUI>();
                eQuantity.text = quantity.ToString();
            }
            else
            {
                GameObject receivedNotificationObject = Instantiate(ReceivedNotificationPanelPrefab, PopupPanel);
                TextMeshProUGUI messageText = receivedNotificationObject.transform.Find("MessageText").GetComponent<TextMeshProUGUI>();
                messageText.text = LocalizationManager.Get(MessageConstants.PURCHASE_FAILED);
            }
        });
    }
    private void OnPageSelected(int pageNumber)
    {
        CurrentPage = pageNumber;
        Offset = (CurrentPage - 1) * PAGE_SIZE;
        _ = LoadCurrentPageAsync();
    }

    private void OnDestroy()
    {
        // Luôn luôn hủy đăng ký sự kiện khi Object bị xóa để tránh lỗi bộ nhớ
        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged -= OnPageSelected;
        }
    }
    public void PopupCampaignDetail(CampaignDetail campaignDetail)
    {
        GameObject popupObject = Instantiate(CampaignDetailPrefab, MainPanel);
        Transform itemsGroup = popupObject.transform.Find("ItemsGroup/Scroll View/Viewport/Content");
        Transform enemyGroup = popupObject.transform.Find("EnemyGroup/Scroll View/Viewport/Content");
        Transform currencyGroup = popupObject.transform.Find("CurrencyGroup");
        Transform starsGroup = popupObject.transform.Find("StarsGroup");
        Button closeButton = popupObject.transform.Find("CloseButton").GetComponent<Button>();
        Button startButton = popupObject.transform.Find("StartButton").GetComponent<Button>();
        TextMeshProUGUI titleText = popupObject.transform.Find("TitleText").GetComponent<TextMeshProUGUI>();

        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);
            Destroy(popupObject);
        });
        titleText.text = campaignDetail.Name;
        foreach (CampaignReward campaignReward in campaignDetail.CampaignRewards)
        {
            GameObject itemObject = Instantiate(ItemsPrefab, itemsGroup);
            Text itemTitleText = itemObject.transform.Find("ItemName").GetComponent<Text>();
            RawImage itemBackground = itemObject.transform.Find("ItemBackground").GetComponent<RawImage>();
            itemTitleText.gameObject.SetActive(false);
            // itemBackground.gameObject.SetActive(false);

            Texture backgroundTexture = TextureHelper.LoadTextureCached("UI/Material_473");
            itemBackground.texture = backgroundTexture;

            RawImage itemImage = itemObject.transform.Find("ItemImage").GetComponent<RawImage>();
            Texture itemTexture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(campaignReward.Items.Image)}");
            itemImage.texture = itemTexture;

            // Chỉnh kích thước RectTransform thành 100x100
            RectTransform rectTransform = itemImage.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 100);
            RectTransform backgroundRectTransform = itemBackground.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(100, 100);
            // Debug.Log(campaignReward.items.image);
        }
        foreach (CampaignDetailCard campaignDetailCardcard in campaignDetail.CampaignDetailCards)
        {
            GameObject cardObject = Instantiate(CardsPrefab, enemyGroup);
            RawImage Image = cardObject.transform.Find("Image").GetComponent<RawImage>();
            Texture texture = TextureHelper.LoadTextureCached($"{ImageHelper.RemoveImageExtension(campaignDetailCardcard.Cards.Image)}");
            Image.texture = texture;
        }
    }
}
