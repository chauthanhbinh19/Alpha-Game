// VfxMagicLanceShuriken.cs - thương phép kèm phi tiêu xoay. Cần VfxProjectile.cs và VfxMagicLanceShuriken.shader.
namespace GameVfx
{
    public class VfxMagicLanceShuriken : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/MagicLanceShuriken";
        protected override float Speed => 12f;

        protected override void Layers()
        {
            Motes(1, 6, 0.75f, 3.2f, 0.2f, true, 1.0f, 2);
            Strip(0, 4.4f, 1.0f, 0.45f, 3);
            Head(2, 1.0f, 5);
        }
    }
}
