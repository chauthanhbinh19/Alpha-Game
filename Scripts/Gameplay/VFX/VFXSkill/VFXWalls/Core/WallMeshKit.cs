// Khối cơ bản để ghép dáng tường. Đơn vị = 1 ô, mọi đỉnh được ép trong ô.
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class WallMeshKit
    {
        private readonly List<Vector3> v = new List<Vector3>();
        private readonly List<Vector2> uv = new List<Vector2>();
        private readonly int seed;
        private int n;
        public WallMeshKit(int seed) { this.seed = seed; }

        public float R(int i) => Mathf.Repeat(Mathf.Sin((seed + i) * 91.7f) * 43758.5f, 1f);
        private float J() => R(++n * 13 + 101) - 0.5f;
        private static Vector3 Fit(Vector3 p) => new Vector3(Mathf.Clamp(p.x, -0.5f, 0.5f), Mathf.Max(0f, p.y), Mathf.Clamp(p.z, -0.5f, 0.5f));

        private void Tri(Vector3 a, Vector3 b, Vector3 c, float id)
        {
            foreach (var p in new[] { Fit(a), Fit(b), Fit(c) }) { v.Add(p); uv.Add(new Vector2(id, p.y)); }
        }
        private void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, float id) { Tri(a, b, c, id); Tri(a, c, d, id); }

        /// <summary>Khối vát cạnh. s = nửa kích thước, bevel 0..0.5, rough = độ méo, yaw = độ.</summary>
        public void Stone(float x, float y, float z, float sx, float sy, float sz, float bevel, float rough, float yaw, float id)
        {
            var s = new Vector3(sx, sy, sz);
            var p = new Vector3[24];
            var q = Quaternion.Euler(J() * rough * 40f, yaw, J() * rough * 40f);
            for (int c = 0; c < 8; c++)
            {
                var sign = new Vector3((c & 1) == 0 ? -1 : 1, (c & 2) == 0 ? -1 : 1, (c & 4) == 0 ? -1 : 1);
                var jit = new Vector3(J(), J(), J()) * rough;
                for (int a = 0; a < 3; a++)
                {
                    Vector3 d = Vector3.Scale(sign, Vector3.one + jit);
                    for (int o = 0; o < 3; o++) if (o != a) d[o] *= 1f - bevel;
                    p[c * 3 + a] = new Vector3(x, y, z) + q * Vector3.Scale(d, s);
                }
            }
            for (int a = 0; a < 3; a++)
            {
                int b = 1 << ((a + 1) % 3), c = 1 << ((a + 2) % 3), m = 1 << a;
                for (int side = 0; side < 2; side++) // 6 mặt
                {
                    int o = side * m;
                    Quad(p[o * 3 + a], p[(o + b) * 3 + a], p[(o + b + c) * 3 + a], p[(o + c) * 3 + a], id);
                }
                for (int e = 0; e < 4; e++) // 12 cạnh vát
                {
                    int o = (e & 1) * b + (e >> 1) * c, a1 = (a + 1) % 3, a2 = (a + 2) % 3;
                    Quad(p[o * 3 + a1], p[(o + m) * 3 + a1], p[(o + m) * 3 + a2], p[o * 3 + a2], id);
                }
            }
            for (int c = 0; c < 8; c++) Tri(p[c * 3], p[c * 3 + 1], p[c * 3 + 2], id);
        }

        /// <summary>Cột lục giác: chân loe, vai vát, đỉnh nghiêng theo slant.</summary>
        public void Column(float x, float z, float radius, float height, float slant, float leanX, float leanZ, float id)
        {
            var ring = new Vector3[4, 6];
            float turn = J() * 1.2f;
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + turn;
                var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)) * radius * (1f + J() * 0.18f);
                var at = new Vector3(x, 0, z);
                var lean = new Vector3(leanX, height, leanZ);
                var tilt = Vector3.up * (d.x / radius * slant);
                ring[0, i] = at + d * 1.18f;
                ring[1, i] = at + d * 0.94f + lean * 0.22f;
                ring[2, i] = at + d + lean + tilt;
                ring[3, i] = at + d * 0.72f + lean + tilt * 0.72f + Vector3.up * radius * 0.35f;
            }
            var top = Vector3.zero;
            for (int i = 0; i < 6; i++) top += ring[3, i] / 6f;
            for (int i = 0; i < 6; i++)
            {
                int j = (i + 1) % 6;
                for (int k = 0; k < 3; k++) Quad(ring[k, i], ring[k, j], ring[k + 1, j], ring[k + 1, i], k == 2 ? id + 0.04f : id);
                Tri(ring[3, i], ring[3, j], top + Vector3.up * radius * 0.2f, id + 0.07f);
            }
        }

        /// <summary>Gai cong mọc toả ra từ (x, z) theo góc angle (radian).</summary>
        public void Shard(float x, float z, float angle, float length, float height, float width, float id)
        {
            var dir = new Vector3(Mathf.Cos(angle), 0, Mathf.Sin(angle));
            var side = new Vector3(-dir.z, 0, dir.x) * width;
            var a = new Vector3(x, 0, z);
            var mid = a + dir * length * 0.35f + Vector3.up * height * 0.65f;
            var tip = a + dir * length + Vector3.up * height;
            var back = a - dir * width;
            var front = a + dir * width * 1.4f;
            Vector3[] b = { back, a + side, front, a - side };
            Vector3[] m = { mid - dir * width * 0.5f, mid + side * 0.5f, mid + dir * width * 0.4f, mid - side * 0.5f };
            for (int i = 0; i < 4; i++) { int j = (i + 1) % 4; Quad(b[i], b[j], m[j], m[i], id); Tri(m[i], m[j], tip, id + 0.05f); }
        }

        public Mesh ToMesh()
        {
            var mesh = new Mesh();
            mesh.SetVertices(v);
            mesh.SetUVs(0, uv);
            var tri = new int[v.Count];
            for (int i = 0; i < tri.Length; i++) tri[i] = i;
            mesh.triangles = tri;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }
    }
}
