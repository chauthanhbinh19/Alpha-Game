// VfxKunai.cs - ném kunai. Cần VfxKunai.shader và VfxArrow.shader (dùng cho vệt đuôi).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxKunai : GridVfx
    {
        /// <summary>Model của bạn (mũi hướng +Z, dài 1 đơn vị). Để null sẽ dùng kunai dựng bằng code.</summary>
        public static GameObject CustomModel;

        protected virtual int Count => 1;
        protected virtual float Interval => 0.07f;
        protected virtual float Spread => 0f; // độ tản tại đích, tính theo ô

        private const float Windup = 0.22f, TailTime = 0.18f, Stuck = 0.9f;
        private const int Segments = 16;

        private float Flight => Mathf.Max(0.15f, Vector2Int.Distance(Ctx.From, Ctx.Cell) * 0.055f);
        protected override float ImpactDelay => Windup + Flight;

        private class Strip { public GameObject go; public Material mat; public Mesh mesh; }

        private class Knife
        {
            public float fire;
            public Vector3 from, to;
            public Transform body;
            public Vector3 baseScale;
            public Strip trail, ink, thread, cutA, cutB;
            public Transform ring;
            public Material ringMat;
        }

        private static Mesh kunaiMesh, ringMesh;
        private readonly List<Object> owned = new List<Object>();
        private readonly List<Knife> knives = new List<Knife>();
        private Material metal;
        private Shader fxShader;
        private Vector3 up;

        protected override void Build()
        {
            fxShader = Shader.Find("GameVfx/Arrow");
            Shader metalShader = Shader.Find("GameVfx/Kunai");
            if (fxShader == null || metalShader == null) { Debug.LogError("Thiếu VfxKunai.shader hoặc VfxArrow.shader"); return; }
            if (kunaiMesh == null) kunaiMesh = KunaiMesh();
            if (ringMesh == null) ringMesh = RingMesh();

            float cell = Ctx.CellSize;
            up = Ctx.System.Up;
            Vector3 origin = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.65f;
            Vector3 target = Ctx.Center + up * cell * 0.2f;
            if ((target - origin).sqrMagnitude < cell * cell) origin = target + up * cell * 6f;
            Vector3 side = Vector3.Cross(up, target - origin).normalized;
            if (side == Vector3.zero) side = Vector3.right;

            metal = Colored(new Material(metalShader));

            for (int i = 0; i < Count; i++)
            {
                float lane = Count == 1 ? 0f : (float)i / (Count - 1) * 2f - 1f;
                var k = new Knife
                {
                    fire = i * Interval, from = origin + side * lane * cell * 0.2f,
                    to = target + side * lane * Spread * cell
                };
                k.body = MakeBody();
                k.baseScale = k.body.localScale;
                k.trail = MakeStrip(0, 3, i);
                k.ink = MakeStrip(1, 4, i + 4);
                k.thread = MakeStrip(2, 5, i + 8);
                k.cutA = MakeStrip(0, 7, i);
                k.cutB = MakeStrip(0, 7, i + 2);
                k.ringMat = Fx(4, 2, i);
                k.ring = MakeObject("Ring", ringMesh, k.ringMat);
                knives.Add(k);

                float go = k.fire + Windup, hit = go + Flight;
                Flash(k.from, cell * 0.5f, k.fire + Windup * 0.5f);   // ánh thép lóe
                Sparks(k.from, 6, cell * 0.35f, go);
                Flash(k.to, cell * 0.85f, hit);
                Sparks(k.to, 18, cell * 0.7f, hit);
                Ink(k.to, 9, cell * 0.5f, hit);
                Debris(k.to - up * cell * 0.2f, 5, cell * 0.6f, hit);
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);

            CellRipple(0.04f, ImpactDelay);
            Glow(target, cell * 1.5f, 0.3f, ImpactDelay);
            Shake(ImpactDelay);
            KeepAlive((Count - 1) * Interval + ImpactDelay + Stuck);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float cell = Ctx.CellSize;
            float total = (Count - 1) * Interval + ImpactDelay + Stuck;

            for (float t = 0; t < total; t += Time.deltaTime)
            {
                foreach (var k in knives)
                {
                    float age = t - k.fire;
                    float fly = age - Windup;
                    float after = fly - Flight;
                    Vector3 dir = (k.to - k.from).normalized;
                    float length = Vector3.Distance(k.from, k.to);

                    // ---- thân kunai ----
                    k.body.gameObject.SetActive(age >= 0 && after < Stuck);
                    if (age >= 0 && after < 0)
                    {
                        float pull = Mathf.Clamp01(age / Windup);
                        float u = Mathf.Clamp01(fly / Flight);
                        Vector3 pos = fly < 0 ? k.from - dir * cell * 0.3f * pull : Vector3.Lerp(k.from, k.to, u);
                        // lộn vòng khi vung tay, sau đó xoáy quanh trục bay
                        Quaternion rot = Quaternion.LookRotation(dir, up) * (fly < 0
                            ? Quaternion.Euler((1f - pull) * 540f, 0, 0)
                            : Quaternion.Euler(0, 0, fly * 2200f));
                        k.body.SetPositionAndRotation(pos, rot);
                        k.body.localScale = k.baseScale * Mathf.Lerp(0.3f, 1f, pull);
                    }
                    else if (after >= 0 && after < Stuck) // cắm xuống đất, rung rồi thu nhỏ
                    {
                        Vector3 flat = Vector3.ProjectOnPlane(dir, up).normalized;
                        if (flat == Vector3.zero) flat = Vector3.forward;
                        Vector3 stick = (flat - up * 1.1f).normalized;
                        float wobble = Mathf.Sin(after * 60f) * 12f * Mathf.Exp(-after * 9f);
                        Vector3 pos = k.to - up * cell * 0.2f - stick * cell * 0.25f;
                        k.body.SetPositionAndRotation(pos, Quaternion.AngleAxis(wobble, Vector3.Cross(up, flat)) * Quaternion.LookRotation(stick, up));
                        k.body.localScale = k.baseScale * (1f - Mathf.InverseLerp(Stuck * 0.75f, Stuck, after));
                    }

                    // ---- vệt đuôi ----
                    float tail = Mathf.Min(0.8f, cell * 2.6f / Mathf.Max(0.01f, length));
                    float head = Mathf.Clamp01(fly / Flight);
                    float back = after > 0 ? Mathf.Lerp(1f - tail, 1f, after / TailTime) : Mathf.Max(0f, head - tail);
                    bool show = fly > 0 && after < TailTime && head - back > 0.001f;
                    Vector3 a = Vector3.Lerp(k.from, k.to, back), b = Vector3.Lerp(k.from, k.to, head);
                    Draw(k.trail, show, a, b, cell * 0.2f, 0f, 0f);
                    Draw(k.ink, show, a, b, cell * 0.34f, 0f, 0f);
                    Draw(k.thread, show, a, b, cell * 0.05f, cell * 0.18f, t * 30f);

                    // ---- hai nhát cắt chữ X khi trúng ----
                    bool cut = after >= 0 && after < 0.22f;
                    float open = Mathf.Clamp01(after / 0.07f);
                    float thin = 1f - Mathf.InverseLerp(0.07f, 0.22f, after);
                    Camera cam = Camera.main;
                    Vector3 rightV = cam != null ? cam.transform.right : Vector3.right;
                    Vector3 upV = cam != null ? cam.transform.up : up;
                    Vector3 d1 = (rightV + upV).normalized * cell * 0.75f, d2 = (rightV - upV).normalized * cell * 0.75f;
                    Draw(k.cutA, cut, k.to - d1, k.to - d1 + d1 * 2f * open, cell * 0.22f * thin, 0f, 0f);
                    Draw(k.cutB, cut, k.to - d2, k.to - d2 + d2 * 2f * open, cell * 0.22f * thin, 0f, 0f);

                    // ---- vòng nén khí lúc rời tay ----
                    float ring = fly / 0.22f;
                    k.ring.gameObject.SetActive(ring >= 0 && ring < 1);
                    k.ring.SetPositionAndRotation(k.from, Quaternion.LookRotation(dir, up));
                    k.ring.localScale = Vector3.one * cell * Mathf.Lerp(0.15f, 0.8f, ring);
                    k.ringMat.SetFloat("_Progress", Mathf.Clamp01(ring));
                }
                metal.SetFloat("_Heat", 1f - 0.7f * Mathf.InverseLerp(ImpactDelay, total, t));
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        // Dải quay mặt về camera từ a đến b
        private void Draw(Strip s, bool visible, Vector3 a, Vector3 b, float width, float twist, float phase)
        {
            s.go.SetActive(visible && (b - a).sqrMagnitude > 0.00001f);
            if (!s.go.activeSelf) return;
            s.go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            Camera cam = Camera.main;
            Vector3 tangent = (b - a).normalized;
            var verts = new Vector3[(Segments + 1) * 2];
            for (int i = 0; i <= Segments; i++)
            {
                float x = (float)i / Segments;
                Vector3 p = Vector3.Lerp(a, b, x);
                Vector3 view = cam != null ? (cam.transform.position - p).normalized : up;
                Vector3 side = Vector3.Cross(tangent, view).normalized;
                if (twist > 0) p += (side * Mathf.Cos(phase - x * 12f) + Vector3.Cross(side, tangent) * Mathf.Sin(phase - x * 12f)) * twist * x;
                float w = width * 0.5f * Mathf.Sin(Mathf.Clamp01(x * 0.92f) * Mathf.PI * 0.6f);
                verts[i * 2] = p - side * w;
                verts[i * 2 + 1] = p + side * w;
            }
            s.mesh.vertices = verts;
            s.mesh.RecalculateBounds();
        }

        private Transform MakeBody()
        {
            float size = Ctx.CellSize * 0.85f;
            if (CustomModel != null)
            {
                var model = Instantiate(CustomModel, transform);
                model.transform.localScale = CustomModel.transform.localScale * size;
                return model.transform;
            }
            var body = MakeObject("Kunai", kunaiMesh, metal);
            body.localScale = Vector3.one * size;
            return body;
        }

        private Transform MakeObject(string objectName, Mesh mesh, Material mat)
        {
            var go = new GameObject(objectName);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go.transform;
        }

        private Material Colored(Material m)
        {
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Dark", theme.dark);
            owned.Add(m);
            return m;
        }

        private Material Fx(int mode, int order, int seed)
        {
            var m = Colored(new Material(fxShader) { renderQueue = 3000 + order });
            m.SetFloat("_Intensity", Ctx.Theme.intensity * Ctx.Tuning.brightness);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_Seed", seed * 2.3f);
            return m;
        }

        private Strip MakeStrip(int mode, int order, int seed)
        {
            var mesh = new Mesh();
            var uv = new Vector2[(Segments + 1) * 2];
            var tri = new List<int>();
            for (int i = 0; i <= Segments; i++)
            {
                uv[i * 2] = new Vector2((float)i / Segments, 0);
                uv[i * 2 + 1] = new Vector2((float)i / Segments, 1);
                if (i == Segments) continue;
                int a = i * 2;
                tri.AddRange(new[] { a, a + 1, a + 2, a + 2, a + 1, a + 3 });
            }
            mesh.vertices = new Vector3[uv.Length];
            mesh.uv = uv;
            mesh.triangles = tri.ToArray();
            owned.Add(mesh);
            var mat = Fx(mode, order, seed);
            return new Strip { go = MakeObject("Strip", mesh, mat).gameObject, mat = mat, mesh = mesh };
        }

        protected override void Cleanup()
        {
            foreach (var o in owned) Destroy(o);
        }

        // ---------- Mesh: kunai trơn một lưỡi, dài 1 đơn vị, mũi hướng +Z ----------
        private static Mesh KunaiMesh()
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>();
            void Tri(Vector3 a, Vector3 b, Vector3 c, float part)
            {
                v.Add(a); v.Add(b); v.Add(c);
                uv.Add(new Vector2(part, a.z)); uv.Add(new Vector2(part, b.z)); uv.Add(new Vector2(part, c.z));
            }
            // lưỡi hình lá
            Vector3 tip = new Vector3(0, 0, 0.55f), neck = new Vector3(0, 0, -0.02f);
            Vector3[] mid = { new Vector3(0.13f, 0, 0.14f), new Vector3(0, 0.035f, 0.14f),
                              new Vector3(-0.13f, 0, 0.14f), new Vector3(0, -0.035f, 0.14f) };
            for (int i = 0; i < 4; i++)
            {
                Tri(mid[i], mid[(i + 1) % 4], tip, 0);
                Tri(mid[(i + 1) % 4], mid[i], neck, 0);
            }
            // cán
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f, b = (i + 1) * Mathf.PI / 4f;
                var p = new Vector3(Mathf.Cos(a), Mathf.Sin(a)) * 0.034f;
                var q = new Vector3(Mathf.Cos(b), Mathf.Sin(b)) * 0.034f;
                Vector3 f = Vector3.back * 0.01f, r = Vector3.back * 0.33f;
                Tri(p + f, q + f, p + r, 1);
                Tri(p + r, q + f, q + r, 1);
            }
            // vòng chuôi
            const int seg = 20;
            var center = new Vector3(0, 0, -0.39f);
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg, b = (i + 1) * Mathf.PI * 2f / seg;
                var p = new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a));
                var q = new Vector3(Mathf.Sin(b), 0, Mathf.Cos(b));
                Vector3 y = Vector3.up * 0.018f;
                foreach (var h in new[] { y, -y })
                {
                    Tri(center + p * 0.072f + h, center + q * 0.072f + h, center + p * 0.042f + h, 2);
                    Tri(center + p * 0.042f + h, center + q * 0.072f + h, center + q * 0.042f + h, 2);
                }
                foreach (float radius in new[] { 0.072f, 0.042f })
                {
                    Tri(center + p * radius + y, center + p * radius - y, center + q * radius + y, 2);
                    Tri(center + q * radius + y, center + p * radius - y, center + q * radius - y, 2);
                }
            }
            var tris = new int[v.Count];
            for (int i = 0; i < tris.Length; i++) tris[i] = i;
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh RingMesh()
        {
            const int cols = 40;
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

    /// <summary>Ném 3 kunai xòe quạt.</summary>
    public class VfxKunaiFan : VfxKunai
    {
        protected override int Count => 3;
        protected override float Spread => 1f;
    }
}
