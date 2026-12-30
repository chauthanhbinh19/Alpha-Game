// VfxShot.cs - lớp nền cho bộ đạn đầy đủ: lửa nòng, đạn, vệt bay, va chạm, mảnh văng, khói, vệt đất.
// VfxSystem.Instance.Play<VfxStarBloom>(targetCell, theme, from: shooterCell, onImpact: cells => { });
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public struct ShotSpec
    {
        public float speed;                       // ô mỗi giây
        public float head, spin;                  // cỡ đầu đạn, độ xoay (độ/giây)
        public bool headAlong;                    // đầu đạn xoay theo hướng bay
        public float trailLength, trailWidth;
        public int motes; public float moteSize, moteBack, moteSpread, moteSpin, moteAspect;
        public int burst; public float burstSize, burstSpeed, burstGravity, burstAspect;
        public float impact, ground;
        public int smoke;
    }

    public abstract class VfxShot : GridVfx
    {
        protected abstract string ShaderName { get; }
        protected abstract ShotSpec Spec { get; }

        private const float ImpactTime = 0.55f, After_ = 1f, MuzzleTime = 0.16f;
        private float flight;
        protected override float ImpactDelay => flight;

        private readonly List<Action<float>> updates = new List<Action<float>>();
        private readonly List<Material> materials = new List<Material>();
        private static Mesh quad, flat;
        private Shader shader;
        private Vector3 start, end, up, dir, side, head;
        private Quaternion face, along;
        private float dirAngle;

        protected override void Build()
        {
            shader = Shader.Find(ShaderName);
            if (shader == null) { Debug.LogError($"Không tìm thấy shader {ShaderName}"); return; }
            if (quad == null) quad = Quad(false);
            if (flat == null) flat = Quad(true);

            ShotSpec s = Spec;
            float cell = Ctx.CellSize;
            up = Ctx.System.Up;
            start = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.6f;
            end = Ctx.Center + up * cell * 0.45f;
            if ((end - start).sqrMagnitude < cell * cell) start = end - Vector3.right * cell * 5f;
            dir = (end - start).normalized;
            side = Vector3.Cross(up, dir).normalized;
            flight = Mathf.Max(0.25f, Vector3.Distance(start, end) / (cell * s.speed));

            // ---- lửa nòng ----
            Card(5, 9, 0f, t => t < MuzzleTime, (tf, t) => Set(tf, start, face, cell * 1.5f), t => t / MuzzleTime);

            // ---- vệt và đầu đạn ----
            Card(1, 3, 0f, t => t < flight + 0.2f, (tf, t) =>
            {
                float travel = Vector3.Distance(start, head);
                float shrink = 1f - Mathf.Clamp01((t - flight) / 0.2f);
                float len = Mathf.Min(s.trailLength * cell, travel + cell * 0.2f) * Mathf.Max(0.05f, shrink);
                tf.SetPositionAndRotation(head - dir * len * 0.5f, along);
                tf.localScale = new Vector3(len, s.trailWidth * cell, 1f);
            }, null);
            Card(0, 6, 0f, t => t < flight, (tf, t) =>
                Set(tf, head, s.headAlong ? along : face * Quaternion.Euler(0, 0, t * s.spin), s.head * cell), null);

            // ---- hạt rải dọc đường bay ----
            for (int i = 0; i < s.motes; i++)
            {
                int n = i;
                float at = (i + 0.5f) / s.motes;                    // vị trí sinh trên đường bay
                float ox = Hash(i * 3 + 1) * 2 - 1, oy = Hash(i * 3 + 2) * 2 - 1;
                Card(2, 4, i * 1.37f, t => t >= at * flight && t < at * flight + 0.75f, (tf, t) =>
                {
                    float k = (t - at * flight) / 0.75f;
                    Vector3 pos = Vector3.Lerp(start, end, at) + (side * ox + up * oy) * s.moteSpread * cell * (0.3f + k * 0.7f);
                    float size = s.moteSize * cell * (0.6f + Hash(n * 7) * 0.8f) * (1f - k * k);
                    Quaternion rot = s.moteAspect > 1.5f ? along : face * Quaternion.Euler(0, 0, s.moteSpin * k + n * 47f);
                    tf.SetPositionAndRotation(pos, rot);
                    tf.localScale = new Vector3(size * s.moteAspect, size, 1f);
                }, null);
            }

            // ---- va chạm ----
            Card(4, 8, 0f, t => t >= flight && t < flight + ImpactTime,
                 (tf, t) => Set(tf, end, face, s.impact * cell), t => (t - flight) / ImpactTime);
            Card(6, -10, 0f, t => t >= flight && t < flight + After_, (tf, t) =>
            {
                tf.SetPositionAndRotation(Ctx.Center + up * cell * 0.04f, Quaternion.FromToRotation(Vector3.up, up));
                tf.localScale = Vector3.one * s.ground * cell;
            }, t => (t - flight) / After_);

            for (int i = 0; i < s.burst; i++)
            {
                float a = i * 2.39996f + Hash(i) * 0.6f, v = (0.45f + Hash(i + 40) * 0.75f) * s.burstSpeed;
                float life = 0.45f + Hash(i + 80) * 0.45f, size = 0.6f + Hash(i + 120) * 0.8f;
                Card(3, 7, i * 2.11f, t => t >= flight && t < flight + life, (tf, t) =>
                {
                    float k = (t - flight) / life, ease = 1f - Mathf.Pow(1f - k, 3f);
                    var vel = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * v;
                    Vector2 pos = vel * ease + Vector2.down * s.burstGravity * k * k;
                    Vector2 motion = vel * 3f * (1f - k) * (1f - k) + Vector2.down * s.burstGravity * 2f * k;
                    float roll = s.burstAspect > 1.2f ? Mathf.Atan2(motion.y, motion.x) * Mathf.Rad2Deg : k * 260f + a * 57f;
                    tf.SetPositionAndRotation(end + face * (Vector3)pos * cell, face * Quaternion.Euler(0, 0, roll));
                    float d = s.burstSize * cell * size * (1f - k * k * 0.75f);
                    tf.localScale = new Vector3(d * s.burstAspect, d, 1f);
                }, null);
            }

            for (int i = 0; i < s.smoke; i++)
            {
                float ox = Hash(i + 200) * 2 - 1, oy = Hash(i + 240) * 2 - 1, delay = Hash(i + 280) * 0.12f;
                Card(7, 2, i * 3.1f, t => t >= flight + delay && t < flight + After_, (tf, t) =>
                {
                    float k = (t - flight - delay) / (After_ - delay);
                    Vector3 pos = end + face * new Vector3(ox, oy + k, 0) * cell * 0.7f * (0.4f + k);
                    Set(tf, pos, face, cell * (0.6f + k * 1.1f));
                }, t => (t - flight - delay) / (After_ - delay));
            }

            Sparks(end, 14, cell * 0.8f, flight);
            Glow(start - up * cell * 0.3f, cell * 1.4f, 0.2f);
            Glow(end - up * cell * 0.3f, cell * 2f, 0.45f, flight);
            Shake(flight);
            CellRipple(0.05f, flight);

            KeepAlive(flight + After_);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            for (float t = 0; t < flight + After_; t += Time.deltaTime)
            {
                Camera cam = Camera.main;
                face = cam != null ? cam.transform.rotation : Quaternion.identity;
                Vector3 view = cam != null ? cam.transform.forward : -up;
                Vector3 across = Vector3.Cross(dir, view).normalized;
                along = Quaternion.LookRotation(Vector3.Cross(dir, across), across); // trục X theo hướng bay
                head = Vector3.Lerp(start, end, t / flight);
                foreach (var update in updates) update(t);
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private void Card(int mode, int order, float seed, Func<float, bool> visible, Action<Transform, float> place, Func<float, float> progress)
        {
            var go = new GameObject("Mode" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mode == 6 ? flat : quad;
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Dark", theme.dark);
            m.SetFloat("_Intensity", theme.intensity);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_Seed", seed);
            materials.Add(m);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            go.SetActive(false);
            updates.Add(t =>
            {
                bool on = visible(t);
                go.SetActive(on);
                if (!on) return;
                place(go.transform, t);
                if (progress != null) m.SetFloat("_Progress", Mathf.Clamp01(progress(t)));
            });
        }

        private static void Set(Transform tf, Vector3 pos, Quaternion rot, float size)
        {
            tf.SetPositionAndRotation(pos, rot);
            tf.localScale = Vector3.one * size;
        }

        private static float Hash(int n) => Mathf.Repeat(Mathf.Sin(n * 91.7f) * 43758.5f, 1f);

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        private static Mesh Quad(bool ground)
        {
            Vector3 y = ground ? Vector3.forward : Vector3.up;
            var mesh = new Mesh
            {
                vertices = new[] { (-Vector3.right - y) * 0.5f, (-Vector3.right + y) * 0.5f, (Vector3.right - y) * 0.5f, (Vector3.right + y) * 0.5f },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) },
                triangles = new[] { 0, 1, 2, 2, 1, 3 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
