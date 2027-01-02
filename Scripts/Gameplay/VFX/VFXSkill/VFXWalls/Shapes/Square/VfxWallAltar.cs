// Bệ thờ: đế, bốn trụ, mái và viên đá giữa.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallAltar : VfxWall
    {
        public static VfxWallAltar Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallAltar>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.1f, 0f, 0.46f, 0.1f, 0.46f, 0.15f, 0f, 0f, 0.2f);
            for (int i = 0; i < 4; i++)
                k.Column(i % 2 == 0 ? -0.32f : 0.32f, i < 2 ? -0.32f : 0.32f, 0.08f, 0.8f, 0f, 0f, 0f, 1.3f);
            k.Stone(0f, 0.93f, 0f, 0.45f, 0.08f, 0.45f, 0.25f, 0.03f, 0f, 1.6f);
            k.Stone(0f, 0.45f, 0f, 0.15f, 0.2f, 0.15f, 0.5f, 0.2f, 45f, 1.9f);
        }
    }
}
