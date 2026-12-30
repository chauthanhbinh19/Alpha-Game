// VfxLeafGale.cs - lưỡi gió xanh cuốn lá và quả mọng. Cần VfxShot.cs và VfxLeafGale.shader.
namespace GameVfx
{
    public class VfxLeafGale : VfxShot
    {
        protected override string ShaderName => "GameVfx/LeafGale";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 2.0f, spin = 0.0f, headAlong = true, trailLength = 3.6f, trailWidth = 1.0f, motes = 28, moteSize = 0.297f, moteSpread = 0.55f, moteSpin = 420.0f, moteAspect = 1.0f, burst = 26, burstSize = 0.325f, burstSpeed = 1.5f, burstGravity = 0.7f, burstAspect = 1.0f, impact = 3.2f, ground = 2.4f, smoke = 0
        };
    }
}
