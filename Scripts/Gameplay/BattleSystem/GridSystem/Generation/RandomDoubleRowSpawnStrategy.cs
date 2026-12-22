using System;
using System.Collections.Generic;
using UnityEngine;

public class RandomDoubleRowSpawnStrategy : IGridSpawnStrategy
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

        var playerCandidates = new List<GridCell>();
        var enemyCandidates = new List<GridCell>();

        for (int z = minZ + 1; z < maxZ - 1; z++)
        {
            AddIfExists(grid, maxX - 2, z, playerCandidates);
            AddIfExists(grid, maxX - 3, z, playerCandidates);
            AddIfExists(grid, minX + 1, z, enemyCandidates);
            AddIfExists(grid, minX + 2, z, enemyCandidates);
        }

        Shuffle(playerCandidates);
        Shuffle(enemyCandidates);

        Populate(playerCandidates, true, palette.PlayerPositionMaterial, playerSpawnCells);
        Populate(enemyCandidates, false, palette.EnemyPositionMaterial, enemySpawnCells);
    }

    private static void AddIfExists(IReadOnlyDictionary<Vector2Int, GridCell> grid, int x, int z, List<GridCell> list)
    {
        if (grid.TryGetValue(new Vector2Int(x, z), out GridCell cell) && cell != null)
            list.Add(cell);
    }

    private static void Populate(List<GridCell> candidates, bool isPlayer, Material mat, List<GridCell> output)
    {
        int count = Mathf.Min(10, candidates.Count);
        for (int i = 0; i < count; i++)
        {
            candidates[i].SetAsSpawnCell(i + 1, isPlayer, mat);
            output.Add(candidates[i]);
        }
    }

    private static void Shuffle<T>(List<T> list)
    {
        var rng = new System.Random();
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
