using System.Collections.Generic;

public class PatternTargetStrategy : ITargetSelectionStrategy
{
    private readonly bool _excludeCenter;

    public PatternTargetStrategy(bool excludeCenter)
    {
        _excludeCenter = excludeCenter;
    }

    public IEnumerable<string> SupportedTargetIds => new[]
    {
        _excludeCenter ? AppConstants.Target.PATTERN_SPLASH : AppConstants.Target.PATTERN_ALL
    };

    public void CollectTargets(TargetSelectionContext context, List<CardBase> output, HashSet<CardBase> uniqueTargets)
    {
        List<GridCell> cells = CombatTargetSelector.GetCellsInPattern(
            context.CastTargetCell,
            context.SkillPattern,
            context.Board);

        foreach (GridCell cell in cells)
        {
            if (cell == null || (_excludeCenter && cell == context.CastTargetCell)) continue;
            TargetCollectionHelper.AddIfValid(cell.OccupiedCard, output, uniqueTargets);
        }
    }
}
