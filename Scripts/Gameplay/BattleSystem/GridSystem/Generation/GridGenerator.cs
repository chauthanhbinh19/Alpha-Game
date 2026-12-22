using System.Collections.Generic;
using UnityEngine;

public class GridGenerator
{
    public void Generate(
        int width, int height, float cellSize,
        GameObject cellPrefab, Transform parent,
        GridPaletteSettings palette,
        IGridSpawnStrategy spawnStrategy,
        Dictionary<Vector2Int, GridCell> gridDict,
        List<GridCell> playerSpawnCells,
        List<GridCell> enemySpawnCells)
    {
        gridDict.Clear();

        int id = 0;
        int minX = -width / 2;
        int maxX = width / 2;
        int minZ = -height / 2;
        int maxZ = height / 2;

        for (int x = minX; x < maxX; x++)
        {
            for (int z = minZ; z < maxZ; z++)
            {
                GameObject obj = Object.Instantiate(cellPrefab, parent);
                obj.name = $"Cell ({x}, {z})";
                obj.transform.localPosition = new Vector3(x * cellSize, 0f, z * cellSize);
                obj.transform.localRotation = Quaternion.identity;

                var cell = obj.GetComponent<GridCell>();
                var pos = new Vector2Int(x, z);
                cell.Setup(id++, pos);
                cell.SetDefaultMaterial(palette.EmptyPositionMaterial);
                gridDict[pos] = cell;
            }
        }

        spawnStrategy?.ApplySpawnPositions(gridDict, minX, maxX, minZ, maxZ, palette, playerSpawnCells, enemySpawnCells);
    }
}
