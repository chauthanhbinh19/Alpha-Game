using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class ImageManager : MonoBehaviour
{
    public static ImageManager Instance { get; private set; }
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
    public void ApplySizeByObjectType(string objectType, RawImage image, Texture texture, float iconWidth = 250f)
    {
        if (image == null || texture == null || texture.width <= 0 || texture.height <= 0)
        {
            return;
        }

        string normalizedType = string.IsNullOrWhiteSpace(objectType)
            ? string.Empty
            : objectType.Trim().ToUpperInvariant();

        switch (normalizedType)
        {
            // Nhóm thẻ / nhân vật / sinh vật / công trình / phương tiện / trang phục -> fit theo tỉ lệ khung chứa
            case AppConstants.ObjectType.CARD_HEROES:
            case AppConstants.ObjectType.CARD_CAPTAINS:
            case AppConstants.ObjectType.CARD_MILITARIES:
            case AppConstants.ObjectType.CARD_SPELLS:
            case AppConstants.ObjectType.CARD_MONSTERS:
            case AppConstants.ObjectType.CARD_COLONELS:
            case AppConstants.ObjectType.CARD_GENERALS:
            case AppConstants.ObjectType.CARD_ADMIRALS:
            case AppConstants.ObjectType.CARD_SOLDIERS:
            case AppConstants.ObjectType.CARD_LIVES:
                ChangeSizeImageByTextureScale(image, 300, 400);
                break;
            case AppConstants.ObjectType.SPIRIT_CARDS:
            case AppConstants.ObjectType.PETS:
            case AppConstants.ObjectType.PUPPETS:
            case AppConstants.ObjectType.SPIRIT_BEASTS:
            case AppConstants.ObjectType.MECHA_BEASTS:
            case AppConstants.ObjectType.ROBOTS:
            case AppConstants.ObjectType.VEHICLES:
            case AppConstants.ObjectType.ARCHITECTURES:
            case AppConstants.ObjectType.TECHNOLOGIES:
            case AppConstants.ObjectType.BUILDINGS:
            case AppConstants.ObjectType.FURNITURES:
            case AppConstants.ObjectType.PLANTS:
            case AppConstants.ObjectType.ARTWORKS:
            case AppConstants.ObjectType.OUTFITS:
            case AppConstants.ObjectType.FASHIONS:
            case AppConstants.ObjectType.COLLABORATIONS:
                ChangeSizeImageByTextureScale(image, texture);
                break;

            // Nhóm vật phẩm / tiền tệ / trang bị / kỹ năng / huy hiệu / đồ tiêu hao -> chỉnh theo iconWidth
            case AppConstants.ObjectType.ITEMS:
            case AppConstants.ObjectType.CURRENCIES:
            case AppConstants.ObjectType.EQUIPMENTS:
            case AppConstants.ObjectType.COLLABORATION_EQUIPMENTS:
            case AppConstants.ObjectType.BOOKS:
            case AppConstants.ObjectType.MEDALS:
            case AppConstants.ObjectType.SKILLS:
            case AppConstants.ObjectType.SYMBOLS:
            case AppConstants.ObjectType.TITLES:
            case AppConstants.ObjectType.MAGIC_FORMATION_CIRCLES:
            case AppConstants.ObjectType.RELICS:
            case AppConstants.ObjectType.BORDERS:
            case AppConstants.ObjectType.TALISMANS:
            case AppConstants.ObjectType.ALCHEMIES:
            case AppConstants.ObjectType.FORGES:
            case AppConstants.ObjectType.AVATARS:
            case AppConstants.ObjectType.ARTIFACTS:
            case AppConstants.ObjectType.CORES:
            case AppConstants.ObjectType.WEAPONS:
            case AppConstants.ObjectType.BADGES:
            case AppConstants.ObjectType.RUNES:
            case AppConstants.ObjectType.FOODS:
            case AppConstants.ObjectType.BEVERAGES:
            case AppConstants.ObjectType.EMOJIS:
            case AppConstants.ObjectType.ACHIEVEMENTS:
                ChangeSizeImage(image, texture);
                break;

            default:
                ChangeSizeImageByTextureScale(image, texture);
                break;
        }
    }
    public void ChangeSizeImage(RawImage Image, Texture texture, float width = 250f)
    {
        // Lấy tỷ lệ khung hình của ảnh gốc
        float aspectRatio = (float)texture.height / texture.width;

        // Chiều rộng cố định là 250
        float newWidth = width;
        float newHeight = newWidth * aspectRatio; // Tính chiều cao dựa theo tỷ lệ

        // Cập nhật kích thước ảnh
        Image.rectTransform.sizeDelta = new Vector2(newWidth, newHeight);
    }
    public void ChangeSizeImageByTextureScale(RawImage image, Texture texture)
    {
        RectTransform rect = image.rectTransform;

        float containerWidth = rect.sizeDelta.x;
        float containerHeight = rect.sizeDelta.y;

        float textureRatio = (float)texture.width / texture.height;
        float containerRatio = containerWidth / containerHeight;

        float newWidth;
        float newHeight;

        if (textureRatio > containerRatio)
        {
            // Ảnh rộng hơn khung -> fit theo width
            newWidth = containerWidth;
            newHeight = containerWidth / textureRatio;
        }
        else
        {
            // Ảnh cao hơn khung -> fit theo height
            newHeight = containerHeight;
            newWidth = containerHeight * textureRatio;
        }

        rect.sizeDelta = new Vector2(newWidth, newHeight);
    }
    public void ChangeSizeImageByTextureScale(RawImage image, float customWidth, float customHeight)
    {
        // Guard clause: Tránh chia cho 0 nếu kích thước truyền vào không hợp lệ
        if (image == null || customWidth <= 0 || customHeight <= 0) return;

        RectTransform rect = image.rectTransform;

        float containerWidth = rect.sizeDelta.x;
        float containerHeight = rect.sizeDelta.y;

        // Tính tỉ lệ dựa trên chiều rộng và chiều cao truyền vào
        float customRatio = customWidth / customHeight;
        float containerRatio = containerWidth / containerHeight;

        float newWidth;
        float newHeight;

        if (customRatio > containerRatio)
        {
            // Tỉ lệ tùy chỉnh rộng hơn khung -> fit theo width
            newWidth = containerWidth;
            newHeight = containerWidth / customRatio;
        }
        else
        {
            // Tỉ lệ tùy chỉnh cao hơn khung -> fit theo height
            newHeight = containerHeight;
            newWidth = containerHeight * customRatio;
        }

        rect.sizeDelta = new Vector2(newWidth, newHeight);
    }
}