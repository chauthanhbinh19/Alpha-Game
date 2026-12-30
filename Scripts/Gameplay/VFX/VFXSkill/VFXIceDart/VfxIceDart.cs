// VfxIceDart.cs - phi tiêu băng. Cần VfxProjectile.cs và VfxIceDart.shader.
namespace GameVfx
{
    public class VfxIceDart : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/IceDart";
        protected override float Speed => 12f;

        protected override void Layers()
        {
            Motes(1, 7, 0.8f, 3.4f, 0.15f, true, 1.0f, 2);
            Strip(0, 3.8f, 1.0f, 0.3f, 4);
            Motes(2, 10, 0.13f, 3.6f, 0.5f, false, 2.2f, 6);
        }
    }
}
