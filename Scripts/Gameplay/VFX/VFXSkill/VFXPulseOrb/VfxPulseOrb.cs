// VfxPulseOrb.cs - quả cầu xung để lại chuỗi vòng sóng. Cần VfxShot.cs và VfxPulseOrb.shader.
namespace GameVfx
{
    public class VfxPulseOrb : VfxShot
    {
        protected override string ShaderName => "GameVfx/PulseOrb";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 8.0f, head = 1.0f, spin = 0.0f, headAlong = false, trailLength = 4.8f, trailWidth = 1.2f, motes = 14, moteSize = 0.27f, moteSpread = 0.15f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 14, burstSize = 0.286f, burstSpeed = 1.4f, burstGravity = 0.0f, burstAspect = 2.4f, impact = 2.8f, ground = 2.4f, smoke = 0
        };
    }
}
