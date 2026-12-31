// VfxMusicCast.cs - thi triển: vòng khuông bao quanh và các cột sóng âm. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicCast.shader.
namespace GameVfx
{
    public class VfxMusicCast : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicCast";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.2f, 0.6f, 0.22f, 6.28f, 1.1f, 0.34f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 2.0f, 1.0f, 1.0f, 1.0f, 13.0f, 4.5f, 0.2f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 2.0f, 0.85f, 0.9f, 0.8f, 11.0f, -5.5f, 0.16f, 2.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 0.0f, 16.0f, 1.15f, 0.25f, 1.1f, 0.18f, 0.3f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 1.0f, 10.0f, 0.8f, 0.1f, 2.0f, 0.14f, 0.4f, 0.0f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 0.7f, 1.2f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
