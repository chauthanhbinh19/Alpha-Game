// VfxRockSling.cs - tảng đá bọc sóng xung kích. Cần VfxProjectile.cs và VfxRockSling.shader.
namespace GameVfx
{
    public class VfxRockSling : VfxProjectile
    {
        protected override string ShaderName => "GameVfx/RockSling";
        protected override float Speed => 9f;

        protected override void Layers()
        {
            Motes(3, 9, 0.85f, 3.6f, 0.2f, true, 1.0f, 1);
            Ball(0, 0.45f, 3);
            Strip(1, 1.5f, 1.8f, 0.75f, 5);
            Motes(2, 16, 0.09f, 2.6f, 0.55f, false, 5.0f, 6);
        }
    }
}
