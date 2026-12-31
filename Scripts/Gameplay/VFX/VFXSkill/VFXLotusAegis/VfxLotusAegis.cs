// VfxLotusAegis.cs - hoa sen ánh sáng nở trong khiên. Cần VfxAegis.cs, VfxStatus.cs và VfxLotusAegis.shader.
namespace GameVfx
{
    public class VfxLotusAegis : VfxAegis
    {
        protected override string ShaderName => "GameVfx/LotusAegis";
        protected override bool FrontArt => true;
    }
}
