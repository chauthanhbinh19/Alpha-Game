// VfxCrescentRift.cs - thương tím, nổ thành các vết chém lưỡi liềm. Cần VfxShot.cs và VfxCrescentRift.shader.
namespace GameVfx
{
    public class VfxCrescentRift : VfxShot
    {
        protected override string ShaderName => "GameVfx/CrescentRift";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 13.0f, head = 1.3f, spin = 0.0f, headAlong = true, trailLength = 3.8f, trailWidth = 0.55f, motes = 26, moteSize = 0.176f, moteSpread = 0.4f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 16, burstSize = 0.26f, burstSpeed = 1.4f, burstGravity = -0.1f, burstAspect = 1.0f, impact = 4.0f, ground = 2.4f, smoke = 6
        };
    }
}
