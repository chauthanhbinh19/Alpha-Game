// VfxFirework.cs - pháo sáng vàng, tam giác rơi, nổ sao và dải ruy băng. Cần VfxShot.cs và VfxFirework.shader.
namespace GameVfx
{
    public class VfxFirework : VfxShot
    {
        protected override string ShaderName => "GameVfx/Firework";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 10.0f, head = 1.1f, spin = 0.0f, headAlong = false, trailLength = 3.8f, trailWidth = 0.35f, motes = 24, moteSize = 0.189f, moteSpread = 0.22f, moteSpin = 400.0f, moteAspect = 1.0f, burst = 30, burstSize = 0.26f, burstSpeed = 2.0f, burstGravity = 0.9f, burstAspect = 1.0f, impact = 2.6f, ground = 2.4f, smoke = 0
        };
    }
}
