// VfxBlazeStreak.cs - vệt lửa nóng rụng tàn than. Cần VfxShot.cs và VfxBlazeStreak.shader.
namespace GameVfx
{
    public class VfxBlazeStreak : VfxShot
    {
        protected override string ShaderName => "GameVfx/BlazeStreak";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 11.0f, head = 1.5f, spin = 0.0f, headAlong = true, trailLength = 4.6f, trailWidth = 0.75f, motes = 22, moteSize = 0.135f, moteSpread = 0.5f, moteSpin = 0.0f, moteAspect = 2.6f, burst = 22, burstSize = 0.221f, burstSpeed = 1.4f, burstGravity = 0.6f, burstAspect = 2.8f, impact = 3.0f, ground = 2.4f, smoke = 0
        };
    }
}
