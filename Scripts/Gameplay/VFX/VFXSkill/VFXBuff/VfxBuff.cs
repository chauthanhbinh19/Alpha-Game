// VfxBuff.cs - luồng sức mạnh đi lên (cũng là lớp gốc của VfxDebuff). Cần VfxBuff.shader.
// var fx = VfxSystem.Instance.Play<VfxBuff>(cell, theme);
// fx.Shape = AuraShape.Hexagon;  fx.Target = unit;  fx.Duration = 0;  fx.Close();
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public enum AuraShape { Square, Circle, Hexagon }

    public class VfxBuff : GridVfx
    {
        /// <summary>+1 đi lên, -1 đi xuống.</summary>
        protected virtual float Direction => 1f;
        protected virtual string ShaderName => "GameVfx/Buff";

        /// <summary>Hạt bung ra lúc kích hoạt, lớp con override.</summary>
        protected virtual void Burst(float r) => Rise(Ctx.Center, 24, r, ImpactDelay);

        public float Duration { get; set; } = 3f;   // <= 0: đến khi gọi Close()
        public Transform Target { get; set; }       // bám theo đơn vị
        private AuraShape shape = AuraShape.Hexagon;
        public AuraShape Shape
        {
            get => shape;
            set { shape = value; ApplyShape(); }
        }
        private bool closeRequested;
        public void Close() => closeRequested = true;

        private const float OpenTime = 0.4f, CloseTime = 0.45f;
        private const int MoteCount = 24;
        protected override float ImpactDelay => 0.3f;

        private static readonly Dictionary<AuraShape, Mesh> walls = new Dictionary<AuraShape, Mesh>();
        private static Mesh ground, quad;
        private readonly List<Material> materials = new List<Material>();
        private readonly List<Transform> motes = new List<Transform>(), arrows = new List<Transform>();
        private Transform floor, outer, inner;
        private Shader shader;
        private float radius;

        protected override void Build()
        {
            shader = Shader.Find(ShaderName);
            if (shader == null) { Debug.LogError($"Không tìm thấy shader {ShaderName}"); return; }
            if (ground == null) ground = Quad(true);
            if (quad == null) quad = Quad(false);

            transform.rotation = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);
            radius = Ctx.Span * 0.5f;
            floor = Make(ground, Mat(0, 0, 0f));
            outer = Make(null, Mat(1, 1, 0f));
            inner = Make(null, Mat(1, 2, 7f));
            Material moteMat = Mat(2, 4, 0f), arrowMat = Mat(3, 5, 0f);
            for (int i = 0; i < MoteCount; i++) motes.Add(Make(quad, moteMat));
            for (int i = 0; i < 3; i++) arrows.Add(Make(quad, arrowMat));
            ApplyShape();

            Flash(Ctx.Center, Ctx.Span * 1.1f, ImpactDelay);
            Burst(radius);

            KeepAlive(OpenTime + CloseTime);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float t = 0, closing = -1;
            while (closing < 0 || t < closing + CloseTime)
            {
                if (closing < 0 && t >= OpenTime && (closeRequested || (Duration > 0 && t >= Duration))) closing = t;
                KeepAlive(t + CloseTime + 0.5f);

                float cell = Ctx.CellSize;
                float open = Mathf.Clamp01(t / OpenTime);
                float fade = closing < 0 ? 1f : 1f - Mathf.Clamp01((t - closing) / CloseTime);
                if (Target != null) transform.position = Target.position;
                Vector3 basePos = Target != null ? Vector3.zero : transform.InverseTransformPoint(Ctx.Center);

                floor.localPosition = basePos + Vector3.up * cell * 0.04f;
                floor.localScale = Vector3.one * radius * Mathf.Lerp(0.5f, 1f, open);
                Wall(outer, basePos, radius * 0.98f, cell * 1.7f, open, fade);
                Wall(inner, basePos, radius * 0.82f, cell * 1.2f, open, fade * 0.6f);
                floor.GetComponent<Renderer>().sharedMaterial.SetFloat("fade", fade);

                Camera cam = Camera.main;
                Quaternion face = cam != null ? cam.transform.rotation : Quaternion.identity;
                for (int i = 0; i < motes.Count; i++)
                {
                    float k = Mathf.Repeat(t * (0.6f + (i % 5) * 0.1f) + i * 0.618f, 1f);
                    float a = i * 2.39996f, r = radius * (0.35f + 0.6f * ((i * 7) % 10) / 10f);
                    float h = (Direction > 0 ? k : 1f - k) * cell * 1.8f;
                    motes[i].localPosition = basePos + new Vector3(Mathf.Cos(a) * r, h, Mathf.Sin(a) * r);
                    motes[i].rotation = face;
                    motes[i].localScale = new Vector3(0.035f, 0.16f, 1f) * cell * Mathf.Sin(k * Mathf.PI) * fade;
                }
                for (int i = 0; i < arrows.Count; i++)
                {
                    float k = Mathf.Repeat(t * 0.8f + i / 3f, 1f);
                    float h = (Direction > 0 ? Mathf.Lerp(0.3f, 1.8f, k) : Mathf.Lerp(1.8f, 0.3f, k)) * cell;
                    arrows[i].localPosition = basePos + Vector3.up * h;
                    arrows[i].rotation = face;
                    arrows[i].localScale = Vector3.one * cell * 0.22f * Mathf.Sin(k * Mathf.PI) * fade;
                }
                yield return null;
                t += Time.deltaTime;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private static void Wall(Transform tf, Vector3 pos, float r, float height, float open, float fade)
        {
            tf.localPosition = pos;
            tf.localScale = new Vector3(r, height, r);
            var m = tf.GetComponent<Renderer>().sharedMaterial;
            m.SetFloat("prog", open * 1.01f);
            m.SetFloat("fade", fade);
        }

        private void ApplyShape()
        {
            if (outer == null) return;
            if (!walls.TryGetValue(shape, out Mesh mesh) || mesh == null) walls[shape] = mesh = Walls(shape);
            outer.GetComponent<MeshFilter>().sharedMesh = mesh;
            inner.GetComponent<MeshFilter>().sharedMesh = mesh;
            floor.GetComponent<Renderer>().sharedMaterial.SetFloat("shape", (int)shape);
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

        private Material Mat(int mode, int order, float seed)
        {
            var m = new Material(shader) { renderQueue = 3000 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Dark", theme.dark);
            m.SetFloat("mode", mode);
            m.SetFloat("seed", seed);
            m.SetFloat("fade", 1f);
            materials.Add(m);
            return m;
        }

        protected override void Cleanup()
        {
            foreach (var m in materials) Destroy(m);
        }

        private static Mesh Quad(bool flat)
        {
            var mesh = new Mesh
            {
                vertices = flat
                    ? new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, -1), new Vector3(1, 0, 1) }
                    : new[] { new Vector3(-1, -1), new Vector3(-1, 1), new Vector3(1, -1), new Vector3(1, 1) },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) },
                triangles = new[] { 0, 1, 2, 2, 1, 3 }
            };
            mesh.RecalculateBounds();
            return mesh;
        }

        // Thành đứng theo cạnh đáy. uv.x nguyên = vị trí cột sáng (ở góc), uv.y = độ cao
        private static Mesh Walls(AuraShape shape)
        {
            int sides = shape == AuraShape.Square ? 4 : shape == AuraShape.Hexagon ? 6 : 48;
            int posts = shape == AuraShape.Circle ? 8 : sides;
            float r = shape == AuraShape.Square ? 1.41421f : 1f;
            float offset = shape == AuraShape.Square ? Mathf.PI / 4f : 0f;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i <= sides; i++)
            {
                float a = offset + (float)i / sides * Mathf.PI * 2f;
                var p = new Vector3(Mathf.Cos(a) * r, 0, Mathf.Sin(a) * r);
                float u = (float)i / sides * posts;
                v.Add(p); v.Add(p + Vector3.up);
                uv.Add(new Vector2(u, 0)); uv.Add(new Vector2(u, 1));
                if (i == sides) continue;
                int n = i * 2;
                tri.AddRange(new[] { n, n + 1, n + 2, n + 2, n + 1, n + 3 });
            }
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            mesh.SetTriangles(tri, 0);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
