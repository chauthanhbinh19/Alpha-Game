// VfxRiseBoost.cs - tăng sức mạnh: trụ sáng vàng, mũi tên lớn bay lên. Cần VfxStatus.cs và VfxRiseBoost.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxRiseBoost : VfxStatus
    {
        protected override string ShaderName => "GameVfx/RiseBoost";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.15f * Open));
            Add(Flat, 3, 1, tf => Place(tf, Vector3.up * Cell * 0.02f, Vector3.one * Radius * 1.75f * Open));
            Add(Tube, 1, 2, tf => Place(tf, Vector3.zero, new Vector3(Radius * 0.95f, Cell * 1.5f * Open, Radius * 0.95f)));
            for (int i = 0; i < 7; i++)
            {
                int n = i;
                Add(Card, 2, 3, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.55f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.46f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.8f, Cell * Mathf.Lerp(0.6f, 2.2f, k), Mathf.Sin(a) * Radius * 0.8f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            for (int i = 0; i < 10; i++)
            {
                int n = i;
                Add(Card, 4, 4, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.9f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.05f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.7f, Cell * Mathf.Lerp(0.2f, 1.8f, k), Mathf.Sin(a) * Radius * 0.7f);
                    Sprite(tf, pos, size, size * 5.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
