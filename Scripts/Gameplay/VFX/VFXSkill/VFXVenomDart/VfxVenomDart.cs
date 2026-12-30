// VfxVenomDart.cs - ám khí nọc độc. Cần VfxProjectile.cs và VfxVenomDart.shader.
namespace GameVfx
{
    public class VfxVenomDart : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/VenomDart";
        protected override float Speed => 13f;

        protected override void Layers()
        {
            Motes(2, 12, 0.1f, 4.0f, 0.4f, false, 4.0f, 2);
            Strip(0, 4.0f, 0.95f, 0.35f, 4);
            Head(1, 1.1f, 6);
        }
    }
}
