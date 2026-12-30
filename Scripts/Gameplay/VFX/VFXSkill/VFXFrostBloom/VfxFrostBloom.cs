// VfxFrostBloom.cs - sao băng lạnh, va chạm nở bông tuyết pha lê. Cần VfxShot.cs và VfxFrostBloom.shader.
namespace GameVfx
{
    public class VfxFrostBloom : VfxShot
    {
        protected override string ShaderName => "GameVfx/FrostBloom";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 12.0f, head = 1.0f, spin = 0.0f, headAlong = false, trailLength = 3.6f, trailWidth = 0.55f, motes = 20, moteSize = 0.243f, moteSpread = 0.45f, moteSpin = 160.0f, moteAspect = 1.0f, burst = 28, burstSize = 0.221f, burstSpeed = 1.7f, burstGravity = 0.7f, burstAspect = 1.0f, impact = 3.6f, ground = 2.4f, smoke = 8
        };
    }
}
