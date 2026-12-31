// VfxWeakened.cs - suy yếu: màn tím đè xuống, mũi nhọn chúc đất, lấp lánh. Cần VfxStatus.cs và VfxWeakened.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxWeakened : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Weakened";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.1f * Open));
            Add(Tube, 1, 1, tf => Place(tf, Vector3.zero, new Vector3(Radius * 0.95f, Cell * 1.7f * Open, Radius * 0.95f)));
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.6f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.34f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.65f, Cell * Mathf.Lerp(1.8f, 0.2f, k), Mathf.Sin(a) * Radius * 0.65f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                Add(Card, 3, 3, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.35f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.2f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.8f, Cell * Mathf.Lerp(0.3f, 2.0f, k), Mathf.Sin(a) * Radius * 0.8f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
