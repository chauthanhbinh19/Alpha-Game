// VfxEmberShell.cs - đạn pháo lửa, khói uốn lượn, nổ lửa răng cưa. Cần VfxShot.cs và VfxEmberShell.shader.
namespace GameVfx
{
    public class VfxEmberShell : VfxShot
    {
        protected override string ShaderName => "GameVfx/EmberShell";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 0.8f, spin = 0.0f, headAlong = false, trailLength = 3.6f, trailWidth = 0.55f, motes = 20, moteSize = 0.176f, moteSpread = 0.3f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 20, burstSize = 0.221f, burstSpeed = 1.8f, burstGravity = 1.0f, burstAspect = 2.2f, impact = 3.4f, ground = 2.4f, smoke = 9
        };
    }
}
