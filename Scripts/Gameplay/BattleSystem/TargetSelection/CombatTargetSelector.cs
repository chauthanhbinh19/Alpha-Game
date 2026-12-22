using System.Collections.Generic;
using UnityEngine;

public static class CombatTargetSelector
{
    private static readonly IGridBoardQuery DefaultBoard = new UnityGridBoardQuery();
    private static readonly ICardRosterQuery DefaultRoster = new UnityCardRosterQuery();
    private static readonly Dictionary<string, ITargetSelectionStrategy> Strategies = BuildStrategies();

    private static Dictionary<string, ITargetSelectionStrategy> BuildStrategies()
    {
        var strategies = new ITargetSelectionStrategy[]
        {
            new SelfTargetStrategy(),
            new CastCellTargetStrategy(),
            new PatternTargetStrategy(excludeCenter: false),
            new PatternTargetStrategy(excludeCenter: true),
            new TeamTargetStrategy(targetAllies: true),
            new TeamTargetStrategy(targetAllies: false)
        };

        var map = new Dictionary<string, ITargetSelectionStrategy>();
        foreach (var strategy in strategies)
        {
            foreach (string id in strategy.SupportedTargetIds)
            {
                if (!string.IsNullOrWhiteSpace(id))
                    map[id.Trim().ToUpperInvariant()] = strategy;
            }
        }

        return map;
    }

    public static List<GridCell> GetCellsInPattern(
        GridCell castTargetCell,
        Patterns skillPattern,
        IGridBoardQuery board = null)
    {
        board ??= DefaultBoard;
        List<GridCell> affectedCells = new List<GridCell>();
        if (castTargetCell == null) return affectedCells;

        if (skillPattern == null || skillPattern.Cells == null || skillPattern.Cells.Count == 0)
        {
            affectedCells.Add(castTargetCell);
            return affectedCells;
        }

        if (!board.IsAvailable) return affectedCells;

        HashSet<GridCell> uniqueCells = new HashSet<GridCell>();
        foreach (var patternCell in skillPattern.Cells)
        {
            GridCell cell = board.GetCellAt(
                castTargetCell.GridPosition.x + patternCell.OffsetX,
                castTargetCell.GridPosition.y + patternCell.OffsetY);

            if (cell != null && uniqueCells.Add(cell))
            {
                affectedCells.Add(cell);
            }
        }

        return affectedCells;
    }

    public static List<CardBase> GetAffectedTargets(
        string targetId,
        GridCell casterCell,
        GridCell castTargetCell,
        Patterns skillPattern,
        IGridBoardQuery board = null,
        ICardRosterQuery roster = null)
    {
        List<CardBase> targets = new List<CardBase>();
        HashSet<CardBase> uniqueTargets = new HashSet<CardBase>();
        string normalizedTargetId = targetId != null ? targetId.Trim().ToUpperInvariant() : string.Empty;

        if (!Strategies.TryGetValue(normalizedTargetId, out var strategy))
        {
            Debug.LogWarning($"[CombatTargetSelector] Unsupported or empty target id '{targetId}'.");
            return targets;
        }

        var context = new TargetSelectionContext(
            casterCell,
            castTargetCell,
            skillPattern,
            board ?? DefaultBoard,
            roster ?? DefaultRoster);

        strategy.CollectTargets(context, targets, uniqueTargets);
        return targets;
    }
}
