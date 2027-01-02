// Cột lục giác cao dần theo vòng xoắn.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallSteps : VfxWall
    {
        public static VfxWallSteps Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallSteps>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i * Mathf.PI / 3f;
                float r = i == 6 ? 0f : 0.29f;
                k.Column(Mathf.Cos(a) * r, Mathf.Sin(a) * r, 0.16f, 0.16f + i * 0.17f, 0f, 0f, 0f, 1f + i * 0.13f);
            }
        }
    }
}
