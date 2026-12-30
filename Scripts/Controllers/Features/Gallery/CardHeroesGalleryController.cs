using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardHeroesGalleryController : MonoBehaviour
{
    public static CardHeroesGalleryController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject CardHeroBlockButtonPrefab;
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
        CardHeroBlockButtonPrefab = UIManager.Instance.Get(PrefabConstants.Component.CARD_HERO_BLOCK_BUTTON_PREFAB);
    }
    public void CreateCardHeroesGallery(List<CardHeroes> cardHeroes, Transform contentPanel)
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
            list.Initialize(scroll, CardHeroBlockButtonPrefab);
        }
        list.SetPrefab(CardHeroBlockButtonPrefab);

        // Màu ảnh gốc của prefab, để trả ô về mặc định khi dùng lại
        Color defaultImageColor = CardHeroBlockButtonPrefab.transform.Find("Image").GetComponent<RawImage>().color;

        list.Show(cardHeroes.Count, (cardHeroObject, index) =>
        {
            CardHeroes cardHero = cardHeroes[index];
            Transform item = cardHeroObject.transform;

            bool available = cardHero.Status.Equals(AppConstants.Status.AVAILABLE);
            bool pending = cardHero.Status.Equals(AppConstants.Status.PENDING);
            bool blocked = cardHero.Status.Equals(AppConstants.Status.BLOCK);

            item.Find("TitleText").GetComponent<TextMeshProUGUI>().text = cardHero.Name.Replace("_", " ");

            RawImage image = item.Find("Image").GetComponent<RawImage>();
            image.texture = TextureHelper.LoadTextureCached(ImageHelper.RemoveImageExtension(cardHero.Image));
            image.color = available ? Color.white : defaultImageColor;

            item.Find("LevelText").GetComponent<TextMeshProUGUI>().text = cardHero.Level.ToString();
            item.Find("TagGroup/CardPanel/TitleText").GetComponent<TextMeshProUGUI>().text =
                LocalizationManager.Get(AppDisplayConstants.Title.CARD_ADMIRAL);
            item.Find("TagGroup/TypePanel/TitleText").GetComponent<TextMeshProUGUI>().text =
                cardHero.Type.ToString().Replace("_", " ");

            Color rareColor = ColorHelper.HexToColor(QualityEvaluatorHelper.CheckRareColor(cardHero.Rarity));
            item.Find("RareBackground").GetComponent<Image>().color = rareColor;

            TextMeshProUGUI rareText = item.Find("RareText").GetComponent<TextMeshProUGUI>();
            rareText.color = rareColor;
            rareText.text = cardHero.Rarity;

            item.Find("Block").gameObject.SetActive(pending || blocked);

            Button button = cardHeroObject.GetComponent<Button>();
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                PopupDetailsManager.Instance.PopupDetails(cardHero, MainPanel);
            });

            Button unlockButton = item.Find("UnlockButton").GetComponent<Button>();
            unlockButton.gameObject.SetActive(pending);
            unlockButton.onClick.RemoveAllListeners();
            unlockButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                await CardHeroesGalleryService.Create().UpdateStatusCardHeroGalleryAsync(UserSession.CurrentUserId, cardHero.Id);

                cardHero.Status = AppConstants.Status.AVAILABLE; // lưu vào dữ liệu
                if (list != null) list.RefreshItems();              // vẽ lại, giữ vị trí cuộn

                PowerResultDTO result = await PowerHelper.RefreshAndSyncTotalPowerAsync(
                    AppConstants.Power.GALLERY_CARD_HEROES,
                    PowerHelper.GetCardHeroesGalleryPowerAsync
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
            upgradeButton.gameObject.SetActive(available && cardHero.CurrentStar < cardHero.TempStar);
            upgradeButton.onClick.RemoveAllListeners();
            upgradeButton.onClick.AddListener(async () =>
            {
                AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                await CardHeroesGalleryService.Create().UpdateCardHeroGalleryPowerAsync(UserSession.CurrentUserId, cardHero.Id);
                NotificationManager.Instance.ShowSuccessNotification(MessageConstants.UPGRADED_SUCCESSFULLY);
            });
        });
    }
}
