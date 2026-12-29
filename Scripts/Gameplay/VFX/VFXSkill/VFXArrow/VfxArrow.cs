// VfxArrow.cs - mũi tên năng lượng bay từ ô "from" đến ô đích. Cần VfxArrow.shader (Built-in).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxArrow : GridVfx
    {
        private const float Charge = 0.4f, TailTime = 0.25f, After_ = 0.9f;
        private const int Segments = 32;

        private float Distance => Vector2Int.Distance(Ctx.From, Ctx.Cell);
        private float Flight => Mathf.Max(0.2f, Distance * 0.07f);
        protected override float ImpactDelay => Charge + Flight;

        private class Part
        {
            public Transform tf;
            public Material mat;
            public Mesh mesh; // chỉ dùng cho dải đuôi
            public void Set(float progress, float fade)
            { mat.SetFloat("_Progress", progress); mat.SetFloat("_Fade", fade); }
        }

        private static Mesh arrowMesh, spikeMesh, ringMesh, groundMesh;
        private readonly List<Object> owned = new List<Object>();
        private readonly List<Part> spikes = new List<Part>();
        private readonly List<Vector3> spikeDirs = new List<Vector3>();
        private Part arrow, trail, ink, threadA, threadB, mark, launchRing;
        private Vector3 start, end, up;
        private float arc;

        protected override void Build()
        {
            Shader shader = Shader.Find("GameVfx/Arrow");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Arrow"); return; }
            BuildMeshes();

            float cell = Ctx.CellSize;
            up = Ctx.System.Up;
            start = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.6f;
            end = Ctx.Center + up * cell * 0.3f;
            if (Distance < 0.5f) start = end + up * cell * 8f; // cùng ô: bắn từ trên xuống
            arc = Distance < 0.5f ? 0f : cell * Mathf.Min(2f, Distance * 0.12f);
            float hit = ImpactDelay;
            Vector3 ground = Ctx.Center;

            arrow = Make(shader, arrowMesh, 3, 6);
            trail = MakeRibbon(shader, 0, 3, 0f);
            ink = MakeRibbon(shader, 1, 4, 5f);
            threadA = MakeRibbon(shader, 2, 5, 2f);
            threadB = MakeRibbon(shader, 2, 5, 9f);
            launchRing = Make(shader, ringMesh, 4, 2);
            mark = Make(shader, groundMesh, 5, -10);
            mark.tf.SetPositionAndRotation(ground + up * cell * 0.03f, Quaternion.FromToRotation(Vector3.up, up));
            mark.tf.localScale = Vector3.one * Mathf.Max(cell * 0.8f, Ctx.Span * 0.6f);

            int count = 7 + (int)Ctx.Tier * 3;
            for (int i = 0; i < count; i++)
            {
                spikes.Add(Make(shader, spikeMesh, 6, 7));
                float a = (i + Random.value * 0.5f) / count * Mathf.PI * 2f;
                var flat = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                spikeDirs.Add(Quaternion.FromToRotation(Vector3.up, up) * (flat + Vector3.up * Random.Range(0.2f, 1.1f)).normalized);
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);

            // ---- tụ lực tại cung ----
            Ring(start, cell * 1.4f, Charge, shrink: true);
            Orb(start, cell * 0.55f, Charge);
            Rise(start - up * cell * 0.4f, 14, cell * 0.4f);
            // ---- rời cung ----
            Flash(start, cell * 1.1f, Charge);
            Sparks(start, 14, cell * 0.5f, Charge);
            // ---- trúng đích ----
            Flash(end, Mathf.Max(cell * 1.6f, Ctx.Span), hit);
            Ring(end, Mathf.Max(cell * 1.8f, Ctx.Span * 1.2f), 0.4f, hit);
            Sparks(end, 34, Mathf.Max(cell * 0.8f, Ctx.Span * 0.5f), hit);
            Ink(end, 20, Mathf.Max(cell * 0.7f, Ctx.Span * 0.45f), hit);
            Smoke(ground, 5, Ctx.Span * 0.35f, hit + 0.15f);
            CellRipple(0.05f, hit);
            Glow(ground, Mathf.Max(cell, Ctx.Span * 0.6f), 0.5f, hit);
            Shake(hit);
            if (Ctx.Tier >= VfxTier.Small) Debris(ground, 12, Ctx.Span * 0.4f, hit);

            KeepAlive(hit + After_);
            StartCoroutine(Animate());
        }

        private Vector3 Path(float u) => Vector3.LerpUnclamped(start, end, u) + up * (4f * arc * u * (1f - u));

        private IEnumerator Animate()
        {
            float cell = Ctx.CellSize, hit = ImpactDelay, total = hit + After_;
            float length = Mathf.Min(0.75f, cell * 4f / Mathf.Max(0.01f, Vector3.Distance(start, end)));
            float nextDrop = Charge;

            for (float t = 0; t < total; t += Time.deltaTime)
            {
                float u = Mathf.Clamp01((t - Charge) / Flight);
                u = u * u * 0.35f + u * 0.65f; // tăng tốc nhẹ
                bool flying = t >= Charge && t < hit;
                float after = Mathf.Clamp01((t - hit) / After_);

                // ---- mũi tên: hiện dần khi kéo cung, rồi bay ----
                Vector3 head = Path(u);
                Vector3 dir = (Path(u + 0.02f) - Path(u - 0.02f)).normalized;
                arrow.tf.gameObject.SetActive(t < hit);
                float pull = Mathf.Clamp01(t / Charge);
                arrow.tf.SetPositionAndRotation(head - dir * (flying ? 0f : cell * 0.25f * pull),
                                                Quaternion.LookRotation(dir, up) * Quaternion.Euler(0, 0, t * 900f));
                arrow.tf.localScale = Vector3.one * cell * 0.75f * Mathf.Lerp(0.2f, 1f, pull);
                arrow.Set(0f, 1f);

                // ---- đuôi: co lại về đích sau khi trúng ----
                float headU = u;
                float tailU = Mathf.Max(0f, headU - length);
                if (t > hit) tailU = Mathf.Lerp(1f - length, 1f, (t - hit) / TailTime);
                bool showTrail = t >= Charge && t < hit + TailTime;
                Ribbon(trail, showTrail, tailU, headU, cell * 0.28f, 0f, 0f);
                Ribbon(ink, showTrail, tailU, headU, cell * 0.45f, 0f, 0f);
                Ribbon(threadA, showTrail, tailU, headU, cell * 0.07f, cell * 0.3f, t * 22f);
                Ribbon(threadB, showTrail, tailU, headU, cell * 0.07f, cell * 0.3f, t * 22f + Mathf.PI);

                // vòng nén khí lúc rời cung
                float ring = Mathf.Clamp01((t - Charge) / 0.3f);
                launchRing.tf.gameObject.SetActive(t >= Charge && ring < 1f);
                launchRing.tf.SetPositionAndRotation(start, Quaternion.LookRotation((Path(0.02f) - start).normalized, up));
                launchRing.tf.localScale = Vector3.one * cell * Mathf.Lerp(0.2f, 1.1f, ring);
                launchRing.Set(ring, 1f);

                // hạt rơi lại trên đường bay
                if (flying && t >= nextDrop)
                {
                    nextDrop = t + 0.05f;
                    Emit(new Layer
                    { role = VfxLayer.Role.Secondary, position = head, count = 4, size = cell * 0.12f,
                      spread = cell * 0.2f, speed = cell * 0.6f, life = 0.35f, startScale = 1f, endScale = 0f });
                }

                // ---- trúng: gai nổ và vết nứt ----
                if (t >= hit)
                {
                    float burst = 1f - Mathf.Pow(1f - Mathf.Clamp01((t - hit) / 0.18f), 3f);
                    float shrink = Mathf.InverseLerp(0.15f, 0.55f, after);
                    float reach = Mathf.Max(cell * 0.9f, Ctx.Span * 0.4f);
                    for (int i = 0; i < spikes.Count; i++)
                    {
                        var s = spikes[i];
                        float len = reach * (0.6f + 0.4f * ((i * 37) % 10) / 10f);
                        s.tf.gameObject.SetActive(shrink < 1f);
                        s.tf.SetPositionAndRotation(end + spikeDirs[i] * len * (burst * 0.3f + shrink * 0.9f),
                                                    Quaternion.LookRotation(spikeDirs[i]));
                        float w = cell * 0.45f * (1f - shrink);
                        s.tf.localScale = new Vector3(w, w, len * burst * (1f - shrink * 0.6f));
                        s.Set(shrink, 1f);
                    }
                    mark.tf.gameObject.SetActive(true);
                    mark.Set(after, 1f - Mathf.InverseLerp(0.65f, 1f, after));
                }
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        // Dải quay mặt về camera, bám theo đường bay. twist > 0 thì xoắn quanh đường bay.
        private void Ribbon(Part part, bool visible, float from, float to, float width, float twist, float phase)
        {
            part.tf.gameObject.SetActive(visible && to - from > 0.001f);
            if (!part.tf.gameObject.activeSelf) return;
            part.tf.SetPositionAndRotation(Vector3.zero, Quaternion.identity); // đỉnh tính theo world

            Camera cam = Camera.main;
            var verts = new Vector3[(Segments + 1) * 2];
            for (int i = 0; i <= Segments; i++)
            {
                float k = (float)i / Segments, u = Mathf.Lerp(from, to, k);
                Vector3 p = Path(u);
                Vector3 tangent = (Path(u + 0.01f) - Path(u - 0.01f)).normalized;
                Vector3 view = cam != null ? (cam.transform.position - p).normalized : up;
                Vector3 side = Vector3.Cross(tangent, view).normalized;
                if (twist > 0f)
                {
                    float a = phase - k * 14f;
                    p += (side * Mathf.Cos(a) + Vector3.Cross(side, tangent) * Mathf.Sin(a)) * twist * k;
                }
                float w = width * 0.5f * Mathf.Sin(Mathf.Clamp01(k * 0.9f) * Mathf.PI * 0.5f);
                verts[i * 2] = p - side * w;
                verts[i * 2 + 1] = p + side * w;
            }
            part.mesh.vertices = verts;
            part.mesh.RecalculateBounds();
            part.Set(0f, 1f);
        }

        private Part Make(Shader shader, Mesh mesh, int mode, int order)
        {
            var go = new GameObject("Layer" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rend = go.AddComponent<MeshRenderer>();
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Dark", theme.dark);
            m.SetFloat("_Intensity", theme.intensity * Ctx.Tuning.brightness);
            m.SetFloat("_Mode", mode);
            rend.sharedMaterial = m;
            owned.Add(m);
            return new Part { tf = go.transform, mat = m };
        }

        private Part MakeRibbon(Shader shader, int mode, int order, float seed)
        {
            var mesh = new Mesh();
            var verts = new Vector3[(Segments + 1) * 2];
            var uv = new Vector2[verts.Length];
            var tri = new List<int>();
            for (int i = 0; i <= Segments; i++)
            {
                uv[i * 2] = new Vector2((float)i / Segments, 0);
                uv[i * 2 + 1] = new Vector2((float)i / Segments, 1);
                if (i == Segments) continue;
                int a = i * 2;
                tri.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 });
            }
            mesh.vertices = verts;
            mesh.uv = uv;
            mesh.triangles = tri.ToArray();
            owned.Add(mesh);
            var part = Make(shader, mesh, mode, order);
            part.mesh = mesh;
            part.mat.SetFloat("_Seed", seed);
            return part;
        }

        protected override void Cleanup()
        {
            foreach (var o in owned) Destroy(o);
        }

        // ---------- Mesh dùng chung ----------
        private static void BuildMeshes()
        {
            if (arrowMesh == null)
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>();
                Crystal(v, uv, 0.55f, -0.05f, 0.15f, 0.18f);   // đầu mũi tên
                Crystal(v, uv, 0.2f, -1.1f, -0.9f, 0.045f);    // thân
                Vector3[] fins = { Vector3.up, Vector3.down, Vector3.left, Vector3.right };
                foreach (var f in fins) // lông đuôi
                {
                    v.Add(new Vector3(0, 0, -0.7f)); v.Add(f * 0.22f + Vector3.back * 1.2f); v.Add(new Vector3(0, 0, -1.05f));
                    uv.Add(Vector2.zero); uv.Add(Vector2.up); uv.Add(Vector2.zero);
                }
                arrowMesh = Flat(v, uv);
            }
            if (spikeMesh == null)
            {
                var v = new List<Vector3>(); var uv = new List<Vector2>();
                Crystal(v, uv, 1f, 0f, 0.3f, 0.22f);
                spikeMesh = Flat(v, uv);
            }
            if (ringMesh == null) ringMesh = Ring2D();
            if (groundMesh == null)
            {
                var v = new List<Vector3> { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, -1),
                                            new Vector3(1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1) };
                var uv = new List<Vector2> { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0),
                                             new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
                groundMesh = Flat(v, uv);
            }
        }

        // Tinh thể 4 cạnh dọc trục +Z. uv.x: mặt sáng/tối, uv.y: gốc -> mũi
        private static void Crystal(List<Vector3> v, List<Vector2> uv, float tip, float tail, float mid, float r)
        {
            Vector3[] ring = { Vector3.right * r, Vector3.up * r, Vector3.left * r, Vector3.down * r };
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = ring[i] + Vector3.forward * mid, b = ring[(i + 1) % 4] + Vector3.forward * mid;
                float shade = i % 2;
                v.Add(a); v.Add(b); v.Add(Vector3.forward * tip);
                uv.Add(new Vector2(shade, 0.3f)); uv.Add(new Vector2(shade, 0.3f)); uv.Add(new Vector2(shade, 1f));
                v.Add(b); v.Add(a); v.Add(Vector3.forward * tail);
                uv.Add(new Vector2(shade, 0.3f)); uv.Add(new Vector2(shade, 0.3f)); uv.Add(new Vector2(shade, 0f));
            }
        }

        private static Mesh Flat(List<Vector3> v, List<Vector2> uv)
        {
            var tri = new int[v.Count];
            for (int i = 0; i < tri.Length; i++) tri[i] = i;
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.triangles = tri;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh Ring2D() // vòng trong mặt phẳng XY, vuông góc hướng bay
        {
            const int cols = 48;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int x = 0; x <= cols; x++)
            {
                float a = (float)x / cols * Mathf.PI * 2f;
                var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0);
                v.Add(d * 0.7f); v.Add(d);
                uv.Add(new Vector2((float)x / cols, 0)); uv.Add(new Vector2((float)x / cols, 1));
                if (x == cols) continue;
                int i = x * 2;
                tri.AddRange(new[] { i, i + 1, i + 2, i + 2, i + 1, i + 3 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.triangles = tri.ToArray();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
