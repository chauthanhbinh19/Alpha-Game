// VfxGrid.cs - hình vùng ô, cấp độ (tier) và thông số theo cấp độ
using System.Collections.Generic;
using UnityEngine;

namespace GameVfx
{
    public enum GridPlane { XZ, XY }  // XZ: 3D nhìn từ trên, XY: 2D

    public enum CellShape
    {
        Square,   // range 1 = 3x3
        Diamond,  // khoảng cách Manhattan
        Circle,
        Cross,    // chữ thập
        Line,     // range + 1 ô theo direction
        Front     // hàng 3 ô ngay trước mặt (chém)
    }

    /// <summary>Single = 1 ô, Small = bán kính 1, Medium = 2, Large = từ 3 trở lên.</summary>
    public enum VfxTier { Single, Small, Medium, Large }

    /// <summary>Nổ to không chỉ là phóng to: nhiều hạt hơn, lâu hơn, rung mạnh hơn, thêm lớp.</summary>
    public readonly struct TierTuning
    {
        public readonly float count, time, shake, brightness;
        private TierTuning(float c, float t, float s, float b) { count = c; time = t; shake = s; brightness = b; }

        public static TierTuning Of(VfxTier tier)
        {
            switch (tier)
            {
                case VfxTier.Single: return new TierTuning(0.5f, 0.6f, 0f, 0.8f);
                case VfxTier.Small: return new TierTuning(1f, 1f, 0.1f, 1f);
                case VfxTier.Medium: return new TierTuning(1.6f, 1.25f, 0.25f, 1.15f);
                default: return new TierTuning(2.2f, 1.5f, 0.5f, 1.3f);
            }
        }

        public static VfxTier TierFor(int range) => (VfxTier)Mathf.Clamp(range, 0, 3);
    }

    public static class GridShapes
    {
        /// <summary>Danh sách ô bị ảnh hưởng. Dùng chung cho cả VFX và sát thương.</summary>
        public static List<Vector2Int> Cells(Vector2Int center, int range, CellShape shape, Vector2Int dir)
        {
            var list = new List<Vector2Int>();
            if (dir == Vector2Int.zero) dir = Vector2Int.up;

            if (shape == CellShape.Line)
            {
                for (int i = 0; i <= range; i++) list.Add(center + dir * i);
                return list;
            }
            if (shape == CellShape.Front)
            {
                var side = new Vector2Int(dir.y, dir.x);
                for (int i = -1; i <= 1; i++) list.Add(center + dir + side * i);
                return list;
            }

            for (int x = -range; x <= range; x++)
            for (int y = -range; y <= range; y++)
            {
                bool inside = shape == CellShape.Square
                    || (shape == CellShape.Diamond && Mathf.Abs(x) + Mathf.Abs(y) <= range)
                    || (shape == CellShape.Circle && x * x + y * y <= (range + 0.5f) * (range + 0.5f))
                    || (shape == CellShape.Cross && (x == 0 || y == 0));
                if (inside) list.Add(center + new Vector2Int(x, y));
            }
            return list;
        }
    }
}
