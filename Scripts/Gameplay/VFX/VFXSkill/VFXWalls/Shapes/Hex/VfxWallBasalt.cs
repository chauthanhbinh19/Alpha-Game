// Bó cột bazan xếp khít như tổ ong.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallBasalt : VfxWall
    {
        public static VfxWallBasalt Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallBasalt>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Column(0f, 0f, 0.17f, 0.9f + k.R(0) * 0.25f, 0.03f, 0f, 0f, 1.5f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f + 0.52f;
                k.Column(Mathf.Cos(a) * 0.29f, Mathf.Sin(a) * 0.29f, 0.165f, 0.25f + k.R(i + 1) * 0.6f, (k.R(i + 10) - 0.5f) * 0.05f, 0f, 0f, 1f + k.R(i + 20) * 0.9f);
            }
        }
    }
}
