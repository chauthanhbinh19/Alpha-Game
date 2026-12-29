// VfxPoison.cs - trúng độc: vũng sủi bọt, bong bóng, khí độc, biểu tượng đầu lâu. Cần VfxStatus.cs và VfxPoison.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxPoison : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Poison";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.25f));
            for (int i = 0; i < 12; i++)
            {
                int n = i;
                Add(Card, 1, 5, tf =>
                {
                    float k = Mathf.Repeat(Age * (0.4f + (n % 3) * 0.14f) + n * 0.618f, 1f), a = n * 2.4f;
                    float size = Cell * (0.07f + (n % 4) * 0.035f) * (k < 0.9f ? Mathf.Clamp01(k * 4f) : 1f + (k - 0.9f) * 8f) * (1f - Closing);
                    var p = new Vector3(Mathf.Cos(a) * Radius * 0.7f + Mathf.Sin(Age * 3f + n) * Cell * 0.05f,
                                        k * Cell * 1.1f, Mathf.Sin(a) * Radius * 0.7f);
                    Sprite(tf, p, size, k < 0.9f ? size : size * 0.4f);
                });
            }
            for (int i = 0; i < 6; i++)
            {
                int n = i;
                Add(Card, 2, 3, tf =>
                {
                    float a = n * 1.047f + Age * 0.6f, size = Cell * (0.7f + 0.15f * Mathf.Sin(Age * 2f + n)) * Open;
                    Sprite(tf, new Vector3(Mathf.Cos(a) * Radius * 0.55f, Cell * (0.25f + (n % 3) * 0.18f), Mathf.Sin(a) * Radius * 0.55f), size, size);
                }, n * 2f);
            }
            Add(Card, 3, 8, tf =>
            {
                float size = Cell * 0.34f * Open * (1f + 0.08f * Mathf.Sin(Age * 5f));
                Sprite(tf, Vector3.up * Cell * (1.45f + 0.05f * Mathf.Sin(Age * 2.5f)), size, size, Mathf.Sin(Age * 2f) * 8f);
            });
        }
    }
}
