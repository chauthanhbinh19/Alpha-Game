// VfxMusicBurst.cs - nổ: vòm tinh vân, ba vòng khuông đỏ, khuông sóng và mưa nốt. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicBurst.shader.
namespace GameVfx
{
    public class VfxMusicBurst : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicBurst";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 3.0f, 2.4f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('S', 0.0f, 0.0f, 0.45f, 2.0f, 1.9f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('G', 0.12f, 0.0f, 0.4f, -1.0f, 1.45f, 1.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.75f, 0.75f, 0.45f, 5.2f, 1.0f, 0.34f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.65f, 1.25f, 0.5f, 4.2f, -1.3f, 0.3f, 2.6f),
            new MusicLayer('N', 0.1f, 0.0f, 0.4f, 4.0f, 46.0f, 1.7f, 0.2f, 1.9f, 0.3f, 0.25f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 2.0f, 24.0f, 2.4f, 0.3f, 2.0f, 0.26f, 0.7f, 0.0f),
            new MusicLayer('F', 0.0f, 0.7f, 0.25f, 0.25f, 2.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 1.4f, 1.8f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
