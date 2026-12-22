using UnityEngine;

public class CardTextureLoader
{
    private static readonly int MainTexPropertyId = Shader.PropertyToID("_MainTex");

    public void ApplyTexture(MeshRenderer renderer, CardBase cardData)
    {
        if (renderer == null || cardData == null) return;

        string texturePath = ImageHelper.RemoveImageExtension(cardData.Image);
        Texture2D cardTexture = TextureHelper.LoadTexture2DCached(texturePath);

        if (cardTexture != null)
        {
            renderer.material.SetTexture(MainTexPropertyId, cardTexture);
        }
        else
        {
            Debug.LogError($"[CardTextureLoader] Không tìm thấy ảnh tại đường dẫn: Assets/Resources/{cardData.Image}");
        }
    }
}
