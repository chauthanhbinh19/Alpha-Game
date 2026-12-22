using System;

public interface ITurnEventNotifier
{
    event Action<int> OnRoundChanged;
    event Action<CardBase> OnTurnStarted;
    event Action<CardBase> OnTurnEnded;
    event Action<TurnPhase, CardBase> OnPhaseChanged;

    void NotifyRoundChanged(int round);
    void NotifyTurnStarted(CardBase unit);
    void NotifyTurnEnded(CardBase unit);
    void NotifyPhaseChanged(TurnPhase phase, CardBase unit);
}
