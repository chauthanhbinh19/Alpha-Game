// VfxVoltOrb.cs - quả cầu điện, tia gấp khúc quay quanh. Cần VfxShot.cs và VfxVoltOrb.shader.
namespace GameVfx
{
    public class VfxVoltOrb : VfxShot
    {
        protected override string ShaderName => "GameVfx/VoltOrb";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 7.0f, head = 1.7f, spin = 0.0f, headAlong = false, trailLength = 1.4f, trailWidth = 0.7f, motes = 16, moteSize = 0.27f, moteSpread = 0.55f, moteSpin = 0.0f, moteAspect = 2.0f, burst = 20, burstSize = 0.234f, burstSpeed = 1.4f, burstGravity = 0.1f, burstAspect = 1.0f, impact = 3.0f, ground = 2.4f, smoke = 0
        };
    }
}
