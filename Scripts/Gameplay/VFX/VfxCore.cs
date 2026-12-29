// VfxCore.cs - kiểu dữ liệu, vị trí, kích thước và phạm vi trúng
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public enum VfxAnchor { Pivot, Center, Top, Bottom, Socket }

    public enum SizeMeasure
    {
        MaxSide,        // cạnh dài nhất (đường kính)
        Height,         // chiều cao
        Width,          // bề ngang (trục X)
        Footprint,      // max(X, Z): diện tích chiếm trên mặt đất
        BoundingRadius, // BÁN KÍNH mặt cầu bao quanh
        Diagonal        // đường chéo hộp bao
    }

    public enum VfxSizeMode { Multiplier, World, FitTarget }

    /// <summary>Gắn lên object nếu muốn tự quy định kích thước (boss có cánh, vũ khí dài...).</summary>
    public interface IVfxSizeProvider { Bounds GetVfxBounds(); }

    /// <summary>Vị trí effect: một điểm cố định hoặc bám theo object.</summary>
    [Serializable]
    public struct VfxLocation
    {
        [Tooltip("Để trống nếu dùng điểm cố định")] public Transform target;
        [Tooltip("Dùng khi không có target")] public Vector3 point;
        public VfxAnchor anchor;
        [Tooltip("Tên child khi anchor = Socket, ví dụ \"Hand_R\" hoặc \"Rig/Hand_R\"")] public string socket;
        [Tooltip("Offset theo world space")] public Vector3 offset;
        [Tooltip("Cập nhật vị trí mỗi frame")] public bool follow;

        public static VfxLocation At(Vector3 p) => new VfxLocation { point = p };

        public static VfxLocation On(Transform t, VfxAnchor anchor = VfxAnchor.Center,
                                     bool follow = false, Vector3 offset = default) =>
            new VfxLocation { target = t, anchor = anchor, follow = follow, offset = offset };

        public Vector3 Resolve()
        {
            if (target == null) return point + offset;

            Vector3 p = target.position;
            if (anchor == VfxAnchor.Socket)
            {
                Transform s = string.IsNullOrEmpty(socket) ? null : target.Find(socket);
                if (s != null) p = s.position;
            }
            else if (anchor != VfxAnchor.Pivot && VfxUtils.TryGetBounds(target.gameObject, out Bounds b))
            {
                p = b.center;
                if (anchor == VfxAnchor.Top) p.y = b.max.y;
                if (anchor == VfxAnchor.Bottom) p.y = b.min.y;
            }
            return p + offset;
        }
    }

    /// <summary>
    /// Kích thước mong muốn (đơn vị world). Scale thực = kích thước mong muốn / referenceSize,
    /// với referenceSize là kích thước của prefab khi scale = 1.
    /// </summary>
    [Serializable]
    public struct VfxSize
    {
        public VfxSizeMode mode;
        [Tooltip("World: kích thước. Multiplier / FitTarget: hệ số (0 được hiểu là 1)")] public float value;
        public GameObject target;
        public SizeMeasure measure;
        [Tooltip("0 = không giới hạn")] public float min;
        [Tooltip("0 = không giới hạn")] public float max;

        public static VfxSize Scale(float multiplier = 1f) =>
            new VfxSize { mode = VfxSizeMode.Multiplier, value = multiplier };

        public static VfxSize World(float size) =>
            new VfxSize { mode = VfxSizeMode.World, value = size };

        public static VfxSize Fit(GameObject target, SizeMeasure measure = SizeMeasure.MaxSide,
                                  float multiplier = 1f, float min = 0f, float max = 0f) =>
            new VfxSize { mode = VfxSizeMode.FitTarget, target = target, measure = measure,
                          value = multiplier, min = min, max = max };

        /// <returns>Kích thước world sau khi tính và giới hạn.</returns>
        public float Resolve(float referenceSize)
        {
            float k = value > 0f ? value : 1f;
            float size = referenceSize * k;

            if (mode == VfxSizeMode.World) size = value;
            else if (mode == VfxSizeMode.FitTarget && VfxUtils.TryGetBounds(target, out Bounds b))
                size = VfxUtils.Measure(b, measure) * k;

            if (min > 0f) size = Mathf.Max(size, min);
            if (max > 0f) size = Mathf.Min(size, max);
            return size;
        }
    }

    public struct VfxHit
    {
        public Vector3 point;
        public Vector3 direction;
        public float damage;
        public float knockback;
        public GameObject source;
    }

    /// <summary>Object nhận sát thương từ effect.</summary>
    public interface IDamageable { void TakeHit(in VfxHit hit); }

    public static class VfxUtils
    {
        /// <summary>Ưu tiên IVfxSizeProvider, rồi collider (không phải trigger), rồi renderer.</summary>
        public static bool TryGetBounds(GameObject go, out Bounds bounds)
        {
            bounds = default;
            if (go == null) return false;

            var provider = go.GetComponentInChildren<IVfxSizeProvider>();
            if (provider != null) { bounds = provider.GetVfxBounds(); return true; }

            bool found = false;
            foreach (var c in go.GetComponentsInChildren<Collider>())
            {
                if (c.isTrigger || !c.enabled) continue;
                if (!found) { bounds = c.bounds; found = true; }
                else bounds.Encapsulate(c.bounds);
            }
            if (found) return true;

            foreach (var r in go.GetComponentsInChildren<Renderer>())
            {
                // bỏ particle và trail vì bounds của chúng thay đổi liên tục
                if (r is ParticleSystemRenderer || r is TrailRenderer || r is LineRenderer) continue;
                if (!found) { bounds = r.bounds; found = true; }
                else bounds.Encapsulate(r.bounds);
            }
            return found;
        }

        public static float Measure(Bounds b, SizeMeasure m)
        {
            Vector3 s = b.size;
            switch (m)
            {
                case SizeMeasure.Height: return s.y;
                case SizeMeasure.Width: return s.x;
                case SizeMeasure.Footprint: return Mathf.Max(s.x, s.z);
                case SizeMeasure.BoundingRadius: return b.extents.magnitude;
                case SizeMeasure.Diagonal: return s.magnitude;
                default: return Mathf.Max(s.x, Mathf.Max(s.y, s.z));
            }
        }

        /// <summary>Mỗi IDamageable trong hình cầu chỉ trả về một lần.</summary>
        public static IEnumerable<(IDamageable target, Collider collider)> Query(
            Vector3 center, float radius, LayerMask mask, GameObject owner)
        {
            var seen = new HashSet<IDamageable>();
            foreach (var c in Physics.OverlapSphere(center, radius, mask, QueryTriggerInteraction.Ignore))
            {
                if (owner != null && c.transform.IsChildOf(owner.transform)) continue;
                var d = c.GetComponentInParent<IDamageable>();
                if (d != null && seen.Add(d)) yield return (d, c);
            }
        }

        /// <summary>Điểm có nằm trong vùng chém hình quạt không.</summary>
        public static bool IsInSector(Vector3 point, Vector3 origin, Vector3 forward, Vector3 normal,
                                      float radius, float innerRadius, float arcAngle, float thickness)
        {
            Vector3 d = point - origin;
            if (Mathf.Abs(Vector3.Dot(d, normal)) > thickness * 0.5f) return false;

            Vector3 planar = Vector3.ProjectOnPlane(d, normal);
            float dist = planar.magnitude;
            if (dist > radius || dist < innerRadius) return false;
            if (dist < 0.001f) return true;
            return Vector3.Angle(Vector3.ProjectOnPlane(forward, normal), planar) <= arcAngle * 0.5f;
        }
    }
}
