// VfxPortal.cs - cổng dịch chuyển. Cần VfxPortal.shader (Built-in).
// var portal = VfxSystem.Instance.Play<VfxPortal>(cell, theme);  portal.Duration = 10;  portal.Close();
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxPortal : GridVfx
    {
        private const float OpenTime = 0.55f, CloseTime = 0.45f, After_ = 0.6f;
        private const int MoteCount = 28, OrbCount = 5;

        /// <summary>Thời gian mở (giây). 0 hoặc âm = mở đến khi gọi Close().</summary>
        public float Duration { get; set; } = 4f;
        private bool closeRequested;
        public void Close() => closeRequested = true;

        protected override float ImpactDelay => OpenTime;

        private static Mesh disc, rim, wisp, crystal, quad;
        private readonly List<Material> materials = new List<Material>();
        private readonly List<Transform> wisps = new List<Transform>(), stones = new List<Transform>();
        private readonly List<Transform> motes = new List<Transform>(), orbs = new List<Transform>();
        private Transform halo, vortex, rimA, rimB;
        private Light lamp;
        private Shader shader;
        private float radius;

        protected override void Build()
        {
            shader = Shader.Find("GameVfx/Portal");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Portal"); return; }
            BuildMeshes();

            transform.rotation = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);
            radius = Ctx.Span * 0.5f;
            Vector3 center = Ctx.Center;

            halo = Make(disc, Mat(6, -10));
            vortex = Make(disc, Mat(0, -9));
            rimA = Make(rim, Mat(1, -8));
            rimB = Make(rim, Mat(1, -7, 8f));

            Material orbMat = Mat(4, -6);
            for (int i = 0; i < OrbCount; i++) orbs.Add(Make(quad, orbMat));
            Material moteMat = Mat(5, -3);
            for (int i = 0; i < MoteCount; i++) motes.Add(Make(quad, moteMat));
            Material stoneMat = Mat(3, -4);
            stoneMat.SetFloat("_ZWrite", 1);
            for (int i = 0; i < 5 + (int)Ctx.Tier; i++) stones.Add(Make(crystal, stoneMat));
            for (int i = 0; i < 3; i++) wisps.Add(Make(wisp, Mat(2, -2, i * 4.1f)));

            lamp = new GameObject("PortalLight").AddComponent<Light>();
            lamp.transform.SetParent(transform, false);
            lamp.transform.localPosition = Vector3.up * Ctx.CellSize * 0.6f;
            lamp.color = Ctx.Theme.primary;
            lamp.range = radius * 4f;
            lamp.intensity = 0f;

            Ring(center, Ctx.Span * 1.2f, 0.3f, shrink: true);
            Flash(center, Ctx.Span * 0.9f, 0.15f);
            Sparks(center, 26, radius, 0.2f);
            Ink(center, 14, radius, 0.2f);
            CellRipple(0.06f, 0.2f);
            Shake(0.2f);

            KeepAlive(OpenTime + CloseTime + After_);
            StartCoroutine(Animate(center));
        }

        private IEnumerator Animate(Vector3 center)
        {
            float t = 0, closing = -1;
            Vector3 up = Vector3.up;

            while (closing < 0 || t < closing + CloseTime)
            {
                if (closing < 0 && t >= OpenTime && (closeRequested || (Duration > 0 && t >= OpenTime + Duration)))
                {
                    closing = t;
                    // các khối hạt nhận delay tính từ lúc gọi
                    Sparks(center, 30, radius * 1.2f, CloseTime * 0.8f);
                    Flash(center, Ctx.Span, CloseTime * 0.8f);
                    Ring(center, Ctx.Span * 1.4f, 0.35f, CloseTime * 0.8f);
                    Smoke(center, 5, radius, CloseTime * 0.8f);
                }
                KeepAlive(t + CloseTime + After_ + 0.5f); // giữ sống khi còn mở

                float o = Mathf.Clamp01(t / OpenTime);
                float open = 1f + 2.7f * Mathf.Pow(o - 1f, 3) + 1.7f * Mathf.Pow(o - 1f, 2); // bung quá đà rồi thu về
                float c = closing < 0 ? 0f : Mathf.Clamp01((t - closing) / CloseTime);
                float s = open * (1f - c * c * c);
                float breathe = 1f + 0.03f * Mathf.Sin(t * 5f);
                float unit = radius * s;
                float cell = Ctx.CellSize;

                Place(halo, up * cell * 0.02f, unit * 1.5f, 0f);
                Place(vortex, up * cell * 0.04f, unit * 0.92f * breathe, 0f);
                Place(rimA, up * cell * 0.06f, unit * breathe, t * -40f);
                Place(rimB, up * cell * 0.14f, unit * 0.93f, t * 65f);

                for (int i = 0; i < wisps.Count; i++)
                {
                    Place(wisps[i], up * cell * (0.1f + 0.12f * i), unit * (1.12f + 0.1f * i), t * (150f + 45f * i) + i * 120f);
                    wisps[i].localRotation *= Quaternion.Euler(7f * Mathf.Sin(t * 2f + i), 0, 7f * Mathf.Cos(t * 1.7f + i));
                }
                for (int i = 0; i < stones.Count; i++)
                {
                    float a = (float)i / stones.Count * Mathf.PI * 2f - t * 0.9f;
                    var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                    stones[i].localPosition = dir * radius * Mathf.Lerp(2f, 1.18f, open) * (1f - c)
                                            + up * cell * (0.28f + 0.09f * Mathf.Sin(t * 3f + i * 2f) + c * 0.8f);
                    stones[i].localRotation = Quaternion.LookRotation(dir) * Quaternion.Euler(-18f, 0, t * 70f);
                    stones[i].localScale = Vector3.one * cell * 0.28f * s;
                }
                Camera cam = Camera.main;
                Quaternion face = cam != null ? cam.transform.rotation : Quaternion.identity;
                for (int i = 0; i < motes.Count; i++) // xoắn ốc từ ngoài vào tâm
                {
                    float k = Mathf.Repeat(t * (0.55f + (i % 5) * 0.06f) + i * 0.6180339f, 1f);
                    float a = i * 2.39996f + k * 5f;
                    float dist = radius * Mathf.Lerp(1.75f, 0.1f, k * k);
                    motes[i].localPosition = new Vector3(Mathf.Cos(a) * dist, cell * Mathf.Lerp(0.55f, 0.08f, k), Mathf.Sin(a) * dist);
                    motes[i].rotation = face;
                    motes[i].localScale = Vector3.one * cell * 0.06f * Mathf.Sin(k * Mathf.PI) * s;
                }
                for (int i = 0; i < orbs.Count; i++)
                {
                    float a = i * 2.1f + t * (0.5f + i * 0.13f);
                    float dist = unit * (0.15f + 0.08f * i);
                    orbs[i].localPosition = new Vector3(Mathf.Cos(a) * dist, cell * (0.1f + 0.05f * Mathf.Sin(t * 2f + i)), Mathf.Sin(a) * dist);
                    orbs[i].rotation = face;
                    orbs[i].localScale = Vector3.one * unit * (i == 0 ? 0.17f : 0.05f + 0.012f * i);
                }
                lamp.intensity = Ctx.Theme.intensity * 0.8f * s * breathe;

                yield return null;
                t += Time.deltaTime;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private static void Place(Transform tf, Vector3 pos, float size, float yaw)
        {
            tf.localPosition = pos;
            tf.localScale = new Vector3(size, size, size);
            tf.localRotation = Quaternion.Euler(0, yaw, 0);
        }

        private Transform Make(Mesh mesh, Material mat)
        {
            var go = new GameObject("Layer");
            go.transform.SetParent(transform, false);
            go.transform.localScale = Vector3.zero;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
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
            m.SetFloat("_Intensity", theme.intensity * Ctx.Tuning.brightness);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_Seed", seed);
            materials.Add(m);
            return m;
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        // ---------- Mesh ----------
        private static void BuildMeshes()
        {
            if (disc == null) disc = Surface(1, 1, (u, v) => new Vector3(u * 2f - 1f, 0, v * 2f - 1f));
            if (quad == null) quad = Surface(1, 1, (u, v) => new Vector3(u * 2f - 1f, v * 2f - 1f, 0));
            if (rim == null) rim = Surface(72, 3, (u, v) => Around(u, 0.72f + v * 0.62f, Mathf.Sin(v * Mathf.PI) * 0.1f));
            if (wisp == null) // cung 230 độ, dâng dần lên
                wisp = Surface(64, 2, (u, v) => Around(u * 0.64f, 0.88f + v * 0.36f * Mathf.Sin(u * Mathf.PI), u * 0.3f + v * 0.12f));
            if (crystal == null) crystal = Crystal();
        }

        private static Vector3 Around(float turn, float r, float y)
        {
            float a = turn * Mathf.PI * 2f;
            return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        }

        private static Mesh Surface(int cols, int rows, System.Func<float, float, Vector3> point)
        {
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                float u = (float)x / cols, w = (float)y / rows;
                v.Add(point(u, w));
                uv.Add(new Vector2(u, w));
            }
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                int i = y * (cols + 1) + x, up = i + cols + 1;
                tri.AddRange(new[] { i, up, i + 1, i + 1, up, up + 1 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh Crystal() // hướng +Z, mũi quay ra ngoài
        {
            Vector3[] side = { new Vector3(0.22f, 0, 0), new Vector3(0, 0.22f, 0), new Vector3(-0.22f, 0, 0), new Vector3(0, -0.22f, 0) };
            var v = new List<Vector3>(); var uv = new List<Vector2>();
            for (int i = 0; i < 4; i++)
            {
                Vector3 a = side[i], b = side[(i + 1) % 4];
                v.Add(a); v.Add(b); v.Add(Vector3.forward * 0.8f);
                uv.Add(Vector2.zero); uv.Add(Vector2.zero); uv.Add(Vector2.up);
                v.Add(b); v.Add(a); v.Add(Vector3.back * 0.4f);
                uv.Add(Vector2.zero); uv.Add(Vector2.zero); uv.Add(Vector2.zero);
            }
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
    }
}
