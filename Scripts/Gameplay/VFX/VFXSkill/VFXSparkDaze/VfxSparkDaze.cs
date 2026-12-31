// VfxSparkDaze.cs - loá mắt: chùm đốm sáng nhấp nháy quanh đầu. Cần VfxStatus.cs và VfxSparkDaze.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxSparkDaze : VfxStatus
    {
        protected override string ShaderName => "GameVfx/SparkDaze";

        protected override void Setup()
        {
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Card, 0, 0, tf =>
                {
                    float a = Age * 2.6f + n * Mathf.PI * 2f / 3f, size = Cell * 0.34f * Open * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.75f, Cell * (1.05f + Mathf.Sin(a * 2f + n) * 0.04f), Mathf.Sin(a) * Radius * 0.75f);
                    Sprite(tf, pos, size, size, Mathf.Sin(Age * 4f + n) * 12f);
                }, n * 1.7f);
            }
            for (int i = 0; i < 12; i++)
            {
                int n = i;
                Add(Card, 1, 1, tf =>
                {
                    float k = Mathf.Repeat(Age * 1.0f + n * 0.618f, 1f), a = n * 2.39996f;
                    float size = Cell * 0.09f * Mathf.Sin(k * Mathf.PI) * (0.7f + (n % 3) * 0.2f) * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.95f, Cell * Mathf.Lerp(0.6f, 1.4f, k), Mathf.Sin(a) * Radius * 0.95f);
                    Sprite(tf, pos, size, size * 1.0f);
                }, n * 2.3f);
            }
            for (int i = 0; i < 5; i++)
            {
                int n = i;
                Add(Card, 2, 2, tf =>
                {
                    float a = Age * -3.4f + n * Mathf.PI * 2f / 5f, size = Cell * 0.14f * Open * (1f - Closing);
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 0.55f, Cell * (1.25f + Mathf.Sin(a * 2f + n) * 0.04f), Mathf.Sin(a) * Radius * 0.55f);
                    Sprite(tf, pos, size, size, Mathf.Sin(Age * 4f + n) * 12f);
                }, n * 1.7f);
            }
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.4f, Cell * 1.3f, 0.05f);
        }
    }
}
