using System.Collections.Generic;

public class TurnManagerBattleController : IBattleTurnController
{
    public CardBase ActiveCard => TurnManager.Instance != null ? TurnManager.Instance.ActiveCard : null;
    public int RoundNumber => TurnManager.Instance != null ? TurnManager.Instance.RoundNumber : 0;

    public void StartBattle(IEnumerable<CardBase> allCards)
        => TurnManager.Instance?.StartBattle(allCards);

    public void NextTurn()
        => TurnManager.Instance?.NextTurn();

    public void EndTurn()
        => TurnManager.Instance?.EndTurn();
}
