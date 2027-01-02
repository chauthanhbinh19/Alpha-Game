// Kim tự tháp bậc, đỉnh nhọn.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallPyramid : VfxWall
    {
        public static VfxWallPyramid Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallPyramid>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
                k.Stone(0f, 0.09f + i * 0.18f, 0f, 0.47f - i * 0.1f, 0.09f, 0.47f - i * 0.1f, 0.12f, 0.02f, 0f, 1f + i * 0.25f);
            k.Column(0f, 0f, 0.08f, 0.92f, 0f, 0f, 0f, 1.9f);
        }
    }
}
