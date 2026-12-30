using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CollaborationEquipmentsGalleryController : MonoBehaviour
{
    public static CollaborationEquipmentsGalleryController Instance { get; private set; }
    private Transform MainPanel;
    private GameObject CollaborationEquipmentBlockButtonPrefab;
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
        CollaborationEquipmentBlockButtonPrefab = UIManager.Instance.Get(PrefabConstants.Component.COLLABORATION_EQUIPMENT_BLOCK_BUTTON_PREFAB);
    }
    public void CreateCollaborationEquipmentsGallery(List<CollaborationEquipments> collaborationEquipments, Transform contentPanel)
    {
        var oldAnim = contentPanel.GetComponent<StaggeredSlideAnimation>();
        if (oldAnim != null) Destroy(oldAnim);

        Texture bgTexture = TextureHelper.LoadTextureCached(ImageConstants.Background.COLLABORATION_EQUIPMENT_BUTTON_BACKGROUND_URL);

        // Phải đặt cellSize TRƯỚC khi Show
        GridLayoutGroup gridLayout = contentPanel.GetComponent<GridLayoutGroup>();
        if (gridLayout != null) gridLayout.cellSize = new Vector2(200, 240);

        ScrollRect scroll = contentPanel.GetComponentInParent<ScrollRect>();
        if (!scroll.TryGetComponent(out RecyclingScrollList list))
        {
            list = scroll.gameObject.AddComponent<RecyclingScrollList>();
            list.Initialize(scroll, CollaborationEquipmentBlockButtonPrefab);
        }
        list.SetPrefab(CollaborationEquipmentBlockButtonPrefab);

        // Giá trị gốc của prefab, để trả ô về mặc định khi dùng lại
        RawImage prefabImage = CollaborationEquipmentBlockButtonPrefab.transform.Find("Image").GetComponent<RawImage>();
        Vector2 defaultImageSize = prefabImage.rectTransform.sizeDelta;
        Color defaultImageColor = prefabImage.color;

        list.Show(collaborationEquipments.Count, (collaborationEquipmentObject, index) =>
        {
            try
            {
                CollaborationEquipments collaborationEquipment = collaborationEquipments[index];
                Transform item = collaborationEquipmentObject.transform;

                item.Find("TitleText").GetComponent<TextMeshProUGUI>().text = collaborationEquipment.Name.Replace("_", " ");

                RawImage image = item.Find("Image").GetComponent<RawImage>();
                Texture texture = TextureHelper.LoadTextureCached(ImageHelper.RemoveImageExtension(collaborationEquipment.Image));
                image.texture = texture;
                image.rectTransform.sizeDelta = defaultImageSize;
                ImageManager.Instance.ChangeSizeImageByTextureScale(image, texture);

                item.Find("RectMask2/Background").GetComponent<RawImage>().texture = bgTexture;

                TextMeshProUGUI rareText = item.Find("RareText").GetComponent<TextMeshProUGUI>();
                rareText.color = ColorHelper.HexToColor(QualityEvaluatorHelper.CheckRareColor(collaborationEquipment.Rarity));
                rareText.text = collaborationEquipment.Rarity;

                bool available = collaborationEquipment.Status.Equals(AppConstants.Status.AVAILABLE);
                bool pending = collaborationEquipment.Status.Equals(AppConstants.Status.PENDING);
                bool blocked = collaborationEquipment.Status.Equals(AppConstants.Status.BLOCK);

                GameObject block = item.Find("Block").gameObject;
                block.SetActive(pending || blocked);
                image.color = available ? Color.white : defaultImageColor;

                Button button = collaborationEquipmentObject.GetComponent<Button>();
                button.onClick.RemoveAllListeners();
                button.onClick.AddListener(() =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    PopupDetailsManager.Instance.PopupDetails(collaborationEquipment, MainPanel);
                });

                Button unlockButton = item.Find("UnlockButton").GetComponent<Button>();
                unlockButton.gameObject.SetActive(pending);
                unlockButton.onClick.RemoveAllListeners();
                unlockButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    await CollaborationEquipmentsGalleryService.Create().UpdateStatusCollaborationEquipmentGalleryAsync(UserSession.CurrentUserId, collaborationEquipment.Id);

                    collaborationEquipment.Status = AppConstants.Status.AVAILABLE; // lưu vào dữ liệu
                    if (list != null) list.RefreshItems();              // vẽ lại, giữ vị trí cuộn

                    PowerResultDTO result = await PowerHelper.RefreshAndSyncTotalPowerAsync(
                        AppConstants.Power.GALLERY_COLLABORATION_EQUIPMENTS,
                        PowerHelper.GetCollaborationEquipmentsGalleryPowerAsync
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
                upgradeButton.gameObject.SetActive(available && collaborationEquipment.CurrentStar < collaborationEquipment.TempStar);
                upgradeButton.onClick.RemoveAllListeners();
                upgradeButton.onClick.AddListener(async () =>
                {
                    AudioManager.Instance.PlaySFX(AudioConstants.SFX.BUTTON_CLICK_SOUND);
                    await CollaborationEquipmentsGalleryService.Create().UpdateCollaborationEquipmentGalleryPowerAsync(UserSession.CurrentUserId, collaborationEquipment.Id);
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
