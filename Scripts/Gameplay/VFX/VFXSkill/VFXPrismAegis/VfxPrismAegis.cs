// VfxPrismAegis.cs - vỏ tinh thể tam giác, mảnh vỡ bay quanh. Cần VfxAegis.cs, VfxStatus.cs và VfxPrismAegis.shader.
namespace GameVfx
{
    public class VfxPrismAegis : VfxAegis
    {
        protected override string ShaderName => "GameVfx/PrismAegis";
    }
}
