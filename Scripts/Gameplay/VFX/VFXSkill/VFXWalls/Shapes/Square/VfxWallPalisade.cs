// Hàng rào cọc nhọn.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallPalisade : VfxWall
    {
        public static VfxWallPalisade Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallPalisade>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 12; i++)
            {
                float u = -0.33f + (i % 4) * 0.22f;
                float w = (Mathf.Floor(i / 4f) - 1f) * 0.28f;
                k.Column(u, w, 0.095f, 0.6f + k.R(i) * 0.3f, 0.02f, 0f, 0f, 1f + k.R(i + 12) * 0.9f);
            }
            k.Stone(0f, 0.32f, 0f, 0.48f, 0.05f, 0.4f, 0.2f, 0f, 0f, 0.2f);
        }
    }
}
