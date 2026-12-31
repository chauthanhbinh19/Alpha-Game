// VfxMusicVortex.cs - lốc khuông nhạc dựng từ một nốt sáng. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicVortex.shader.
namespace GameVfx
{
    public class VfxMusicVortex : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicVortex";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 3.6f, 1.1f, 0.34f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 4.1f, 1.35f, 0.34f, 0.785f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 4.6f, 1.1f, 0.34f, 1.57f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 3.6f, 1.35f, 0.34f, 2.355f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 4.1f, 1.1f, 0.34f, 3.14f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 4.6f, 1.35f, 0.34f, 3.9250000000000003f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 3.6f, 1.1f, 0.34f, 4.71f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.35f, 0.15f, 3.2f, 4.1f, 1.35f, 0.34f, 5.495f),
            new MusicLayer('G', 0.0f, 0.0f, 0.4f, 1.0f, 0.3f, 0.75f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 1.0f, 14.0f, 0.8f, 0.1f, 2.8f, 0.13f, 0.25f, 0.0f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 0.2f, 1.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 4.0f, 1.2f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
