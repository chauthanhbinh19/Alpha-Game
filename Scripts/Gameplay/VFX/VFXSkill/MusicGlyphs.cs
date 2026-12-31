// MusicGlyphs.cs - hình 10 ký hiệu âm nhạc, vẽ bằng code thành atlas 4x3 (không cần asset ảnh).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    [Flags]
    public enum MusicNote
    {
        Quarter = 1 << 0,
        Eighth = 1 << 1,
        Beamed = 1 << 2,
        Half = 1 << 3,
        Sixteenth = 1 << 4,
        Rest = 1 << 5,
        EighthRest = 1 << 6,
        BassClef = 1 << 7,
        TrebleClef = 1 << 8,
        CommonTime = 1 << 9,
        All = (1 << 10) - 1
    }

    public static class MusicGlyphs
    {
        public const int Count = 10;

        private struct Stroke
        {
            public bool oval;
            public float[] v;
            public static Stroke Oval(float cx, float cy, float rx, float ry, float degrees) =>
                new Stroke { oval = true, v = new[] { cx, cy, rx, ry, degrees } };
            public static Stroke Line(float radius, params float[] points)
            {
                var v = new float[points.Length + 1];
                v[0] = radius;
                points.CopyTo(v, 1);
                return new Stroke { v = v };
            }
        }

        private static readonly Stroke[][] Shapes =
        {
            new[] { Stroke.Oval(-0.2f, -0.62f, 0.3f, 0.21f, 25.0f), Stroke.Line(0.055f, 0.07f, -0.56f, 0.07f, 0.78f) }, // Quarter
            new[] { Stroke.Oval(-0.25f, -0.62f, 0.3f, 0.21f, 25.0f), Stroke.Line(0.055f, 0.02f, -0.56f, 0.02f, 0.78f), Stroke.Line(0.08f, 0.02f, 0.78f, 0.16f, 0.48f, 0.46f, 0.22f, 0.42f, -0.14f) }, // Eighth
            new[] { Stroke.Oval(-0.55f, -0.62f, 0.3f, 0.21f, 25.0f), Stroke.Oval(0.36f, -0.48f, 0.3f, 0.21f, 25.0f), Stroke.Line(0.055f, -0.29f, -0.56f, -0.29f, 0.55f), Stroke.Line(0.055f, 0.62f, -0.42f, 0.62f, 0.72f), Stroke.Line(0.12f, -0.29f, 0.55f, 0.62f, 0.72f) }, // Beamed
            new[] { Stroke.Line(0.075f, -0.45f, -0.7f, -0.3f, -0.46f, 0.02f, -0.43f, 0.07f, -0.55f, -0.12f, -0.77f, -0.4f, -0.8f, -0.45f, -0.7f), Stroke.Line(0.055f, 0.07f, -0.56f, 0.07f, 0.8f) }, // Half
            new[] { Stroke.Oval(-0.25f, -0.62f, 0.3f, 0.21f, 25.0f), Stroke.Line(0.055f, 0.02f, -0.56f, 0.02f, 0.82f), Stroke.Line(0.07f, 0.02f, 0.82f, 0.2f, 0.56f, 0.46f, 0.36f, 0.42f, 0.06f), Stroke.Line(0.07f, 0.02f, 0.42f, 0.2f, 0.18f, 0.46f, -0.02f, 0.4f, -0.3f) }, // Sixteenth
            new[] { Stroke.Line(0.075f, -0.16f, 0.82f, 0.22f, 0.36f, -0.14f, 0.02f, 0.24f, -0.38f), Stroke.Line(0.07f, 0.24f, -0.38f, -0.14f, -0.28f, -0.24f, -0.56f, 0.08f, -0.84f) }, // Rest
            new[] { Stroke.Oval(-0.28f, 0.34f, 0.17f, 0.17f, 0.0f), Stroke.Line(0.055f, -0.24f, 0.2f, 0.04f, 0.14f, 0.36f, 0.42f), Stroke.Line(0.065f, 0.36f, 0.42f, -0.08f, -0.78f) }, // EighthRest
            new[] { Stroke.Oval(-0.42f, 0.28f, 0.18f, 0.18f, 0.0f), Stroke.Line(0.085f, -0.52f, 0.34f, -0.3f, 0.68f, 0.12f, 0.7f, 0.34f, 0.36f, 0.24f, -0.16f, -0.08f, -0.54f, -0.55f, -0.82f), Stroke.Oval(0.62f, 0.46f, 0.1f, 0.1f, 0.0f), Stroke.Oval(0.62f, 0.08f, 0.1f, 0.1f, 0.0f) }, // BassClef
            new[] { Stroke.Oval(-0.2f, -0.76f, 0.14f, 0.14f, 0.0f), Stroke.Line(0.06f, -0.2f, -0.78f, -0.08f, -0.94f, 0.16f, -0.9f, 0.2f, -0.68f, 0.04f, 0.32f, -0.03f, 0.66f, 0.1f, 0.94f, 0.25f, 0.78f, 0.2f, 0.52f, -0.1f, 0.24f, -0.42f, -0.08f, -0.38f, -0.4f, -0.06f, -0.56f, 0.3f, -0.48f, 0.42f, -0.22f, 0.24f, -0.02f, -0.02f, -0.04f, -0.15f, -0.2f, -0.06f, -0.36f) }, // TrebleClef
            new[] { Stroke.Line(0.11f, 0.42f, 0.34f, 0.22f, 0.54f, -0.18f, 0.5f, -0.46f, 0.08f, -0.36f, -0.4f, 0.06f, -0.58f, 0.46f, -0.3f), Stroke.Oval(0.36f, 0.28f, 0.15f, 0.15f, 0.0f) }, // CommonTime
        };

        private static Texture2D atlas;
        public static Texture2D Atlas => atlas != null ? atlas : atlas = Draw();

        // làm mượt đường gấp khúc (Catmull-Rom)
        private static List<Vector2> Smooth(float[] v)
        {
            var p = new List<Vector2>();
            for (int i = 1; i < v.Length; i += 2) p.Add(new Vector2(v[i], v[i + 1]));
            if (p.Count < 3) return p;
            var result = new List<Vector2>();
            for (int i = 0; i < p.Count - 1; i++)
            {
                Vector2 a = p[Mathf.Max(0, i - 1)], b = p[i], c = p[i + 1], d = p[Mathf.Min(p.Count - 1, i + 2)];
                for (int k = 0; k < 6; k++)
                {
                    float t = k / 6f;
                    result.Add(0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * t * t + (3f * b - a - 3f * c + d) * t * t * t));
                }
            }
            result.Add(p[p.Count - 1]);
            return result;
        }

        private static Texture2D Draw()
        {
            const int n = 128;
            var pixels = new Color32[n * 4 * n * 3];
            for (int g = 0; g < Count; g++)
            {
                var curves = new List<(List<Vector2> points, float radius)>();
                foreach (var s in Shapes[g]) if (!s.oval) curves.Add((Smooth(s.v), s.v[0]));
                for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    var p = new Vector2((x + 0.5f) / n * 2.4f - 1.2f, (y + 0.5f) / n * 2.4f - 1.2f);
                    float d = 9f;
                    foreach (var s in Shapes[g])
                    {
                        if (!s.oval) continue;
                        float a = -s.v[4] * Mathf.Deg2Rad;
                        Vector2 q = p - new Vector2(s.v[0], s.v[1]);
                        q = new Vector2(q.x * Mathf.Cos(a) - q.y * Mathf.Sin(a), q.x * Mathf.Sin(a) + q.y * Mathf.Cos(a));
                        d = Mathf.Min(d, (new Vector2(q.x / s.v[2], q.y / s.v[3]).magnitude - 1f) * Mathf.Min(s.v[2], s.v[3]));
                    }
                    foreach (var (points, radius) in curves)
                        for (int i = 0; i < points.Count - 1; i++)
                        {
                            Vector2 a = points[i], ab = points[i + 1] - a;
                            float h = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-5f, ab.sqrMagnitude));
                            d = Mathf.Min(d, (p - a - ab * h).magnitude - radius);
                        }
                    float fill = Mathf.Clamp01(0.5f - d * 40f);
                    float glow = Mathf.Exp(-Mathf.Max(d, 0f) * 9f) * Mathf.Clamp01((1.2f - Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y))) * 5f);
                    pixels[(g / 4 * n + y) * n * 4 + g % 4 * n + x] = new Color32((byte)(fill * 255), (byte)(glow * 255), 0, 255);
                }
            }
            var tex = new Texture2D(n * 4, n * 3, TextureFormat.RGBA32, false, true) { wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(pixels);
            tex.Apply();
            return tex;
        }
    }
}
