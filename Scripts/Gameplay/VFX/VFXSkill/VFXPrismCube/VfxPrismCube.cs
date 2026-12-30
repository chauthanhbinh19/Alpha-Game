// VfxPrismCube.cs - khối lập phương khung sáng, nổ vòm và tia quét. Cần VfxShot.cs và VfxPrismCube.shader.
namespace GameVfx
{
    public class VfxPrismCube : VfxShot
    {
        protected override string ShaderName => "GameVfx/PrismCube";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 8.0f, head = 0.85f, spin = 90.0f, headAlong = false, trailLength = 2.6f, trailWidth = 0.5f, motes = 16, moteSize = 0.324f, moteSpread = 0.4f, moteSpin = 180.0f, moteAspect = 1.0f, burst = 20, burstSize = 0.442f, burstSpeed = 1.5f, burstGravity = 0.2f, burstAspect = 1.0f, impact = 3.4f, ground = 2.4f, smoke = 0
        };
    }
}
