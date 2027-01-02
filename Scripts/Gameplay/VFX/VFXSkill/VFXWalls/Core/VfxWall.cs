// VfxWall.cs - lớp nền. Dáng = lớp con (30 dáng), hệ hiệu ứng và theme = tham số.
//   var wall = VfxWallPaved.Raise(cell, WallElement.Fire, left: 2, right: 1, theme: VfxThemeId.Magma);
//   wall.SetArms(3, 3, 0, 0);   wall.Close();   wall.Cells -> các ô bị chặn
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public enum WallElement
    {
        Physical, Fire, Frost, Water, Wind, Nature, Holy, Light, Arcana, Universe,
        Void, Dark, Crimson, Mist, ShockBlue, ShockYellow, Fairy, Circus, Disco, Tech
    }

    public abstract class VfxWall : GridVfx
    {
        private readonly struct Look
        {
            public readonly VfxThemeId theme; public readonly bool dark, cracks, puffs, ring; public readonly int pattern, aura, particle;
            public Look(VfxThemeId t, bool dark, int pattern, bool cracks, bool puffs, int aura, int particle, bool ring = false)
            { theme = t; this.dark = dark; this.pattern = pattern; this.cracks = cracks; this.puffs = puffs; this.aura = aura; this.particle = particle; this.ring = ring; }
        }

        // theme mặc định, tối, hoa văn thân, đất nứt, khói cụm, luồng khí, hạt, vòng sáng
        private static readonly Look[] Looks =
        {
            new Look(VfxThemeId.Stone, true, 0, true, true, 0, 0),           // Physical
            new Look(VfxThemeId.Fire, false, 1, true, false, 1, 2),          // Fire
            new Look(VfxThemeId.Frost, false, 6, false, true, 0, 7),         // Frost
            new Look(VfxThemeId.Ocean, false, 6, true, false, 4, 8),         // Water
            new Look(VfxThemeId.Lagoon, false, 0, true, true, 0, 0),         // Wind
            new Look(VfxThemeId.Nature, false, 0, true, true, 0, 3),         // Nature
            new Look(VfxThemeId.Holy, false, 0, true, true, 0, 1),           // Holy
            new Look(VfxThemeId.Rainbow, false, 5, false, true, 3, 1, true), // Light
            new Look(VfxThemeId.Arcane, false, 2, true, true, 0, 1),         // Arcana
            new Look(VfxThemeId.Nebula, false, 2, true, true, 0, 1, true),   // Universe
            new Look(VfxThemeId.Void, true, 1, true, true, 0, 1),            // Void
            new Look(VfxThemeId.BlackThunder, true, 1, false, true, 0, 2),   // Dark
            new Look(VfxThemeId.Blood, true, 1, true, true, 0, 0),           // Crimson
            new Look(VfxThemeId.Abyss, true, 0, true, true, 0, 0),           // Mist
            new Look(VfxThemeId.Lightning, false, 1, true, false, 2, 0),     // ShockBlue
            new Look(VfxThemeId.Thunder, false, 1, true, false, 2, 0),       // ShockYellow
            new Look(VfxThemeId.Sakura, false, 2, true, true, 0, 3),         // Fairy
            new Look(VfxThemeId.RedLightning, true, 7, true, true, 0, 4),    // Circus
            new Look(VfxThemeId.NeonPink, false, 3, true, true, 3, 6),       // Disco
            new Look(VfxThemeId.FrozenNight, true, 4, true, true, 0, 5),     // Tech
        };

        /// <summary>Lớp con ghép dáng tường trong một ô.</summary>
        protected abstract void Shape(WallMeshKit k);

        private static Vector4 pendingArms;
        private static bool pendingFilled;
        private static WallElement pendingElement;

        public WallElement Element { get; private set; }
        public float Duration { get; set; }                 // <= 0: đến khi Close()
        public float Height { get; private set; } = 0.85f;  // tính theo ô
        public readonly List<Vector2Int> Cells = new List<Vector2Int>();
        private Vector4 arms;                               // trái, phải, trên, dưới
        private bool filled, closing;
        public void Close() => closing = true;

        private Transform root, anchor;                     // mọi mảnh tường nằm dưới root
        private VfxTheme theme;

        /// <summary>Tường đi theo vị trí, xoay và scale của target.</summary>
        public void Follow(Transform target) { anchor = target; Attach(); }

        private void Attach()
        {
            if (root == null) return;
            if (anchor != null)
            {
                root.SetParent(anchor, false);
                root.localPosition = Vector3.zero;
                root.localRotation = Quaternion.identity;
                root.localScale = Vector3.one;
            }
            else root.SetPositionAndRotation(Ctx.System.CellToWorld(Ctx.Cell), frame);
        }

        /// <summary>Đổi màu ngay, không dựng lại.</summary>
        public void SetTheme(VfxThemeId id)
        {
            theme = VfxConstants.Get(id);
            foreach (var block in blocks.Values) foreach (var n in block.nodes) Paint(n.mat);
            if (ring != null) Paint(ring.mat);
        }

        private void Paint(Material m)
        {
            m.SetColor("_Core", theme.core);
            m.SetColor("_Glow", theme.glow);
            m.SetColor("_Primary", theme.primary);
            m.SetColor("_Secondary", theme.secondary);
            m.SetColor("_Smoke", theme.smoke);
            m.SetColor("_Dark", theme.dark);
        }

        /// <summary>Xoá ngay, không chạy hiệu ứng hạ.</summary>
        public void CloseNow() { closing = true; if (root != null) root.gameObject.SetActive(false); }

        /// <summary>Lớp con gọi qua hàm Raise của nó.</summary>
        protected static T RaiseAs<T>(Vector2Int cell, WallElement element, VfxThemeId? theme, int left, int right, int up, int down, bool filled) where T : VfxWall
        {
            pendingArms = new Vector4(left, right, up, down);
            pendingFilled = filled;
            pendingElement = element;
            return VfxSystem.Instance.Play<T>(cell, theme ?? Looks[(int)element].theme);
        }

        /// <summary>Đổi độ dài tường, chỉ những ô mới mọc lên.</summary>
        public void SetArms(int left, int right, int up, int down)
        {
            arms = new Vector4(left, right, up, down);
            Arrange(Age);
        }

        private class Node { public Transform tf; public Material mat; public System.Action<float> update; }
        private class Block { public float born; public readonly List<Node> nodes = new List<Node>(); }

        private const float RiseTime = 0.35f, SinkTime = 0.45f;
        private readonly Dictionary<Vector2Int, Block> blocks = new Dictionary<Vector2Int, Block>();
        private Node ring;
        private static Mesh quad, flat, card;
        private static readonly Dictionary<(System.Type, int), Mesh> bodies = new Dictionary<(System.Type, int), Mesh>();
        private Shader shader;
        private float Age, sink = 1f;
        private Quaternion frame, face;

        protected override void Build()
        {
            Element = pendingElement;
            shader = Shader.Find($"GameVfx/Wall{Element}");
            if (shader == null) { Debug.LogError($"Không tìm thấy shader GameVfx/Wall{Element}"); return; }
            arms = pendingArms;
            filled = pendingFilled;
            theme = Ctx.Theme;
            blocks.Clear(); previous.Clear(); ring = null;
            Age = 0f; sink = 1f; closing = false; anchor = null;
            frame = Quaternion.FromToRotation(Vector3.up, Ctx.System.Up);
            root = new GameObject("WallRoot").transform;
            root.SetParent(transform, false);
            Attach();
            if (quad == null) quad = Quad(0);
            if (flat == null) flat = Quad(1);
            if (card == null) card = Quad(2);
            Arrange(0f);
            Shake(0.1f);
            KeepAlive(1f);
            StartCoroutine(Animate());
        }

        private void Arrange(float now)
        {
            int l = (int)arms.x, r = (int)arms.y, u = (int)arms.z, d = (int)arms.w;
            var wanted = new HashSet<Vector2Int>();
            for (int x = -l; x <= r; x++)
            for (int y = -d; y <= u; y++)
                if (filled || x == 0 || y == 0) wanted.Add(Ctx.Cell + new Vector2Int(x, y));

            foreach (var cell in new List<Vector2Int>(blocks.Keys)) Remove(cell); // dựng lại để khói bám đúng viền
            var born = new Dictionary<Vector2Int, float>(previous);
            previous.Clear();
            Cells.Clear();
            foreach (var cell in wanted)
            {
                float at = born.TryGetValue(cell, out float old) ? old : now + Vector2Int.Distance(cell, Ctx.Cell) * 0.08f;
                previous[cell] = at;
                Cells.Add(cell);
                blocks[cell] = MakeBlock(cell, at, wanted);
            }

            if (ring != null) { Destroy(ring.mat); Destroy(ring.tf.gameObject); ring = null; }
            if (Looks[(int)Element].ring)
            {
                Vector3 a = new Vector3(-l, 0, -d) * Ctx.CellSize, b = new Vector3(r, 0, u) * Ctx.CellSize;
                ring = Make(flat, 5, 4, 0, 0f);
                ring.tf.localPosition = (a + b) * 0.5f + Vector3.up * Ctx.CellSize * 0.35f;
                Vector3 size = new Vector3((l + r) * 0.62f + 1f, 1f, (u + d) * 0.62f + 1f) * Ctx.CellSize;
                ring.update = fade => ring.tf.localScale = size * Mathf.Clamp01(Age * 2f);
            }
        }

        private readonly Dictionary<Vector2Int, float> previous = new Dictionary<Vector2Int, float>();

        private void Remove(Vector2Int cell)
        {
            foreach (var n in blocks[cell].nodes) { Destroy(n.mat); Destroy(n.tf.gameObject); }
            blocks.Remove(cell);
        }

        private Block MakeBlock(Vector2Int cell, float born, HashSet<Vector2Int> all)
        {
            var look = Looks[(int)Element];
            var block = new Block { born = born };
            float size = Ctx.CellSize;
            Vector2Int off = cell - Ctx.Cell;
            Vector3 center = new Vector3(off.x, 0, off.y) * size, up = Vector3.up;
            int seed = cell.x * 73 + cell.y * 151;
            float Rnd(int i) => Hash(seed + i);
            float Grow() => Mathf.Clamp01((Age - born) / RiseTime);
            float Rise() { float k = Grow(); return (1f + 2.2f * Mathf.Pow(k - 1f, 3f) + 1.2f * Mathf.Pow(k - 1f, 2f)) * sink; }

            // thân
var key = (GetType(), Mathf.Abs(seed) % 4);
            if (!bodies.TryGetValue(key, out var shape))
            {
                var kit = new WallMeshKit(key.Item2 * 977 + 13);
                Shape(kit);
                bodies[key] = shape = kit.ToMesh();
            }
            var body = Make(shape, 0, -1000, look.pattern, 0f);
            body.mat.renderQueue = 2000;
            body.mat.SetFloat("_Src", 1f);
            body.mat.SetFloat("_Dst", 0f);
            body.mat.SetFloat("_ZW", 1f);
            body.update = fade =>
            {
                body.tf.localPosition = center;
                body.tf.localScale = new Vector3(1f, Mathf.Max(0.001f, Rise()), 1f) * size;
            };
            block.nodes.Add(body);

            if (look.cracks)
            {
                var ground = Make(flat, 1, -5, 0, 0f);
                ground.update = fade =>
                {
                    ground.tf.localPosition = center + up * size * 0.02f;
                    ground.tf.localScale = Vector3.one * size * 1.15f * Mathf.Clamp01(Grow() * 1.5f);
                };
                block.nodes.Add(ground);
            }

            // khói cụm chỉ mọc ở cạnh ngoài
            if (look.puffs)
            {
                Vector2Int[] sides = { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
                for (int s = 0; s < 4; s++)
                {
                    if (all.Contains(cell + sides[s])) continue;
                    Vector3 outward = new Vector3(sides[s].x, 0, sides[s].y), along = Vector3.Cross(up, outward);
                    for (int k = 0; k < 2; k++)
                    {
                        int n = s * 2 + k;
                        var puff = Make(quad, 2, 2 + k, 0, n * 2.3f + Rnd(n) * 5f);
                        Vector3 pos = center + (outward * 0.58f + along * (k - 0.5f) * 0.55f) * size + up * size * (0.14f + Rnd(n + 9) * 0.14f);
                        float dim = size * (0.55f + Rnd(n + 20) * 0.3f);
                        puff.update = fade =>
                        {
                            float bob = 1f + 0.07f * Mathf.Sin(Age * 2.5f + n);
                            puff.tf.localPosition = pos;
                            puff.tf.rotation = face;
                            puff.tf.localScale = Vector3.one * dim * bob * Mathf.Clamp01(Grow() * 1.3f) * sink;
                        };
                        block.nodes.Add(puff);
                    }
                }
            }

            for (int k = 0; k < 2; k++)
            {
                var aura = Make(card, 3, 8, look.aura, k * 3.7f + Rnd(k + 30) * 9f);
                Vector3 pos = center + new Vector3((Rnd(k + 40) - 0.5f) * 0.7f, 0.15f, (Rnd(k + 50) - 0.5f) * 0.7f) * size;
                float wide = size * (0.8f + Rnd(k + 60) * 0.5f), tall = size * (look.aura == 1 ? 1.7f : 2.1f) * (0.8f + Rnd(k + 70) * 0.4f);
                aura.update = fade =>
                {
                    Vector3 flatFace = Vector3.ProjectOnPlane(face * Vector3.forward, root.up);
                    aura.tf.localPosition = pos;
                    aura.tf.rotation = Quaternion.LookRotation(flatFace.sqrMagnitude > 0.01f ? flatFace : root.forward, root.up);
                    aura.tf.localScale = new Vector3(wide, tall * Grow() * sink, 1f);
                };
                block.nodes.Add(aura);
            }

            for (int k = 0; k < 6; k++)
            {
                int n = k;
                var bit = Make(quad, 4, 10, look.particle, seed * 0.1f + n * 1.7f);
                float speed = 0.2f + Rnd(n + 80) * 0.35f, radius = 0.45f + Rnd(n + 90) * 0.45f, dim = size * (0.07f + Rnd(n + 100) * 0.1f);
                bit.update = fade =>
                {
                    float k2 = Mathf.Repeat(Age * speed + Rnd(n + 110), 1f), a = n * 2.4f + Age * 0.5f;
                    Vector3 pos = center + new Vector3(Mathf.Cos(a) * radius, 0.1f + k2 * 1.6f, Mathf.Sin(a) * radius) * size;
                    bit.tf.localPosition = pos;
                            bit.tf.rotation = face * Quaternion.Euler(0, 0, Age * 90f * (n % 2 == 0 ? 1 : -1) + n * 40f);
                    bit.tf.localScale = Vector3.one * dim * Mathf.Sin(k2 * Mathf.PI) * Grow() * sink;
                };
                block.nodes.Add(bit);
            }
            return block;
        }

        private IEnumerator Animate()
        {
            float closeAt = -1;
            while (closeAt < 0 || Age < closeAt + SinkTime)
            {
                if (root == null) yield break;
                if (closeAt < 0 && (closing || (Duration > 0 && Age >= Duration))) closeAt = Age;
                KeepAlive(Age + 2f);
                float k = closeAt < 0 ? 0f : Mathf.Clamp01((Age - closeAt) / SinkTime);
                sink = 1f - k * k;
                face = Camera.main != null ? Camera.main.transform.rotation : Quaternion.identity;
                foreach (var block in blocks.Values)
                    foreach (var n in block.nodes)
                    {
                        n.tf.gameObject.SetActive(Age >= block.born);
                        n.update(sink);
                        n.mat.SetMatrix("_ToWall", root.worldToLocalMatrix);
                        n.mat.SetFloat("_Fade", 1f - k);
                    }
                ring?.update(sink);
                ring?.mat.SetFloat("_Fade", 1f - k);
                ring?.mat.SetMatrix("_ToWall", root.worldToLocalMatrix);
                yield return null;
                Age += Time.deltaTime;
            }
            Destroy(root.gameObject);
        }

        private Node Make(Mesh mesh, int mode, int order, int kind, float seed)
        {
            var go = new GameObject("Mode" + mode);
            go.transform.SetParent(root, false);
            go.transform.localScale = Vector3.zero;
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var m = new Material(shader) { renderQueue = 3000 + order };
            Paint(m);
            m.SetMatrix("_ToWall", root.worldToLocalMatrix);
            m.SetFloat("_Mode", mode);
            m.SetFloat("_Kind", kind);
            m.SetFloat("_Seed", seed);
            m.SetFloat("_Fade", 1f);
            m.SetFloat("_Tone", Looks[(int)Element].dark ? 1f : 0f);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            return new Node { tf = go.transform, mat = m };
        }

        protected override void Cleanup()
        {
            foreach (var block in blocks.Values) foreach (var n in block.nodes) Destroy(n.mat);
            if (ring != null) Destroy(ring.mat);
            if (root != null) Destroy(root.gameObject);
        }

        private static Mesh Quad(int type) // 0: thẻ giữa tâm, 1: nằm đất (nửa cạnh 1), 2: thẻ đứng từ chân
        {
            var v = type == 1
                ? new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, -1), new Vector3(1, 0, 1) }
                : new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f) };
            if (type == 2) for (int i = 0; i < 4; i++) v[i].y += 0.5f;
            var mesh = new Mesh { vertices = v, uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) }, triangles = new[] { 0, 1, 2, 2, 1, 3 } };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static float Hash(int n) => Mathf.Repeat(Mathf.Sin(n * 91.7f) * 43758.5f, 1f);
    }
}
