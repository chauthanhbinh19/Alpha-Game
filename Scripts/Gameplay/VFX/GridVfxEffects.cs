// GridVfxEffects.cs - các VFX mẫu. Đây là khuôn để viết VFX mới.
using System.Collections;
using UnityEngine;

namespace GameVfx
{
    /// <summary>Nổ. 1 ô: gọn, nhanh. Nhiều ô: tụ lực, sóng xung kích, lan theo ô.</summary>
    public class GridExplosion : GridVfx
    {
        protected override float ImpactDelay => Ctx.Tier >= VfxTier.Medium ? 0.3f : 0f;

        protected override void Build()
        {
            Vector3 p = Ctx.Center;
            float span = Ctx.Span, t = ImpactDelay;

            if (Ctx.Tier >= VfxTier.Medium) Ring(p, span, t, shrink: true); // tụ lực

            Flash(p, span * 1.1f, t);
            Orb(p, span * 0.7f, 0.35f * Ctx.Tuning.time, t);
            Sparks(p, 20, span * 0.5f, t);
            CellRipple(0.06f, t);

            if (Ctx.Tier == VfxTier.Single) return; // 1 ô: dừng ở đây cho gọn

            Ring(p, span, 0.45f * Ctx.Tuning.time, t);
            Smoke(p, 8, span * 0.4f, t + 0.1f);
            Glow(p, span, 0.5f * Ctx.Tuning.time, t);
            Shake(t);

            if (Ctx.Tier >= VfxTier.Medium) Debris(p, 14, span * 0.5f, t);
            if (Ctx.Tier == VfxTier.Large) Ring(p, span * 1.3f, 0.7f, t + 0.15f);
        }
    }

    /// <summary>Chém. Gọi với shape = CellShape.Front và direction.</summary>
    public class GridSlash : GridVfx
    {
        protected override float ImpactDelay => 0.1f;

        protected override void Build()
        {
            for (int i = 0; i < Ctx.Cells.Count; i++)
            {
                Vector3 p = Ctx.System.CellToWorld(Ctx.Cells[i]);
                float delay = i * 0.04f;
                Flash(p, Ctx.CellSize * 0.8f, delay);
                Sparks(p, 16, Ctx.CellSize * 0.6f, delay);
            }
            CellRipple(0.03f, 0.05f, VfxLayer.Role.Secondary);
        }
    }

    /// <summary>Mũi tên bay từ ô "from" đến ô đích.</summary>
    public class GridArrow : GridVfx
    {
        private float Flight => Mathf.Max(0.1f, Vector2Int.Distance(Ctx.From, Ctx.Cell) * 0.07f);
        protected override float ImpactDelay => Flight;

        protected override void Build()
        {
            KeepAlive(Flight);
            StartCoroutine(Fly());
        }

        private IEnumerator Fly()
        {
            Vector3 a = Ctx.System.CellToWorld(Ctx.From), b = Ctx.Center;
            Vector3 last = a;
            for (float t = 0; t < Flight; t += Time.deltaTime)
            {
                Vector3 p = Vector3.Lerp(a, b, t / Flight);
                for (int i = 1; i <= 4; i++) // lấp kín vệt giữa hai frame
                    Emit(new Layer
                    { role = VfxLayer.Role.Primary, position = Vector3.Lerp(last, p, i / 4f),
                      size = Ctx.CellSize * 0.25f, life = 0.15f, startScale = 1f, endScale = 0.1f });
                last = p;
                yield return null;
            }
            Flash(b, Ctx.CellSize * 0.8f);
            Sparks(b, 14, Ctx.CellSize * 0.5f);
            CellRipple(0.05f);
        }
    }

    /// <summary>Hồi máu / buff: hạt bay lên trong từng ô.</summary>
    public class GridHeal : GridVfx
    {
        protected override void Build()
        {
            CellRipple(0.08f);
            foreach (var c in Ctx.Cells)
                Rise(Ctx.System.CellToWorld(c), 12, Ctx.CellSize * 0.35f,
                     Vector2Int.Distance(c, Ctx.Cell) * 0.08f);
        }
    }
}
