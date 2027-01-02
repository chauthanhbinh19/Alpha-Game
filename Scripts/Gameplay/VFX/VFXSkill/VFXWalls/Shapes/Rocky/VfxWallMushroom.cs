// Nấm đá.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallMushroom : VfxWall
    {
        public static VfxWallMushroom Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallMushroom>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 3; i++)
            {
                float x = i == 0 ? -0.18f : (i == 1 ? 0.24f : 0.05f);
                float z = i == 0 ? -0.08f : (i == 1 ? -0.14f : 0.26f);
                float h = 0.8f - i * 0.22f;
                k.Column(x, z, 0.08f, h, 0f, 0f, 0f, 0.3f);
                k.Stone(x, h + 0.08f, z, 0.28f - i * 0.05f, 0.11f, 0.28f - i * 0.05f, 0.5f, 0.15f, i * 33f, 1.5f);
            }
        }
    }
}
