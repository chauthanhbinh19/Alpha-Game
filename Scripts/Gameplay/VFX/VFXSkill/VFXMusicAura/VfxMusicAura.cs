// VfxMusicAura.cs - hào quang: hai cung khuông nhạc quay quanh, khói xoáy dưới chân. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicAura.shader.
namespace GameVfx
{
    public class VfxMusicAura : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicAura";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 4.0f, 1.9f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.15f, 0.45f, 0.08f, 2.4f, 1.9f, 0.3f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.15f, 1.25f, 0.1f, 2.4f, 1.9f, 0.3f, 3.14f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 0.0f, 26.0f, 1.2f, 0.3f, 1.45f, 0.16f, 0.3f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 1.0f, 8.0f, 0.9f, 0.0f, 1.8f, 0.12f, 0.35f, 0.0f),
        };
    }
}
