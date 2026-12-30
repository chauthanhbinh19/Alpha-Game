// VfxViperFang.cs - lưỡi năng lượng xé gió, nổ gai như lá sắc. Cần VfxShot.cs và VfxViperFang.shader.
namespace GameVfx
{
    public class VfxViperFang : VfxShot
    {
        protected override string ShaderName => "GameVfx/ViperFang";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 12.0f, head = 1.6f, spin = 0.0f, headAlong = true, trailLength = 3.4f, trailWidth = 0.8f, motes = 18, moteSize = 0.176f, moteSpread = 0.45f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 18, burstSize = 0.26f, burstSpeed = 1.5f, burstGravity = 0.5f, burstAspect = 2.0f, impact = 3.0f, ground = 2.4f, smoke = 0
        };
    }
}
