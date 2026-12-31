// VfxAegis.cs - lớp nền cho 10 khiên cầu. Cần VfxStatus.cs.
// var s = VfxSystem.Instance.Play<VfxSolarAegis>(cell, VfxThemeId.Gold);  s.Target = unit;  s.Hit(attackerPos);  s.Close();
using UnityEngine;

namespace GameVfx
{
    public abstract class VfxAegis : VfxStatus
    {
        private Material bubble;
        private Vector3 hitDir = Vector3.forward;
        private float hitAt = -9f;

        protected virtual bool FrontArt => false;   // có hình vẽ phía trước (cánh sen)
        private float R => Radius * 1.25f;
        private Vector3 Middle => Vector3.up * R * 0.78f;

        /// <summary>Gọi khi khiên đỡ đòn.</summary>
        public void Hit(Vector3 attacker)
        {
            hitDir = (transform.InverseTransformPoint(attacker) - Middle).normalized;
            hitAt = Age;
            Sparks(Base + Ctx.System.Up * R * 0.78f + transform.TransformDirection(hitDir) * R, 18, Cell * 0.45f);
        }

        private float Punch
        {
            get
            {
                float since = Age - hitAt;
                return since < 0.2f ? 1f - 0.07f * Mathf.Sin(since / 0.2f * Mathf.PI) : 1f;
            }
        }

        private float Size => R * Punch * (1f - Mathf.Pow(1f - Open, 3f)) * (1f + 0.015f * Mathf.Sin(Age * 4f) + Closing * 0.35f);

        protected override void Setup()
        {
            Add(Card, 1, -2, tf => Sprite(tf, Middle, Size * 3f, Size * 3f));                                   // hào quang ngoài
            Add(Flat, 2, 0, tf => Place(tf, Vector3.up * Cell * 0.03f, Vector3.one * Size * 0.8f));               // vòng dưới chân
            bubble = Add(Ball, 0, 3, tf =>
            {
                Place(tf, Middle, Vector3.one * Size);
                bubble.SetVector("_Hit", new Vector4(hitDir.x, hitDir.y, hitDir.z, Age - hitAt));
            });
            for (int i = 0; i < 34; i++)
            {
                int n = i;
                Add(Card, 3, 6, tf =>
                {
                    float k = Mathf.Repeat(Age * (0.12f + (n % 5) * 0.03f) + n * 0.618f, 1f), a = n * 2.39996f + Age * 0.5f;
                    float y = Mathf.Lerp(-0.75f, 0.95f, k), ring = Mathf.Sqrt(1f - y * y) * (n % 4 == 0 ? 0.6f : 1.02f);
                    var pos = Middle + new Vector3(Mathf.Cos(a) * ring, y, Mathf.Sin(a) * ring) * Size;
                    float size = Cell * (0.035f + (n % 4) * 0.018f) * Mathf.Sin(k * Mathf.PI) * (1f - Closing);
                    Sprite(tf, pos, size * 2.2f, size * 2.2f);
                }, n * 1.3f);
            }
            if (FrontArt) Add(Card, 4, 5, tf => Sprite(tf, Middle, Size * 2.15f, Size * 2.15f));
            Flash(Ctx.Center + Ctx.System.Up * R * 0.78f, R * 2.4f, 0.1f);
        }
    }
}
