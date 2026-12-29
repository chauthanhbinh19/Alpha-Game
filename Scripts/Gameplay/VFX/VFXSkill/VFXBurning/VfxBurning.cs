// VfxBurning.cs - thiêu đốt: lửa nhiều tầng, đất cháy, khói đen, tàn lửa. Cần VfxStatus.cs và VfxBurning.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxBurning : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Burning";

        protected override void Setup()
        {
            Add(Flat, 1, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.2f));
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                float a = n * Mathf.PI * 2f / 8f, dist = n == 8 ? 0f : 0.55f;
                Add(Card, 0, n % 2 == 0 ? 3 : 5, tf =>
                {
                    float h = Cell * (n == 8 ? 1.5f : 0.75f + (n % 3) * 0.22f) * (1f + 0.12f * Mathf.Sin(Age * 9f + n)) * (1f - Closing * 0.7f);
                    var p = new Vector3(Mathf.Cos(a) * Radius * dist, h * 0.45f, Mathf.Sin(a) * Radius * dist);
                    Sprite(tf, p, Cell * (n == 8 ? 0.85f : 0.5f), h);
                }, n * 1.7f);
            }
            for (int i = 0; i < 5; i++)
            {
                int n = i;
                Add(Card, 2, 6, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.45f + n * 0.2f, 1f);
                    float size = Cell * (0.3f + k * 0.8f) * Mathf.Sin(k * Mathf.PI);
                    Sprite(tf, new Vector3(Mathf.Sin(n * 4f) * Radius * 0.3f, Cell * (0.8f + k * 1.3f), 0), size, size);
                }, n * 3f);
            }
            for (int i = 0; i < 18; i++)
            {
                int n = i;
                Add(Card, 3, 7, tf =>
                {
                    float k = Mathf.Repeat(Age * (0.6f + (n % 4) * 0.2f) + n * 0.618f, 1f), a = n * 2.4f + k * 3f;
                    float size = Cell * 0.06f * (1f - k) * (1f - Closing);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * Radius * 0.7f, k * Cell * 2f, Mathf.Sin(a) * Radius * 0.7f), size, size * 2f);
                });
            }
            Glow(Ctx.Center, Cell * 1.8f, 1f);
            Sparks(Ctx.Center, 16, Radius);
        }
    }
}
