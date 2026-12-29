// VfxBullet.cs - đạn bắn từ ô "from" đến ô đích. Cần VfxBullet.shader (Built-in).
// Muốn kiểu súng khác: kế thừa và override Shots / Interval / Spread.
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public class VfxBullet : GridVfx
    {
        protected virtual int Shots => 1;
        protected virtual float Interval => 0.09f;  // giãn cách giữa 2 viên
        protected virtual float Spread => 0f;       // độ tản tại đích, tính theo ô
        protected virtual float Speed => 28f;       // ô mỗi giây
        protected virtual float Thickness => 0.12f; // bề rộng vệt đạn, tính theo ô

        private const float MuzzleTime = 0.09f, StarTime = 0.22f, HoleTime = 0.8f, RingTime = 0.25f;

        private float Flight => Mathf.Max(0.07f, Vector2Int.Distance(Ctx.From, Ctx.Cell) / Speed);
        protected override float ImpactDelay => Flight;

        private class Part
        {
            public Transform tf;
            public Material mat;
            public void Show(bool visible, float progress = 0f)
            {
                tf.gameObject.SetActive(visible);
                if (visible) mat.SetFloat("_Progress", progress);
            }
        }

        private class Shot
        {
            public float fire, roll;
            public Vector3 from, to;
            public Mesh mesh;
            public Part tracer, muzzle, star, ring, hole;
        }

        private static Mesh quad, ground, muzzleMesh;
        private readonly List<Object> owned = new List<Object>();
        private readonly List<Shot> shots = new List<Shot>();

        protected override void Build()
        {
            Shader shader = Shader.Find("GameVfx/Bullet");
            if (shader == null) { Debug.LogError("Không tìm thấy shader GameVfx/Bullet"); return; }
            BuildMeshes();

            float cell = Ctx.CellSize;
            Vector3 up = Ctx.System.Up;
            Vector3 origin = Ctx.System.CellToWorld(Ctx.From) + up * cell * 0.5f;
            Vector3 target = Ctx.Center + up * cell * 0.35f;
            if ((target - origin).sqrMagnitude < cell * cell * 0.25f) origin = target + up * cell * 6f;
            Vector3 dir = (target - origin).normalized;
            Vector3 side = Vector3.Cross(up, dir).normalized;
            Vector3 muzzle = origin + dir * cell * 0.35f;
            Quaternion flat = Quaternion.FromToRotation(Vector3.up, up);

            for (int i = 0; i < Shots; i++)
            {
                Vector2 jitter = Random.insideUnitCircle * Spread * cell;
                var s = new Shot
                {
                    fire = i * Interval, roll = Random.Range(0f, 360f), from = muzzle,
                    to = target + side * jitter.x + flat * new Vector3(0, 0, jitter.y)
                };
                s.mesh = Strip();
                s.tracer = Make(shader, s.mesh, 0, 5, i);
                s.muzzle = Make(shader, muzzleMesh, 1, 6, i);
                s.star = Make(shader, quad, 2, 7, i);
                s.ring = Make(shader, ground, 4, 4, i);
                s.hole = Make(shader, ground, 3, -10, i);

                s.muzzle.tf.SetPositionAndRotation(muzzle, Quaternion.LookRotation(dir, up));
                s.muzzle.tf.localScale = Vector3.one * cell * Random.Range(0.7f, 0.95f);
                s.ring.tf.SetPositionAndRotation(s.to, flat);
                s.ring.tf.localScale = Vector3.one * cell * 0.75f;
                s.hole.tf.SetPositionAndRotation(s.to - up * cell * 0.32f, flat * Quaternion.Euler(0, s.roll, 0));
                s.hole.tf.localScale = Vector3.one * cell * 0.4f;
                shots.Add(s);

                float hit = s.fire + Flight;
                Flash(muzzle, cell * 0.6f, s.fire);
                Sparks(muzzle, 4, cell * 0.35f, s.fire);
                Smoke(muzzle, 2, cell * 0.15f, s.fire + 0.04f);
                Debris(origin, 1, cell * 0.8f, s.fire + 0.02f); // vỏ đạn văng
                Flash(s.to, cell * 0.75f, hit);
                Sparks(s.to, 14, cell * 0.6f, hit);
                Ink(s.to, 6, cell * 0.4f, hit);
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);

            float first = ImpactDelay;
            CellRipple(0.04f, first);
            Glow(muzzle, cell * 1.2f, 0.1f + Interval * (Shots - 1));
            Glow(target, cell * 1.5f, 0.25f, first);
            Shake(first);

            KeepAlive((Shots - 1) * Interval + Flight + HoleTime);
            StartCoroutine(Animate());
        }

        private IEnumerator Animate()
        {
            float cell = Ctx.CellSize;
            float total = (Shots - 1) * Interval + Flight + HoleTime;
            for (float t = 0; t < total; t += Time.deltaTime)
            {
                Camera cam = Camera.main;
                foreach (var s in shots)
                {
                    float age = t - s.fire;
                    float after = age - Flight;

                    s.muzzle.Show(age >= 0 && age < MuzzleTime, age / MuzzleTime);

                    // vệt đạn: đầu chạy trước, đuôi đuổi theo và thu vào đích
                    float length = Vector3.Distance(s.from, s.to);
                    float tail = Mathf.Min(1f, cell * 2.2f / Mathf.Max(0.01f, length));
                    float u = age / Flight;
                    float head = Mathf.Clamp01(u), back = Mathf.Clamp01(u - tail);
                    bool show = age >= 0 && back < 1f && head > back;
                    s.tracer.Show(show);
                    if (show) Stretch(s, Vector3.Lerp(s.from, s.to, back), Vector3.Lerp(s.from, s.to, head), cell * Thickness, cam);

                    s.star.Show(after >= 0 && after < StarTime, after / StarTime);
                    if (after >= 0 && after < StarTime && cam != null)
                    {
                        s.star.tf.SetPositionAndRotation(s.to, cam.transform.rotation * Quaternion.Euler(0, 0, s.roll));
                        s.star.tf.localScale = Vector3.one * cell * 0.65f * Mathf.Lerp(0.5f, 1.15f, after / StarTime * 2f);
                    }
                    s.ring.Show(after >= 0 && after < RingTime, after / RingTime);
                    s.hole.Show(after >= 0 && after < HoleTime, after / HoleTime);
                }
                yield return null;
            }
            foreach (Transform child in transform) child.gameObject.SetActive(false);
        }

        private void Stretch(Shot s, Vector3 a, Vector3 b, float width, Camera cam)
        {
            s.tracer.tf.SetPositionAndRotation(Vector3.zero, Quaternion.identity); // đỉnh tính theo world
            Vector3 view = cam != null ? (cam.transform.position - b).normalized : Ctx.System.Up;
            Vector3 side = Vector3.Cross(b - a, view).normalized * width * 0.5f;
            s.mesh.vertices = new[] { a - side * 0.3f, a + side * 0.3f, b - side, b + side };
            s.mesh.RecalculateBounds();
        }

        private Part Make(Shader shader, Mesh mesh, int mode, int order, int seed)
        {
            var go = new GameObject("Layer" + mode);
            go.transform.SetParent(transform, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var rend = go.AddComponent<MeshRenderer>();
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
            m.SetFloat("_Seed", seed * 3.7f);
            rend.sharedMaterial = m;
            owned.Add(m);
            return new Part { tf = go.transform, mat = m };
        }

        private Mesh Strip() // 4 đỉnh, uv.x đuôi -> đầu
        {
            var mesh = new Mesh();
            mesh.vertices = new Vector3[4];
            mesh.uv = new[] { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) };
            mesh.triangles = new[] { 0, 1, 2, 2, 1, 3 };
            owned.Add(mesh);
            return mesh;
        }

        protected override void Cleanup()
        {
            foreach (var o in owned) Destroy(o);
        }

        private static void BuildMeshes()
        {
            Vector2[] uv = { new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 0), new Vector2(1, 1) };
            int[] tri = { 0, 1, 2, 2, 1, 3 };
            if (quad == null)
                quad = new Mesh { vertices = new[] { new Vector3(-1, -1), new Vector3(-1, 1), new Vector3(1, -1), new Vector3(1, 1) },
                                  uv = uv, triangles = tri };
            if (ground == null)
                ground = new Mesh { vertices = new[] { new Vector3(-1, 0, -1), new Vector3(-1, 0, 1), new Vector3(1, 0, -1), new Vector3(1, 0, 1) },
                                    uv = uv, triangles = tri };
            if (muzzleMesh == null) // hai mặt phẳng cắt chéo dọc trục +Z
                muzzleMesh = new Mesh
                {
                    vertices = new[] { new Vector3(-0.45f, 0, 0), new Vector3(-0.45f, 0, 1.3f), new Vector3(0.45f, 0, 0), new Vector3(0.45f, 0, 1.3f),
                                       new Vector3(0, -0.45f, 0), new Vector3(0, -0.45f, 1.3f), new Vector3(0, 0.45f, 0), new Vector3(0, 0.45f, 1.3f) },
                    uv = new[] { uv[0], uv[1], uv[2], uv[3], uv[0], uv[1], uv[2], uv[3] },
                    triangles = new[] { 0, 1, 2, 2, 1, 3, 4, 5, 6, 6, 5, 7 }
                };
        }
    }

    /// <summary>Bắn loạt 3 viên.</summary>
    public class VfxBulletBurst : VfxBullet
    {
        protected override int Shots => 3;
        protected override float Spread => 0.18f;
    }

    /// <summary>Shotgun: nhiều viên cùng lúc, tản rộng theo vùng.</summary>
    public class VfxBulletShotgun : VfxBullet
    {
        protected override int Shots => 7;
        protected override float Interval => 0f;
        protected override float Spread => 0.45f + Ctx.Range;
        protected override float Thickness => 0.07f;
    }
}
