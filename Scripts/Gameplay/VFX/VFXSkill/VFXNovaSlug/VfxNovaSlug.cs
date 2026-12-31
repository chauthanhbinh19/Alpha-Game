// VfxNovaSlug.cs - đạn trăng khuyết nén, vệt ba sợi. Cần VfxShot.cs và VfxNovaSlug.shader.
namespace GameVfx
{
    public class VfxNovaSlug : VfxShot
    {
        protected override string ShaderName => "GameVfx/NovaSlug";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 11.0f, head = 1.8f, spin = 0.0f, headAlong = true, trailLength = 4.4f, trailWidth = 0.9f, motes = 12, moteSize = 0.405f, moteSpread = 0.45f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 20, burstSize = 0.286f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 2.6f, impact = 3.4f, ground = 2.4f, smoke = 0
        };
    }
}
