// VfxMusicAreaBuff.cs - buff vùng: tụ vòng, vút lên loé sáng, rồi nở vòm nốt nhạc. Cần VfxMusic.cs, MusicGlyphs.cs và VfxMusicAreaBuff.shader.
namespace GameVfx
{
    public class VfxMusicAreaBuff : VfxMusic
    {
        protected override string ShaderName => "GameVfx/MusicAreaBuff";
        protected override float TravelTime => 0.0f;
        protected override float Cycle => 5.5f;
        protected override MusicLayer[] Layers => layers;

        // (loại, bắt đầu, kết thúc, thời gian nở, tham số...) - xem VfxMusic.cs
        private static readonly MusicLayer[] layers =
        {
            new MusicLayer('D', 0.0f, 2.0f, 0.5f, 3.0f, 1.5f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 0.0f, 1.7f, 0.5f, 1.0f, 0.7f, 0.1f, 1.6f, 7.0f, 4.0f, 0.24f, 0.0f),
            new MusicLayer('R', 0.0f, 1.7f, 0.5f, 1.0f, 0.7f, 0.1f, 1.6f, 7.0f, 4.0f, 0.24f, 3.14f),
            new MusicLayer('N', 0.0f, 1.7f, 0.4f, 0.0f, 14.0f, 0.8f, 0.2f, 1.4f, 0.14f, 0.6f, 0.0f),
            new MusicLayer('F', 0.95f, 1.8f, 0.25f, 2.2f, 3.4f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('D', 1.2f, 0.0f, 0.8f, 3.0f, 3.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('S', 1.45f, 0.0f, 0.9f, 7.0f, 3.0f, 0.0f, 1.0f, 0.0f, 0.0f, 0.0f, 0.0f),
            new MusicLayer('R', 1.5f, 0.0f, 0.5f, 2.0f, 0.8f, 2.9f, 0.45f, 9.0f, 3.0f, 0.22f, 0.0f),
            new MusicLayer('R', 1.6f, 0.0f, 0.5f, 0.0f, 2.9f, 0.25f, 0.12f, 6.2f, 0.7f, 0.26f, 0.0f),
            new MusicLayer('N', 1.7f, 0.0f, 0.4f, 4.0f, 44.0f, 2.9f, 0.15f, 2.6f, 0.3f, 0.15f, 0.0f),
            new MusicLayer('N', 1.5f, 0.0f, 0.4f, 0.0f, 30.0f, 2.9f, 0.1f, 0.4f, 0.16f, 0.2f, 0.0f),
        };
    }
}
