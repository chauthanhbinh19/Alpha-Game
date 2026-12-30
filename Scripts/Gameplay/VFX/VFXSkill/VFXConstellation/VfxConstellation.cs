// VfxConstellation.cs - mảnh sao bốn cánh, va chạm vẽ chòm sao. Cần VfxShot.cs và VfxConstellation.shader.
namespace GameVfx
{
    public class VfxConstellation : VfxShot
    {
        protected override string ShaderName => "GameVfx/Constellation";
        protected override ShotSpec Spec => new ShotSpec
        {
            speed = 9.0f, head = 0.9f, spin = 260.0f, headAlong = false, trailLength = 3.4f, trailWidth = 0.45f, motes = 18, moteSize = 0.23f, moteSpread = 0.4f, moteSpin = 200.0f, moteAspect = 1.0f, burst = 20, burstSize = 0.26f, burstSpeed = 1.4f, burstGravity = 0.1f, burstAspect = 1.0f, impact = 3.4f, ground = 2.4f, smoke = 0
        };
    }
}
