// VfxMusicSphere.cs - quả cầu lớn: khoá Sol giữa đàn nốt nhiều màu, dòng khuông bay lên. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicSphere.shader.
namespace GameVfx
{
    public class VfxMusicSphere : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicSphere";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 0.0f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('S', 0.0f, 0.0f, 0.5f, 2.0f, 1.7f, 1.7f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('G', 0.0f, 0.0f, 0.4f, -1.0f, 1.75f, 2.2f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 4.0f, 34.0f, 1.45f, 0.5f, 2.9f, 0.36f, 0.18f, 0.0f),
            new MusicLayer('N', 0.0f, 0.0f, 0.4f, 0.0f, 34.0f, 0.9f, 3.3f, 3.55f, 0.2f, 0.3f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.2f, 3.3f, 1.6f, 4.0f, 1.4f, 0.34f, 0.0f),
            new MusicLayer('R', 0.0f, 0.0f, 0.5f, 1.0f, 1.2f, 3.3f, 1.6f, 4.0f, 1.4f, 0.34f, 3.14f),
            new MusicLayer('F', 0.0f, 0.0f, 0.25f, 1.7f, 2.2f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('D', 0.0f, 0.0f, 0.5f, 4.0f, 1.6f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
        };
    }
}
