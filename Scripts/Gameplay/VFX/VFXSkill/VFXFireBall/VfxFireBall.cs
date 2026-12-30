// VfxFireBall.cs - cầu lửa đuôi rách. Cần VfxProjectile.cs và VfxFireBall.shader.
namespace GameVfx
{
    public class VfxFireBall : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/FireBall";
        protected override float Speed => 9f;

        protected override void Layers()
        {
            Strip(0, 3.4f, 1.25f, 0.4f, 3);
            Head(1, 2.0f, 5);
            Motes(2, 12, 0.16f, 3.6f, 0.45f, false, 1.0f, 6);
        }
    }
}
