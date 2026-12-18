using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TradingManager : MonoBehaviour
{
    public static TradingManager Instance { get; private set; }

    private const long DEFAULT_MAX_QUANTITY = 1_000_000_000L; // 1 tỷ

    private Transform MainPanel;
    private GameObject TradingPanelPrefab;
    private GameObject TradingButtonPrefab;
    private GameObject ItemPopup3Prefab;
    private GameObject ItemPopup4Prefab;
    private GameObject TradingPopupPanelPrefab;

    private PaginationManager PaginationManager;
    private Transform currentTransform;

    private int Offset = 0;
    private int CurrentPage = 1;
    private int TotalItems;
    private const int PAGE_SIZE = 100;

    private string MainType;
    private TextMeshProUGUI TitleText;
    private string Search = "";
    // private string Type = AppConstants.Type.ALL;
    private string Rare = AppConstants.Rare.ALL;
    private string ObjectType = "";

    // Xác định tra cứu theo 1 item cụ thể (ById) hay theo danh sách phân trang
    private string _activeObjectId = "";
    private bool _isLookupById = false;
    private bool _forceLookupById = false;

    // Trạng thái phiên giao dịch hiện tại (mặc định = 0, max mặc định = 1 tỷ)
    private Tradings _currentTrading;
    private long _tradeMultiplier = 0;
    private long _maxAffordableTrades = DEFAULT_MAX_QUANTITY;

    // Hỗ trợ cả TMP_InputField lẫn TextMeshProUGUI cho ItemUsedQuantityText
    private TMP_InputField _itemUsedQuantityInputField;
    private TextMeshProUGUI _itemUsedQuantityLabel;
    private bool _isSanitizingInput = false;

    // Tổng số lượng đang chọn trên popup hiện tại
    private TextMeshProUGUI _popupTotalQuantityText;

    // Cache các dòng UI ItemPopup3 để cập nhật số lượng, màu Color.red và ActiveBackground
    private readonly List<MaterialRowUI> _requiredRowUIs = new List<MaterialRowUI>();
    private readonly List<MaterialRowUI> _producedRowUIs = new List<MaterialRowUI>();

    // Cache lựa chọn GENERAL theo key của material (VD: "REQ_0_...", "PROD_0_...")
    private string _activeMaterialKey = "";
    private string _activeMaterialId = "";
    private bool _activeMaterialIsRequired = true;
    private double _activeTargetQuantity = 0;
    private readonly Dictionary<string, Dictionary<string, TradingInventoryItemDTO>> _generalSelectionsByKey =
        new Dictionary<string, Dictionary<string, TradingInventoryItemDTO>>();

    // Buffer tạm trong popup trước khi bấm Confirm
    private readonly Dictionary<string, TradingInventoryItemDTO> _popupBuffer =
        new Dictionary<string, TradingInventoryItemDTO>();

    // Hàm bỏ chọn UI của từng item trong popup (dùng cho chế độ chọn 1 món bên Produced)
    private readonly Dictionary<string, Action> _popupItemClearers = new Dictionary<string, Action>();

    private bool _isExecutingTrade = false;

    private sealed class MaterialRowUI
    {
        public string Key;
        public string MaterialId;
        public bool IsRequired;
        public string SelectionType;
        public string ObjectType;
        public string ObjectId;
        public double BaseQuantityPerTrade;
        public double AvailableQuantity;
        public TextMeshProUGUI AvailableQuantityText;
        public TextMeshProUGUI TargetQuantityText;
        public Transform ActiveBackground;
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

    private void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        TradingPanelPrefab = UIManager.Instance.Get(PrefabConstants.Progression.TRADING_PANEL_PREFAB);
        ItemPopup3Prefab = UIManager.Instance.Get(PrefabConstants.Component.ITEM_POPUP_3_PREFAB);
        ItemPopup4Prefab = UIManager.Instance.Get(PrefabConstants.Component.ITEM_POPUP_4_PREFAB);
        TradingPopupPanelPrefab = UIManager.Instance.Get(PrefabConstants.Progression.TRADING_POPUP_PANEL_PREFAB);
    }

    public async Task CreateTradingAsync(string codeName, string tradingType, string objectId = null, string objectType = null, long defaultQuantity = 0)
    {
        _tradeMultiplier = ClampQuantity(defaultQuantity);
        _maxAffordableTrades = DEFAULT_MAX_QUANTITY;
        _generalSelectionsByKey.Clear();
        _requiredRowUIs.Clear();
        _producedRowUIs.Clear();

        _activeObjectId = string.IsNullOrWhiteSpace(objectId) ? string.Empty : objectId.Trim();
        _forceLookupById = !string.IsNullOrWhiteSpace(_activeObjectId);
        _isLookupById = _forceLookupById;
        if (!string.IsNullOrWhiteSpace(objectType))
        {
            ObjectType = objectType.Trim();
        }

        GameObject currentObject = Instantiate(TradingPanelPrefab, MainPanel);
        Transform panelTransform = currentObject.transform;

        Button increaseOneButton = panelTransform.Find("IncreaseOneButton").GetComponent<Button>();
        Button increaseTenButton = panelTransform.Find("IncreaseTenButton").GetComponent<Button>();
        Button increaseMaxButton = panelTransform.Find("IncreaseMaxButton").GetComponent<Button>();
        Button decreaseOneButton = panelTransform.Find("DecreaseOneButton").GetComponent<Button>();
        Button decreaseTenButton = panelTransform.Find("DecreaseTenButton").GetComponent<Button>();
        Button decreaseMaxButton = panelTransform.Find("DecreaseMaxButton").GetComponent<Button>();
        Button confirmButton = panelTransform.Find("ConfirmButton").GetComponent<Button>();
        Button closeButton = panelTransform.Find("CloseButton").GetComponent<Button>();

        Transform qtyObj = FindChildRecursive(panelTransform, "ItemUsedQuantityText");
        _itemUsedQuantityInputField = qtyObj?.GetComponent<TMP_InputField>();
        _itemUsedQuantityLabel = qtyObj?.GetComponent<TextMeshProUGUI>();

        ConfigureQuantityInputField(_itemUsedQuantityInputField);

        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            Destroy(currentObject);
        });

        TextMeshProUGUI titleText = panelTransform.Find("IconText").GetComponent<TextMeshProUGUI>();
        titleText.text = LocalizationManager.Get(AppDisplayConstants.Title.TRADING);

        TextMeshProUGUI titleText2 = panelTransform.Find("TitleText").GetComponent<TextMeshProUGUI>();
        titleText2.text = LocalizationManager.Get(AppDisplayConstants.Title.TRADING);

        Transform leftPanel = panelTransform.Find("Left Scroll View/Viewport/Content");
        Transform rightPanel = panelTransform.Find("Right Scroll View/Viewport/Content");

        _currentTrading = await TradingsService.Create().GetTradingAsync(codeName, tradingType, UserSession.CurrentUserId);
        if (_currentTrading == null)
        {
            Debug.LogError($"Không tìm thấy Trading: {codeName} ({tradingType})");
            return;
        }

        if (_currentTrading.RequiredMaterials != null)
        {
            for (int i = 0; i < _currentTrading.RequiredMaterials.Count; i++)
            {
                var req = _currentTrading.RequiredMaterials[i];
                string key = $"REQ_{i}_{req.Id}";
                CreateItemPopup3TradingUI(leftPanel, key, req, null);
            }
        }

        if (_currentTrading.ProducedMaterials != null)
        {
            for (int i = 0; i < _currentTrading.ProducedMaterials.Count; i++)
            {
                var prod = _currentTrading.ProducedMaterials[i];
                string key = $"PROD_{i}_{prod.Id}";
                CreateItemPopup3TradingUI(rightPanel, key, null, prod);
            }
        }

        RecalculateMaxAffordableTrades();
        SyncMultiplierUI();
        RefreshAllRowUI();

        increaseOneButton.onClick.AddListener(() => ChangeMultiplier(1));
        increaseTenButton.onClick.AddListener(() => ChangeMultiplier(10));
        increaseMaxButton.onClick.AddListener(() => SetMultiplier(_maxAffordableTrades));
        decreaseOneButton.onClick.AddListener(() => ChangeMultiplier(-1));
        decreaseTenButton.onClick.AddListener(() => ChangeMultiplier(-10));
        decreaseMaxButton.onClick.AddListener(() => SetMultiplier(0));

        confirmButton.onClick.AddListener(async () =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            await OnConfirmTradingAsync(confirmButton, currentObject);
        });

        // Nút Reset: xóa các item đã add và đưa số lượt về 0 (prefab cần có child tên "ResetButton")
        Button resetButton = panelTransform.Find("ResetButton")?.GetComponent<Button>();
        if (resetButton != null)
        {
            resetButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                ResetTradingSelections();
            });
        }
    }

    private void ConfigureQuantityInputField(TMP_InputField inputField)
    {
        if (inputField == null) return;

        inputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        inputField.characterLimit = DEFAULT_MAX_QUANTITY.ToString().Length;

        inputField.onValueChanged.RemoveAllListeners();
        inputField.onValueChanged.AddListener(OnTradeQuantityInputChanged);

        inputField.onEndEdit.RemoveAllListeners();
        inputField.onEndEdit.AddListener(OnTradeQuantityInputEndEdit);
    }

    private string ExtractDigitsOnly(string rawValue)
    {
        if (string.IsNullOrEmpty(rawValue)) return string.Empty;

        var sb = new StringBuilder(rawValue.Length);
        foreach (char c in rawValue)
        {
            if (c >= '0' && c <= '9')
            {
                sb.Append(c);
            }
        }
        return sb.ToString();
    }

    private long ParseAndClampInput(string rawValue, out bool needsTextCorrection)
    {
        needsTextCorrection = false;
        string digitsOnly = ExtractDigitsOnly(rawValue);

        if (digitsOnly != (rawValue ?? string.Empty))
        {
            needsTextCorrection = true;
        }

        if (string.IsNullOrEmpty(digitsOnly))
        {
            return 0L;
        }

        if (long.TryParse(digitsOnly, out long parsed))
        {
            long clamped = ClampQuantity(parsed);
            if (clamped != parsed || (digitsOnly.Length > 1 && digitsOnly.StartsWith("0")))
            {
                needsTextCorrection = true;
            }
            return clamped;
        }

        // Trường hợp nhập số vượt quá Int64.MaxValue
        needsTextCorrection = true;
        return DEFAULT_MAX_QUANTITY;
    }

    private long ClampQuantity(long value)
    {
        if (value <= 0) return 0L;
        if (value >= DEFAULT_MAX_QUANTITY) return DEFAULT_MAX_QUANTITY;
        return value;
    }

    private Transform FindChildRecursive(Transform root, string targetName)
    {
        if (root == null) return null;
        if (root.name == targetName) return root;

        foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == targetName)
            {
                return child;
            }
        }
        return null;
    }

    public void CreateItemPopup3TradingUI(
        Transform transform,
        TradingMaterialsRequired tradingMaterialsRequired = null,
        TradingMaterialsProduced tradingMaterialsProduced = null)
    {
        CreateItemPopup3TradingUI(transform, Guid.NewGuid().ToString(), tradingMaterialsRequired, tradingMaterialsProduced);
    }

    private void CreateItemPopup3TradingUI(
        Transform parentTransform,
        string materialKey,
        TradingMaterialsRequired tradingMaterialsRequired,
        TradingMaterialsProduced tradingMaterialsProduced)
    {
        GameObject gameObject = Instantiate(ItemPopup3Prefab, parentTransform);
        Transform requiredTransform = gameObject.transform.Find("Required");
        Transform producedTransform = gameObject.transform.Find("Produced");
        TextMeshProUGUI availableTitleText = gameObject.transform.Find("AvailableTitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI availableQuantityText = gameObject.transform.Find("AvailableQuantityText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI requiredTitleText = gameObject.transform.Find("Required/RequiredTitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI requiredQuantityText = gameObject.transform.Find("Required/RequiredQuantityText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI producedTitleText = gameObject.transform.Find("Produced/ProducedTitleText").GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI producedQuantityText = gameObject.transform.Find("Produced/ProducedQuantityText").GetComponent<TextMeshProUGUI>();
        RawImage cimage = gameObject.transform.Find("Image").GetComponent<RawImage>();
        Transform generalTransform = gameObject.transform.Find("GeneralGroup");
        Button addButton = gameObject.transform.Find("GeneralGroup/AddButton").GetComponent<Button>();
        Transform activeBackground = FindChildRecursive(gameObject.transform, "ActiveBackground");

        if (activeBackground != null)
        {
            activeBackground.gameObject.SetActive(false);
        }

        availableTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.AVAILABLE);
        requiredTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.REQUIRED);
        producedTitleText.text = LocalizationManager.Get(AppDisplayConstants.Title.PRODUCED);

        if (tradingMaterialsRequired != null && tradingMaterialsProduced == null)
        {
            requiredTransform.gameObject.SetActive(true);
            producedTransform.gameObject.SetActive(false);

            availableQuantityText.text = tradingMaterialsRequired.ObjectQuantity.ToString();
            requiredQuantityText.text = (tradingMaterialsRequired.RequiredQuantity * _tradeMultiplier).ToString();

            if (!string.IsNullOrEmpty(tradingMaterialsRequired.ObjectImage))
            {
                cimage.texture = TextureHelper.LoadTexture2DCached(ImageHelper.RemoveImageExtension(tradingMaterialsRequired.ObjectImage));
            }

            bool isGeneral = string.Equals(tradingMaterialsRequired.SelectionType, "GENERAL", StringComparison.OrdinalIgnoreCase);
            generalTransform.gameObject.SetActive(isGeneral);

            _requiredRowUIs.Add(new MaterialRowUI
            {
                Key = materialKey,
                MaterialId = tradingMaterialsRequired.Id,
                IsRequired = true,
                SelectionType = tradingMaterialsRequired.SelectionType,
                ObjectType = tradingMaterialsRequired.ObjectType,
                ObjectId = tradingMaterialsRequired.ObjectId,
                BaseQuantityPerTrade = tradingMaterialsRequired.RequiredQuantity,
                AvailableQuantity = tradingMaterialsRequired.ObjectQuantity,
                AvailableQuantityText = availableQuantityText,
                TargetQuantityText = requiredQuantityText,
                ActiveBackground = activeBackground
            });

            if (isGeneral)
            {
                addButton.onClick.RemoveAllListeners();
                addButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    ObjectType = tradingMaterialsRequired.ObjectType;

                    if (_forceLookupById)
                    {
                        _isLookupById = true;
                    }
                    else
                    {
                        _activeObjectId = string.Empty;
                        _isLookupById = false;
                    }

                    _activeMaterialId = tradingMaterialsRequired.Id;
                    _activeMaterialKey = materialKey;
                    _activeMaterialIsRequired = true;
                    _activeTargetQuantity = tradingMaterialsRequired.RequiredQuantity * _tradeMultiplier;
                    await CreateTradingPopupPanel(_activeTargetQuantity);
                });
            }
        }
        else if (tradingMaterialsRequired == null && tradingMaterialsProduced != null)
        {
            requiredTransform.gameObject.SetActive(false);
            producedTransform.gameObject.SetActive(true);

            availableQuantityText.text = tradingMaterialsProduced.ObjectQuantity.ToString();
            producedQuantityText.text = (tradingMaterialsProduced.ProducedQuantity * _tradeMultiplier).ToString();

            if (!string.IsNullOrEmpty(tradingMaterialsProduced.ObjectImage))
            {
                cimage.texture = TextureHelper.LoadTexture2DCached(ImageHelper.RemoveImageExtension(tradingMaterialsProduced.ObjectImage));
            }

            bool isGeneral = string.Equals(tradingMaterialsProduced.SelectionType, "GENERAL", StringComparison.OrdinalIgnoreCase);
            generalTransform.gameObject.SetActive(isGeneral);

            _producedRowUIs.Add(new MaterialRowUI
            {
                Key = materialKey,
                MaterialId = tradingMaterialsProduced.Id,
                IsRequired = false,
                SelectionType = tradingMaterialsProduced.SelectionType,
                ObjectType = tradingMaterialsProduced.ObjectType,
                ObjectId = tradingMaterialsProduced.ObjectId,
                BaseQuantityPerTrade = tradingMaterialsProduced.ProducedQuantity,
                AvailableQuantity = tradingMaterialsProduced.ObjectQuantity,
                AvailableQuantityText = availableQuantityText,
                TargetQuantityText = producedQuantityText,
                ActiveBackground = activeBackground
            });

            if (isGeneral)
            {
                addButton.onClick.RemoveAllListeners();
                addButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    ObjectType = tradingMaterialsProduced.ObjectType;

                    if (_forceLookupById)
                    {
                        _isLookupById = true;
                    }
                    else
                    {
                        _activeObjectId = string.Empty;
                        _isLookupById = false;
                    }

                    _activeMaterialId = tradingMaterialsProduced.Id;
                    _activeMaterialKey = materialKey;
                    _activeMaterialIsRequired = false;
                    _activeTargetQuantity = tradingMaterialsProduced.ProducedQuantity * _tradeMultiplier;
                    await CreateTradingPopupPanel(_activeTargetQuantity);
                });
            }
        }
    }

    public async Task CreateTradingPopupPanel(double quantity)
    {
        _activeTargetQuantity = quantity;
        CurrentPage = 1;
        Offset = 0;

        _popupBuffer.Clear();
        if (!string.IsNullOrEmpty(_activeMaterialKey) &&
            _generalSelectionsByKey.TryGetValue(_activeMaterialKey, out var savedMap))
        {
            foreach (var kv in savedMap)
            {
                _popupBuffer[kv.Key] = new TradingInventoryItemDTO
                {
                    Id = kv.Value.Id,
                    ObjectType = kv.Value.ObjectType,
                    ObjectId = kv.Value.ObjectId,
                    AvailableQuantity = kv.Value.AvailableQuantity,
                    SelectedQuantity = kv.Value.SelectedQuantity
                };
            }
        }

        GameObject currentObject = Instantiate(TradingPopupPanelPrefab, MainPanel);
        Transform popupTransform = currentObject.transform;
        Transform contentPanel = popupTransform.Find("Scroll View/Viewport/Content");
        currentTransform = contentPanel;

        _popupTotalQuantityText = FindChildRecursive(popupTransform, "TotalQuantityText")?.GetComponent<TextMeshProUGUI>();
        RefreshPopupTotalQuantityText();

        Button closeButton = popupTransform.Find("CloseButton").GetComponent<Button>();
        closeButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
            _popupBuffer.Clear();
            _popupTotalQuantityText = null;
            Destroy(currentObject);
        });

        Button confirmPopupButton = popupTransform.Find("ConfirmButton")?.GetComponent<Button>();
        if (confirmPopupButton != null)
        {
            confirmPopupButton.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                CommitPopupBufferToCache();
                RefreshAllRowUI();
                _popupTotalQuantityText = null;
                Destroy(currentObject);
            });
        }

        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged -= OnPageSelected;
        }

        PaginationManager = popupTransform.Find("PaginationPanelPrefab")?.GetComponent<PaginationManager>();
        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged += OnPageSelected;
        }

        await LoadCurrentPageAsync();
    }

    private void RefreshPopupTotalQuantityText()
    {
        if (_popupTotalQuantityText == null) return;

        double totalSelected = _popupBuffer.Values.Sum(x => Math.Max(0, x.SelectedQuantity));
        long totalRounded = (long)Math.Floor(Math.Min(totalSelected, DEFAULT_MAX_QUANTITY));
        _popupTotalQuantityText.text = totalRounded.ToString();
    }

    public async Task LoadCurrentPageAsync()
    {
        if (currentTransform == null) return;

        for (int i = currentTransform.childCount - 1; i >= 0; i--)
        {
            Destroy(currentTransform.GetChild(i).gameObject);
        }
        _popupItemClearers.Clear();

        var service = UserGameItemCatalogService.Create();
        if (service == null) return;

        List<UserGameItemCatalog> itemsToRender = new List<UserGameItemCatalog>();

        if (_isLookupById && !string.IsNullOrWhiteSpace(_activeObjectId))
        {
            var singleItem = await service.GetUserGameItemCatalogByIdAsync(_activeObjectId, ObjectType);
            if (singleItem != null)
            {
                itemsToRender.Add(singleItem);
            }
            TotalItems = itemsToRender.Count;
        }
        else
        {
            var userGameItemCatalog = await service
                .GetUserGameItemCatalogAsync(UserSession.CurrentUserId, Search, ObjectType, Rare, PAGE_SIZE, Offset);

            if (userGameItemCatalog == null) return;

            int total = await service.GetUserGameItemCatalogCountAsync(UserSession.CurrentUserId, Search, ObjectType, Rare);

            itemsToRender = userGameItemCatalog;
            TotalItems = total;
        }

        foreach (var item in itemsToRender)
        {
            CreateItemPopup4TradingUI(item);
        }

        if (PaginationManager != null)
        {
            // Tạm thời gỡ sự kiện để việc Init không kích hoạt ngược lại hàm Load lần nữa
            PaginationManager.OnPageChanged -= OnPageSelected;

            // Vẽ lại dải nút số dựa trên TotalItems mới sau khi đã Lọc/Search
            PaginationManager.InitPagination(TotalItems, PAGE_SIZE, CurrentPage);

            // Đăng ký lại sự kiện sau khi Init đã hoàn tất sạch sẽ
            PaginationManager.OnPageChanged += OnPageSelected;
        }
    }

    public void CreateItemPopup4TradingUI(UserGameItemCatalog userGameItemCatalog)
    {
        if (currentTransform == null || userGameItemCatalog == null) return;

        GameObject gameObject = Instantiate(ItemPopup4Prefab, currentTransform);
        RawImage image = gameObject.transform.Find("Image")?.GetComponent<RawImage>();

        if (image != null && !string.IsNullOrEmpty(userGameItemCatalog.ObjectImage))
        {
            string fileNameWithoutExtension = ImageHelper.RemoveImageExtension(userGameItemCatalog.ObjectImage);
            Texture texture = TextureHelper.LoadTextureCached(fileNameWithoutExtension);
            image.texture = texture;
            ImageManager.Instance.ApplySizeByObjectType(ObjectType, image, texture);
        }

        TextMeshProUGUI nameText = gameObject.transform.Find("TitleText")?.GetComponent<TextMeshProUGUI>();
        if (nameText != null)
        {
            nameText.text = userGameItemCatalog.ObjectName;
        }

        TMP_InputField quantityInputText = gameObject.transform.Find("QuantityInputText")?.GetComponent<TMP_InputField>();
        Slider slider = gameObject.transform.Find("Slider")?.GetComponent<Slider>();

        TextMeshProUGUI qtyText = gameObject.transform.Find("QuantityText")?.GetComponent<TextMeshProUGUI>();
        if (qtyText != null)
        {
            qtyText.text = userGameItemCatalog.Quantity.ToString();
        }

        Toggle toggle = gameObject.GetComponent<Toggle>() ?? gameObject.GetComponentInChildren<Toggle>();

        string itemKey = $"{userGameItemCatalog.ObjectType}_{userGameItemCatalog.ObjectId}";
        double maxAvailableDouble = Math.Max(0, Math.Min(userGameItemCatalog.Quantity, DEFAULT_MAX_QUANTITY));
        long maxItemQty = (long)Math.Floor(maxAvailableDouble);

        double initialSelectedQty = 0;
        if (_popupBuffer.TryGetValue(itemKey, out var existing) && existing.SelectedQuantity > 0)
        {
            initialSelectedQty = Math.Min(existing.SelectedQuantity, maxItemQty);
        }

        // PRODUCED: chỉ chọn 1 món. Số lượng nhận = ProducedQuantity x số lượt (tính lúc Confirm),
        // KHÔNG phụ thuộc số lượng người chơi đang có.
        if (!_activeMaterialIsRequired)
        {
            bool isChosen = _popupBuffer.ContainsKey(itemKey);
            string targetStr = ((long)Math.Floor(Math.Max(0, _activeTargetQuantity))).ToString();

            if (quantityInputText != null)
            {
                quantityInputText.onValueChanged.RemoveAllListeners();
                quantityInputText.onEndEdit.RemoveAllListeners();
                quantityInputText.SetTextWithoutNotify(targetStr);
                quantityInputText.interactable = false;
            }

            if (slider != null)
            {
                slider.onValueChanged.RemoveAllListeners();
                slider.minValue = 0f;
                slider.maxValue = 1f;
                slider.SetValueWithoutNotify(isChosen ? 1f : 0f);
                slider.interactable = false;
            }

            if (toggle != null)
            {
                toggle.SetIsOnWithoutNotify(isChosen);

                _popupItemClearers[itemKey] = () =>
                {
                    toggle.SetIsOnWithoutNotify(false);
                    if (slider != null) slider.SetValueWithoutNotify(0f);
                };

                toggle.onValueChanged.RemoveAllListeners();
                toggle.onValueChanged.AddListener(isOn =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                    if (!isOn)
                    {
                        _popupBuffer.Remove(itemKey);
                        if (slider != null) slider.SetValueWithoutNotify(0f);
                        RefreshPopupTotalQuantityText();
                        return;
                    }

                    // Chọn món mới -> bỏ chọn món cũ
                    foreach (var otherKey in _popupBuffer.Keys.Where(k => k != itemKey).ToList())
                    {
                        _popupBuffer.Remove(otherKey);
                        if (_popupItemClearers.TryGetValue(otherKey, out var clear)) clear();
                    }

                    _popupBuffer[itemKey] = new TradingInventoryItemDTO
                    {
                        Id = _activeMaterialId,
                        ObjectType = userGameItemCatalog.ObjectType,
                        ObjectId = userGameItemCatalog.ObjectId,
                        AvailableQuantity = userGameItemCatalog.Quantity, // số đang có, chỉ để hiển thị
                        SelectedQuantity = Math.Max(0, _activeTargetQuantity)
                    };

                    if (slider != null) slider.SetValueWithoutNotify(1f);
                    RefreshPopupTotalQuantityText();
                });
            }
            return;
        }

        // REQUIRED: được chọn nhiều món
        bool isSyncingItemUI = false;

        void SyncPopupItemControls(double qty, bool updateInput, bool updateSlider, bool updateToggle)
        {
            if (isSyncingItemUI) return;
            isSyncingItemUI = true;
            try
            {
                long clampedQty = ClampPopupItemQuantity(qty, maxItemQty);
                string qtyStr = clampedQty.ToString();

                if (updateInput && quantityInputText != null)
                {
                    quantityInputText.SetTextWithoutNotify(qtyStr);
                    quantityInputText.caretPosition = qtyStr.Length;
                }

                if (updateSlider && slider != null)
                {
                    slider.SetValueWithoutNotify(Math.Min(clampedQty, slider.maxValue));
                }

                if (updateToggle && toggle != null)
                {
                    toggle.SetIsOnWithoutNotify(clampedQty > 0);
                }
            }
            finally
            {
                isSyncingItemUI = false;
            }
        }

        void ApplyPopupItemQuantity(double rawQty, bool updateInput, bool updateSlider, bool updateToggle)
        {
            long clampedQty = ClampPopupItemQuantity(rawQty, maxItemQty);

            if (clampedQty <= 0)
            {
                _popupBuffer.Remove(itemKey);
                SyncPopupItemControls(0, updateInput, updateSlider, updateToggle);
                RefreshPopupTotalQuantityText();
                return;
            }

            _popupBuffer[itemKey] = new TradingInventoryItemDTO
            {
                Id = _activeMaterialId,
                ObjectType = userGameItemCatalog.ObjectType,
                ObjectId = userGameItemCatalog.ObjectId,
                AvailableQuantity = maxItemQty,
                SelectedQuantity = clampedQty
            };

            SyncPopupItemControls(clampedQty, updateInput, updateSlider, updateToggle);
            RefreshPopupTotalQuantityText();
        }

        if (slider != null)
        {
            slider.minValue = 0f;
            slider.maxValue = Math.Max(0f, (float)maxItemQty);
            slider.wholeNumbers = true;
            slider.SetValueWithoutNotify((float)Math.Min(initialSelectedQty, slider.maxValue));

            slider.onValueChanged.RemoveAllListeners();
            slider.onValueChanged.AddListener(val =>
            {
                if (isSyncingItemUI) return;
                ApplyPopupItemQuantity(val, updateInput: true, updateSlider: false, updateToggle: true);
            });
        }

        if (quantityInputText != null)
        {
            quantityInputText.contentType = TMP_InputField.ContentType.IntegerNumber;
            quantityInputText.characterLimit = Math.Max(1, maxItemQty.ToString().Length);
            quantityInputText.SetTextWithoutNotify(((long)Math.Floor(initialSelectedQty)).ToString());

            quantityInputText.onValueChanged.RemoveAllListeners();
            quantityInputText.onValueChanged.AddListener(rawText =>
            {
                if (isSyncingItemUI) return;

                if (string.IsNullOrEmpty(rawText))
                {
                    _popupBuffer.Remove(itemKey);
                    SyncPopupItemControls(0, updateInput: false, updateSlider: true, updateToggle: true);
                    RefreshPopupTotalQuantityText();
                    return;
                }

                long parsed = ParseAndClampPopupItemInput(rawText, maxItemQty, out bool needsFix);
                ApplyPopupItemQuantity(parsed, updateInput: needsFix, updateSlider: true, updateToggle: true);
            });

            quantityInputText.onEndEdit.RemoveAllListeners();
            quantityInputText.onEndEdit.AddListener(rawText =>
            {
                if (isSyncingItemUI) return;
                long parsed = ParseAndClampPopupItemInput(rawText, maxItemQty, out _);
                ApplyPopupItemQuantity(parsed, updateInput: true, updateSlider: true, updateToggle: true);
            });
        }

        if (toggle != null)
        {
            toggle.SetIsOnWithoutNotify(initialSelectedQty > 0);

            toggle.onValueChanged.RemoveAllListeners();
            toggle.onValueChanged.AddListener(isOn =>
            {
                if (isSyncingItemUI) return;
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);

                if (!isOn)
                {
                    ApplyPopupItemQuantity(0, updateInput: true, updateSlider: true, updateToggle: false);
                    return;
                }

                if (maxItemQty <= 0)
                {
                    ApplyPopupItemQuantity(0, updateInput: true, updateSlider: true, updateToggle: true);
                    return;
                }

                double currentSelectedSum = _popupBuffer
                    .Where(kv => kv.Key != itemKey)
                    .Sum(kv => kv.Value.SelectedQuantity);

                double remainingNeeded = Math.Max(0, _activeTargetQuantity - currentSelectedSum);
                long qtyToSelect = remainingNeeded > 0
                    ? ClampPopupItemQuantity(remainingNeeded, maxItemQty)
                    : 1L;

                if (qtyToSelect <= 0)
                {
                    qtyToSelect = 1L;
                }

                ApplyPopupItemQuantity(qtyToSelect, updateInput: true, updateSlider: true, updateToggle: false);
            });
        }
    }

    private long ClampPopupItemQuantity(double value, long maxItemQty)
    {
        if (maxItemQty <= 0 || double.IsNaN(value) || double.IsInfinity(value) || value <= 0)
        {
            return 0L;
        }

        long rounded = (long)Math.Floor(value);
        if (rounded < 0) return 0L;
        if (rounded > maxItemQty) return maxItemQty;
        return rounded;
    }

    private long ParseAndClampPopupItemInput(string rawValue, long maxItemQty, out bool needsTextCorrection)
    {
        needsTextCorrection = false;
        string digitsOnly = ExtractDigitsOnly(rawValue);

        if (digitsOnly != (rawValue ?? string.Empty))
        {
            needsTextCorrection = true;
        }

        if (string.IsNullOrEmpty(digitsOnly))
        {
            return 0L;
        }

        if (long.TryParse(digitsOnly, out long parsed))
        {
            long clamped = ClampPopupItemQuantity(parsed, maxItemQty);
            if (clamped != parsed || (digitsOnly.Length > 1 && digitsOnly.StartsWith("0")))
            {
                needsTextCorrection = true;
            }
            return clamped;
        }

        needsTextCorrection = true;
        return maxItemQty;
    }

    private void OnPopupItemToggled(UserGameItemCatalog catalogItem, string itemKey, bool isOn)
    {
        if (!isOn)
        {
            _popupBuffer.Remove(itemKey);
            RefreshPopupTotalQuantityText();
            return;
        }

        double availableQty = Math.Min(catalogItem.Quantity, DEFAULT_MAX_QUANTITY);
        double currentSelectedSum = _popupBuffer.Values.Sum(x => x.SelectedQuantity);
        double remainingNeeded = Math.Max(0, _activeTargetQuantity - currentSelectedSum);
        double qtyToTake = remainingNeeded > 0
            ? Math.Min(availableQty, remainingNeeded)
            : availableQty;

        if (qtyToTake <= 0)
        {
            qtyToTake = availableQty;
        }

        _popupBuffer[itemKey] = new TradingInventoryItemDTO
        {
            Id = _activeMaterialId,
            ObjectType = catalogItem.ObjectType,
            ObjectId = catalogItem.ObjectId,
            AvailableQuantity = availableQty,
            SelectedQuantity = qtyToTake
        };

        RefreshPopupTotalQuantityText();
    }

    private void CommitPopupBufferToCache()
    {
        if (string.IsNullOrEmpty(_activeMaterialKey)) return;

        var validItems = _popupBuffer.Values
            .Where(x => !string.IsNullOrWhiteSpace(x.ObjectId))
            .ToDictionary(x => $"{x.ObjectType}_{x.ObjectId}", x => x);

        _generalSelectionsByKey[_activeMaterialKey] = validItems;
        _popupBuffer.Clear();
    }

    private void OnTradeQuantityInputChanged(string rawValue)
    {
        if (_isSanitizingInput) return;

        _isSanitizingInput = true;
        try
        {
            // Cho phép xóa trắng tạm thời khi đang gõ, nhưng loại ký tự lạ và chặn vượt max
            if (string.IsNullOrEmpty(rawValue))
            {
                _tradeMultiplier = 0;
                if (_itemUsedQuantityLabel != null)
                {
                    _itemUsedQuantityLabel.text = "0";
                }
                ResetActiveBackgrounds();
                RefreshAllRowUI();
                return;
            }

            long clamped = ParseAndClampInput(rawValue, out bool needsTextCorrection);
            _tradeMultiplier = clamped;

            if (needsTextCorrection && _itemUsedQuantityInputField != null)
            {
                string cleanText = clamped.ToString();
                _itemUsedQuantityInputField.SetTextWithoutNotify(cleanText);
                _itemUsedQuantityInputField.caretPosition = cleanText.Length;
            }

            if (_itemUsedQuantityLabel != null)
            {
                _itemUsedQuantityLabel.text = clamped.ToString();
            }

            ResetActiveBackgrounds();
            RefreshAllRowUI();
        }
        finally
        {
            _isSanitizingInput = false;
        }
    }

    private void OnTradeQuantityInputEndEdit(string rawValue)
    {
        if (_isSanitizingInput) return;

        _isSanitizingInput = true;
        try
        {
            long clamped = ParseAndClampInput(rawValue, out _);
            _tradeMultiplier = clamped;
            SyncMultiplierUI();
            ResetActiveBackgrounds();
            RefreshAllRowUI();
        }
        finally
        {
            _isSanitizingInput = false;
        }
    }

    private void SyncMultiplierUI()
    {
        string textVal = _tradeMultiplier.ToString();
        if (_itemUsedQuantityInputField != null)
        {
            _itemUsedQuantityInputField.SetTextWithoutNotify(textVal);
        }
        if (_itemUsedQuantityLabel != null)
        {
            _itemUsedQuantityLabel.text = textVal;
        }
    }

    private void ChangeMultiplier(long delta)
    {
        SetMultiplier(_tradeMultiplier + delta);
    }

    private void SetMultiplier(long newValue)
    {
        _tradeMultiplier = ClampQuantity(newValue);
        ResetActiveBackgrounds();
        SyncMultiplierUI();
        RefreshAllRowUI();
    }

    private void ResetActiveBackgrounds()
    {
        foreach (var row in _requiredRowUIs)
        {
            if (row.ActiveBackground != null)
            {
                row.ActiveBackground.gameObject.SetActive(false);
            }
        }

        foreach (var row in _producedRowUIs)
        {
            if (row.ActiveBackground != null)
            {
                row.ActiveBackground.gameObject.SetActive(false);
            }
        }
    }

    private void RecalculateMaxAffordableTrades()
    {
        var specificReqs = _requiredRowUIs
            .Where(r => !string.Equals(r.SelectionType, "GENERAL", StringComparison.OrdinalIgnoreCase) && r.BaseQuantityPerTrade > 0)
            .ToList();

        if (specificReqs.Count == 0)
        {
            _maxAffordableTrades = DEFAULT_MAX_QUANTITY;
            return;
        }

        long minTrades = DEFAULT_MAX_QUANTITY;
        foreach (var req in specificReqs)
        {
            long possible = (long)Math.Floor(req.AvailableQuantity / req.BaseQuantityPerTrade);
            if (possible < minTrades)
            {
                minTrades = possible;
            }
        }

        _maxAffordableTrades = ClampQuantity(minTrades);
    }

    private static bool IsGeneral(string selectionType)
    {
        return string.Equals(selectionType, "GENERAL", StringComparison.OrdinalIgnoreCase);
    }

    private void RefreshAllRowUI()
    {
        foreach (var row in _requiredRowUIs)
        {
            double neededQty = row.BaseQuantityPerTrade * _tradeMultiplier;
            double providedQty = IsGeneral(row.SelectionType)
                ? GetSelectedQuantityForKey(row.Key)
                : row.AvailableQuantity;

            row.AvailableQuantityText.text = providedQty.ToString();
            row.TargetQuantityText.text = neededQty.ToString();

            // Đủ / không đủ -> đổi màu ở Available, Required luôn trắng
            row.AvailableQuantityText.color = providedQty >= neededQty ? Color.white : Color.red;
            row.TargetQuantityText.color = Color.white;
        }

        foreach (var row in _producedRowUIs)
        {
            double producedQty = row.BaseQuantityPerTrade * _tradeMultiplier;
            double ownedQty = IsGeneral(row.SelectionType)
                ? GetChosenOwnedQuantityForKey(row.Key)
                : row.AvailableQuantity;

            row.AvailableQuantityText.text = ownedQty.ToString();
            row.TargetQuantityText.text = producedQty.ToString();
            row.AvailableQuantityText.color = Color.white;
            row.TargetQuantityText.color = Color.white;
        }
    }

    private bool HasSelection(string materialKey)
    {
        return _generalSelectionsByKey.TryGetValue(materialKey, out var map) && map.Count > 0;
    }

    private double GetSelectedQuantityForKey(string materialKey)
    {
        if (_generalSelectionsByKey.TryGetValue(materialKey, out var map))
        {
            return map.Values.Sum(x => x.SelectedQuantity);
        }
        return 0;
    }

    // Số lượng người chơi đang có của món Produced đã chọn (chỉ để hiển thị)
    private double GetChosenOwnedQuantityForKey(string materialKey)
    {
        if (_generalSelectionsByKey.TryGetValue(materialKey, out var map))
        {
            return map.Values.Sum(x => x.AvailableQuantity);
        }
        return 0;
    }

    // Chia số cần trừ cho các món Required GENERAL đã chọn, chỉ trừ đúng số cần (không trừ dư)
    private List<(TradingInventoryItemDTO chosen, double take)> AllocateRequiredGeneral(string materialKey, double neededQty)
    {
        var result = new List<(TradingInventoryItemDTO chosen, double take)>();
        if (neededQty <= 0 || !_generalSelectionsByKey.TryGetValue(materialKey, out var map)) return result;

        double remaining = neededQty;
        foreach (var chosen in map.Values)
        {
            if (remaining <= 0) break;
            if (chosen.SelectedQuantity <= 0 || string.IsNullOrWhiteSpace(chosen.ObjectId)) continue;

            double take = Math.Min(chosen.SelectedQuantity, remaining);
            result.Add((chosen, take));
            remaining -= take;
        }
        return result;
    }

    /// <summary>
    /// Chỉ bật ActiveBackground khi bấm Confirm:
    /// - Required: chưa add item (GENERAL) hoặc số lượng không đủ.
    /// - Produced: chỉ kiểm tra đã add item hay chưa (GENERAL), không xét số đang có.
    /// </summary>
    private bool ValidateAndHighlightInsufficientRows()
    {
        bool allMet = _tradeMultiplier > 0 && _tradeMultiplier <= DEFAULT_MAX_QUANTITY;

        foreach (var row in _requiredRowUIs)
        {
            double neededQty = row.BaseQuantityPerTrade * _tradeMultiplier;
            bool isGeneral = IsGeneral(row.SelectionType);

            bool notAdded = isGeneral && !HasSelection(row.Key);
            double providedQty = isGeneral ? GetSelectedQuantityForKey(row.Key) : row.AvailableQuantity;
            bool insufficient = providedQty < neededQty;

            bool showBackground = notAdded || insufficient;
            if (showBackground) allMet = false;
            if (row.ActiveBackground != null) row.ActiveBackground.gameObject.SetActive(showBackground);
        }

        foreach (var row in _producedRowUIs)
        {
            bool showBackground = IsGeneral(row.SelectionType) && !HasSelection(row.Key);
            if (showBackground) allMet = false;
            if (row.ActiveBackground != null) row.ActiveBackground.gameObject.SetActive(showBackground);
        }

        return allMet;
    }

    /// <summary>
    /// Cập nhật số lượng hiển thị sau khi giao dịch thành công, GIỮ NGUYÊN các item đã chọn.
    /// </summary>
    private void ApplySuccessfulTradeToLocalState(int executedMultiplier)
    {
        // Required SPECIFIC
        if (_currentTrading.RequiredMaterials != null)
        {
            foreach (var req in _currentTrading.RequiredMaterials)
            {
                if (!IsGeneral(req.SelectionType))
                {
                    req.ObjectQuantity = Math.Max(0, req.ObjectQuantity - (req.RequiredQuantity * executedMultiplier));
                }
            }
        }

        foreach (var row in _requiredRowUIs)
        {
            double usedQty = row.BaseQuantityPerTrade * executedMultiplier;

            if (!IsGeneral(row.SelectionType))
            {
                row.AvailableQuantity = Math.Max(0, row.AvailableQuantity - usedQty);
                continue;
            }

            // Required GENERAL: trừ số đang có của từng món, giữ lựa chọn nhưng không vượt số còn lại
            foreach (var (chosen, take) in AllocateRequiredGeneral(row.Key, usedQty))
            {
                chosen.AvailableQuantity = Math.Max(0, chosen.AvailableQuantity - take);
                chosen.SelectedQuantity = Math.Min(chosen.SelectedQuantity, chosen.AvailableQuantity);
            }

            if (_generalSelectionsByKey.TryGetValue(row.Key, out var map))
            {
                foreach (var emptyKey in map.Where(kv => kv.Value.SelectedQuantity <= 0).Select(kv => kv.Key).ToList())
                {
                    map.Remove(emptyKey);
                }
            }
        }

        // Produced: cộng số đang có để hiển thị
        foreach (var row in _producedRowUIs)
        {
            double producedQty = row.BaseQuantityPerTrade * executedMultiplier;

            if (IsGeneral(row.SelectionType))
            {
                if (_generalSelectionsByKey.TryGetValue(row.Key, out var map))
                {
                    foreach (var chosen in map.Values)
                    {
                        chosen.AvailableQuantity += producedQty;
                    }
                }
            }
            else
            {
                row.AvailableQuantity += producedQty;
                var prod = _currentTrading.ProducedMaterials?.FirstOrDefault(p => p.Id == row.MaterialId);
                if (prod != null) prod.ObjectQuantity += producedQty;
            }
        }
    }

    // 5. Reset: xóa item đã add, số lượt = 0
    private void ResetTradingSelections()
    {
        _generalSelectionsByKey.Clear();
        _popupBuffer.Clear();
        _tradeMultiplier = 0;
        SyncMultiplierUI();
        ResetActiveBackgrounds();
        RefreshAllRowUI();
    }

    private async Task OnConfirmTradingAsync(Button confirmButton, GameObject panelObject)
    {
        if (_isExecutingTrade || _currentTrading == null) return;

        // Chốt lại input lần cuối trước khi kiểm tra
        _tradeMultiplier = ClampQuantity(_tradeMultiplier);
        SyncMultiplierUI();

        RefreshAllRowUI();
        if (!ValidateAndHighlightInsufficientRows())
        {
            NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.INSUFFICIENT_MATERIALS_OR_ZERO_TRANSACTIONS));
            return;
        }

        _isExecutingTrade = true;
        confirmButton.interactable = false;

        try
        {
            int effectiveMultiplier = (int)Math.Min(_tradeMultiplier, int.MaxValue);
            TradingDTO tradingDto = BuildTradingDTO(_currentTrading, effectiveMultiplier);
            List<TradingInventoryItemDTO> requiredItems = BuildRequiredInventoryItems(_currentTrading, effectiveMultiplier);
            List<TradingInventoryItemDTO> producedItems = BuildProducedInventoryItems(_currentTrading, effectiveMultiplier);

            var result = await TradingsService.Create()
                .ExecuteTradingAsync(UserSession.CurrentUserId, tradingDto, requiredItems, producedItems);

            if (result != null && result.IsSuccess)
            {
                int executedMultiplier = effectiveMultiplier;
                ApplySuccessfulTradeToLocalState(executedMultiplier);

                // Gom các ObjectType từ producedItems (loại bỏ null/rỗng và trùng lặp)
                List<string> input = producedItems?
                    .Where(x => x != null && !string.IsNullOrWhiteSpace(x.ObjectType))
                    .Select(x => x.ObjectType.Trim())
                    .Distinct()
                    .ToList() ?? new List<string>();

                if (input.Count > 0)
                {
                    PowerResultDTO powerResult = await PowerHelper.RefreshPowerByObjectTypesAsync(input);

                    if (powerResult != null && powerResult.HasChanged)
                    {
                        double diff = powerResult.Difference;
                        int status = diff > 0 ? 1 : (diff < 0 ? -1 : 0);
                        double deltaPower = Math.Abs(diff);

                        PowerController.Instance.ShowPower(powerResult.CurrentPower, deltaPower, status);
                    }
                }

                // Giữ nguyên item đã chọn, chỉ đưa số lượt về 0
                _tradeMultiplier = 0;
                SyncMultiplierUI();
                ResetActiveBackgrounds();

                RecalculateMaxAffordableTrades();
                RefreshAllRowUI();
                NotificationManager.Instance.ShowSuccessNotification(LocalizationManager.Get(MessageConstants.TRANSACTION_SUCCESSFUL));
            }
            else
            {
                NotificationManager.Instance.ShowErrorNotification(LocalizationManager.Get(MessageConstants.TRANSACTION_FAILED));
            }
        }
        finally
        {
            _isExecutingTrade = false;
            if (confirmButton != null)
            {
                confirmButton.interactable = true;
            }
        }
    }

    private TradingDTO BuildTradingDTO(Tradings source, int multiplier)
    {
        var dto = new TradingDTO
        {
            CodeName = source.CodeName,
            Name = source.Name,
            Description = source.Description,
            TradingType = source.TradingType,
            MinLevel = source.MinLevel,
            MaxLevel = source.MaxLevel,
            IsActive = source.IsActive
        };

        if (source.RequiredMaterials != null)
        {
            for (int i = 0; i < source.RequiredMaterials.Count; i++)
            {
                var r = source.RequiredMaterials[i];
                string key = $"REQ_{i}_{r.Id}";
                var matDto = new TradingMaterialDTO
                {
                    Id = r.Id,
                    ObjectType = r.ObjectType,
                    ObjectId = r.ObjectId,
                    SelectionType = r.SelectionType,
                    ObjectValue = r.ObjectValue,
                    TargetQuantity = r.RequiredQuantity * multiplier
                };

                if (_generalSelectionsByKey.TryGetValue(key, out var chosenMap))
                {
                    matDto.ChosenInventoryItems = chosenMap.Values.ToList();
                }

                dto.RequiredMaterials.Add(matDto);
            }
        }

        if (source.ProducedMaterials != null)
        {
            for (int i = 0; i < source.ProducedMaterials.Count; i++)
            {
                var p = source.ProducedMaterials[i];
                string key = $"PROD_{i}_{p.Id}";
                var matDto = new TradingMaterialDTO
                {
                    Id = p.Id,
                    ObjectType = p.ObjectType,
                    ObjectId = p.ObjectId,
                    SelectionType = p.SelectionType,
                    ObjectValue = p.ObjectValue,
                    TargetQuantity = p.ProducedQuantity * multiplier
                };

                if (_generalSelectionsByKey.TryGetValue(key, out var chosenMap))
                {
                    matDto.ChosenInventoryItems = chosenMap.Values.ToList();
                }

                dto.ProducedMaterials.Add(matDto);
            }
        }

        return dto;
    }

    private List<TradingInventoryItemDTO> BuildRequiredInventoryItems(Tradings source, int multiplier)
    {
        var list = new List<TradingInventoryItemDTO>();
        if (source.RequiredMaterials == null) return list;

        for (int i = 0; i < source.RequiredMaterials.Count; i++)
        {
            var r = source.RequiredMaterials[i];
            string key = $"REQ_{i}_{r.Id}";

            if (string.Equals(r.SelectionType, "GENERAL", StringComparison.OrdinalIgnoreCase))
            {
                double neededQty = r.RequiredQuantity * multiplier;
                foreach (var (chosen, take) in AllocateRequiredGeneral(key, neededQty))
                {
                    list.Add(new TradingInventoryItemDTO
                    {
                        Id = chosen.Id,
                        ObjectType = chosen.ObjectType,
                        ObjectId = chosen.ObjectId,
                        AvailableQuantity = chosen.AvailableQuantity,
                        SelectedQuantity = take
                    });
                }
            }
            else
            {
                double qty = r.RequiredQuantity * multiplier;
                if (qty > 0 && !string.IsNullOrWhiteSpace(r.ObjectId))
                {
                    list.Add(new TradingInventoryItemDTO
                    {
                        Id = r.Id,
                        ObjectType = r.ObjectType,
                        ObjectId = r.ObjectId,
                        AvailableQuantity = r.ObjectQuantity,
                        SelectedQuantity = qty
                    });
                }
            }
        }

        return list;
    }

    private List<TradingInventoryItemDTO> BuildProducedInventoryItems(Tradings source, int multiplier)
    {
        var list = new List<TradingInventoryItemDTO>();
        if (source.ProducedMaterials == null) return list;

        for (int i = 0; i < source.ProducedMaterials.Count; i++)
        {
            var p = source.ProducedMaterials[i];
            string key = $"PROD_{i}_{p.Id}";
            double qty = p.ProducedQuantity * multiplier;
            if (qty <= 0) continue;

            if (IsGeneral(p.SelectionType))
            {
                // GENERAL: món đã chọn trong popup, số lượng nhận = qty (không phụ thuộc số đang có)
                if (_generalSelectionsByKey.TryGetValue(key, out var chosenMap))
                {
                    var chosen = chosenMap.Values.FirstOrDefault(c => !string.IsNullOrWhiteSpace(c.ObjectId));
                    if (chosen != null)
                    {
                        list.Add(new TradingInventoryItemDTO
                        {
                            Id = chosen.Id,
                            ObjectType = chosen.ObjectType,
                            ObjectId = chosen.ObjectId,
                            AvailableQuantity = chosen.AvailableQuantity,
                            SelectedQuantity = qty
                        });
                    }
                }
            }
            else if (!string.IsNullOrWhiteSpace(p.ObjectId))
            {
                list.Add(new TradingInventoryItemDTO
                {
                    Id = p.Id,
                    ObjectType = p.ObjectType,
                    ObjectId = p.ObjectId,
                    AvailableQuantity = p.ObjectQuantity,
                    SelectedQuantity = qty
                });
            }
        }
        return list;
    }

    private void OnPageSelected(int pageNumber)
    {
        CurrentPage = pageNumber;
        Offset = (CurrentPage - 1) * PAGE_SIZE;
        _ = LoadCurrentPageAsync();
    }

    private void OnDestroy()
    {
        if (PaginationManager != null)
        {
            PaginationManager.OnPageChanged -= OnPageSelected;
        }
    }
}