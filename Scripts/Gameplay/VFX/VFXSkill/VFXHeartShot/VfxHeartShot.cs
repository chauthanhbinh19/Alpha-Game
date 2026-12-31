// VfxHeartShot.cs - trái tim bay kéo mây hồng và tim nhỏ. Cần VfxShot.cs và VfxHeartShot.shader.
namespace GameVfx
{
    public class VfxHeartShot : VfxShot
    {
        protected override string ShaderName => "GameVfx/HeartShot";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 7.0f, head = 1.1f, spin = 0.0f, headAlong = false, trailLength = 4.0f, trailWidth = 1.0f, motes = 18, moteSize = 0.297f, moteSpread = 0.55f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 22, burstSize = 0.312f, burstSpeed = 1.4f, burstGravity = -0.2f, burstAspect = 1.0f, impact = 2.6f, ground = 2.4f, smoke = 8
        };
    }
}
