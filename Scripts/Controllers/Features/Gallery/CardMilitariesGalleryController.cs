using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardMilitariesGalleryController : MonoBehaviour
{
    public static CardMilitariesGalleryController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject CardMilitaryBlockButtonPrefab;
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
        CardMilitaryBlockButtonPrefab = UIManager.Instance.Get(PrefabConstants.Component.CARD_MILITARY_BLOCK_BUTTON_PREFAB);
    }
    public void CreateCardMilitariesGallery(List<CardMilitaries> cardMilitaries, Transform contentPanel)
    {
        var oldAnim = contentPanel.GetComponent<StaggeredSlideAnimation>();
        if (oldAnim != null) Destroy(oldAnim);

        // Phải đặt cellSize, spacing TRƯỚC khi Show
        GridLayoutGroup gridLayout = contentPanel.GetComponent<GridLayoutGroup>();
        if (gridLayout != null)
        {
            gridLayout.cellSize = new Vector2(250, 360);
            gridLayout.spacing = new Vector2(23, 10);
        }

        ScrollRect scroll = contentPanel.GetComponentInParent<ScrollRect>();
        if (!scroll.TryGetComponent(out RecyclingScrollList list))
        {
            list = scroll.gameObject.AddComponent<RecyclingScrollList>();
            list.Initialize(scroll, CardMilitaryBlockButtonPrefab);
        }
        list.SetPrefab(CardMilitaryBlockButtonPrefab);

        // Màu ảnh gốc của prefab, để trả ô về mặc định khi dùng lại
        Color defaultImageColor = CardMilitaryBlockButtonPrefab.transform.Find("Image").GetComponent<RawImage>().color;

        list.Show(cardMilitaries.Count, (cardMilitaryObject, index) =>
        {
            CardMilitaries cardMilitary = cardMilitaries[index];
            Transform item = cardMilitaryObject.transform;

            bool available = cardMilitary.Status.Equals(AppConstants.Status.AVAILABLE);
            bool pending = cardMilitary.Status.Equals(AppConstants.Status.PENDING);
            bool blocked = cardMilitary.Status.Equals(AppConstants.Status.BLOCK);

            item.Find("TitleText").GetComponent<TextMeshProUGUI>().text = cardMilitary.Name.Replace("_", " ");

            RawImage image = item.Find("Image").GetComponent<RawImage>();
            image.texture = TextureHelper.LoadTextureCached(ImageHelper.RemoveImageExtension(cardMilitary.Image));
            image.color = available ? Color.white : defaultImageColor;

            item.Find("LevelText").GetComponent<TextMeshProUGUI>().text = cardMilitary.Level.ToString();
            item.Find("TagGroup/CardPanel/TitleText").GetComponent<TextMeshProUGUI>().text =
                LocalizationManager.Get(AppDisplayConstants.Title.CARD_ADMIRAL);
            item.Find("TagGroup/TypePanel/TitleText").GetComponent<TextMeshProUGUI>().text =
                cardMilitary.Type.ToString().Replace("_", " ");

            Color rareColor = ColorHelper.HexToColor(QualityEvaluatorHelper.CheckRareColor(cardMilitary.Rarity));
            item.Find("RareBackground").GetComponent<Image>().color = rareColor;

            TextMeshProUGUI rareText = item.Find("RareText").GetComponent<TextMeshProUGUI>();
            rareText.color = rareColor;
            rareText.text = cardMilitary.Rarity;

            item.Find("Block").gameObject.SetActive(pending || blocked);

            Button button = cardMilitaryObject.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                PopupDetailsManager.Instance.PopupDetails(cardMilitary, MainPanel);
            });

            Button unlockButton = item.Find("UnlockButton").GetComponent<Button>();
            unlockButton.gameObject.SetActive(pending);
            unlockButton.onClick.RemoveAllListeners();
            unlockButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                await CardMilitariesGalleryService.Create().UpdateStatusCardMilitaryGalleryAsync(UserSession.CurrentUserId, cardMilitary.Id);

                cardMilitary.Status = AppConstants.Status.AVAILABLE; // lưu vào dữ liệu
                if (list != null) list.RefreshItems();              // vẽ lại, giữ vị trí cuộn

                PowerResultDTO result = await PowerHelper.RefreshAndSyncTotalPowerAsync(
                    AppConstants.Power.GALLERY_CARD_MILITARIES,
                    PowerHelper.GetCardMilitariesGalleryPowerAsync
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
            upgradeButton.gameObject.SetActive(available && cardMilitary.CurrentStar < cardMilitary.TempStar);
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                await CardMilitariesGalleryService.Create().UpdateCardMilitaryGalleryPowerAsync(UserSession.CurrentUserId, cardMilitary.Id);
                NotificationManager.Instance.ShowSuccessNotification(MessageConstants.UPGRADED_SUCCESSFULLY);
            });
        });
    }
}
