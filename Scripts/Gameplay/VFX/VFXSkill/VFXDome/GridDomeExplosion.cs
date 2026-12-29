// GridDomeExplosion.cs - vụ nổ vòm năng lượng phong cách anime. Cần VfxDome.shader (URP).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class GridDomeExplosion : GridVfx
    {
        private const float Charge = 0.3f;   // tụ lực
        private const float Blast = 1.4f;    // nổ và tan

        protected override float ImpactDelay => Charge;

        private readonly List<Material> materials = new List<Material>();
        private static Mesh domeMesh, sphereMesh, groundMesh, arcMesh, rockMesh;

        private class Part
        {
            public Transform tf;
            public Material mat;
            public void Set(float progress, float fade = 1f)
            { mat.SetFloat("_Progress", progress); mat.SetFloat("_Fade", fade); }
        }

        private class Rock { public Part part; public Vector3 from, to; public float size, height; }

        private Part dome, inner, core, ground;
        private readonly List<Part> arcs = new List<Part>();
        private readonly List<Rock> rocks = new List<Rock>();
        private readonly List<LineRenderer> bolts = new List<LineRenderer>();
        private float radius;

        protected override void Build()
        {
            Shader shader = Shader.Find("GameVfx/Dome");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Dome"); return; }
            BuildMeshes();

            radius = Ctx.Span * 0.5f;
            float time = Ctx.Tuning.time;
            Vector3 center = Ctx.Center;
            transform.rotation = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);

            // 1. Đất nứt  2. Lõi  3. Vỏ vòm ngoài và trong
            ground = Make(shader, "Ground", groundMesh, 2, -10);
            ground.tf.localScale = Vector3.one * radius * 1.5f;
            ground.tf.localPosition = Vector3.up * 0.02f * Ctx.CellSize;
            core = Make(shader, "Core", sphereMesh, 1, 0);
            inner = Make(shader, "InnerDome", domeMesh, 0, 1);
            inner.mat.SetFloat("_Seed", 7.3f);
            dome = Make(shader, "Dome", domeMesh, 0, 2);
            dome.mat.SetFloat("_Bands", Ctx.Tier >= VfxTier.Medium ? 3f : 0f);
            dome.tf.gameObject.SetActive(false);
            inner.tf.gameObject.SetActive(false);

            // 4. Vòng cung quấn lệch trục
            int arcCount = Ctx.Tier == VfxTier.Single ? 1 : 3;
            for (int i = 0; i < arcCount; i++)
            {
                var arc = Make(shader, "Arc", arcMesh, 3, 3);
                arc.mat.SetFloat("_Seed", i * 4.7f);
                arc.tf.localRotation = Quaternion.Euler(Random.Range(-28f, 28f), i * 120f, Random.Range(-28f, 28f));
                arcs.Add(arc);
            }

            // 5. Tia điện  6. Đá
            if (Ctx.Tier >= VfxTier.Small)
                for (int i = 0; i < 3 + (int)Ctx.Tier * 2; i++) bolts.Add(MakeBolt(shader));
            if (Ctx.Tier >= VfxTier.Small) MakeRocks(shader, 8 + (int)Ctx.Tier * 8);

            // 7. Các lớp hạt dùng khối có sẵn của GridVfx
            Ring(center, Ctx.Span, Charge, shrink: true);
            Flash(center, Ctx.Span * 1.3f, Charge);
            Ring(center, Ctx.Span * 1.35f, 0.5f * time, Charge);
            Sparks(center, 40, radius, Charge);
            Sparks(center, 16, radius * 0.7f, Charge + 0.2f);
            Ink(center, 24, radius, Charge + 0.05f);
            Ink(center, 14, radius * 0.7f, Charge + 0.45f * time);
            if (Ctx.Tier >= VfxTier.Small)
            {
                Smoke(center, 8, radius, Charge + 0.55f * time);
                Rise(center, 30, radius * 0.8f, Charge + 0.4f);
            }
            Glow(center, Ctx.Span, Blast * time, Charge);
            Shake(Charge);
            CellRipple(0.05f, Charge);

            KeepAlive(Charge + Blast * time + 0.3f);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float total = Charge + Blast * Ctx.Tuning.time;
            float nextBolt = 0;

            for (float t = 0; t < total; t += Time.deltaTime)
            {
                float charge = Mathf.Clamp01(t / Charge);
                float p = Mathf.Clamp01((t - Charge) / (total - Charge)); // 0..1 sau khi nổ
                bool blasted = t >= Charge;
                float grow = 1f - Mathf.Pow(1f - Mathf.Clamp01(p * 3.5f), 3f); // phình nhanh rồi chậm
                float fade = 1f - Mathf.InverseLerp(0.8f, 1f, p);

                ground.Set(Mathf.Clamp01(t / total), 1f - Mathf.InverseLerp(0.85f, 1f, t / total));

                float coreSize = blasted ? Mathf.Lerp(0.35f, 0.62f, grow) * (1f - p * p)
                                         : 0.35f * charge * (1f + 0.08f * Mathf.Sin(t * 60f));
                core.tf.localScale = Vector3.one * radius * coreSize;
                core.Set(p, fade);

                if (blasted && !dome.tf.gameObject.activeSelf)
                {
                    dome.tf.gameObject.SetActive(true);
                    inner.tf.gameObject.SetActive(true);
                }
                float size = radius * Mathf.Lerp(0.25f, 1f, grow) * (1f + 0.08f * p);
                dome.tf.localScale = new Vector3(size, size * 0.85f, size);
                inner.tf.localScale = dome.tf.localScale * 0.82f;
                float dissolve = Mathf.InverseLerp(0.3f, 1f, p); // giữ nguyên vòm rồi mới thủng
                dome.Set(dissolve, fade);
                inner.Set(Mathf.Clamp01(dissolve * 1.2f), fade * 0.7f);

                for (int i = 0; i < arcs.Count; i++)
                {
                    float arcSize = blasted ? radius * Mathf.Lerp(0.6f, 1.18f, grow)
                                            : radius * Mathf.Lerp(1f, 0.45f, charge); // hút vào
                    arcs[i].tf.localScale = Vector3.one * arcSize;
                    arcs[i].tf.localPosition = Vector3.up * radius * (0.15f + 0.18f * i);
                    arcs[i].tf.Rotate(0, (360f + i * 120f) * Time.deltaTime, 0, Space.Self);
                    arcs[i].Set(p, 1f - Mathf.InverseLerp(0.4f, 0.75f, p));
                }

                if (t >= nextBolt)
                {
                    nextBolt = t + 0.06f; // nháy theo nhịp, không chạy mượt
                    foreach (var bolt in bolts)
                    {
                        bolt.enabled = blasted && p < 0.7f && Random.value > 0.35f;
                        if (bolt.enabled) Shape(bolt, size);
                    }
                }

                if (blasted)
                {
                    float r01 = Mathf.Clamp01((t - Charge) / 0.55f);
                    foreach (var rock in rocks)
                    {
                        Vector3 pos = Vector3.Lerp(rock.from, rock.to, r01);
                        pos.y += rock.height * 4f * r01 * (1f - r01);
                        rock.part.tf.gameObject.SetActive(true);
                        rock.part.tf.localPosition = pos;
                        rock.part.tf.localScale = Vector3.one * rock.size * fade;
                        rock.part.Set(p);
                    }
                }
                yield return null;
            }

            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private Part Make(Shader shader, string partName, Mesh mesh, int mode, int order)
        {
            var go = new GameObject(partName);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rend = go.AddComponent<MeshRenderer>();
            rend.sharedMaterial = MakeMaterial(shader, mode, order);
            return new Part { tf = go.transform, mat = rend.sharedMaterial };
        }

        private Material MakeMaterial(Shader shader, int mode, int order)
        {
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme; // màu lấy hoàn toàn từ theme
            m.SetColor("_Core", theme.core);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Glow", theme.glow);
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
            line.positionCount = 9;
            line.widthMultiplier = Ctx.CellSize * 0.07f;
            line.widthCurve = new AnimationCurve(new Keyframe(0, 0.2f), new Keyframe(0.3f, 1), new Keyframe(1, 0));
            line.sharedMaterial = MakeMaterial(shader, 4, 4);
            line.enabled = false;
            return line;
        }

        // Tia bò trên mặt vòm, gấp khúc ngẫu nhiên
        private void Shape(LineRenderer line, float size)
        {
            float yaw = Random.Range(0f, 360f), pitch = Random.Range(0f, 60f);
            for (int i = 0; i < line.positionCount; i++)
            {
                yaw += Random.Range(-14f, 14f);
                pitch = Mathf.Clamp(pitch + Random.Range(-6f, 14f), 0f, 88f);
                Vector3 dir = Quaternion.Euler(-pitch, yaw, 0) * Vector3.forward;
                dir.y *= 0.85f;
                line.SetPosition(i, dir * size * Random.Range(1.02f, 1.16f));
            }
        }

        private void MakeRocks(Shader shader, int count)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (i + Random.value * 0.6f) / count * Mathf.PI * 2f;
                var dir = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a));
                var part = Make(shader, "Rock", rockMesh, 5, -5);
                part.mat.SetFloat("_ZWrite", 1);
                part.mat.SetFloat("_Seed", i);
                part.tf.localRotation = Random.rotation;
                part.tf.gameObject.SetActive(false);
                rocks.Add(new Rock
                {
                    part = part, from = dir * radius * 0.4f, to = dir * radius * Random.Range(0.95f, 1.2f),
                    size = Ctx.CellSize * Random.Range(0.12f, 0.28f), height = Ctx.CellSize * Random.Range(0.3f, 1f)
                });
            }
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        // ---------- Mesh tạo bằng code, dùng chung ----------
        private static void BuildMeshes()
        {
            if (domeMesh == null) domeMesh = Sphere(0f);
            if (sphereMesh == null) sphereMesh = Sphere(-90f);
            if (groundMesh == null) groundMesh = Quad();
            if (arcMesh == null) arcMesh = Annulus(0.82f);
            if (rockMesh == null) rockMesh = RockShape();
        }

        private static Mesh ToMesh(List<Vector3> v, List<Vector2> uv, List<int> tri, bool sphereNormals)
        {
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            if (sphereNormals) mesh.SetNormals(v); else mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static void Triangles(List<int> tri, int cols, int rows)
        {
            for (int y = 0; y < rows; y++)
            for (int x = 0; x < cols; x++)
            {
                int i = y * (cols + 1) + x, up = i + cols + 1;
                tri.AddRange(new[] { i, up, i + 1, i + 1, up, up + 1 });
            }
        }

        private static Mesh Sphere(float minLat)
        {
            const int cols = 48, rows = 24;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                float lat = Mathf.Lerp(minLat, 90f, (float)y / rows) * Mathf.Deg2Rad;
                float lon = (float)x / cols * Mathf.PI * 2f;
                v.Add(new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon)));
                uv.Add(new Vector2((float)x / cols, (float)y / rows));
            }
            Triangles(tri, cols, rows);
            return ToMesh(v, uv, tri, true);
        }

        private static Mesh Annulus(float inner)
        {
            const int cols = 64;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= 1; y++)
            for (int x = 0; x <= cols; x++)
            {
                float a = (float)x / cols * Mathf.PI * 2f, r = y == 0 ? inner : 1f;
                v.Add(new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r));
                uv.Add(new Vector2((float)x / cols, y));
            }
            Triangles(tri, cols, 1);
            return ToMesh(v, uv, tri, false);
        }

        private static Mesh Quad()
        {
            var v = new List<Vector3> { new Vector3(-1, 0, -1), new Vector3(1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, 1) };
            var uv = new List<Vector2> { new Vector2(0, 0), new Vector2(1, 0), new Vector2(0, 1), new Vector2(1, 1) };
            var tri = new List<int>();
            Triangles(tri, 1, 1);
            return ToMesh(v, uv, tri, false);
        }

        private static Mesh RockShape()
        {
            Vector3[] p = { Vector3.right * 1.2f, Vector3.left * 0.8f, Vector3.up * 1.5f,
                            Vector3.down * 0.6f, Vector3.forward, Vector3.back * 0.7f };
            int[] faces = { 2,4,0, 2,0,5, 2,5,1, 2,1,4, 3,0,4, 3,5,0, 3,1,5, 3,4,1 };
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i < faces.Length; i++) // đỉnh riêng cho mỗi mặt để thấy cạnh sắc
            {
                v.Add(p[faces[i]]); uv.Add(Vector2.zero); tri.Add(i);
            }
            return ToMesh(v, uv, tri, false);
        }
    }
}
