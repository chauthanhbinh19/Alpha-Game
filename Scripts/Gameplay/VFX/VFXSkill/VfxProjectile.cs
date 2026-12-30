// VfxProjectile.cs - lớp nền cho đạn bay. Lớp con chỉ khai báo các lớp hình trong Layers().
// VfxSystem.Instance.Play<VfxFireBall>(targetCell, theme, from: shooterCell, onImpact: cells => { });
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public abstract class VfxProjectile : GridVfx
    {
        protected abstract string ShaderName { get; }
        protected abstract void Layers();
        protected virtual float Speed => 10f; // ô mỗi giây

        private const float FadeTime = 0.3f, ImpactTime = 0.45f;
        private float Flight => Mathf.Max(0.35f, Vector2Int.Distance(Ctx.From, Ctx.Cell) / Speed);
        protected override float ImpactDelay => Flight;

        private readonly List<Action<float>> updates = new List<Action<float>>();
        private readonly List<Material> materials = new List<Material>();
        private static Mesh quad, rock;
        private Shader shader;
        private Vector3 start, end, up, head, dir, side;
        private Quaternion face, along;
        private float shrink, fade; // sau khi trúng: đuôi co lại và mờ dần

        protected override void Build()
        {
            shader = Shader.Find(ShaderName);
            if (shader == null) { Debug.LogError($"Không tìm thấy shader {ShaderName}"); return; }
            if (quad == null) quad = Quad();
            if (rock == null) rock = Rock();

            float cell = Ctx.CellSize;
            up = Ctx.System.Up;
            start = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.6f;
            end = Ctx.Center + up * cell * 0.45f;
            if ((end - start).sqrMagnitude < cell * cell) start = end - Vector3.right * cell * 5f;
            dir = (end - start).normalized;
            side = Vector3.Cross(up, dir).normalized;

            Layers();

            // va chạm (mode 9, chung cho mọi shader đạn)
            Material boom = Mat(9, 12);
            Transform boomTf = Make(quad, boom);
            updates.Add(t =>
            {
                float k = (t - Flight) / ImpactTime;
                boomTf.gameObject.SetActive(k >= 0 && k < 1);
                boomTf.SetPositionAndRotation(end, face);
                boomTf.localScale = Vector3.one * cell * 3f;
                boom.SetFloat("_Progress", Mathf.Clamp01(k));
            });

            Flash(end, cell * 1.6f, Flight);
            Sparks(end, 22, cell * 0.8f, Flight);
            Glow(end - up * cell * 0.3f, cell * 1.6f, 0.4f, Flight);
            CellRipple(0.05f, Flight);
            Shake(Flight);

            KeepAlive(Flight + ImpactTime + 0.1f);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float total = Flight + ImpactTime;
            for (float t = 0; t < total; t += Time.deltaTime)
            {
                Camera cam = Camera.main;
                face = cam != null ? cam.transform.rotation : Quaternion.identity;
                Vector3 view = cam != null ? cam.transform.forward : -up;
                Vector3 across = Vector3.Cross(dir, view).normalized;
                along = Quaternion.LookRotation(Vector3.Cross(dir, across), across); // trục X theo hướng bay
                head = Vector3.Lerp(start, end, t / Flight);
                float after = Mathf.Clamp01((t - Flight) / FadeTime);
                shrink = 1f - after;
                fade = 1f - after;
                foreach (var update in updates) update(t);
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        // ---------- Các loại lớp ----------
        /// <summary>Dải dọc theo hướng bay. lead = phần ló ra trước đầu đạn (đơn vị: ô).</summary>
        protected void Strip(int mode, float length, float width, float lead, int order)
        {
            Material m = Mat(mode, order);
            Transform tf = Make(quad, m);
            updates.Add(t =>
            {
                float cell = Ctx.CellSize;
                float len = length * cell * Mathf.Clamp01(t / 0.12f) * Mathf.Max(0.05f, shrink);
                tf.gameObject.SetActive(fade > 0f);
                tf.SetPositionAndRotation(head + dir * (lead * cell - len * 0.5f), along);
                tf.localScale = new Vector3(len, width * cell, 1f);
                m.SetFloat("_Fade", fade);
            });
        }

        /// <summary>Thẻ quay mặt camera đặt tại đầu đạn.</summary>
        protected void Head(int mode, float size, int order)
        {
            Material m = Mat(mode, order);
            Transform tf = Make(quad, m);
            updates.Add(t =>
            {
                tf.gameObject.SetActive(t < Flight);
                tf.SetPositionAndRotation(head, face);
                tf.localScale = Vector3.one * size * Ctx.CellSize;
            });
        }

        /// <summary>Hạt rơi lại phía sau. grow: nở dần (khói). aspect > 1: kéo dài theo hướng bay.</summary>
        protected void Motes(int mode, int count, float size, float back, float spread, bool grow, float aspect, int order)
        {
            for (int i = 0; i < count; i++)
            {
                int n = i;
                Material m = Mat(mode, order, i * 1.37f);
                Transform tf = Make(quad, m);
                float ox = UnityEngine.Random.Range(-1f, 1f), oy = UnityEngine.Random.Range(-1f, 1f);
                updates.Add(t =>
                {
                    float cell = Ctx.CellSize, k = Mathf.Repeat(t * 2.2f + n * 0.618f, 1f);
                    float travel = Vector3.Distance(start, head);
                    bool visible = k * back * cell <= travel && fade > 0f; // không sinh hạt sau lưng người bắn
                    tf.gameObject.SetActive(visible);
                    if (!visible) return;
                    Vector3 pos = head - dir * k * back * cell + (side * ox + up * oy) * spread * cell * (0.3f + k);
                    float s = size * cell * (grow ? (0.4f + k * 1.3f) : (1f - k * 0.7f));
                    tf.SetPositionAndRotation(pos, aspect > 1f ? along : face);
                    tf.localScale = new Vector3(s * aspect, s, 1f);
                    m.SetFloat("_Fade", fade * (grow ? 1f - k : Mathf.Clamp01((1f - k) * 2f)));
                });
            }
        }

        /// <summary>Khối đá 3D quay tại đầu đạn.</summary>
        protected void Ball(int mode, float radius, int order)
        {
            Material m = Mat(mode, order);
            m.SetFloat("_ZWrite", 1f);
            Transform tf = Make(rock, m);
            updates.Add(t =>
            {
                tf.gameObject.SetActive(t < Flight);
                tf.SetPositionAndRotation(head, Quaternion.AngleAxis(t * 420f, side + up * 0.4f));
                tf.localScale = Vector3.one * radius * Ctx.CellSize;
            });
        }

        // ---------- Nội bộ ----------
        private Transform Make(Mesh mesh, Material m)
        {
            var go = new GameObject("Layer");
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            go.SetActive(false);
            return go.transform;
        }

        private Material Mat(int mode, int order, float seed = 0f)
        {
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
            return m;
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        private static Mesh Quad()
        {
            var mesh = new Mesh
            {
                vertices = new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f) },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) },
                triangles = new[] { 0, 1, 2, 2, 1, 3 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh Rock() // cầu lồi lõm
        {
            const int cols = 24, rows = 16;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                float a = (float)x / cols * Mathf.PI * 2f, b = (float)y / rows * Mathf.PI;
                float r = 1f + 0.2f * Mathf.Sin(5f * a) * Mathf.Sin(4f * b) + 0.12f * Mathf.Sin(3f * a + 7f * b) * Mathf.Sin(b);
                v.Add(new Vector3(Mathf.Sin(b) * Mathf.Cos(a), Mathf.Cos(b), Mathf.Sin(b) * Mathf.Sin(a)) * r);
                uv.Add(new Vector2((float)x / cols, (float)y / rows));
            }
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                int i = y * (cols + 1) + x, next = i + cols + 1;
                tri.AddRange(new[] { i, i + 1, next, i + 1, next + 1, next });
            }
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
