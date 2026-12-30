// VfxStarBloom.cs - lửa đỏ rơi giọt, nổ thành hoa sao. Cần VfxShot.cs và VfxStarBloom.shader.
namespace GameVfx
{
    public class VfxStarBloom : VfxShot
    {
        protected override string ShaderName => "GameVfx/StarBloom";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 1.0f, spin = 0.0f, headAlong = true, trailLength = 3.0f, trailWidth = 0.6f, motes = 22, moteSize = 0.324f, moteSpread = 0.25f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 18, burstSize = 0.338f, burstSpeed = 1.4f, burstGravity = 0.5f, burstAspect = 1.0f, impact = 3.2f, ground = 2.4f, smoke = 0
        };
    }
}
