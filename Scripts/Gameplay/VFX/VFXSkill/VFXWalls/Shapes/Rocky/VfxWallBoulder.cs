// Một tảng đá khổng lồ.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallBoulder : VfxWall
    {
        public static VfxWallBoulder Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallBoulder>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.48f, 0f, 0.43f, 0.52f, 0.41f, 0.5f, 0.35f, k.R(0) * 90f, 1.4f);
            for (int i = 0; i < 6; i++)
                k.Stone(Mathf.Cos(i * 1.05f) * 0.4f, 0.07f, Mathf.Sin(i * 1.05f) * 0.4f, 0.09f, 0.09f, 0.09f, 0.4f, 0.5f, i * 40f, 0.3f);
        }
    }
}
