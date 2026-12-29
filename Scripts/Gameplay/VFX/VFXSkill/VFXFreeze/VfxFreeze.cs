// VfxFreeze.cs - đóng băng: sương giá, tinh thể mọc lên, khối băng, tuyết; đóng = vỡ tung. Cần VfxStatus.cs và VfxFreeze.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxFreeze : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Freeze";

        protected override float CloseTime => 0.6f;

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.35f));
            for (int i = 0; i < 11; i++)
            {
                int n = i;
                float a = n * Mathf.PI * 2f / 11f;
                var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                float height = Cell * (0.3f + (n * 7 % 5) * 0.11f);
                Add(Shard, 1, 3, tf =>
                {
                    float grow = Mathf.Clamp01((Age - n * 0.025f) / 0.18f);
                    float c = Closing;
                    tf.localPosition = dir * (Radius * 0.72f + c * Cell * 0.9f) + Vector3.up * (Mathf.Sin(c * Mathf.PI) * Cell * 0.6f);
                    tf.localRotation = Quaternion.AngleAxis(24f + c * 200f, Vector3.Cross(Vector3.up, dir));
                    tf.localScale = new Vector3(Cell * 0.1f, height * grow, Cell * 0.1f) * (1f - c * 0.5f);
                });
            }
            Add(Tube, 2, 5, tf =>
            {
                float s = Radius * 0.68f * (1f + Closing * 0.8f);
                Place(tf, Vector3.zero, new Vector3(s, Cell * 1.15f, s));
            });
            for (int i = 0; i < 14; i++)
            {
                int n = i;
                Add(Card, 3, 7, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.35f + n * 0.618f, 1f), a = n * 2.4f + k * 2f;
                    float size = Cell * (0.08f + (n % 3) * 0.04f) * Mathf.Sin(k * Mathf.PI) * (1f - Closing);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * Radius, Cell * 1.8f * (1f - k), Mathf.Sin(a) * Radius), size, size, Age * 90f + n * 30f);
                });
            }
            Flash(Ctx.Center, Cell * 1.5f, 0.1f);
            Sparks(Ctx.Center, 20, Radius, 0.15f);
        }

        protected override void OnClosing() // băng vỡ
        {
            Flash(Base, Cell * 1.8f);
            Sparks(Base, 30, Cell);
            Debris(Base, 14, Cell);
        }
    }
}
