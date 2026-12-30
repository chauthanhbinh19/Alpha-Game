// VfxPoison.cs - trúng độc: vũng sủi bọt, bong bóng, khí độc, biểu tượng đầu lâu. Cần VfxStatus.cs và VfxPoison.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxPoison : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Poison";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.4f));
            for (int i = 0; i < 16; i++)
            {
                int n = i;
                Add(Card, 4, 3 + n % 4, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.22f + n * 0.618f, 1f), a = n * 2.4f + Age * 0.5f;
                    float dist = Radius * (0.95f - 0.45f * k);
                    float size = Cell * (0.6f + 0.55f * k) * Mathf.Sin(k * Mathf.PI) * Open * (1f + Closing * 0.5f);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * dist, Cell * (0.15f + k * 1.3f), Mathf.Sin(a) * dist), size, size);
                }, n * 1.7f);
            }
            Add(Card, 3, 9, tf =>
            {
                float size = Cell * 0.46f * Open * (1f - Closing) * (1f + 0.08f * Mathf.Sin(Age * 5f));
                Sprite(tf, Vector3.up * Cell * (1.55f + 0.05f * Mathf.Sin(Age * 2.5f)), size, size, Mathf.Sin(Age * 2f) * 8f);
            });
        }
    }
}
