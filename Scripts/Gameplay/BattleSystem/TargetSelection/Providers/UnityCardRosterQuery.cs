using System;
using System.Collections.Generic;

public class UnityCardRosterQuery : ICardRosterQuery
{
    public IReadOnlyList<CardBase> GetAllCards()
    {
        if (TurnManager.Instance == null || TurnManager.Instance.AllCards == null)
            return Array.Empty<CardBase>();

        return TurnManager.Instance.AllCards;
    }
}
