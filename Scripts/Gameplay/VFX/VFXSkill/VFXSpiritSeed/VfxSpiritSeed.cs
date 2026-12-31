// VfxSpiritSeed.cs - hạt linh khí khắc dấu thập, kéo móc năng lượng. Cần VfxShot.cs và VfxSpiritSeed.shader.
namespace GameVfx
{
    public class VfxSpiritSeed : VfxShot
    {
        protected override string ShaderName => "GameVfx/SpiritSeed";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 1.2f, spin = 0.0f, headAlong = true, trailLength = 4.0f, trailWidth = 0.6f, motes = 12, moteSize = 0.459f, moteSpread = 0.4f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 18, burstSize = 0.312f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 2.2f, impact = 3.2f, ground = 2.4f, smoke = 0
        };
    }
}
