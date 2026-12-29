// GridVfx.cs - LỚP GỐC. VFX mới: kế thừa, override Build(), ghép các khối có sẵn.
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public sealed class VfxContext
    {
        public readonly VfxSystem System;
        public readonly VfxTheme Theme;
        public readonly Vector2Int Cell, From, Direction;
        public readonly int Range;
        public readonly CellShape Shape;
        public readonly VfxTier Tier;
        public readonly TierTuning Tuning;
        public readonly List<Vector2Int> Cells;

        public VfxContext(VfxSystem system, VfxTheme theme, Vector2Int cell, Vector2Int from,
                          int range, CellShape shape, Vector2Int direction)
        {
            System = system; Theme = theme; Cell = cell; From = from;
            Range = Mathf.Max(0, range); Shape = shape; Direction = direction;
            Tier = TierTuning.TierFor(Range);
            Tuning = TierTuning.Of(Tier);
            Cells = GridShapes.Cells(cell, Range, shape, direction);
        }

        public float CellSize => System.cellSize;
        /// <summary>Đường kính vùng ảnh hưởng. 1 ô thì thu 90% để không tràn sang ô bên.</summary>
        public float Span => Range == 0 ? CellSize * 0.9f : CellSize * (2 * Range + 1);
        public Vector3 Center => System.CellToWorld(Cell);
    }

    public enum ParticleLook { Billboard, Flat, Stretched }

    /// <summary>Mô tả một lớp hạt. Đơn vị world.</summary>
    public struct Layer
    {
        public VfxLayer.Role role;
        public VfxTexture texture;
        public ParticleLook look;
        public Vector3 position;
        public int count;
        public float delay, life, size;
        public float speed;          // bay tỏa ra
        public float spread;         // bán kính vùng sinh hạt
        public float rise;           // vận tốc đi lên
        public float gravity;        // chỉ dùng cho mặt phẳng XZ
        public float startScale, endScale;
        public float alpha;          // 0 = đậm đủ
        public bool alphaBlend;      // false = additive (phát sáng)
    }

    public abstract class GridVfx : MonoBehaviour
    {
        protected VfxContext Ctx { get; private set; }

        private readonly List<ParticleSystem> rented = new List<ParticleSystem>();
        private float endTime;

        /// <summary>Thời điểm trúng đòn (giây).</summary>
        protected virtual float ImpactDelay => 0f;

        /// <summary>Ghép các lớp hiệu ứng tại đây.</summary>
        protected abstract void Build();

        internal void Begin(VfxContext context, Action<List<Vector2Int>> onImpact)
        {
            Ctx = context;
            Build();
            // quầng sáng nền: che các mép cứng, nối các lớp lại với nhau
            Emit(new Layer
            { role = VfxLayer.Role.Primary, look = ParticleLook.Flat, position = Ctx.Center + Ctx.System.Up * Ctx.CellSize * 0.05f,
              size = Ctx.Span * 2.4f, delay = ImpactDelay, life = 0.7f, startScale = 0.7f, endScale = 1.2f, alpha = 0.35f });
            StartCoroutine(Life(onImpact));
        }

        private IEnumerator Life(Action<List<Vector2Int>> onImpact)
        {
            float t = 0;
            bool hit = false;
            while (!hit || t < endTime)
            {
                if (!hit && t >= ImpactDelay) { hit = true; onImpact?.Invoke(Ctx.Cells); }
                yield return null;
                t += Time.deltaTime;
            }
            Destroy(gameObject);
        }

        private void OnDestroy()
        {
            if (Ctx == null || Ctx.System == null) return;
            foreach (var ps in rented) Ctx.System.Return(ps);
            Cleanup();
        }

        /// <summary>Lớp con override để hủy material... (không khai báo OnDestroy ở lớp con).</summary>
        protected virtual void Cleanup() { }

        protected Color ColorOf(VfxLayer.Role role)
        {
            var t = Ctx.Theme;
            return role == VfxLayer.Role.Core ? t.core : role == VfxLayer.Role.Primary ? t.primary
                 : role == VfxLayer.Role.Secondary ? t.secondary : role == VfxLayer.Role.Glow ? t.glow
                 : role == VfxLayer.Role.Dark ? t.dark : t.smoke;
        }

        // ================= KHỐI CƠ BẢN =================
        protected void Emit(Layer l)
        {
            endTime = Mathf.Max(endTime, l.delay + l.life);
            if (l.delay > 0) StartCoroutine(Delayed(l));
            else Spawn(l);
        }

        private IEnumerator Delayed(Layer l)
        {
            yield return new WaitForSeconds(l.delay);
            Spawn(l);
        }

        private void Spawn(Layer l)
        {
            var sys = Ctx.System;
            var ps = sys.Rent();
            rented.Add(ps);
            bool flatGround = sys.plane == GridPlane.XZ;

            var main = ps.main;
            main.maxParticles = 500;
            main.gravityModifier = flatGround ? l.gravity : 0f;

            // mỗi hạt tự chuyển màu trong đời sống: nóng -> màu vai trò -> tối
            var theme = Ctx.Theme;
            Color tone = ColorOf(l.role);
            var fade = new Gradient();
            fade.SetKeys(l.alphaBlend
                ? new[] { new GradientColorKey(theme.primary, 0), new GradientColorKey(tone, 0.3f),
                          new GradientColorKey(theme.dark, 1) }
                : new[] { new GradientColorKey(theme.core, 0), new GradientColorKey(theme.glow, 0.15f),
                          new GradientColorKey(tone, 0.45f), new GradientColorKey(theme.smoke, 1) },
                new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(1, 0.55f), new GradientAlphaKey(0, 1) });
            var color = ps.colorOverLifetime;
            color.enabled = true;
            color.color = new ParticleSystem.MinMaxGradient(fade);

            var size = ps.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0, l.startScale, 1, l.endScale));

            var rend = ps.GetComponent<ParticleSystemRenderer>();
            rend.sharedMaterial = sys.MaterialFor(l.texture, !l.alphaBlend);
            rend.renderMode = l.look == ParticleLook.Stretched ? ParticleSystemRenderMode.Stretch
                : l.look == ParticleLook.Flat && flatGround ? ParticleSystemRenderMode.HorizontalBillboard
                : ParticleSystemRenderMode.Billboard;
            rend.lengthScale = 4f;
            rend.maxParticleSize = 10f; // mặc định 0.5 sẽ cắt mất chớp sáng lớn
            rend.sortingOrder = sys.sortingOrder + (l.alphaBlend ? 0 : 1);

            // hệ số thấp để không bị cháy trắng khi không có Bloom
            float k = l.alphaBlend ? 1f : 1f + (Ctx.Theme.intensity - 1f) * 0.3f * Ctx.Tuning.brightness;
            var block = new MaterialPropertyBlock();
            var hdr = new Color(k, k, k, 1f);
            block.SetColor("_BaseColor", hdr);
            block.SetColor("_Color", hdr);
            rend.SetPropertyBlock(block);

            ps.Play();
            for (int i = 0; i < Mathf.Max(1, l.count); i++)
            {
                Vector2 a = UnityEngine.Random.insideUnitCircle;
                Vector3 flat = flatGround ? new Vector3(a.x, 0, a.y) : new Vector3(a.x, a.y, 0);
                var p = new ParticleSystem.EmitParams
                {
                    position = l.position + flat * l.spread,
                    velocity = flat.normalized * l.speed * UnityEngine.Random.Range(0.5f, 1f)
                             + (flatGround ? Vector3.up : Vector3.zero) * l.rise,
                    startSize = l.size * (l.count > 1 ? UnityEngine.Random.Range(0.6f, 1f) : 1f),
                    startLifetime = l.life,
                    startColor = new Color(1f, 1f, 1f, l.alpha > 0f ? l.alpha : 1f)
                };
                ps.Emit(p, 1);
            }
        }

        private int Count(int baseCount) => Mathf.RoundToInt(baseCount * Ctx.Tuning.count);

        // ================= KHỐI DỰNG SẴN =================
        protected void Flash(Vector3 pos, float size, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Core, position = pos, size = size, life = 0.18f * Ctx.Tuning.time,
          delay = delay, startScale = 0.4f, endScale = 1.3f });

        protected void Orb(Vector3 pos, float size, float life, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Primary, position = pos, size = size, life = life, delay = delay,
          startScale = 0.5f, endScale = 1f });

        protected void Ring(Vector3 pos, float size, float life, float delay = 0, bool shrink = false) => Emit(new Layer
        { role = VfxLayer.Role.Secondary, texture = VfxTexture.Ring, look = ParticleLook.Flat, position = pos,
          size = size, life = life, delay = delay, startScale = shrink ? 1f : 0.2f, endScale = shrink ? 0.1f : 1.15f });

        protected void Sparks(Vector3 pos, int count, float radius, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Secondary, look = ParticleLook.Stretched, position = pos, count = Count(count),
          size = Ctx.CellSize * 0.08f, life = 0.4f, speed = radius * 2.5f, delay = delay,
          startScale = 1f, endScale = 0.2f });

        protected void Smoke(Vector3 pos, int count, float radius, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Smoke, alphaBlend = true, position = pos, count = Count(count),
          size = Ctx.CellSize * 0.8f, spread = radius * 0.6f, speed = radius * 0.3f, rise = Ctx.CellSize * 0.5f,
          life = 1f * Ctx.Tuning.time, delay = delay, startScale = 0.5f, endScale = 1.4f });

        protected void Debris(Vector3 pos, int count, float radius, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Smoke, alphaBlend = true, position = pos, count = Count(count),
          size = Ctx.CellSize * 0.15f, speed = radius, rise = Ctx.CellSize * 4f, gravity = 2f,
          life = 0.8f, delay = delay, startScale = 1f, endScale = 0.6f });

        /// <summary>Mảnh tối văng ra, tạo tương phản với phần phát sáng.</summary>
        protected void Ink(Vector3 pos, int count, float radius, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Dark, alphaBlend = true, look = ParticleLook.Stretched, position = pos,
          count = Count(count), size = Ctx.CellSize * 0.2f, speed = radius * 2f, life = 0.55f, delay = delay,
          startScale = 1f, endScale = 0.3f });

        protected void Rise(Vector3 pos, int count, float radius, float delay = 0) => Emit(new Layer
        { role = VfxLayer.Role.Secondary, position = pos, count = Count(count), size = Ctx.CellSize * 0.15f,
          spread = radius, rise = Ctx.CellSize * 1.2f, life = 1f, delay = delay, startScale = 1f, endScale = 0f });

        /// <summary>Đánh dấu đúng từng ô, lan dần từ tâm ra.</summary>
        protected void CellRipple(float delayPerCell, float delay = 0, VfxLayer.Role role = VfxLayer.Role.Primary)
        {
            foreach (var c in Ctx.Cells)
                Emit(new Layer
                { role = role, texture = VfxTexture.Tile, look = ParticleLook.Flat,
                  position = Ctx.System.CellToWorld(c), size = Ctx.CellSize, life = 0.6f * Ctx.Tuning.time,
                  delay = delay + Vector2Int.Distance(c, Ctx.Cell) * delayPerCell,
                  startScale = 0.7f, endScale = 1f });
        }

        protected void Glow(Vector3 pos, float radius, float life, float delay = 0)
        {
            endTime = Mathf.Max(endTime, delay + life);
            StartCoroutine(GlowRoutine(pos, radius, life, delay));
        }

        private IEnumerator GlowRoutine(Vector3 pos, float radius, float life, float delay)
        {
            if (delay > 0) yield return new WaitForSeconds(delay);
            var lamp = new GameObject("Glow").AddComponent<Light>();
            lamp.transform.SetParent(transform);
            lamp.transform.position = pos + Ctx.System.Up * Ctx.CellSize;
            lamp.color = Ctx.Theme.primary;
            lamp.range = radius * 2f;
            for (float t = 0; t < life; t += Time.deltaTime)
            {
                lamp.intensity = Ctx.Theme.intensity * (1f - t / life);
                yield return null;
            }
            Destroy(lamp.gameObject);
        }

        protected void Shake(float delay = 0)
        {
            if (Ctx.Tuning.shake <= 0) return;
            StartCoroutine(After(delay, () => Ctx.System.RaiseShake(Ctx.Tuning.shake)));
            endTime = Mathf.Max(endTime, delay);
        }

        protected IEnumerator After(float delay, Action action)
        {
            if (delay > 0) yield return new WaitForSeconds(delay);
            action();
        }

        /// <summary>
        /// Dùng prefab có sẵn (vòm mesh, VFX bạn tự làm). Prefab phải rộng đúng 1 đơn vị khi scale 1,
        /// và gắn VfxLayer vào từng lớp con để nhận theme.
        /// </summary>
        protected void Prefab(GameObject prefab, Vector3 pos, float size, float life, float delay = 0)
        {
            if (prefab == null) return;
            KeepAlive(delay + life);
            StartCoroutine(After(delay, () =>
            {
                var go = Instantiate(prefab, pos, prefab.transform.rotation, transform);
                go.transform.localScale = prefab.transform.localScale * size;
                var request = new ThemeRequest { theme = Ctx.Theme };
                foreach (var part in go.GetComponentsInChildren<IVfxConfigurable>())
                    part.Configure(request, size);
                Destroy(go, life);
            }));
        }

        private sealed class ThemeRequest : VfxRequest { }

        /// <summary>Giữ VFX sống thêm (dùng cho coroutine tự viết).</summary>
        protected void KeepAlive(float seconds) => endTime = Mathf.Max(endTime, seconds);
    }
}
