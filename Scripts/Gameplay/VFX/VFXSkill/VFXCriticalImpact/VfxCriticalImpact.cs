// VfxCriticalImpact.cs - đòn chí mạng. Cần VfxImpact.cs, VfxImpact.shader, VfxCriticalImpact.shader.
// VfxImpact.On<VfxCriticalImpact>(enemy, VfxThemeId.Inferno, attacker.position);
using UnityEngine;

namespace GameVfx
{
    public class VfxCriticalImpact : VfxImpact
    {
        protected override int Slashes => 3;
        protected override float Power => 1.6f;
        protected override float HitTime => 0.14f; // lấy đà: tia hội tụ trước khi nổ
        protected override float Life => 1.1f;

        protected override void Compose()
        {
            Shader crit = Shader.Find("GameVfx/CriticalImpact");
            if (crit == null) { Debug.LogError("Không tìm thấy shader GameVfx/CriticalImpact"); base.Compose(); return; }

            float cell = Ctx.CellSize, t0 = HitTime;
            Vector3 up = Ctx.System.Up, ground = Ctx.Center + up * cell * 0.03f;
            Quaternion flat = Quaternion.FromToRotation(Vector3.back, up);
            float roll = Random.Range(0f, 360f);

            // lấy đà
            Add(crit, 5, 6, 0f, t0, (tf, k) => Put(tf, Point, roll, cell * 2.2f), -1f);
            base.Compose();

            // đất vỡ
            Add(crit, 4, -20, t0, 0.95f, (tf, k) =>
            {
                tf.SetPositionAndRotation(ground, flat);
                tf.localScale = Vector3.one * cell * 1.7f;
            }, 3f).SetFloat("_ZTest", 4f); // nằm dưới mục tiêu
            // cột sáng
            Add(crit, 1, 0, t0, 0.4f, (tf, k) =>
            {
                tf.SetPositionAndRotation(Point + Face * Vector3.up * cell * 1.6f, Face);
                tf.localScale = new Vector3(cell * 0.6f, cell * 2.2f, 1f);
            });
            // hai đợt nổ gai
            Add(crit, 0, 4, t0, 0.34f, (tf, k) => Put(tf, Point, roll, cell * 1.8f * Pop(k)), 1f);
            Add(crit, 0, 5, t0 + 0.14f, 0.28f, (tf, k) => Put(tf, Point, roll + 40f, cell * 1.25f * Pop(k)), 8f);
            // tia toả, chữ X, hai sóng xung kích
            Add(crit, 5, 7, t0, 0.3f, (tf, k) => Put(tf, Point, roll, cell * 2.6f), 2f);
            Add(crit, 3, 12, t0 + 0.05f, 0.45f, (tf, k) => Put(tf, Point, HitAngle * 0.25f, cell * 2.1f));
            Add(crit, 2, 9, t0, 0.4f, (tf, k) => Put(tf, Point, 0f, cell * 2.4f), 4f);
            Add(crit, 2, 10, t0 + 0.16f, 0.45f, (tf, k) => Put(tf, Point, 90f, cell * 3f), 11f);

            Flash(Point, cell * 2.4f, t0);
            Ring(ground, cell * 3f, 0.5f, t0);
            Debris(ground, 16, cell, t0);
            Sparks(Point, 30, cell, t0 + 0.14f);
            StartCoroutine(After(t0, () => Ctx.System.RaiseShake(0.3f)));
        }
    }
}
