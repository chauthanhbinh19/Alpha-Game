// VfxMusicRain.cs - mưa nốt nhạc, mỗi giọt tạo vòng gợn. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicRain.shader.
namespace GameVfx
{
    public class VfxMusicRain : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicRain";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 5.0f, 2.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 3.0f, 34.0f, 1.4f, 3.6f, 0.1f, 0.3f, 0.42f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 3.0f, 18.0f, 1.7f, 3.0f, 0.05f, 0.17f, 0.6f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 1.0f, 8.0f, 1.2f, 0.0f, 0.9f, 0.14f, 0.5f, 0.0f),
        };
    }
}
