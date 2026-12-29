// VfxDebuff.cs - luồng sức mạnh đè xuống. Cần VfxBuff.cs và VfxDebuff.shader.
namespace GameVfx
{
    public class VfxDebuff : VfxBuff
    {
        protected override float Direction => -1f;
        protected override string ShaderName => "GameVfx/Debuff";
        protected override void Burst(float r) => Ink(Ctx.Center, 16, r, ImpactDelay);
    }
}
