// VfxRequests.cs - tham số cho từng loại effect và các interface
using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public interface IVfxHandle
    {
        bool IsAlive { get; }
        Transform Instance { get; }
        float WorldSize { get; }              // kích thước thực sau khi tính
        void SetPaused(bool paused);
        /// <param name="immediate">false: ngừng phát, chờ particle tắt dần.</param>
        void Stop(bool immediate = false);
        event Action<IVfxHandle> Finished;    // đăng ký ngay sau khi Play
    }

    /// <summary>Component trên prefab, nhận tham số riêng (vẽ tia, vùng cảnh báo, đổi màu...).</summary>
    public interface IVfxConfigurable { void Configure(VfxRequest request, float worldSize); }

    public interface IVfxManager
    {
        IVfxHandle PlayProjectile(ProjectileVfx request);
        IVfxHandle PlaySlash(SlashVfx request);
        IVfxHandle PlayExplosion(ExplosionVfx request);
        IVfxHandle PlayBeam(BeamVfx request);
        IVfxHandle PlayArea(AreaVfx request);
        IVfxHandle PlayAura(AuraVfx request);
        IVfxHandle PlayTelegraph(TelegraphVfx request);
        IVfxHandle PlayChain(ChainVfx request);
        void Prewarm(GameObject prefab, int count);
        void StopAll();
    }

    [Serializable]
    public abstract class VfxRequest
    {
        public GameObject prefab;
        public VfxTheme theme;               // null = giữ màu gốc của prefab
        [Tooltip("Kích thước của prefab khi scale = 1 (ý nghĩa tùy loại effect)")]
        public float referenceSize = 1f;
        public float delay;
        [Tooltip("Thời gian tồn tại (giây)")] public float duration = 1f;
        [Tooltip("Thời gian chờ particle tắt trước khi trả về pool")] public float linger = 0.5f;
        public bool useUnscaledTime;
        public Color tint = Color.white;      // dùng trong IVfxConfigurable
        [NonSerialized] public GameObject owner; // người tạo, không bị trúng đòn của chính mình
        public Action<IVfxHandle> onStart;

        /// <summary>Manager sao chép request khi Play để có thể dùng lại một request nhiều lần.</summary>
        public VfxRequest Clone() => (VfxRequest)MemberwiseClone();
    }

    [Serializable]
    public abstract class CombatVfxRequest : VfxRequest
    {
        public LayerMask hitMask = ~0;
        public float damage;
        public float knockback;
        public Action<IDamageable, VfxHit> onHit;
    }

    public enum Trajectory { Straight, Arc, Homing }

    /// <summary>Mũi tên, đạn, cầu lửa. size = chiều dài, referenceSize = chiều dài prefab. Prefab hướng +Z.</summary>
    [Serializable]
    public class ProjectileVfx : CombatVfxRequest
    {
        public VfxLocation from;
        public VfxLocation to;
        public VfxSize size = VfxSize.Scale();
        public Trajectory trajectory;
        public float speed = 30f;             // đơn vị/giây
        [Tooltip("> 0 thì ghi đè speed (không áp dụng cho Homing)")] public float flightTime;
        public float arcHeight = 2f;
        public bool orientToVelocity = true;
        public float hitRadius = 0.15f;       // <= 0: không kiểm tra va chạm
        public int pierce;                    // số mục tiêu được xuyên qua
        public float maxLifetime = 10f;       // chặn đạn Homing bay mãi
        [Tooltip("Nổ tại điểm cuối, để prefab trống nếu không dùng")] public ExplosionVfx impact;
        public Action<Vector3> onArrive;
    }

    /// <summary>Chém hình quạt. radius = tầm chém, referenceSize = tầm của prefab.</summary>
    [Serializable]
    public class SlashVfx : CombatVfxRequest
    {
        public VfxLocation origin;
        public Vector3 forward = Vector3.forward;
        public VfxSize radius = VfxSize.Scale();
        [Range(0, 1)] public float innerRadiusRatio;
        [Range(0, 360)] public float arcAngle = 120f;
        [Tooltip("Nghiêng mặt chém quanh forward. 0 = ngang, 90 = dọc")] public float roll;
        public float thickness = 1f;
        public bool mirror;                   // chém ngược chiều (combo)
        [Range(0, 1)] public float hitTime = 0.4f; // trúng đòn ở % của duration
    }

    /// <summary>Nổ. radius = BÁN KÍNH sát thương, referenceSize = bán kính của prefab.</summary>
    [Serializable]
    public class ExplosionVfx : CombatVfxRequest
    {
        public VfxLocation center;
        public VfxSize radius = VfxSize.Scale();
        [Tooltip("X: khoảng cách 0..1, Y: hệ số sát thương")]
        public AnimationCurve falloff = AnimationCurve.Linear(0, 1, 1, 0.3f);
        public float damageDelay;
        public bool requireLineOfSight;
        public LayerMask obstacleMask;
        public float cameraShake;
        public Action<Vector3, float> onCameraShake; // (tâm, cường độ)
    }

    /// <summary>Tia laser. size = bề rộng. Prefab dài 1 đơn vị theo +Z (được kéo dài theo Z).</summary>
    [Serializable]
    public class BeamVfx : CombatVfxRequest
    {
        public VfxLocation from;
        public VfxLocation to;
        public VfxSize width = VfxSize.Scale();
        public float tickInterval = 0.2f;     // damage là sát thương mỗi tick
    }

    /// <summary>Vùng tồn tại (vũng độc, biển lửa). radius = bán kính.</summary>
    [Serializable]
    public class AreaVfx : CombatVfxRequest
    {
        public VfxLocation center;
        public VfxSize radius = VfxSize.Scale();
        public float tickInterval = 0.5f;
    }

    /// <summary>Hào quang, buff, khiên bám theo object. size = đường kính.</summary>
    [Serializable]
    public class AuraVfx : VfxRequest
    {
        public VfxLocation anchor;
        public VfxSize size = VfxSize.Scale();
    }

    public enum TelegraphShape { Circle, Sector, Line }

    /// <summary>Vùng cảnh báo trước đòn đánh. Prefab dùng IVfxConfigurable để vẽ hình.</summary>
    [Serializable]
    public class TelegraphVfx : VfxRequest
    {
        public VfxLocation center;
        public Vector3 forward = Vector3.forward;
        public TelegraphShape shape;
        public VfxSize radius = VfxSize.Scale(); // Line: chiều dài
        [Range(0, 360)] public float angle = 90f;
        public float lineWidth = 1f;
        public Action onFilled;
    }

    /// <summary>Sét chuyền giữa các điểm. Mỗi đoạn là một instance dạng beam.</summary>
    [Serializable]
    public class ChainVfx : VfxRequest
    {
        public List<VfxLocation> points = new List<VfxLocation>();
        public VfxSize width = VfxSize.Scale();
        public float jumpDelay = 0.08f;
        public Action<int, Vector3> onReachPoint;
    }
}
