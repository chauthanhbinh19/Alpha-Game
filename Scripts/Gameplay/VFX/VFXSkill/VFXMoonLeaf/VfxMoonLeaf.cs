// VfxMoonLeaf.cs - trăng vàng để lại dư ảnh khuyết và lá non. Cần VfxShot.cs và VfxMoonLeaf.shader.
namespace GameVfx
{
    public class VfxMoonLeaf : VfxShot
    {
        protected override string ShaderName => "GameVfx/MoonLeaf";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 8.0f, head = 1.25f, spin = 0.0f, headAlong = false, trailLength = 4.8f, trailWidth = 1.1f, motes = 18, moteSize = 0.324f, moteSpread = 0.6f, moteSpin = 260.0f, moteAspect = 1.0f, burst = 18, burstSize = 0.312f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 1.0f, impact = 2.8f, ground = 2.4f, smoke = 0
        };
    }
}
