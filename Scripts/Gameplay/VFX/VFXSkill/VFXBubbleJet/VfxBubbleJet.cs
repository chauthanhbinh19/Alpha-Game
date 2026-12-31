// VfxBubbleJet.cs - giọt nước lao đi nhả chuỗi bong bóng. Cần VfxShot.cs và VfxBubbleJet.shader.
namespace GameVfx
{
    public class VfxBubbleJet : VfxShot
    {
        protected override string ShaderName => "GameVfx/BubbleJet";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 7.5f, head = 1.2f, spin = 0.0f, headAlong = true, trailLength = 4.2f, trailWidth = 0.8f, motes = 28, moteSize = 0.23f, moteSpread = 0.4f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 24, burstSize = 0.286f, burstSpeed = 1.4f, burstGravity = 0.7f, burstAspect = 1.0f, impact = 3.0f, ground = 2.4f, smoke = 4
        };
    }
}
