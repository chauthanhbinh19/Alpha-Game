using System;
using System.Collections.Generic;
using UnityEngine;

public class GridBattleBoardInitializer : IBattleBoardInitializer
{
    public void InitializeBoard(Action onReady)
    {
        if (GridManager.Instance == null)
        {
            Debug.LogError("[GridBattleBoardInitializer] GridManager.Instance is null.");
            onReady?.Invoke();
            return;
        }

        GridManager.Instance.InitializeGridAsync(onReady);
    }

    public void DeployCards(
        IReadOnlyList<CardBase> playerCards,
        IReadOnlyList<CardBase> enemyCards,
        Action<CardBase, GridCell> onCardDeployed = null)
    {
        GridManager grid = GridManager.Instance;
        if (grid == null) return;

        DeployTeam(playerCards, grid.PlayerSpawnCells, onCardDeployed);
        DeployTeam(enemyCards, grid.EnemySpawnCells, onCardDeployed);
    }

    private static void DeployTeam(
    IReadOnlyList<CardBase> cards,
    IReadOnlyList<GridCell> spawnCells,
    Action<CardBase, GridCell> onCardDeployed)
    {
        if (cards == null || spawnCells == null || spawnCells.Count == 0)
        {
            Debug.LogWarning("[GridBattleBoardInitializer] Cards hoặc SpawnCells rỗng.");
            return;
        }

        int count = Mathf.Min(cards.Count, spawnCells.Count);
        for (int i = 0; i < count; i++)
        {
            CardBase card = cards[i];
            GridCell cell = spawnCells[i];
            if (card == null || cell == null) continue;

            cell.OccupiedCard = card;
            onCardDeployed?.Invoke(card, cell);
        }
    }
}
