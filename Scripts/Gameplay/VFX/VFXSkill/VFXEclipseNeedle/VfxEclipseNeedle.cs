// VfxEclipseNeedle.cs - kim nhật thực, nổ thành vành khuyết gai. Cần VfxShot.cs và VfxEclipseNeedle.shader.
namespace GameVfx
{
    public class VfxEclipseNeedle : VfxShot
    {
        protected override string ShaderName => "GameVfx/EclipseNeedle";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 14.0f, head = 1.4f, spin = 0.0f, headAlong = true, trailLength = 2.6f, trailWidth = 0.45f, motes = 12, moteSize = 0.216f, moteSpread = 0.3f, moteSpin = 0.0f, moteAspect = 3.0f, burst = 16, burstSize = 0.182f, burstSpeed = 1.6f, burstGravity = 0.2f, burstAspect = 2.8f, impact = 3.2f, ground = 2.4f, smoke = 0
        };
    }
}
