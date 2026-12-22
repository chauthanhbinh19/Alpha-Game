using System.Collections.Generic;

public class BattleRoster
{
    public List<CardBase> PlayerCards { get; } = new List<CardBase>();
    public List<CardBase> EnemyCards { get; } = new List<CardBase>();

    public IEnumerable<CardBase> AllCards
    {
        get
        {
            foreach (CardBase card in PlayerCards)
                if (card != null) yield return card;

            foreach (CardBase card in EnemyCards)
                if (card != null) yield return card;
        }
    }

    public void Clear()
    {
        PlayerCards.Clear();
        EnemyCards.Clear();
    }
}
