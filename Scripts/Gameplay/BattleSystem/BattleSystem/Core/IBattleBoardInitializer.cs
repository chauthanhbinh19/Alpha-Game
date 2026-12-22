using System;
using System.Collections.Generic;

public interface IBattleBoardInitializer
{
    void InitializeBoard(Action onReady);
    void DeployCards(
        IReadOnlyList<CardBase> playerCards,
        IReadOnlyList<CardBase> enemyCards,
        Action<CardBase, GridCell> onCardDeployed = null);
}
