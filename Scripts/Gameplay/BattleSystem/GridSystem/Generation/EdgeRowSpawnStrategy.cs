using System.Collections.Generic;
using UnityEngine;

public class EdgeRowSpawnStrategy : IGridSpawnStrategy
{
    public void ApplySpawnPositions(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        int minX, int maxX, int minZ, int maxZ,
        GridPaletteSettings palette,
        List<GridCell> playerSpawnCells,
        List<GridCell> enemySpawnCells)
    {
        playerSpawnCells.Clear();
        enemySpawnCells.Clear();

        int playerIndex = 1;
        int enemyIndex = 1;

        for (int z = minZ + 1; z < maxZ - 1; z++)
        {
            if (grid.TryGetValue(new Vector2Int(maxX - 2, z), out GridCell pCell) && pCell != null && playerIndex <= 10)
            {
                pCell.SetAsSpawnCell(playerIndex++, true, palette.PlayerPositionMaterial);
                playerSpawnCells.Add(pCell);
            }

            if (grid.TryGetValue(new Vector2Int(minX + 1, z), out GridCell eCell) && eCell != null && enemyIndex <= 10)
            {
                eCell.SetAsSpawnCell(enemyIndex++, false, palette.EnemyPositionMaterial);
                enemySpawnCells.Add(eCell);
            }
        }
    }
}
