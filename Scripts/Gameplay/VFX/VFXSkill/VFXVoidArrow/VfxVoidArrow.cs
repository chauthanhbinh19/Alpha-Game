// VfxVoidArrow.cs - mũi tên hư không, đá vỡ và toé tinh thể. Cần VfxShot.cs và VfxVoidArrow.shader.
namespace GameVfx
{
    public class VfxVoidArrow : VfxShot
    {
        protected override string ShaderName => "GameVfx/VoidArrow";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 14.0f, head = 1.5f, spin = 0.0f, headAlong = true, trailLength = 4.2f, trailWidth = 0.5f, motes = 28, moteSize = 0.149f, moteSpread = 0.35f, moteSpin = 0.0f, moteAspect = 2.4f, burst = 28, burstSize = 0.182f, burstSpeed = 1.8f, burstGravity = 0.8f, burstAspect = 3.0f, impact = 2.8f, ground = 2.4f, smoke = 0
        };
    }
}
