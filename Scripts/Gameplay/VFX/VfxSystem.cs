// VfxSystem.cs - gắn vào một GameObject. Quản lý ô lưới, material, pool, và là nơi gọi VFX.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public enum VfxTexture { Dot, Ring, Tile }

    public class VfxSystem : MonoBehaviour
    {
        public static VfxSystem Instance { get; private set; }

        [Header("Ô lưới")]
        [Tooltip("Kéo 1 ô mẫu vào đây, kích thước ô được đo tự động")] public GameObject sampleCell;
        [Tooltip("Dùng khi không có ô mẫu")] public float cellSize = 1f;
        [Tooltip("Vị trí TÂM của ô (0,0)")] public Vector3 origin;
        public GridPlane plane = GridPlane.XZ;

        [Header("Material (để trống sẽ dùng Sprites/Default)")]
        public Material additiveMaterial;
        public Material alphaMaterial;
        public int sortingOrder = 10;

        /// <summary>Camera của bạn đăng ký để rung.</summary>
        public event Action<float> Shake;

        private readonly Stack<ParticleSystem> pool = new Stack<ParticleSystem>();
        private readonly Dictionary<(VfxTexture, bool), Material> materials = new Dictionary<(VfxTexture, bool), Material>();

        private void Awake()
        {
            Instance = this;
            if (VfxUtils.TryGetBounds(sampleCell, out Bounds b))
                cellSize = Mathf.Max(b.size.x, plane == GridPlane.XZ ? b.size.z : b.size.y);
        }

        public Vector3 Up => plane == GridPlane.XZ ? Vector3.up : Vector3.back;

        public Vector3 CellToWorld(Vector2Int c) => origin + (plane == GridPlane.XZ
            ? new Vector3(c.x, 0, c.y) : new Vector3(c.x, c.y, 0)) * cellSize;

        public Vector2Int WorldToCell(Vector3 w)
        {
            Vector3 p = (w - origin) / cellSize;
            return new Vector2Int(Mathf.RoundToInt(p.x),
                                  Mathf.RoundToInt(plane == GridPlane.XZ ? p.z : p.y));
        }

        /// <param name="range">0 = đúng 1 ô</param>
        /// <param name="from">Ô xuất phát (mũi tên)</param>
        /// <param name="onImpact">Gọi đúng lúc trúng, kèm danh sách ô. Gây sát thương ở đây.</param>
        public T Play<T>(Vector2Int cell, VfxThemeId theme, int range = 0, CellShape shape = CellShape.Square,
                         Vector2Int? from = null, Vector2Int direction = default,
                         Action<List<Vector2Int>> onImpact = null) where T : GridVfx
        {
            var go = new GameObject(typeof(T).Name);
            go.transform.SetParent(transform);
            go.transform.position = CellToWorld(cell);
            var fx = go.AddComponent<T>();
            fx.Begin(new VfxContext(this, VfxConstants.Get(theme), cell, from ?? cell, range, shape, direction), onImpact);
            return fx;
        }

        public void RaiseShake(float amount) => Shake?.Invoke(amount);

        public ParticleSystem Rent()
        {
            if (pool.Count > 0)
            {
                var reused = pool.Pop();
                reused.gameObject.SetActive(true);
                return reused;
            }
            var go = new GameObject("Particles");
            go.transform.SetParent(transform);
            var ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var emission = ps.emission; emission.enabled = false;
            var shape = ps.shape; shape.enabled = false;
            var main = ps.main;
            main.playOnAwake = false;
            main.loop = true;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            return ps;
        }

        public void Return(ParticleSystem ps)
        {
            if (ps == null) return;
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            ps.gameObject.SetActive(false);
            pool.Push(ps);
        }

        public Material MaterialFor(VfxTexture tex, bool additive)
        {
            if (materials.TryGetValue((tex, additive), out var m)) return m;
            Material source = additive ? additiveMaterial : alphaMaterial;
            m = source != null ? new Material(source) : new Material(Shader.Find("Sprites/Default"));
            Texture2D t = MakeTexture(tex);
            if (m.HasProperty("_MainTex")) m.SetTexture("_MainTex", t);
            if (m.HasProperty("_BaseMap")) m.SetTexture("_BaseMap", t);
            return materials[(tex, additive)] = m;
        }

        // Vẽ texture bằng code nên không cần asset ảnh
        private static Texture2D MakeTexture(VfxTexture type)
        {
            const int n = 64;
            var tex = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < n; x++)
            for (int y = 0; y < n; y++)
            {
                float u = (x + 0.5f) / n * 2 - 1, v = (y + 0.5f) / n * 2 - 1;
                float d = Mathf.Sqrt(u * u + v * v), a;
                if (type == VfxTexture.Dot) a = Mathf.Pow(Mathf.Clamp01(1 - d), 1.5f);
                else if (type == VfxTexture.Ring) a = Mathf.Clamp01(1 - Mathf.Abs(d - 0.82f) / 0.14f);
                else
                {
                    float edge = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)); // ô vuông: viền đậm, lòng mờ
                    a = edge > 0.94f ? 0f : edge > 0.8f ? 1f : 0.35f;
                }
                tex.SetPixel(x, y, new Color(1, 1, 1, a));
            }
            tex.Apply();
            return tex;
        }
    }
}
