// VfxBeam.cs - laser từ trời giáng xuống. Kế thừa GridVfx, cần VfxBeam.shader (Built-in).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxBeam : GridVfx
    {
        private const float Charge = 0.6f, Strike = 0.1f, Collapse = 0.35f, After_ = 0.6f;

        protected override float ImpactDelay => Charge + Strike;
        private float Hold => 0.7f * Ctx.Tuning.time;

        private class Part
        {
            public Transform tf;
            public Material mat;
            public void Set(float progress, float reveal, float fade)
            {
                mat.SetFloat("_Progress", progress);
                mat.SetFloat("_Reveal", reveal);
                mat.SetFloat("_Fade", fade);
            }
        }

        private static Mesh tube, crown, quad, annulus, helix;
        private readonly List<Material> materials = new List<Material>();
        private readonly List<Part> ribbons = new List<Part>(), waves = new List<Part>();
        private readonly List<LineRenderer> bolts = new List<LineRenderer>();
        private Part sigil, body, core, sheath, splash, splash2;
        private float radius, height;

        protected override void Build()
        {
            Shader shader = Shader.Find("GameVfx/Beam");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Beam"); return; }
            BuildMeshes();

            Vector3 center = Ctx.Center;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);
            radius = Ctx.Span * 0.24f;
            height = Ctx.CellSize * 12f;
            float hit = ImpactDelay, end = hit + Hold;

            sigil = Make(shader, quad, 4, -10);
            sigil.tf.localPosition = Vector3.up * Ctx.CellSize * 0.03f;
            body = Make(shader, tube, 0, 1);
            core = Make(shader, tube, 1, 2);
            sheath = Make(shader, tube, 2, 3);
            splash = Make(shader, crown, 7, 4);
            splash2 = Make(shader, crown, 7, 0);
            splash2.mat.SetFloat("_Seed", 9f);
            for (int i = 0; i < 2 + (int)Ctx.Tier / 2; i++)
            {
                var ribbon = Make(shader, helix, 3, 5);
                ribbon.mat.SetFloat("_Seed", i * 3.3f);
                ribbons.Add(ribbon);
            }
            for (int i = 0; i < 3; i++)
            {
                var wave = Make(shader, annulus, 5, 6);
                wave.mat.SetFloat("_Seed", i * 5f);
                waves.Add(wave);
            }
            for (int i = 0; i < 2 + (int)Ctx.Tier; i++) bolts.Add(MakeBolt(shader));
            foreach (Transform child in transform) child.gameObject.SetActive(false);

            // ---- tụ lực ----
            Ring(center, Ctx.Span * 1.3f, Charge, shrink: true);
            Ring(center, Ctx.Span * 0.8f, Charge * 0.6f, Charge * 0.4f, shrink: true);
            Rise(center, 30, radius * 2.5f, 0.1f);
            // ---- giáng xuống ----
            Flash(center, Ctx.Span * 1.5f, hit);
            Ring(center, Ctx.Span * 1.5f, 0.5f, hit);
            Sparks(center, 45, Ctx.Span * 0.55f, hit);
            Ink(center, 28, Ctx.Span * 0.5f, hit);
            CellRipple(0.05f, hit);
            Glow(center, Ctx.Span, Hold + Collapse, hit);
            Shake(hit);
            if (Ctx.Tier >= VfxTier.Small)
            {
                Debris(center, 16, Ctx.Span * 0.5f, hit);
                Shake(hit + 0.2f);
            }
            // ---- duy trì và tàn dư ----
            for (int i = 1; i <= 3; i++) Sparks(center, 12, radius * 2f, hit + Hold * i / 4f);
            Ink(center, 14, radius * 2.5f, hit + Hold * 0.6f);
            Smoke(center, 9, Ctx.Span * 0.45f, end);
            Rise(center, 36, Ctx.Span * 0.4f, end);

            KeepAlive(end + Collapse + After_);
            StartCoroutine(Animate(center));
        }

        private IEnumerator Animate(Vector3 center)
        {
            float hit = ImpactDelay, end = hit + Hold, total = end + Collapse + After_;
            float nextBolt = 0;
            sigil.tf.gameObject.SetActive(true);

            for (float t = 0; t < total; t += Time.deltaTime)
            {
                float charge = Mathf.Clamp01(t / Charge);
                float fall = Mathf.Clamp01((t - Charge) / Strike);        // tia lao xuống
                float open = Mathf.Clamp01((t - hit) / 0.12f);            // bung to
                float close = Mathf.Clamp01((t - end) / Collapse);        // thu lại
                float after = Mathf.Clamp01((t - hit) / (total - hit));
                bool falling = t >= Charge, struck = t >= hit, alive = t < end + Collapse;

                // độ dày: sợi chỉ dẫn đường -> phình quá đà -> ổn định rung -> tắt
                float width = !falling ? 0.07f
                            : !struck ? 0.35f
                            : Mathf.Lerp(1.7f, 1f, open) * (1f + 0.07f * Mathf.Sin(t * 55f)) * (1f - close * close);
                float reveal = !falling ? charge : !struck ? fall : 1f;

                sigil.tf.localScale = Vector3.one * Ctx.Span * 0.6f * Mathf.Lerp(1.3f, 1f, charge);
                sigil.Set(struck ? Mathf.Max(0.001f, after) : 0f, charge,
                          1f - Mathf.InverseLerp(total - 0.35f, total, t));

                Beam(core, alive, radius * 0.5f * width, close, reveal);
                Beam(body, alive && falling, radius * width, close, reveal);
                Beam(sheath, alive && struck, radius * 1.55f * width, close, reveal);

                for (int i = 0; i < ribbons.Count; i++)
                {
                    var r = ribbons[i];
                    r.tf.gameObject.SetActive(struck && alive);
                    r.tf.localScale = new Vector3(radius * (1.9f + 0.4f * i) * width, height * 0.6f,
                                                  radius * (1.9f + 0.4f * i) * width);
                    r.tf.localRotation = Quaternion.Euler(0, t * (520f + 90f * i) + i * 137f, 0);
                    r.Set(close, 1f, 1f - close);
                }

                for (int i = 0; i < waves.Count; i++)
                {
                    // vòng sáng trượt dọc tia xuống đất rồi lan ra
                    float k = Mathf.Repeat((t - hit) * 2.2f + i / 3f, 1f);
                    var w = waves[i];
                    w.tf.gameObject.SetActive(struck && t < end);
                    w.tf.localPosition = Vector3.up * height * 0.35f * (1f - Mathf.Clamp01(k * 1.4f));
                    w.tf.localScale = Vector3.one * radius * (k < 0.7f ? 2f : Mathf.Lerp(2f, 4.5f, (k - 0.7f) / 0.3f));
                    w.Set(k, 1f, 1f - Mathf.InverseLerp(0.8f, 1f, k));
                }

                float burst = Mathf.Clamp01((t - hit) / 0.2f);
                Crown(splash, struck && alive, radius * 2.1f * burst, Ctx.CellSize * 0.9f, close, t * 90f);
                Crown(splash2, struck && alive, radius * 2.9f * burst, Ctx.CellSize * 0.5f, close, -t * 60f);

                if (t >= nextBolt)
                {
                    nextBolt = t + 0.05f;
                    foreach (var bolt in bolts)
                    {
                        bolt.gameObject.SetActive(struck && t < end && Random.value > 0.3f);
                        if (bolt.gameObject.activeSelf) Shape(bolt);
                    }
                }
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private void Beam(Part p, bool visible, float r, float progress, float reveal)
        {
            p.tf.gameObject.SetActive(visible);
            p.tf.localScale = new Vector3(r, height, r);
            p.Set(progress, reveal, 1f);
        }

        private static void Crown(Part p, bool visible, float r, float h, float close, float yaw)
        {
            p.tf.gameObject.SetActive(visible && r > 0f);
            p.tf.localScale = new Vector3(r, h * (1f - close * 0.7f), r);
            p.tf.localRotation = Quaternion.Euler(0, yaw, 0);
            p.Set(close, 1f, 1f - close);
        }

        private Part Make(Shader shader, Mesh mesh, int mode, int order)
        {
            var go = new GameObject("Layer" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rend = go.AddComponent<MeshRenderer>();
            rend.sharedMaterial = MakeMaterial(shader, mode, order);
            return new Part { tf = go.transform, mat = rend.sharedMaterial };
        }

        private Material MakeMaterial(Shader shader, int mode, int order)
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
            materials.Add(m);
            return m;
        }

        private LineRenderer MakeBolt(Shader shader)
        {
            var go = new GameObject("Bolt");
            go.transform.SetParent(transform, false);
            var line = go.AddComponent<LineRenderer>();
            line.useWorldSpace = false;
            line.positionCount = 12;
            line.widthMultiplier = Ctx.CellSize * 0.06f;
            line.widthCurve = new AnimationCurve(new Keyframe(0, 0.3f), new Keyframe(0.5f, 1), new Keyframe(1, 0));
            line.sharedMaterial = MakeMaterial(shader, 6, 7);
            return line;
        }

        private void Shape(LineRenderer line) // tia điện quấn quanh thân
        {
            float a = Random.Range(0f, Mathf.PI * 2f), y = Random.Range(0f, height * 0.25f);
            for (int i = 0; i < line.positionCount; i++)
            {
                a += Random.Range(0.25f, 0.7f);
                y += Random.Range(-0.05f, 0.35f) * Ctx.CellSize;
                float r = radius * Random.Range(1.5f, 2.4f);
                line.SetPosition(i, new Vector3(Mathf.Cos(a) * r, Mathf.Max(0, y), Mathf.Sin(a) * r));
            }
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        // ---------- Mesh ----------
        private static void BuildMeshes()
        {
            if (tube == null) tube = Band(48, 1, (u, v) => Around(u, 1f, v), true);
            if (crown == null) crown = Band(48, 6, (u, v) => Around(u, 1f + v * v * 0.9f, v), true);
            if (annulus == null) annulus = Band(64, 1, (u, v) => Around(u, 0.75f + 0.25f * v, 0f), false);
            if (helix == null) helix = Band(160, 1, (u, v) => Around(u * 3f, 1f, u + (v - 0.5f) * 0.05f), true);
            if (quad == null) quad = Band(1, 1, (u, v) => new Vector3(u * 2f - 1f, 0, v * 2f - 1f), false);
        }

        private static Vector3 Around(float turn, float r, float y)
        {
            float a = turn * Mathf.PI * 2f;
            return new Vector3(Mathf.Cos(a) * r, y, Mathf.Sin(a) * r);
        }

        private static Mesh Band(int cols, int rows, System.Func<float, float, Vector3> point, bool radialNormals)
        {
            var v = new List<Vector3>(); var n = new List<Vector3>();
            var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                float u = (float)x / cols, w = (float)y / rows;
                Vector3 p = point(u, w);
                v.Add(p);
                n.Add(radialNormals ? new Vector3(p.x, 0, p.z).normalized : Vector3.up);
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
            mesh.SetNormals(n);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
