using System.Collections.Generic;
using UnityEngine;

public class CenteredDoubleRowSpawnStrategy : IGridSpawnStrategy
{
    private static readonly int[] ActiveZColumns = { -4, -2, 0, 2, 4 };

    public void ApplySpawnPositions(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        int minX, int maxX, int minZ, int maxZ,
        GridPaletteSettings palette,
        List<GridCell> playerSpawnCells,
        List<GridCell> enemySpawnCells)
    {
        playerSpawnCells.Clear();
        enemySpawnCells.Clear();

        AssignRow(grid, 2, 1, true, palette.PlayerPositionMaterial, playerSpawnCells);
        AssignRow(grid, 3, 6, true, palette.PlayerPositionMaterial, playerSpawnCells);
        AssignRow(grid, -3, 1, false, palette.EnemyPositionMaterial, enemySpawnCells);
        AssignRow(grid, -4, 6, false, palette.EnemyPositionMaterial, enemySpawnCells);
    }

    private static void AssignRow(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        int x, int startIndex, bool isPlayer, Material mat, List<GridCell> output)
    {
        for (int i = 0; i < ActiveZColumns.Length; i++)
        {
            if (grid.TryGetValue(new Vector2Int(x, ActiveZColumns[i]), out GridCell cell) && cell != null)
            {
                cell.SetAsSpawnCell(startIndex + i, isPlayer, mat);
                output.Add(cell);
            }
        }
    }
}
