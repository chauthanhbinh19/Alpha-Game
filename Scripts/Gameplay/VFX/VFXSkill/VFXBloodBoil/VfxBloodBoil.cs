// VfxBloodBoil.cs - sôi máu: vòng xoáy đỏ trên đầu, bọt khí sủi lên. Cần VfxStatus.cs và VfxBloodBoil.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxBloodBoil : VfxStatus
    {
        protected override string ShaderName => "GameVfx/BloodBoil";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 1.25f, Vector3.one * Radius * 1.15f * Open));
            Add(Card, 1, 1, tf => Sprite(tf, Vector3.up * Cell * 1.35f, Cell * 1.35f * Open * (1f - Closing), Cell * 1.0f * Open * (1f - Closing)));
            for (int i = 0; i < 9; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.0f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.2f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.6f, Cell * Mathf.Lerp(1.15f, 2.0f, k), Mathf.Sin(a) * Radius * 0.6f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
