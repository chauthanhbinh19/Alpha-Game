// VfxMusicTrail.cs - vệt khuông nhạc dài uốn lượn, đầu là khoá Sol. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicTrail.shader.
namespace GameVfx
{
    public class VfxMusicTrail : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicTrail";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 3.0f, 2.2f, 1.0f, 0.55f, 3.4f, 1.5f, 0.55f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 3.0f, 2.2f, 1.0f, 0.55f, 4.6f, 1.5f, 0.32f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 5.0f, 40.0f, 0.55f, 0.0f, 0.6f, 0.16f, 0.9f, 0.0f),
        };
    }
}
