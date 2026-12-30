// VfxComet.cs - sao chổi rắc tinh tú. Cần VfxProjectile.cs và VfxComet.shader.
namespace GameVfx
{
    public class VfxComet : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/Comet";
        protected override float Speed => 11f;

        protected override void Layers()
        {
            Strip(0, 3.8f, 1.15f, 0.4f, 3);
            Head(1, 1.6f, 4);
            Motes(2, 18, 0.3f, 3.8f, 0.5f, false, 1.0f, 6);
        }
    }
}
