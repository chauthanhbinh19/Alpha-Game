// VfxHolyEnergy.cs - luồng thánh quang xoắn. Cần VfxProjectile.cs và VfxHolyEnergy.shader.
namespace GameVfx
{
    public class VfxHolyEnergy : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/HolyEnergy";
        protected override float Speed => 11f;

        protected override void Layers()
        {
            Strip(0, 4.6f, 1.1f, 0.2f, 3);
            Strip(1, 0.9f, 2.3f, 0.45f, 2);
            Motes(2, 16, 0.11f, 4.0f, 0.4f, false, 1.0f, 6);
        }
    }
}
