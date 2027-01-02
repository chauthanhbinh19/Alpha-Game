// Phiến đá dẹt xếp tầng.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallSlabs : VfxWall
    {
        public static VfxWallSlabs Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallSlabs>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 6; i++)
                k.Stone((k.R(i) - 0.5f) * 0.18f, 0.07f + i * 0.13f, (k.R(i + 6) - 0.5f) * 0.18f, 0.43f - i * 0.04f, 0.065f, 0.32f - i * 0.02f, 0.25f, 0.22f, k.R(i + 12) * 180f, 1f + k.R(i + 18) * 0.9f);
        }
    }
}
