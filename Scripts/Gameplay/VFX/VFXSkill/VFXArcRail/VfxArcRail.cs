// VfxArcRail.cs - đạn điện hai màu phóng tia ngoằn ngoèo. Cần VfxShot.cs và VfxArcRail.shader.
namespace GameVfx
{
    public class VfxArcRail : VfxShot
    {
        protected override string ShaderName => "GameVfx/ArcRail";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 13.0f, head = 1.1f, spin = 0.0f, headAlong = true, trailLength = 4.2f, trailWidth = 0.7f, motes = 16, moteSize = 0.405f, moteSpread = 0.5f, moteSpin = 300.0f, moteAspect = 1.0f, burst = 24, burstSize = 0.234f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 2.6f, impact = 3.2f, ground = 2.4f, smoke = 0
        };
    }
}
