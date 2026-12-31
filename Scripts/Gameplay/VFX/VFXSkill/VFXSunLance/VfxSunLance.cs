// VfxSunLance.cs - thương ánh dương rắc sao lấp lánh. Cần VfxShot.cs và VfxSunLance.shader.
namespace GameVfx
{
    public class VfxSunLance : VfxShot
    {
        protected override string ShaderName => "GameVfx/SunLance";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 11.0f, head = 1.8f, spin = 0.0f, headAlong = true, trailLength = 4.4f, trailWidth = 0.6f, motes = 14, moteSize = 0.27f, moteSpread = 0.55f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 18, burstSize = 0.286f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 2.4f, impact = 3.0f, ground = 2.4f, smoke = 0
        };
    }
}
