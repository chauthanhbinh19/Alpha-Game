// VfxSlumber.cs - ngủ: chữ Z bay chéo, mây mộng và đốm sáng. Cần VfxStatus.cs và VfxSlumber.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxSlumber : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Slumber";

        protected override void Setup()
        {
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Card, 0, 0, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.4f + n / 3f, 1f);
                    float size = Cell * 0.34f * (0.4f + k) * Mathf.Sin(k * Mathf.PI) * (1f - Closing);
                    Vector3 right = transform.InverseTransformDirection(Face * Vector3.right);
                    var pos = right * Cell * (0.3f + k * 0.45f) + Vector3.up * Cell * Mathf.Lerp(1.1f, 2.1f, k);
                    Sprite(tf, pos, size, size, -12f + Mathf.Sin(k * 6f) * 10f);
                }, n);
            }
            Add(Card, 1, 1, tf => Sprite(tf, Vector3.up * Cell * 1.3f, Cell * 1.1f * Open * (1f - Closing), Cell * 0.8f * Open * (1f - Closing)));
            for (int i = 0; i < 7; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.0f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.13f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.55f, Cell * Mathf.Lerp(1.0f, 1.7f, k), Mathf.Sin(a) * Radius * 0.55f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
