// VfxStunStars.cs - choáng váng: sao quay trên đầu, vệt quỹ đạo. Cần VfxStatus.cs và VfxStunStars.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxStunStars : VfxStatus
    {
        protected override string ShaderName => "GameVfx/StunStars";

        protected override void Setup()
        {
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Card, 0, 0, tf =>
                {
                    float a = Age * 3.2f + n * Mathf.PI * 2f / 3f, size = Cell * 0.44f * Open * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.85f, Cell * (1.3f + Mathf.Sin(a * 2f + n) * 0.04f), Mathf.Sin(a) * Radius * 0.85f);
                    Sprite(tf, pos, size, size, Mathf.Sin(Age * 4f + n) * 12f);
                }, n * 1.7f);
            }
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Card, 1, 1, tf =>
                {
                    float a = Age * 3.2f + n * Mathf.PI * 2f / 3f, size = Cell * 0.22f * Open * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 1.05f, Cell * (1.5f + Mathf.Sin(a * 2f + n) * 0.04f), Mathf.Sin(a) * Radius * 1.05f);
                    Sprite(tf, pos, size, size, Mathf.Sin(Age * 4f + n) * 12f);
                }, n * 1.7f);
            }
            Add(Flat, 2, 2, tf => Place(tf, Vector3.up * Cell * 1.28f, Vector3.one * Radius * 1.25f * Open));
            for (int i = 0; i < 8; i++)
            {
                int n = i;
                Add(Card, 3, 3, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.0f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.08f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.9f, Cell * Mathf.Lerp(1.0f, 1.7f, k), Mathf.Sin(a) * Radius * 0.9f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
