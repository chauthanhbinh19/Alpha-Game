// VfxDrench.cs - ướt sũng: giọt nước rơi, vòng gợn lan dưới chân. Cần VfxStatus.cs và VfxDrench.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxDrench : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Drench";

        protected override void Setup()
        {
            for (int i = 0; i < 12; i++)
            {
                int n = i;
                Add(Card, 0, 0, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.9f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.12f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.85f, Cell * Mathf.Lerp(1.6f, 0.05f, k), Mathf.Sin(a) * Radius * 0.85f);
                    Sprite(tf, pos, size, size * 2.2f);
                }, n * 2.3f);
            }
            Add(Flat, 1, 1, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.8f * Open));
            for (int i = 0; i < 8; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.1f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.1f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.95f, Cell * Mathf.Lerp(0.05f, 0.5f, k), Mathf.Sin(a) * Radius * 0.95f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
