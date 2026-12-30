// VfxStoneBarrage.cs - đá ném, bụi cuộn, vòng chấn động. Cần VfxShot.cs và VfxStoneBarrage.shader.
namespace GameVfx
{
    public class VfxStoneBarrage : VfxShot
    {
        protected override string ShaderName => "GameVfx/StoneBarrage";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 8.0f, head = 0.75f, spin = 420.0f, headAlong = false, trailLength = 2.2f, trailWidth = 0.55f, motes = 20, moteSize = 0.176f, moteSpread = 0.45f, moteSpin = 300.0f, moteAspect = 1.0f, burst = 22, burstSize = 0.234f, burstSpeed = 1.5f, burstGravity = 1.4f, burstAspect = 1.0f, impact = 2.8f, ground = 3.2f, smoke = 12
        };
    }
}
