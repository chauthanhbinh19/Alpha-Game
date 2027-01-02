// Bậc thang đá.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallStairs : VfxWall
    {
        public static VfxWallStairs Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallStairs>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
            for (int j = 0; j < 3; j++)
                k.Stone((j - 1) * 0.31f, 0.11f + i * 0.11f, -0.36f + i * 0.24f, 0.15f, 0.11f + i * 0.11f, 0.12f, 0.16f, 0.07f, 0f, 1f + k.R(i * 3 + j) * 0.9f);
        }
    }
}
