// VfxImpact.cs - hiệu ứng bị trúng đòn. Cần VfxImpact.shader (Built-in).
// Gọi:  VfxImpact.On<VfxImpact>(enemy, VfxThemeId.Fire, attacker.position);
// Chém: VfxImpactSlash. Chí mạng: VfxCriticalImpact (file riêng).
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxImpact : GridVfx
    {
        protected virtual int Slashes => 0;
        protected virtual float Power => 1f;
        protected virtual float Life => 0.6f;
        protected virtual float HitTime => 0f;
        protected override float ImpactDelay => HitTime;

        private static Transform pendingTarget;
        private static Vector3 pendingAttacker;

        public static T On<T>(Transform target, VfxThemeId theme, Vector3 attacker) where T : VfxImpact
        {
            var sys = VfxSystem.Instance;
            pendingTarget = target;
            pendingAttacker = attacker;
            var fx = sys.Play<T>(sys.WorldToCell(target.position), theme, from: sys.WorldToCell(attacker));
            pendingTarget = null;
            return fx;
        }

        /// <summary>Hệ của theme (10 theme mỗi hệ): 0 lửa, 1 băng, 2 nước, 3 sét, 4 tự nhiên,
        /// 5 độc, 6 đất/kim loại, 7 thánh, 8 bóng tối, 9 vũ trụ.</summary>
        protected int Element { get; private set; }

        private struct Style
        {
            public float spikes, sharp, gravity, spin, speed, length, width;
            public int count;
            public Style(float sp, float sh, int n, float g, float rot, float v, float l, float w)
            { spikes = sp; sharp = sh; count = n; gravity = g; spin = rot; speed = v; length = l; width = w; }
        }

        // gai, độ nhọn, số hạt, trọng lực (âm = bay lên), xoay, tốc độ, dài, rộng
        private static readonly Style[] Styles =
        {
            new Style(11, 2f,   16, -1.2f,    0, 1.0f, 0.26f, 0.15f), // lửa
            new Style(6,  6f,   14,  1.4f,    0, 1.3f, 0.30f, 0.12f), // băng
            new Style(16, 1.2f, 20,  3.0f,    0, 1.1f, 0.18f, 0.10f), // nước
            new Style(8,  7f,   12,  0.0f,    0, 1.5f, 0.45f, 0.20f), // sét
            new Style(5,  1.4f, 14,  0.8f,  420, 0.8f, 0.18f, 0.14f), // tự nhiên
            new Style(9,  0.7f, 16, -0.6f,    0, 0.5f, 0.12f, 0.12f), // độc
            new Style(7,  1f,   15,  3.5f,  300, 1.0f, 0.14f, 0.14f), // đất
            new Style(8,  9f,   14, -0.3f,   90, 0.6f, 0.18f, 0.18f), // thánh
            new Style(5,  3f,   10, -0.4f,  260, 0.7f, 0.26f, 0.26f), // bóng tối
            new Style(4,  11f,  18,  0.0f,  500, 1.0f, 0.11f, 0.11f), // vũ trụ
        };

        private class Item
        {
            public Transform tf;
            public Material mat;
            public float delay, life;
            public System.Action<Transform, float> place; // (transform, tiến độ 0..1)
        }

        private static Mesh quad;
        private readonly List<Item> items = new List<Item>();
        private readonly List<Material> materials = new List<Material>();
        private readonly List<Renderer> renderers = new List<Renderer>();
        private readonly Dictionary<Renderer, Mesh> baked = new Dictionary<Renderer, Mesh>();
        private Transform target;
        private Shader shader;
        private Material overlay;
        private Vector3 push, lastOffset;

        protected Vector3 Point { get; private set; }
        protected Quaternion Face { get; private set; }
        protected float HitAngle { get; private set; } // góc đòn đánh trên màn hình

        protected override void Build()
        {
            shader = Shader.Find("GameVfx/Impact");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Impact"); return; }
            if (quad == null) quad = Quad();
            Element = System.Enum.TryParse(Ctx.Theme.name, out VfxThemeId id) ? (int)id / 10 : 0;

            float cell = Ctx.CellSize;
            Vector3 up = Ctx.System.Up;
            target = pendingTarget;
            Vector3 attacker = target != null ? pendingAttacker : Ctx.System.CellToWorld(Ctx.From);
            Vector3 point = Ctx.Center + up * cell * 0.5f;
            if (target != null)
            {
                point = VfxUtils.TryGetBounds(target.gameObject, out Bounds b) ? b.center : target.position + up * cell * 0.5f;
                renderers.AddRange(target.GetComponentsInChildren<Renderer>());
            }
            push = Vector3.ProjectOnPlane(point - attacker, up).normalized;
            if (push == Vector3.zero) push = Vector3.right;
            Point = point - push * cell * 0.15f;

            Camera cam = Camera.main;
            Face = cam != null ? cam.transform.rotation : Quaternion.identity;
            Vector3 local = Quaternion.Inverse(Face) * push;
            HitAngle = Mathf.Atan2(local.y, local.x) * Mathf.Rad2Deg;
            overlay = Mat(shader, 3, 0, 4); // 4 = LEqual

            Compose();
            KeepAlive(HitTime + Life);
            StartCoroutine(Animate());
        }

        /// <summary>Ghép các lớp. Lớp con gọi base.Compose() rồi thêm lớp riêng.</summary>
        protected virtual void Compose()
        {
            float cell = Ctx.CellSize * Power, t0 = HitTime;
            Style st = Styles[Element];
            float roll = Random.Range(0f, 360f);

            // sao: bóng tối phía sau tạo tương phản, sao màu phía trước, chữ thập loé
            var shadow = Add(shader, 0, 1, t0, 0.24f, (tf, k) => Put(tf, Point, roll + 19f, cell * 1.05f * Pop(k)), st, 3f);
            shadow.SetColor("_Primary", Ctx.Theme.dark);
            shadow.SetColor("_Glow", Ctx.Theme.dark);
            shadow.SetColor("_Core", Ctx.Theme.dark);
            shadow.SetColor("_Secondary", Ctx.Theme.dark);
            Add(shader, 0, 3, t0, 0.2f, (tf, k) => Put(tf, Point, roll, cell * 0.8f * Pop(k)), st, 7f);
            Add(shader, 5, 8, t0, 0.18f, (tf, k) => Put(tf, Point, 0f, cell * 1.5f), st);
            Add(shader, 2, 2, t0, 0.3f, (tf, k) => Put(tf, Point, roll, cell), st);

            for (int i = 0; i < Slashes; i++)
            {
                float a = HitAngle + 90f + (i % 2 == 0 ? 35f : -35f) + (i / 2) * 20f;
                Add(shader, 1, 6 + i, t0 + i * 0.06f, 0.26f, (tf, k) =>
                {
                    tf.SetPositionAndRotation(Point, Face * Quaternion.Euler(0, 0, a));
                    tf.localScale = new Vector3(cell * 1.3f, cell * 0.17f, 1f);
                }, st);
            }

            for (int i = 0; i < st.count; i++)
            {
                float angle = (i % 3 == 0 ? Random.Range(0f, 360f) : HitAngle + Random.Range(-70f, 70f)) * Mathf.Deg2Rad;
                Vector2 v = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(0.6f, 1.3f) * st.speed;
                float life = Random.Range(0.25f, 0.5f), size = Random.Range(0.6f, 1.2f), turn = Random.Range(-1f, 1f);
                Add(shader, 4, 5, t0, life, (tf, k) =>
                {
                    float ease = 1f - Mathf.Pow(1f - k, 3f);
                    Vector2 pos = v * ease + Vector2.down * st.gravity * k * k * 0.45f;
                    Vector2 dir = v * 3f * (1f - k) * (1f - k) + Vector2.down * st.gravity * 0.9f * k;
                    float rot = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + st.spin * turn * k;
                    if (Element == 3) rot += Mathf.Sin(k * 40f + turn * 9f) * 25f; // sét giật
                    tf.SetPositionAndRotation(Point + Face * (Vector3)pos * cell, Face * Quaternion.Euler(0, 0, rot));
                    tf.localScale = new Vector3(st.length, st.width, 1f) * cell * size * (1f - k * k * 0.6f);
                }, st, i);
            }

            Sparks(Point, (int)(14 * Power), cell * 0.55f, t0);
            Ink(Point, (int)(8 * Power), cell * 0.45f, t0);
            Smoke(Point, 2, cell * 0.2f, t0 + 0.06f);
            Glow(Point - Ctx.System.Up * cell * 0.5f, cell * 1.4f, 0.25f, t0);
        }

        /// <summary>Thêm một lớp vẽ trên quad, sống từ delay đến delay + life.</summary>
        protected Material Add(Shader sh, int mode, int order, float delay, float life,
                               System.Action<Transform, float> place, float seed = 0f)
        {
            var go = new GameObject("Layer" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = quad;
            var m = Mat(sh, mode, order, 8); // 8 = Always
            m.SetFloat("_Seed", seed);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            go.SetActive(false);
            items.Add(new Item { tf = go.transform, mat = m, delay = delay, life = life, place = place });
            return m;
        }

        private Material Add(Shader sh, int mode, int order, float delay, float life,
                             System.Action<Transform, float> place, Style st, float seed = 0f)
        {
            var m = Add(sh, mode, order, delay, life, place, seed);
            m.SetFloat("_Spikes", st.spikes);
            m.SetFloat("_Sharp", st.sharp);
            m.SetFloat("_Element", Element);
            return m;
        }

        protected static float Pop(float k) => 1f - Mathf.Pow(1f - Mathf.Clamp01(k * 3f), 3f);

        protected void Put(Transform tf, Vector3 pos, float roll, float size)
        {
            tf.SetPositionAndRotation(pos, Face * Quaternion.Euler(0, 0, roll));
            tf.localScale = Vector3.one * size;
        }

        private IEnumerator Animate()
        {
            float total = HitTime + Life;
            for (float t = 0; t < total; t += Time.deltaTime)
            {
                foreach (var item in items)
                {
                    float age = t - item.delay;
                    bool visible = age >= 0 && age < item.life;
                    item.tf.gameObject.SetActive(visible);
                    if (!visible) continue;
                    item.mat.SetFloat("_Progress", age / item.life);
                    item.place(item.tf, age / item.life);
                }

                float hit = t - HitTime; // mục tiêu chớp màu và giật lùi
                if (hit >= 0 && hit < 0.45f)
                {
                    overlay.SetFloat("_Progress", hit / 0.45f);
                    DrawOverlay();
                }
                if (target != null && hit >= 0)
                {
                    float fall = hit < 0.45f ? Mathf.Exp(-hit * 14f) : 0f;
                    target.position -= lastOffset;
                    lastOffset = push * Ctx.CellSize * 0.18f * Power * fall * Mathf.Sin(Mathf.Min(hit * 30f, Mathf.PI * 0.5f))
                               + Vector3.Cross(push, Ctx.System.Up) * Mathf.Sin(hit * 90f) * Ctx.CellSize * 0.04f * fall;
                    target.position += lastOffset;
                }
                yield return null;
            }
            Restore();
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        // Vẽ đè mục tiêu bằng material chớp, không đụng vào material gốc
        private void DrawOverlay()
        {
            foreach (var r in renderers)
            {
                if (r == null || !r.enabled || !r.gameObject.activeInHierarchy) continue;
                Mesh mesh = null;
                Matrix4x4 matrix = r.transform.localToWorldMatrix;
                if (r is SkinnedMeshRenderer skin) // mỗi renderer có mesh bake riêng
                {
                    if (!baked.TryGetValue(r, out mesh)) baked[r] = mesh = new Mesh();
                    skin.BakeMesh(mesh, true);
                    matrix = Matrix4x4.TRS(r.transform.position, r.transform.rotation, Vector3.one);
                }
                else if (r is MeshRenderer && r.TryGetComponent(out MeshFilter filter)) mesh = filter.sharedMesh;
                if (mesh == null) continue;

                for (int i = 0; i < mesh.subMeshCount; i++)
                    Graphics.DrawMesh(mesh, matrix, overlay, r.gameObject.layer, null, i);
            }
        }

        private void Restore()
        {
            if (target != null) target.position -= lastOffset;
            lastOffset = Vector3.zero;
        }

        private Material Mat(Shader sh, int mode, int order, int zTest)
        {
            var m = new Material(sh) { renderQueue = 3100 + order };
            var theme = Ctx.Theme;
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Dark", theme.dark);
            m.SetFloat("_Intensity", theme.intensity);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_ZTest", zTest);
            materials.Add(m);
            return m;
        }

        protected override void Cleanup()
        {
            Restore(); // trả mục tiêu về chỗ cũ kể cả khi effect bị hủy giữa chừng
            foreach (var m in materials) Destroy(m);
            foreach (var mesh in baked.Values) Destroy(mesh);
        }

        private static Mesh Quad()
        {
            return new Mesh
            {
                vertices = new[] { new Vector3(-1, -1), new Vector3(-1, 1), new Vector3(1, -1), new Vector3(1, 1) },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) },
                triangles = new[] { 0, 1, 2, 2, 1, 3 }
            };
        }
    }

    /// <summary>Trúng đòn chém.</summary>
    public class VfxImpactSlash : VfxImpact
    {
        protected override int Slashes => 2;
    }
}
