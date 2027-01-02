// Vòng đá dựng đứng.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallHenge : VfxWall
    {
        public static VfxWallHenge Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallHenge>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI * 2f / 7f;
                float h = 0.3f + k.R(i) * 0.15f;
                k.Stone(Mathf.Cos(a) * 0.37f, h, Mathf.Sin(a) * 0.37f, 0.06f, h, 0.1f, 0.25f, 0.2f, -a * 57.3f, 1f + k.R(i + 7) * 0.9f);
            }
            k.Stone(0f, 0.09f, 0f, 0.17f, 0.09f, 0.17f, 0.35f, 0.1f, 0f, 0.3f);
        }
    }
}
