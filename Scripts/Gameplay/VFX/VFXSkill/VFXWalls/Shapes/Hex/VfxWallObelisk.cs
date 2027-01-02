// Trụ nhọn lớn và bốn trụ con.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallObelisk : VfxWall
    {
        public static VfxWallObelisk Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallObelisk>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Column(0f, 0f, 0.2f, 1.15f, 0f, 0f, 0f, 1.3f);
            k.Column(0f, 0f, 0.13f, 1.4f, 0.16f, 0f, 0f, 1.8f);
            for (int i = 0; i < 4; i++)
                k.Column(i % 2 == 0 ? -0.34f : 0.34f, i < 2 ? -0.34f : 0.34f, 0.09f, 0.36f, 0.08f, 0f, 0f, 0.3f);
        }
    }
}
