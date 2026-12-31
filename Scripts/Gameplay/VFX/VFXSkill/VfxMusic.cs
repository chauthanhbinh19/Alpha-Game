// VfxMusic.cs - lớp nền cho bộ VFX âm nhạc.
// var fx = VfxSystem.Instance.Play<VfxMusicAura>(cell, VfxThemeId.Gold);
// fx.Notes = MusicNote.Eighth | MusicNote.Beamed;  fx.HeroNote = MusicNote.BassClef;  fx.Target = unit;  fx.Close();
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public readonly struct MusicLayer
    {
        public readonly char kind;
        public readonly float start, end, grow;
        public readonly float[] p;
        public MusicLayer(char kind, float start, float end, float grow, params float[] p)
        { this.kind = kind; this.start = start; this.end = end; this.grow = grow; this.p = p; }
    }

    public abstract class VfxMusic : GridVfx
    {
        protected abstract string ShaderName { get; }
        protected abstract MusicLayer[] Layers { get; }
        protected virtual float TravelTime => 0f;  // > 0: bay từ ô "from" đến ô đích
        protected virtual float Cycle => 0f;       // > 0: lặp lại cả chuỗi sau chừng này giây

        public MusicNote Notes { get; set; } = MusicNote.All;
        public MusicNote HeroNote { get; set; } = MusicNote.TrebleClef;
        public bool Colorful { get; set; } = true;
        public float Duration { get; set; }        // <= 0: đến khi gọi Close()
        public Transform Target { get; set; }
        private bool closing;
        public void Close() => closing = true;

        protected override float ImpactDelay => TravelTime;

        private const int Segments = 64;
        private const float FadeOut = 0.45f;
        private readonly List<Action<float, float>> updates = new List<Action<float, float>>(); // (thời gian, độ mờ)
        private readonly List<UnityEngine.Object> owned = new List<UnityEngine.Object>();
        private readonly List<int> allowed = new List<int>();
        private static Mesh quad, flat, ball, dome;
        private Shader shader;
        private Vector3 flightDir = Vector3.right, flightStart, flightEnd;
        private Camera cam;
        private Quaternion face;

        protected override void Build()
        {
            shader = Shader.Find(ShaderName);
            if (shader == null) { Debug.LogError($"Không tìm thấy shader {ShaderName}"); return; }
            if (quad == null) quad = Quad(false);
            if (flat == null) flat = Quad(true);
            if (ball == null) ball = Sphere(-0.5f);
            if (dome == null) dome = Sphere(0f);

            flightEnd = Ctx.Center + Vector3.up * Ctx.CellSize * 0.6f;
            flightStart = Ctx.System.CellToWorld(Ctx.From) + Vector3.up * Ctx.CellSize * 0.6f;
            if (TravelTime > 0f) flightDir = Vector3.ProjectOnPlane(flightEnd - flightStart, Vector3.up).normalized;

            int index = 0;
            foreach (var layer in Layers) Make(layer, index++);
            KeepAlive(1f);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float age = 0, closeAt = -1;
            while (closeAt < 0 || age < closeAt + FadeOut)
            {
                if (closeAt < 0 && (closing || (Duration > 0 && age >= Duration))) closeAt = age;
                KeepAlive(age + 2f);
                float fade = closeAt < 0 ? 1f : 1f - (age - closeAt) / FadeOut;
                cam = Camera.main;
                face = cam != null ? cam.transform.rotation : Quaternion.identity;

                allowed.Clear();
                for (int i = 0; i < MusicGlyphs.Count; i++) if (((int)Notes & (1 << i)) != 0) allowed.Add(i);

                float t = Cycle > 0 ? Mathf.Repeat(age, Cycle) : age;
                float loopFade = Cycle > 0 ? Mathf.Clamp01((Cycle - t) / 0.4f) : 1f;
                foreach (var update in updates) update(t, fade * loopFade);
                yield return null;
                age += Time.deltaTime;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        // vị trí gốc của hiệu ứng: đang bay thì chạy theo đường vòng cung
        private Vector3 Anchor(float t)
        {
            Vector3 ground = Target != null ? VfxLocation.On(Target, VfxAnchor.Bottom).Resolve() : Ctx.Center;
            if (TravelTime <= 0f) return ground;
            if (t >= TravelTime) return ground;
            float k = t / TravelTime;
            return Vector3.Lerp(flightStart, flightEnd, k) + Vector3.up * Mathf.Sin(k * Mathf.PI) * Ctx.CellSize * 1.4f;
        }

        private void Make(MusicLayer l, int index)
        {
            float[] p = l.p;
            float cell = Ctx.CellSize * 0.6f; // 1 đơn vị trong bảng thông số
            bool Alive(float t) => t >= l.start && (l.end <= 0 || t < l.end);
            float Open(float t) => Mathf.Clamp01((t - l.start) / Mathf.Max(0.01f, l.grow));
            float Ease(float t) => 1f - Mathf.Pow(1f - Open(t), 3f);
            float Tail(float t) => l.end <= 0 ? 1f : Mathf.Clamp01((l.end - t) / 0.25f);

            if (l.kind == 'R')
            {
                var mesh = Ribbon();
                var part = Part(mesh, 0, 5, index * 3.7f);
                var verts = new Vector3[(Segments + 1) * 2];
                var path = new Vector3[Segments + 1];
                updates.Add((t, fade) =>
                {
                    part.go.SetActive(Alive(t));
                    if (!part.go.activeSelf) return;
                    Vector3 origin = Anchor(t);
                    for (int i = 0; i <= Segments; i++) path[i] = origin + Path(p, (float)i / Segments, t) * cell;
                    for (int i = 0; i <= Segments; i++)
                    {
                        Vector3 tangent = path[Mathf.Min(Segments, i + 1)] - path[Mathf.Max(0, i - 1)];
                        Vector3 view = cam != null ? (cam.transform.position - path[i]).normalized : Vector3.up;
                        Vector3 side = Vector3.Cross(tangent, view).normalized * p[6] * cell * Ease(t) * 0.5f;
                        verts[i * 2] = path[i] - side;
                        verts[i * 2 + 1] = path[i] + side;
                    }
                    part.go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    mesh.vertices = verts;
                    mesh.RecalculateBounds();
                    part.mat.SetFloat("_Fade", fade * Ease(t) * Tail(t));
                });
            }
            else if (l.kind == 'N')
            {
                int motion = (int)p[0], count = (int)p[1];
                for (int i = 0; i < count; i++)
                {
                    int n = i;
                    var part = Part(quad, 1, 8, n % 3);
                    updates.Add((t, fade) =>
                    {
                        part.go.SetActive(Alive(t) && allowed.Count > 0);
                        if (!part.go.activeSelf) return;
                        float k = Mathf.Repeat(t * p[6] + n * 0.618f, 1f), a = n * 2.39996f;
                        float rad = p[2], size = p[5] * (0.7f + Hash(n) * 0.6f);
                        float y = Mathf.Lerp(p[3], p[4], Hash(n + 11)), alpha = 1f;
                        Vector3 pos;
                        if (motion == 0) { a += t * p[6] * 3f; float r = rad * (0.85f + Hash(n + 3) * 0.3f); pos = new Vector3(Mathf.Cos(a) * r, y + Mathf.Sin(t * 2f + n) * 0.08f, Mathf.Sin(a) * r); }
                        else if (motion == 1) { float r = rad * Mathf.Sqrt(Hash(n + 5)); pos = new Vector3(Mathf.Cos(a) * r, Mathf.Lerp(p[3], p[4], k), Mathf.Sin(a) * r); alpha = Mathf.Sin(k * Mathf.PI); }
                        else if (motion == 2) { float e = 1f - Mathf.Pow(1f - k, 3f), r = rad * e * (0.4f + Hash(n + 5) * 0.6f); pos = new Vector3(Mathf.Cos(a) * r, Mathf.Lerp(p[3], p[4], Hash(n + 11)) * e + Mathf.Sin(k * Mathf.PI) * 0.4f, Mathf.Sin(a) * r); alpha = 1f - k * k; }
                        else if (motion == 3) { float r = rad * Mathf.Sqrt(Hash(n + 5)); pos = new Vector3(Mathf.Cos(a) * r, Mathf.Lerp(p[3], p[4], k), Mathf.Sin(a) * r); alpha = Mathf.Clamp01(k * 4f) * Mathf.Clamp01((1f - k) * 8f); }
                        else if (motion == 4) { float r = rad * Mathf.Sqrt(Hash(n + 5)); a += t * p[6]; pos = new Vector3(Mathf.Cos(a) * r, y + Mathf.Sin(t * 1.5f + n) * 0.12f, Mathf.Sin(a) * r); alpha = 0.55f + 0.45f * Mathf.Sin(t * 3f + n); }
                        else // rơi lại phía sau đầu vệt
                        {
                            float back = k * 1.8f;
                            Vector3 basePos = IsTrail() ? TrailPoint(t * 1.5f - back) : -flightDir * back * 2f;
                            pos = basePos + new Vector3(Hash(n + 1) - 0.5f, Hash(n + 2) * p[4] - k * 0.3f, Hash(n + 4) - 0.5f) * rad * 2f;
                            alpha = 1f - k;
                        }
                        int glyph = allowed[(n * 7 + 3) % allowed.Count];
                        part.go.transform.SetPositionAndRotation(Anchor(t) + pos * cell * (motion == 4 ? Ease(t) : 1f),
                            face * Quaternion.Euler(0, 0, Mathf.Sin(t * 2f + n) * 12f));
                        part.go.transform.localScale = Vector3.one * size * cell * 1.6f * Ease(t);
                        part.mat.SetFloat("_Progress", glyph);
                        part.mat.SetFloat("_Seed", Colorful ? n % 3 : 0);
                        part.mat.SetFloat("_Fade", fade * alpha * Tail(t));
                    });
                }
            }
            else
            {
                Mesh mesh = l.kind == 'D' ? flat : l.kind == 'S' ? (p[3] > 0.5f ? dome : ball) : quad;
                int mode = l.kind == 'G' ? 1 : l.kind == 'F' ? 6 : (int)p[0];
                int order = l.kind == 'D' ? -10 : l.kind == 'S' ? 1 : l.kind == 'G' ? 10 : 3;
                var part = Part(mesh, mode, order, 0f);
                updates.Add((t, fade) =>
                {
                    part.go.SetActive(Alive(t));
                    if (!part.go.activeSelf) return;
                    Transform tf = part.go.transform;
                    Vector3 origin = Anchor(t);
                    float a = fade * Tail(t);
                    if (l.kind == 'D')
                    {
                        tf.SetPositionAndRotation(origin + Vector3.up * Ctx.CellSize * 0.04f, Quaternion.identity);
                        tf.localScale = Vector3.one * p[1] * cell * Ease(t);
                    }
                    else if (l.kind == 'S')
                    {
                        tf.SetPositionAndRotation(origin + Vector3.up * p[2] * cell, Quaternion.Euler(0, t * 14f, 0));
                        tf.localScale = Vector3.one * p[1] * cell * Ease(t) * (1f + 0.02f * Mathf.Sin(t * 3f));
                    }
                    else if (l.kind == 'F')
                    {
                        tf.SetPositionAndRotation(origin + Vector3.up * p[0] * cell, face);
                        tf.localScale = Vector3.one * p[1] * cell * Ease(t) * (1f + 0.08f * Mathf.Sin(t * 6f));
                        a *= 0.75f;
                    }
                    else // nốt lớn: -1 = HeroNote, -2 = đổi ngẫu nhiên
                    {
                        int glyph = (int)p[0];
                        if (glyph == -1) glyph = Index(HeroNote);
                        if (glyph == -2) glyph = allowed.Count > 0 ? allowed[(int)(t / 1.6f) * 3 % allowed.Count] : Index(HeroNote);
                        tf.SetPositionAndRotation(origin + Vector3.up * (p[1] + Mathf.Sin(t * 2.2f) * 0.07f) * cell, face);
                        float pop = (int)p[0] == -2 ? 1f + 0.35f * Mathf.Exp(-Mathf.Repeat(t, 1.6f) * 8f) : 1f;
                        tf.localScale = Vector3.one * p[2] * cell * 1.2f * Ease(t) * pop;
                        part.mat.SetFloat("_Progress", glyph);
                        a *= 1.1f;
                    }
                    part.mat.SetFloat("_Fade", a);
                });
            }
        }

        private bool IsTrail()
        {
            foreach (var l in Layers) if (l.kind == 'R' && (int)l.p[0] == 3) return true;
            return false;
        }

        private static Vector3 TrailPoint(float s) =>
            new Vector3(Mathf.Sin(s) * 2.2f, 1f + Mathf.Sin(s * 2.3f) * 0.55f, Mathf.Sin(s * 1.7f) * 1.3f);

        // đường đi của ruy băng, u: 0 = đuôi, 1 = đầu
        private Vector3 Path(float[] p, float u, float t)
        {
            int shape = (int)p[0];
            float rad = p[1], y = p[2], h = p[3], span = p[4], speed = p[5], phase = p[7];
            if (shape == 0)
            {
                float a = phase + t * speed + u * span * Mathf.Sign(speed);
                return new Vector3(Mathf.Cos(a) * rad, y + Mathf.Sin(a * 2f + phase) * h, Mathf.Sin(a) * rad);
            }
            if (shape == 1)
            {
                float a = phase + u * span + t * speed, r = rad * (0.08f + u * u);
                return new Vector3(Mathf.Cos(a) * r, y + u * h, Mathf.Sin(a) * r);
            }
            if (shape == 2)
            {
                float a = u * span + t * speed + phase;
                return new Vector3((u - 0.5f) * rad * 2f, y + Mathf.Sin(a) * h * Mathf.Sin(u * Mathf.PI), Mathf.Cos(a) * rad * 0.4f);
            }
            if (shape == 3) return TrailPoint(t * speed - (1f - u) * span);
            // xoắn kéo sau đạn
            float back = (1f - u) * span;
            float ang = u * 9f + t * speed + phase;
            Vector3 side = Vector3.Cross(Vector3.up, flightDir).normalized;
            return -flightDir * back + (side * Mathf.Cos(ang) + Vector3.up * Mathf.Sin(ang)) * rad * (1f - u * 0.4f);
        }

        private static int Index(MusicNote note)
        {
            for (int i = 0; i < MusicGlyphs.Count; i++) if (((int)note & (1 << i)) != 0) return i;
            return 8;
        }

        private static float Hash(int n) => Mathf.Repeat(Mathf.Sin(n * 91.7f) * 43758.5f, 1f);

        private (GameObject go, Material mat) Part(Mesh mesh, int mode, int order, float seed)
        {
            var go = new GameObject("Mode" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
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
            m.SetTexture("_Atlas", MusicGlyphs.Atlas);
            owned.Add(m);
            go.AddComponent<MeshRenderer>().sharedMaterial = m;
            go.SetActive(false);
            return (go, m);
        }

        protected override void Cleanup()
        {
            foreach (var o in owned) Destroy(o);
        }

        private Mesh Ribbon()
        {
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
            var mesh = new Mesh { vertices = new Vector3[uv.Length], uv = uv, triangles = tri.ToArray() };
            owned.Add(mesh);
            return mesh;
        }

        private static Mesh Quad(bool ground) // đất: nửa cạnh 1, thẻ: cạnh 1
        {
            var mesh = new Mesh
            {
                vertices = ground
                    ? new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, -1), new Vector3(1, 0, 1) }
                    : new[] { new Vector3(-0.5f, -0.5f), new Vector3(-0.5f, 0.5f), new Vector3(0.5f, -0.5f), new Vector3(0.5f, 0.5f) },
                uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) },
                triangles = new[] { 0, 1, 2, 2, 1, 3 }
            };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        private static Mesh Sphere(float from) // from = -0.5: cả cầu, 0: nửa trên
        {
            const int cols = 48, rows = 24;
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int y = 0; y <= rows; y++)
            for (int x = 0; x <= cols; x++)
            {
                float lat = Mathf.Lerp(from, 0.5f, (float)y / rows) * Mathf.PI, lon = (float)x / cols * Mathf.PI * 2f;
                v.Add(new Vector3(Mathf.Cos(lat) * Mathf.Cos(lon), Mathf.Sin(lat), Mathf.Cos(lat) * Mathf.Sin(lon)));
                uv.Add(new Vector2((float)x / cols, (float)y / rows));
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
            mesh.SetNormals(v);
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
