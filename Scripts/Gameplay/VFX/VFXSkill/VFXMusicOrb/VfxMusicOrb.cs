// VfxMusicOrb.cs - quả cầu chứa một nốt ngẫu nhiên, đổi định kỳ. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicOrb.shader.
namespace GameVfx
{
    public class VfxMusicOrb : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicOrb";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('S', 0.0f, 0.0f, 0.5f, 2.0f, 0.95f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('G', 0.0f, 0.0f, 0.4f, -2.0f, 1.0f, 1.15f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 4.0f, 60.0f, 1.3f, 0.05f, 2.0f, 0.14f, 0.2f, 0.0f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 1.0f, 1.4f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
