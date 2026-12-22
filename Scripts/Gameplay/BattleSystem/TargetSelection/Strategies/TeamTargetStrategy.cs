using System.Collections.Generic;

public class TeamTargetStrategy : ITargetSelectionStrategy
{
    private readonly bool _targetAllies;

    public TeamTargetStrategy(bool targetAllies)
    {
        _targetAllies = targetAllies;
    }

    public IEnumerable<string> SupportedTargetIds => new[]
    {
        _targetAllies ? AppConstants.Target.ALLY : AppConstants.Target.ENEMY
    };

    public void CollectTargets(TargetSelectionContext context, List<CardBase> output, HashSet<CardBase> uniqueTargets)
    {
        CardBase caster = context.CasterCell?.OccupiedCard;
        if (caster == null) return;

        IReadOnlyList<CardBase> allCards = context.Roster.GetAllCards();
        foreach (CardBase card in allCards)
        {
            if (card == null || card == caster || !card.IsAlive) continue;

            if ((card.Team == caster.Team) == _targetAllies)
            {
                TargetCollectionHelper.AddIfValid(card, output, uniqueTargets);
            }
        }
    }
}
