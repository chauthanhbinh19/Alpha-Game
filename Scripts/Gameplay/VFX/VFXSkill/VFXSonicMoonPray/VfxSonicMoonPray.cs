// VfxSonicMoonPray.cs - trăng khuyết xé gió. Cần VfxProjectile.cs và VfxSonicMoonPray.shader.
namespace GameVfx
{
    public class VfxSonicMoonPray : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/SonicMoonPray";
        protected override float Speed => 13f;

        protected override void Layers()
        {
            Motes(2, 8, 0.9f, 4.0f, 0.2f, true, 1.0f, 2);
            Strip(0, 4.6f, 1.2f, 0.1f, 3);
            Strip(1, 1.3f, 1.9f, 0.45f, 5);
        }
    }
}
