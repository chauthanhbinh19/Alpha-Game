// Dàn ống đá xếp hàng.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallOrgan : VfxWall
    {
        public static VfxWallOrgan Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallOrgan>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 6; i++)
            {
                float x = -0.38f + i * 0.152f;
                k.Column(x, 0f, 0.082f, 1.25f - Mathf.Abs(i - 2.5f) * 0.28f, 0.06f, 0f, 0f, 1f + k.R(i) * 0.9f);
                k.Column(x, 0.19f, 0.06f, 0.28f + k.R(i + 6) * 0.2f, 0.04f, 0f, 0f, 0.3f);
                k.Column(x, -0.19f, 0.06f, 0.28f + k.R(i + 12) * 0.2f, 0.04f, 0f, 0f, 0.3f);
            }
        }
    }
}
