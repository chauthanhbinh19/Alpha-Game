using System.Collections.Generic;

public class SelfTargetStrategy : ITargetSelectionStrategy
{
    public IEnumerable<string> SupportedTargetIds => new[]
    {
        AppConstants.Target.CASTER,
        AppConstants.Target.SELF
    };

    public void CollectTargets(TargetSelectionContext context, List<CardBase> output, HashSet<CardBase> uniqueTargets)
    {
        TargetCollectionHelper.AddIfValid(context.CasterCell?.OccupiedCard, output, uniqueTargets);
    }
}
