// Đống đá tảng: lõi lớn, vòng đá trụ đứng thấp xung quanh.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallPile : VfxWall
    {
        public static VfxWallPile Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallPile>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.38f, 0f, 0.28f, 0.4f, 0.26f, 0.42f, 0.4f, k.R(1) * 90f, 0.4f);
            for (int i = 0; i < 5; i++)
            {
                float a = i * 1.257f + k.R(i);
                float w = 0.13f + k.R(i + 10) * 0.06f;
                k.Stone(Mathf.Cos(a) * 0.17f, 0.62f + k.R(i + 20) * 0.18f, Mathf.Sin(a) * 0.17f, w, w * 0.9f, w, 0.45f, 0.45f, i * 61f, 0.2f + k.R(i + 25) * 0.25f);
            }
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f + k.R(i + 30) * 0.3f;
                float h = 0.13f + k.R(i + 40) * 0.14f;
                k.Stone(Mathf.Cos(a) * 0.38f, h * 0.95f, Mathf.Sin(a) * 0.38f, 0.1f, h, 0.1f, 0.4f, 0.22f, -a * 57.3f, 1f + k.R(i + 50) * 0.9f);
            }
        }
    }
}
