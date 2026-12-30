// VfxSparkShot.cs - đạn lửa nén, bắn toé gai nhọn và tia lửa. Cần VfxShot.cs và VfxSparkShot.shader.
namespace GameVfx
{
    public class VfxSparkShot : VfxShot
    {
        protected override string ShaderName => "GameVfx/SparkShot";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 15.0f, head = 1.2f, spin = 0.0f, headAlong = true, trailLength = 1.4f, trailWidth = 0.4f, motes = 14, moteSize = 0.162f, moteSpread = 0.3f, moteSpin = 0.0f, moteAspect = 1.0f, burst = 30, burstSize = 0.169f, burstSpeed = 2.1f, burstGravity = 1.1f, burstAspect = 3.2f, impact = 2.6f, ground = 2.4f, smoke = 5
        };
    }
}
