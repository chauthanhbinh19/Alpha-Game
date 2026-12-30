// VfxMeteoriteStraight.cs - thiên thạch kéo khói. Cần VfxProjectile.cs và VfxMeteoriteStraight.shader.
namespace GameVfx
{
    public class VfxMeteoriteStraight : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/MeteoriteStraight";
        protected override float Speed => 8f;

        protected override void Layers()
        {
            Motes(3, 12, 1.1f, 5.0f, 0.22f, true, 1.0f, 1);
            Strip(1, 3.2f, 1.3f, 0.15f, 3);
            Ball(0, 0.42f, 4);
            Motes(2, 14, 0.12f, 4.0f, 0.5f, false, 1.0f, 6);
        }
    }
}
