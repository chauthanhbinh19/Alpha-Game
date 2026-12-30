// VfxHeal.cs - hồi máu: hoa sinh khí, hai dải xoắn, dấu cộng bay lên. Cần VfxStatus.cs và VfxHeal.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxHeal : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Heal";

        protected override void Setup()
        {
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                float a = n * Mathf.PI * 2f / 9f;
                Add(Card, 4, n % 2 == 0 ? 2 : 4, tf =>
                {
                    float h = Cell * (0.85f + (n % 3) * 0.28f) * (1f + 0.12f * Mathf.Sin(Age * 7f + n)) * (1f - Closing * 0.7f);
                    var p = new Vector3(Mathf.Cos(a) * Radius * 0.72f, h * 0.45f, Mathf.Sin(a) * Radius * 0.72f);
                    Sprite(tf, p, Cell * 0.46f, h);
                }, n * 1.7f);
            }
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.15f, Age * 25f));
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? 1f : -1f;
                Add(Tube, 1, 2 + i, tf => Place(tf, Vector3.zero, new Vector3(Radius * 0.75f, Cell * 1.5f, Radius * 0.75f), Age * 90f * side), i * 0.5f);
            }
            Add(Tube, 3, 1, tf => Place(tf, Vector3.zero, new Vector3(Radius * 0.6f, Cell * 2f, Radius * 0.6f)));
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                Add(Card, 2, 6, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.55f + n * 0.618f, 1f), a = n * 2.4f;
                    float size = Cell * (0.1f + (n % 3) * 0.05f) * Mathf.Sin(k * Mathf.PI) * (1f - Closing);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * Radius * 0.7f, k * Cell * 1.7f, Mathf.Sin(a) * Radius * 0.7f), size, size);
                });
            }
            Glow(Ctx.Center, Cell * 1.5f, 0.8f);
            Rise(Ctx.Center, 20, Radius * 0.7f);
        }
    }
}
