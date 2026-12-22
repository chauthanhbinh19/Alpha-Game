using System.Collections.Generic;

public interface ITurnOrderStrategy
{
    List<CardBase> BuildTurnOrder(IEnumerable<CardBase> roster);
}
