using System.Collections.Generic;

public interface ITargetSelectionStrategy
{
    IEnumerable<string> SupportedTargetIds { get; }
    void CollectTargets(TargetSelectionContext context, List<CardBase> output, HashSet<CardBase> uniqueTargets);
}
