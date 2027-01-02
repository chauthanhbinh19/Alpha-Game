// Bia đá nghiêng.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallGraves : VfxWall
    {
        public static VfxWallGraves Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallGraves>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.22f : 0.24f;
                float z = i < 2 ? -0.24f : 0.22f;
                float h = 0.24f + k.R(i) * 0.18f;
                k.Stone(x, h, z, 0.16f, h, 0.06f, 0.3f, 0.12f, (k.R(i + 5) - 0.5f) * 40f, 1f + k.R(i + 9) * 0.9f);
                k.Stone(x, 0.05f, z, 0.2f, 0.05f, 0.11f, 0.3f, 0.1f, 0f, 0.2f);
            }
        }
    }
}
