// Khối hộp chồng lệch nhau.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallBlocks : VfxWall
    {
        public static VfxWallBlocks Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallBlocks>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
                k.Stone(i % 2 == 0 ? -0.23f : 0.23f, 0.21f, i < 2 ? -0.23f : 0.23f, 0.2f, 0.21f, 0.2f, 0.1f, 0.02f, (k.R(i) - 0.5f) * 20f, 1f + k.R(i + 4) * 0.9f);
            k.Stone(-0.08f, 0.6f, 0.04f, 0.2f, 0.18f, 0.2f, 0.1f, 0.02f, 25f, 1.3f);
            k.Stone(0.2f, 0.54f, -0.18f, 0.13f, 0.12f, 0.13f, 0.1f, 0.02f, -18f, 1.6f);
            k.Stone(-0.04f, 0.9f, 0.02f, 0.12f, 0.12f, 0.12f, 0.1f, 0.02f, -30f, 1.8f);
        }
    }
}
