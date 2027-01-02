// Khối lát đá: thân vát, viền nổi, đá cuội mặt trên và bốn mặt bên.
using UnityEngine;

namespace GameVfx
{
    public class VfxWallPaved : VfxWall
    {
        public static VfxWallPaved Raise(Vector2Int cell, WallElement element, int left = 0, int right = 0, int up = 0, int down = 0,
                                        VfxThemeId? theme = null, bool filled = true) =>
            RaiseAs<VfxWallPaved>(cell, element, theme, left, right, up, down, filled);

        protected override void Shape(WallMeshKit k)
        {
            k.Stone(0f, 0.4f, 0f, 0.46f, 0.4f, 0.46f, 0.08f, 0f, 0f, 0f);
            for (int i = 0; i < 4; i++)
            {
                float a = i * Mathf.PI / 2f;
                k.Stone(Mathf.Cos(a) * 0.45f, 0.81f, Mathf.Sin(a) * 0.45f, 0.05f, 0.05f, 0.5f, 0.35f, 0f, -i * 90f, 0.2f);
            }
            for (int i = 0; i < 9; i++)
            {
                float x = (i % 3 - 1) * 0.27f + (k.R(i) - 0.5f) * 0.09f;
                float z = (Mathf.Floor(i / 3f) - 1f) * 0.27f + (k.R(i + 9) - 0.5f) * 0.09f;
                float w = 0.06f + k.R(i + 18) * k.R(i + 18) * 0.12f;
                k.Stone(x, 0.8f, z, w, 0.04f + w * 0.35f, w * (0.7f + k.R(i + 27) * 0.4f), 0.45f, 0.35f, k.R(i + 36) * 180f, 1f + k.R(i + 45) * 0.9f);
            }
            for (int s = 0; s < 4; s++)
            for (int i = 0; i < 5; i++)
            {
                int m = s * 5 + i + 60;
                float a = s * Mathf.PI / 2f;
                float u = (i < 3 ? (i - 1) * 0.3f : (i - 3.5f) * 0.36f) + (k.R(m) - 0.5f) * 0.08f;
                float y = (i < 3 ? 0.18f : 0.55f) + (k.R(m + 30) - 0.5f) * 0.08f;
                float w = 0.11f + k.R(m + 60) * 0.07f;
                k.Stone(Mathf.Cos(a) * 0.43f - Mathf.Sin(a) * u, y, Mathf.Sin(a) * 0.43f + Mathf.Cos(a) * u, 0.07f, w, w * 1.15f, 0.45f, 0.4f, -s * 90f, 1f + k.R(m + 90) * 0.9f);
            }
        }
    }
}
