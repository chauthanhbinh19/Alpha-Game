using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BeveragesGalleryController : MonoBehaviour
{
    public static BeveragesGalleryController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject BeverageBlockButtonPrefab;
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
        MainPanel = UIManager.Instance.GetTransform(AppConstants.Transform.MAIN_PANEL);
        BeverageBlockButtonPrefab = UIManager.Instance.Get(PrefabConstants.Component.BEVERAGE_BLOCK_BUTTON_PREFAB);
    }
    public void CreateBeveragesGallery(List<Beverages> beverages, Transform contentPanel)
    {
        var oldAnim = contentPanel.GetComponent<StaggeredSlideAnimation>();
        if (oldAnim != null) Destroy(oldAnim);

        Texture bgTexture = TextureHelper.LoadTextureCached(ImageConstants.Background.BEVERAGE_BUTTON_BACKGROUND_URL);

        // Phải đặt cellSize TRƯỚC khi Show
        GridLayoutGroup gridLayout = contentPanel.GetComponent<GridLayoutGroup>();
        if (gridLayout != null) gridLayout.cellSize = new Vector2(200, 240);

        ScrollRect scroll = contentPanel.GetComponentInParent<ScrollRect>();
        if (!scroll.TryGetComponent(out RecyclingScrollList list))
        {
            list = scroll.gameObject.AddComponent<RecyclingScrollList>();
            list.Initialize(scroll, BeverageBlockButtonPrefab);
        }
        list.SetPrefab(BeverageBlockButtonPrefab);

        // Giá trị gốc của prefab, để trả ô về mặc định khi dùng lại
        RawImage prefabImage = BeverageBlockButtonPrefab.transform.Find("Image").GetComponent<RawImage>();
        Vector2 defaultImageSize = prefabImage.rectTransform.sizeDelta;
        Color defaultImageColor = prefabImage.color;

        list.Show(beverages.Count, (beverageObject, index) =>
        {
            try
            {
                Beverages beverage = beverages[index];
                Transform item = beverageObject.transform;

                item.Find("TitleText").GetComponent<TextMeshProUGUI>().text = beverage.Name.Replace("_", " ");

                RawImage image = item.Find("Image").GetComponent<RawImage>();
                Texture texture = TextureHelper.LoadTextureCached(ImageHelper.RemoveImageExtension(beverage.Image));
                image.texture = texture;
                image.rectTransform.sizeDelta = defaultImageSize;
                ImageManager.Instance.ChangeSizeImageByTextureScale(image, texture);

                item.Find("RectMask2/Background").GetComponent<RawImage>().texture = bgTexture;

                TextMeshProUGUI rareText = item.Find("RareText").GetComponent<TextMeshProUGUI>();
                rareText.color = ColorHelper.HexToColor(QualityEvaluatorHelper.CheckRareColor(beverage.Rarity));
                rareText.text = beverage.Rarity;

                bool available = beverage.Status.Equals(AppConstants.Status.AVAILABLE);
                bool pending = beverage.Status.Equals(AppConstants.Status.PENDING);
                bool blocked = beverage.Status.Equals(AppConstants.Status.BLOCK);

                GameObject block = item.Find("Block").gameObject;
                block.SetActive(pending || blocked);
                image.color = available ? Color.white : defaultImageColor;

                Button button = beverageObject.GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    PopupDetailsManager.Instance.PopupDetails(beverage, MainPanel);
                });

                Button unlockButton = item.Find("UnlockButton").GetComponent<Button>();
                unlockButton.gameObject.SetActive(pending);
                unlockButton.onClick.RemoveAllListeners();
                unlockButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    await BeveragesGalleryService.Create().UpdateStatusBeverageGalleryAsync(UserSession.CurrentUserId, beverage.Id);

                    beverage.Status = AppConstants.Status.AVAILABLE; // lưu vào dữ liệu
                    if (list != null) list.RefreshItems();              // vẽ lại, giữ vị trí cuộn

                    PowerResultDTO result = await PowerHelper.RefreshAndSyncTotalPowerAsync(
                        AppConstants.Power.GALLERY_BEVERAGES,
                        PowerHelper.GetBeveragesGalleryPowerAsync
                    );

                    if (result.HasChanged)
                    {
                        double diff = result.Difference;
                        int status = diff > 0 ? 1 : (diff < 0 ? -1 : 0);
                        PowerController.Instance.ShowPower(result.CurrentPower, Math.Abs(diff), status);
                    }
                    NotificationManager.Instance.ShowSuccessNotification(MessageConstants.UNLOCK_SUCCESSFULLY);
                });

                Button upgradeButton = item.Find("UpgradeButton").GetComponent<Button>();
                upgradeButton.gameObject.SetActive(available && beverage.CurrentStar < beverage.TempStar);
                upgradeButton.onClick.RemoveAllListeners();
                upgradeButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    await BeveragesGalleryService.Create().UpdateBeverageGalleryPowerAsync(UserSession.CurrentUserId, beverage.Id);
                    NotificationManager.Instance.ShowSuccessNotification(MessageConstants.UPGRADED_SUCCESSFULLY);
                });
            }
            catch (Exception ex)
            {
                Debug.LogException(ex);
            }
        });
    }
}
