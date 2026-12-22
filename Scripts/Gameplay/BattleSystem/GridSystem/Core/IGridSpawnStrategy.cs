using System.Collections.Generic;
using UnityEngine;

public interface IGridSpawnStrategy
{
    void ApplySpawnPositions(
        IReadOnlyDictionary<Vector2Int, GridCell> grid,
        int minX, int maxX, int minZ, int maxZ,
        GridPaletteSettings palette,
        List<GridCell> playerSpawnCells,
        List<GridCell> enemySpawnCells);
}
