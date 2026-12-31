// VfxPowerUp.cs - cường hoá: nền vòng đồng tâm, trụ sáng, mũi V bay lên. Cần VfxStatus.cs và VfxPowerUp.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxPowerUp : VfxStatus
    {
        protected override string ShaderName => "GameVfx/PowerUp";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.2f * Open));
            Add(Tube, 1, 1, tf => Place(tf, Vector3.zero, new Vector3(Radius * 1.0f, Cell * 1.45f * Open, Radius * 1.0f)));
            for (int i = 0; i < 8; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.6f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.3f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.95f, Cell * Mathf.Lerp(0.2f, 1.9f, k), Mathf.Sin(a) * Radius * 0.95f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            for (int i = 0; i < 12; i++)
            {
                int n = i;
                Add(Card, 3, 3, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.7f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.18f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.85f, Cell * Mathf.Lerp(0.2f, 1.8f, k), Mathf.Sin(a) * Radius * 0.85f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            for (int i = 0; i < 8; i++)
            {
                int n = i;
                Add(Card, 4, 4, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.2f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.06f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.6f, Cell * Mathf.Lerp(0.1f, 1.5f, k), Mathf.Sin(a) * Radius * 0.6f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
