using System.Collections.Generic;

internal static class TargetCollectionHelper
{
    public static void AddIfValid(CardBase target, List<CardBase> output, HashSet<CardBase> uniqueTargets)
    {
        if (target != null && target.IsAlive && uniqueTargets.Add(target))
        {
            output.Add(target);
        }
    }
}
