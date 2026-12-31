// VfxSnowStream.cs - tia băng kéo dải lụa và bông tuyết. Cần VfxShot.cs và VfxSnowStream.shader.
namespace GameVfx
{
    public class VfxSnowStream : VfxShot
    {
        protected override string ShaderName => "GameVfx/SnowStream";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 1.5f, spin = 0.0f, headAlong = true, trailLength = 4.6f, trailWidth = 0.9f, motes = 16, moteSize = 0.324f, moteSpread = 0.45f, moteSpin = 140.0f, moteAspect = 1.0f, burst = 16, burstSize = 0.312f, burstSpeed = 1.4f, burstGravity = 0.4f, burstAspect = 1.0f, impact = 2.6f, ground = 2.4f, smoke = 5
        };
    }
}
