// VfxCurse.cs - nguyền rủa: ấn bảy cánh, xích quấn, con mắt, xúc tu bóng tối. Cần VfxStatus.cs và VfxCurse.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxCurse : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Curse";

        protected override void Setup()
        {
            Add(Flat, 0, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.35f));
            for (int i = 0; i < 2; i++)
            {
                float side = i == 0 ? 1f : -1f;
                Add(Tube, 1, 4, tf =>
                {
                    float s = Radius * Mathf.Lerp(1.8f, 0.72f, Open) * (1f + Closing);
                    tf.localPosition = Vector3.up * Cell * (0.5f + 0.18f * side);
                    tf.localScale = new Vector3(s, Cell * 0.14f, s);
                    tf.localRotation = Quaternion.Euler(18f * side, Age * 60f * side, 0);
                });
            }
            for (int i = 0; i < 7; i++)
            {
                int n = i;
                float a = n * Mathf.PI * 2f / 7f;
                Add(Card, 3, 3, tf =>
                {
                    float h = Cell * (0.8f + 0.25f * Mathf.Sin(Age * 3f + n * 2f)) * (1f - Closing);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * Radius * 0.9f, h * 0.48f, Mathf.Sin(a) * Radius * 0.9f), Cell * 0.3f, h);
                }, n * 2.3f);
            }
            Add(Card, 2, 8, tf =>
            {
                float size = Cell * 0.65f * (1f - Closing);
                Sprite(tf, Vector3.up * Cell * (1.55f + 0.06f * Mathf.Sin(Age * 2f)), size, size);
            });
            Ink(Ctx.Center, 18, Radius);
            Smoke(Ctx.Center, 4, Radius, 0.2f);
        }
    }
}
