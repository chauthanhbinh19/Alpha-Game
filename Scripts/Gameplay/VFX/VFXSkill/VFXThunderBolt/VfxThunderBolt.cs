// VfxThunderBolt.cs - tia sét toé nhánh. Cần VfxProjectile.cs và VfxThunderBolt.shader.
namespace GameVfx
{
    public class VfxThunderBolt : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/ThunderBolt";
        protected override float Speed => 13f;

        protected override void Layers()
        {
            Strip(0, 4.2f, 1.6f, 0.25f, 3);
            Head(1, 2.4f, 5);
            Motes(2, 8, 0.12f, 3.0f, 0.5f, false, 3.0f, 6);
        }
    }
}
