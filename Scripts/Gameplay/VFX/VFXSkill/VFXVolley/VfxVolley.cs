// VfxVolley.cs - bắn liên thanh. Cần VfxVolley.shader.
// VfxVolley.Fire(fromCell, toCell, VfxThemeId.Lightning, bullets: 47, onShot: i => { /* trừ máu */ });
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxVolley : GridVfx
    {
        private const float Windup = 0.18f, HitTime = 0.18f, MuzzleTime = 0.08f;

        private static int pendingBullets = 12;
        private static float pendingInterval = 0.06f;

        public int Bullets { get; private set; }
        public float Interval { get; private set; }
        /// <summary>Gọi mỗi khi một viên chạm đích, tham số là số thứ tự viên.</summary>
        public Action<int> OnShot;
        /// <summary>Cứ mỗi N viên có một viên màu tương phản. 0 = tắt.</summary>
        public int AccentEvery = 5;

        public static VfxVolley Fire(Vector2Int from, Vector2Int to, VfxThemeId theme, int bullets,
                                     float interval = 0.06f, Action<int> onShot = null)
        {
            pendingBullets = Mathf.Max(1, bullets);
            pendingInterval = Mathf.Max(0.02f, interval);
            var fx = VfxSystem.Instance.Play<VfxVolley>(to, theme, from: from);
            fx.OnShot = onShot;
            pendingBullets = 12;
            pendingInterval = 0.06f;
            return fx;
        }

        private class Slot { public Transform bolt, muzzle, hit, flare; public int index = -1; public Vector3 offset; }

        private static Mesh quad, flat;
        private readonly List<Material> materials = new List<Material>();
        private Shader shader;
        private MaterialPropertyBlock block;
        private Slot[] slots;
        private Transform lane, aura;
        private Vector3 start, end, up;
        private float flight;

        protected override float ImpactDelay => Windup + flight;

        protected override void Build()
        {
            shader = Shader.Find("GameVfx/Volley");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Volley"); return; }
            if (quad == null) quad = Quad(false);
            if (flat == null) flat = Quad(true);
            block = new MaterialPropertyBlock();

            Bullets = pendingBullets;
            Interval = pendingInterval;
            float cell = Ctx.CellSize;
            up = Ctx.System.Up;
            start = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.55f;
            end = Ctx.Center + up * cell * 0.45f;
            if ((end - start).sqrMagnitude < cell * cell) start = end - Vector3.right * cell * 5f;
            flight = Mathf.Max(0.1f, Vector3.Distance(start, end) / (cell * 22f));

            // chỉ tạo đủ số viên bay cùng lúc rồi dùng lại, 100 viên cũng nhẹ
            int count = Mathf.Min(Bullets, Mathf.CeilToInt((flight + HitTime) / Interval) + 1);
            Material bolt = Mat(0, 4), muzzle = Mat(1, 5), hit = Mat(2, 6), flare = Mat(3, 3);
            slots = new Slot[count];
            for (int i = 0; i < count; i++)
                slots[i] = new Slot { bolt = Make(quad, bolt), muzzle = Make(quad, muzzle), hit = Make(quad, hit), flare = Make(quad, flare) };
            lane = Make(flat, Mat(4, 0));
            aura = Make(flat, Mat(5, 1));

            Glow(start - up * cell * 0.4f, cell * 1.5f, Windup + Bullets * Interval);
            KeepAlive(Total);
            StartCoroutine(Animate());
        }

        private float Total => Windup + (Bullets - 1) * Interval + flight + HitTime + 0.2f;

        private IEnumerator Animate()
        {
            float cell = Ctx.CellSize;
            Vector3 dir = (end - start).normalized;
            Vector3 side = Vector3.Cross(up, dir).normalized;
            float length = Vector3.Distance(start, end);
            int next = 0, landed = 0;
            Quaternion ground = Quaternion.LookRotation(Vector3.Cross(dir, up), up); // trục X theo đường đạn

            for (float t = 0; t < Total; t += Time.deltaTime)
            {
                Camera cam = Camera.main;
                Quaternion face = cam != null ? cam.transform.rotation : Quaternion.identity;
                Vector3 view = cam != null ? cam.transform.forward : -up;
                Vector3 across = Vector3.Cross(dir, view).normalized;
                Quaternion along = Quaternion.LookRotation(Vector3.Cross(dir, across), across);

                while (next < Bullets && t >= Windup + next * Interval) // nạp viên mới vào slot
                {
                    var s = slots[next % slots.Length];
                    s.index = next;
                    // hai nòng luân phiên, lệch ngẫu nhiên một chút
                    s.offset = side * ((next % 2 == 0 ? 0.22f : -0.22f) + UnityEngine.Random.Range(-0.08f, 0.08f)) * cell
                             + up * UnityEngine.Random.Range(-0.08f, 0.1f) * cell;
                    next++;
                }

                while (landed < next && t >= Windup + landed * Interval + flight)
                {
                    OnShot?.Invoke(landed);
                    if (landed % 8 == 7) Ctx.System.RaiseShake(0.06f);
                    landed++;
                }

                foreach (var s in slots)
                {
                    float age = s.index < 0 ? -1f : t - (Windup + s.index * Interval);
                    float alt = AccentEvery > 0 && s.index % AccentEvery == AccentEvery - 1 ? 1f : 0f;
                    Vector3 a = start + s.offset, b = end + s.offset * 0.5f;

                    float travel = age / flight * length;
                    float size = Mathf.Min(cell * 2.3f, travel);
                    bool flying = age >= 0 && age < flight && size > 0.001f;
                    Vector3 head = Vector3.Lerp(a, b, age / flight);
                    Draw(s.bolt, flying, head - (b - a).normalized * size * 0.5f, along, new Vector3(size, cell * 0.75f, 1f), 0f, alt);

                    bool flash = age >= 0 && age < MuzzleTime;
                    Draw(s.muzzle, flash, a + dir * cell * 0.45f, along, new Vector3(cell * 1.2f, cell * 0.8f, 1f), age / MuzzleTime, alt);
                    Draw(s.flare, flash, a, face, new Vector3(cell * 3.2f, cell * 0.35f, 1f), age / MuzzleTime, alt);

                    float after = age - flight;
                    Draw(s.hit, age >= 0 && after >= 0 && after < HitTime, b, face, Vector3.one * cell * 1.3f, after / HitTime, alt);
                }

                float power = Mathf.Clamp01(t / Windup) * Mathf.Clamp01((Total - t) / 0.3f);
                Draw(lane, t > Windup, (start + end) * 0.5f - up * (Vector3.Dot((start + end) * 0.5f - Ctx.Center, up) - cell * 0.04f),
                     ground, new Vector3(length, 1f, cell * 1.3f), power, 0f);
                Draw(aura, true, start - up * cell * 0.5f, ground, Vector3.one * cell * (1.2f + 0.06f * Mathf.Sin(t * 30f)), power, 0f);
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private void Draw(Transform tf, bool visible, Vector3 pos, Quaternion rot, Vector3 scale, float progress, float alt)
        {
            tf.gameObject.SetActive(visible);
            if (!visible) return;
            tf.SetPositionAndRotation(pos, rot);
            tf.localScale = scale;
            block.SetFloat("_Progress", Mathf.Clamp01(progress));
            block.SetFloat("_Alt", alt);
            tf.GetComponent<Renderer>().SetPropertyBlock(block);
        }

        private Transform Make(Mesh mesh, Material mat)
        {
            var go = new GameObject("Layer");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            go.SetActive(false);
            return go.transform;
        }

        private Material Mat(int mode, int order)
        {
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetFloat("_Mode", mode);
            materials.Add(m);
            return m;
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        private static Mesh Quad(bool ground) // rộng 1 đơn vị, uv.x theo trục X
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
