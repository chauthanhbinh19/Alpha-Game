// VfxMusicGrenade.cs - đạn nhạc: cầu bay kéo xoắn khuông, chạm đất bung vòng nốt. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicGrenade.shader.
namespace GameVfx
{
    public class VfxMusicGrenade : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicGrenade";
        protected override float TravelTime => 1.1f;
        protected override float Cycle => 4.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('S', 0.0f, 1.1f, 0.15f, 2.0f, 0.42f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 0.0f, 1.25f, 0.15f, 4.0f, 0.45f, 0.0f, 0.0f, 2.6f, 9.0f, 0.2f, 0.0f),
            new MusicLayer('R', 0.0f, 1.25f, 0.15f, 4.0f, 0.45f, 0.0f, 0.0f, 2.6f, 9.0f, 0.2f, 3.14f),
            new MusicLayer('N', 0.0f, 1.1f, 0.4f, 5.0f, 14.0f, 0.45f, 0.0f, 0.6f, 0.16f, 1.2f, 0.0f),
            new MusicLayer('F', 0.0f, 1.1f, 0.1f, 0.0f, 1.2f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('S', 1.1f, 0.0f, 0.25f, 2.0f, 0.7f, 0.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('D', 1.1f, 0.0f, 0.35f, 3.0f, 1.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 1.1f, 0.0f, 0.5f, 0.0f, 0.95f, 0.35f, 0.3f, 6.28f, 3.0f, 0.24f, 0.0f),
            new MusicLayer('R', 1.1f, 0.0f, 0.5f, 0.0f, 0.85f, 1.0f, 0.35f, 5.5f, -3.5f, 0.2f, 2.0f),
            new MusicLayer('N', 1.1f, 0.0f, 0.4f, 2.0f, 36.0f, 2.1f, 0.6f, 2.2f, 0.3f, 0.8f, 0.0f),
            new MusicLayer('N', 1.15f, 0.0f, 0.4f, 4.0f, 16.0f, 1.1f, 0.1f, 1.5f, 0.22f, 0.3f, 0.0f),
            new MusicLayer('F', 1.1f, 1.5f, 0.25f, 0.6f, 3.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
