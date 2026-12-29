// VfxLayer.cs - gắn lên TỪNG lớp con của prefab và chọn vai trò màu.
// Texture nên là trắng/xám. Color over Lifetime chỉ chỉnh alpha hoặc trắng/xám.
using UnityEngine;

namespace GameVfx
{
    public class VfxLayer : MonoBehaviour, IVfxConfigurable
    {
        public enum Role { Core, Primary, Secondary, Smoke, Glow, Dark }
        public Role role = Role.Primary;

        private static readonly int BaseColor = Shader.PropertyToID("_BaseColor"); // URP

        private ParticleSystem ps;
        private TrailRenderer trail;
        private Light lamp;
        private Renderer rend;
        private ParticleSystem.MinMaxGradient psColor;
        private Color trailStart, trailEnd, lampColor;
        private MaterialPropertyBlock block;

        private void Awake() // lưu màu gốc vì object được dùng lại từ pool
        {
            TryGetComponent(out ps);
            TryGetComponent(out trail);
            TryGetComponent(out lamp);
            TryGetComponent(out rend);
            if (ps != null) psColor = ps.main.startColor;
            if (trail != null) { trailStart = trail.startColor; trailEnd = trail.endColor; }
            if (lamp != null) lampColor = lamp.color;
            block = new MaterialPropertyBlock();
        }

        public void Configure(VfxRequest request, float worldSize)
        {
            VfxTheme t = request.theme;
            Color c = Color.white;
            if (t != null)
                c = role == Role.Core ? t.core
                  : role == Role.Primary ? t.primary
                  : role == Role.Secondary ? t.secondary : role == Role.Glow ? t.glow
                  : role == Role.Dark ? t.dark : t.smoke;

            if (ps != null)
            {
                var main = ps.main;
                main.startColor = t != null ? new ParticleSystem.MinMaxGradient(c) : psColor;
            }
            if (trail != null)
            {
                trail.startColor = t != null ? c : trailStart;
                trail.endColor = t != null ? new Color(c.r, c.g, c.b, 0f) : trailEnd;
            }
            if (lamp != null) lamp.color = t != null ? c : lampColor;
            if (rend != null)
            {
                // màu particle bị giới hạn 0..1 nên độ sáng HDR phải đặt ở material
                block.Clear();
                if (t != null)
                {
                    float k = role == Role.Smoke ? 1f : t.intensity;
                    // mesh/line không có màu particle nên phải tô màu ngay trên material
                    Color m = ps == null && trail == null ? c : Color.white;
                    block.SetColor(BaseColor, new Color(m.r * k, m.g * k, m.b * k, m.a));
                }
                rend.SetPropertyBlock(block);
            }
        }
    }
}
