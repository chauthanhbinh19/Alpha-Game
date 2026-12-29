// VfxShield.cs - khiên lục giác, có sóng lan khi bị đánh qua Hit(). Cần VfxStatus.cs và VfxShield.shader.
using UnityEngine;

namespace GameVfx
{
    public class VfxShield : VfxStatus
    {
        protected override string ShaderName => "GameVfx/Shield";

        private Material bubble;
        private Vector3 hitDir = Vector3.forward;
        private float hitAt = -9f;

        /// <summary>Gọi khi khiên đỡ đòn.</summary>
        public void Hit(Vector3 attacker)
        {
            hitDir = (transform.InverseTransformPoint(attacker) - Vector3.up * Cell * 0.55f).normalized;
            hitAt = Age;
            Sparks(Base + Ctx.System.Up * Cell * 0.55f + transform.TransformDirection(hitDir) * Radius, 16, Cell * 0.4f);
        }

        protected override void Setup()
        {
            bubble = Add(Ball, 0, 3, tf =>
            {
                float since = Age - hitAt;
                float punch = since < 0.2f ? 1f - 0.08f * Mathf.Sin(since / 0.2f * Mathf.PI) : 1f;
                float s = Radius * 1.05f * punch * (1f + 0.02f * Mathf.Sin(Age * 4f) + Closing * 0.4f);
                Place(tf, Vector3.up * Cell * 0.55f, new Vector3(s, Cell * 0.75f * punch * (1f + Closing * 0.4f), s));
                bubble.SetVector("_Hit", new Vector4(hitDir.x, hitDir.y, hitDir.z, since));
            });
            for (int i = 0; i < 3; i++)
            {
                int n = i;
                Add(Tube, 1, 4, tf =>
                {
                    tf.localPosition = Vector3.up * Cell * 0.55f;
                    tf.localScale = new Vector3(Radius * 1.2f, Cell * 0.07f, Radius * 1.2f) * Open;
                    tf.localRotation = Quaternion.Euler(0, Age * (70f + n * 40f) + n * 120f, 0) * Quaternion.Euler(22f + n * 9f, 0, 0);
                });
            }
            Add(Flat, 2, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Radius * 1.3f * Open, -Age * 20f));
            Flash(Ctx.Center + Ctx.System.Up * Cell * 0.55f, Cell * 1.6f, 0.3f);
        }
    }
}
