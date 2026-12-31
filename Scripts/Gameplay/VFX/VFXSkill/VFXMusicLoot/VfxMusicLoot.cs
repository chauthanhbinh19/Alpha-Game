// VfxMusicLoot.cs - vật phẩm: quả cầu, khoá Sol, khuông nhạc xoáy quanh, vòng đất. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicLoot.shader.
namespace GameVfx
{
    public class VfxMusicLoot : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicLoot";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 4.0f, 2.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('S', 0.0f, 0.0f, 0.5f, 2.0f, 0.95f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('G', 0.0f, 0.0f, 0.4f, -1.0f, 1.05f, 1.5f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.15f, 0.45f, 0.45f, 3.0f, 1.5f, 0.3f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.29f, 0.78f, 0.45f, 3.3f, -1.2f, 0.3f, 1.7f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.43f, 1.11f, 0.45f, 3.6f, 1.5f, 0.3f, 3.4f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 0.0f, 1.5699999999999998f, 1.44f, 0.45f, 3.9f, -1.2f, 0.3f, 5.1f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.6f, 0.1f, 2.4f, 4.5f, 1.3f, 0.3f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.6f, 0.1f, 2.4f, 4.5f, 1.3f, 0.3f, 3.14f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 0.0f, 28.0f, 1.05f, 0.35f, 0.75f, 0.2f, 0.35f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 1.0f, 14.0f, 1.1f, 0.1f, 2.2f, 0.14f, 0.3f, 0.0f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 1.05f, 1.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
