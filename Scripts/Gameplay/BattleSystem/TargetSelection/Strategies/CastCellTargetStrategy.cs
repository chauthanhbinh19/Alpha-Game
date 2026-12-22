using System.Collections.Generic;

public class CastCellTargetStrategy : ITargetSelectionStrategy
{
    public IEnumerable<string> SupportedTargetIds => new[]
    {
        "CAST_TARGET",
        AppConstants.Target.PATTERN_MAIN
    };

    public void CollectTargets(TargetSelectionContext context, List<CardBase> output, HashSet<CardBase> uniqueTargets)
    {
        TargetCollectionHelper.AddIfValid(context.CastTargetCell?.OccupiedCard, output, uniqueTargets);
    }
}
