using System.Collections.Generic;

public interface IBattleTurnController
{
    CardBase ActiveCard { get; }
    int RoundNumber { get; }
    void StartBattle(IEnumerable<CardBase> allCards);
    void NextTurn();
    void EndTurn();
}
