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
                Add(Tube, 1, 2, tf =>
                {
                    float s = Radius * Mathf.Lerp(1.8f, 0.8f, Open) * (1f + Closing);
                    tf.localPosition = Vector3.up * Cell * (0.45f + 0.25f * side);
                    tf.localScale = new Vector3(s, Cell * 0.4f, s);
                    tf.localRotation = Quaternion.Euler(14f * side, Age * 60f * side, 0);
                }, i * 4f);
            }
            for (int i = 0; i < 16; i++)
            {
                int n = i;
                Add(Card, 4, 3 + n % 4, tf =>
                {
                    float k = Mathf.Repeat(Age * 0.18f + n * 0.618f, 1f), a = n * 2.4f + Age * 0.5f;
                    float dist = Radius * (0.95f - 0.45f * k);
                    float size = Cell * (0.6f + 0.55f * k) * Mathf.Sin(k * Mathf.PI) * Open * (1f + Closing * 0.5f);
                    Sprite(tf, new Vector3(Mathf.Cos(a) * dist, Cell * (0.15f + k * 1.2f), Mathf.Sin(a) * dist), size, size);
                }, n * 1.7f);
            }
            Add(Card, 2, 9, tf =>
            {
                float size = Cell * 0.65f * Open * (1f - Closing);
                Sprite(tf, Vector3.up * Cell * (1.6f + 0.06f * Mathf.Sin(Age * 2f)), size, size);
            });
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Card, 5, 10, tf =>
                {
                    float a = Age * 2.2f + n * Mathf.PI * 2f / 3f;
                    var pos = new Vector3(Mathf.Cos(a) * Radius * 1.2f, Cell * (0.75f + 0.3f * Mathf.Sin(a * 1.5f + n)), Mathf.Sin(a) * Radius * 1.2f);
                    var next = new Vector3(-Mathf.Sin(a), 0, Mathf.Cos(a)); // hướng bay
                    Vector3 screen = Quaternion.Inverse(Face) * transform.TransformDirection(next);
                    float size = Cell * Open * (1f - Closing);
                    Sprite(tf, pos, size * 0.7f, size * 0.26f, Mathf.Atan2(screen.y, screen.x) * Mathf.Rad2Deg);
                }, n * 2f);
            }
            Smoke(Ctx.Center, 4, Radius, 0.2f);
        }
    }
}
