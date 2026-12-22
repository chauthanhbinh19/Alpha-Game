using System.Collections.Generic;
using System.Linq;

public class SpeedTurnOrderStrategy : ITurnOrderStrategy
{
    public List<CardBase> BuildTurnOrder(IEnumerable<CardBase> roster)
    {
        if (roster == null) return new List<CardBase>();

        return roster
            .Where(card => card != null && card.IsAlive)
            .OrderByDescending(card => card.CurrentSpeed)
            .ThenBy(card => card.Team)
            .ToList();
    }
}
