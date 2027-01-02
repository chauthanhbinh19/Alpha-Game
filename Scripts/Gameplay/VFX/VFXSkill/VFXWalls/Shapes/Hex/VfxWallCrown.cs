// Vương miện tinh thể.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallCrown : VfxWall
    {
        public static VfxWallCrown Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallCrown>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI / 4f;
                float x = Mathf.Cos(a);
                float z = Mathf.Sin(a);
                k.Column(x * 0.32f, z * 0.32f, 0.085f, i % 2 == 0 ? 0.85f : 0.5f, 0.07f, x * 0.08f, z * 0.08f, 1f + k.R(i) * 0.9f);
            }
            k.Column(0f, 0f, 0.26f, 0.24f, 0f, 0f, 0f, 0.3f);
        }
    }
}
