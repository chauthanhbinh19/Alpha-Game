// Trụ đá xếp: tảng tròn chồng lên nhau, nhỏ dần.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallCairn : VfxWall
    {
        public static VfxWallCairn Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallCairn>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            float y = 0f;
            for (int i = 0; i < 4; i++)
            {
                float w = 0.38f - i * 0.075f;
                float h = 0.17f - i * 0.018f;
                y += h * 0.9f;
                k.Stone((k.R(i) - 0.5f) * 0.1f, y, (k.R(i + 5) - 0.5f) * 0.1f, w, h, w * (0.8f + k.R(i + 10) * 0.2f), 0.5f, 0.25f, k.R(i + 15) * 180f, 1f + k.R(i + 20) * 0.9f);
                y += h * 0.75f;
            }
            for (int i = 0; i < 6; i++)
            {
                float a = i * 1.047f + k.R(i + 30);
                float w = 0.07f + k.R(i + 40) * 0.08f;
                k.Stone(Mathf.Cos(a) * 0.4f, w * 0.7f, Mathf.Sin(a) * 0.4f, w, w * 0.75f, w, 0.45f, 0.4f, i * 71f, 1.15f);
            }
        }
    }
}
