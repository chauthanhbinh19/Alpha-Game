// VfxWispSphere.cs - cầu linh quang cuộn vệt, nổ thành vòng cung. Cần VfxShot.cs và VfxWispSphere.shader.
namespace GameVfx
{
    public class VfxWispSphere : VfxShot
    {
        protected override string ShaderName => "GameVfx/WispSphere";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 6.5f, head = 1.5f, spin = 0.0f, headAlong = false, trailLength = 1.6f, trailWidth = 0.5f, motes = 10, moteSize = 0.432f, moteSpread = 0.1f, moteSpin = 500.0f, moteAspect = 1.0f, burst = 14, burstSize = 0.39f, burstSpeed = 1.4f, burstGravity = 0.0f, burstAspect = 2.6f, impact = 3.6f, ground = 2.4f, smoke = 0
        };
    }
}
