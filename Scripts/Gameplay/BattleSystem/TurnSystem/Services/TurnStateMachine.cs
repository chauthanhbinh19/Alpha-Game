using System.Collections.Generic;
using System.Linq;

public class TurnStateMachine
{
    private readonly ITurnOrderStrategy _orderStrategy;
    private readonly ITurnEffectTicker _effectTicker;
    private readonly ITurnEventNotifier _notifier;

    private readonly List<CardBase> _turnQueue = new List<CardBase>();
    private int _queueIndex = -1;

    public int RoundNumber { get; private set; }
    public TurnPhase CurrentPhase { get; private set; } = TurnPhase.None;
    public CardBase ActiveCard { get; private set; }
    public List<CardBase> AllCards { get; } = new List<CardBase>();

    public TurnStateMachine(
        ITurnOrderStrategy orderStrategy,
        ITurnEffectTicker effectTicker,
        ITurnEventNotifier notifier)
    {
        _orderStrategy = orderStrategy;
        _effectTicker = effectTicker;
        _notifier = notifier;
    }

    public void RegisterCombatants(IEnumerable<CardBase> cards)
    {
        AllCards.Clear();
        if (cards != null)
        {
            foreach (CardBase card in cards)
            {
                if (card != null && !AllCards.Contains(card))
                    AllCards.Add(card);
            }
        }

        RoundNumber = 0;
        _queueIndex = -1;
        _turnQueue.Clear();

        CombatEngagementEngine.Instance?.InitializeBattlePassives(AllCards);
        SetPhase(TurnPhase.BattleStart, null);
        CombatEngagementEngine.Instance?.ApplyBattleStartPassives(AllCards);

        StartNextRound();
    }

    public void StartNextRound()
    {
        RoundNumber++;
        _notifier.NotifyRoundChanged(RoundNumber);

        _turnQueue.Clear();
        _turnQueue.AddRange(_orderStrategy.BuildTurnOrder(AllCards));
        _queueIndex = -1;

        AdvanceTurn();
    }

    public void AdvanceTurn()
    {
        if (ActiveCard != null)
        {
            EndCurrentTurn();
        }

        if (IsBattleOver())
        {
            SetPhase(TurnPhase.BattleEnd, null);
            ActiveCard = null;
            return;
        }

        _queueIndex++;
        while (_queueIndex < _turnQueue.Count && (_turnQueue[_queueIndex] == null || !_turnQueue[_queueIndex].IsAlive))
        {
            _queueIndex++;
        }

        if (_queueIndex >= _turnQueue.Count)
        {
            StartNextRound();
            return;
        }

        ActiveCard = _turnQueue[_queueIndex];
        SetPhase(TurnPhase.TurnStart, ActiveCard);
        _notifier.NotifyTurnStarted(ActiveCard);

        _effectTicker.TickStartOfTurn(ActiveCard);
        CombatEngagementEngine.Instance?.TriggerPassiveEffects(
            ActiveCard, null, "TURN_START", AppConstants.TriggerCondition.ON_TURN_START);

        SetPhase(TurnPhase.Main, ActiveCard);
    }

    public void EndCurrentTurn()
    {
        if (ActiveCard == null) return;

        CardBase finishedCard = ActiveCard;
        SetPhase(TurnPhase.TurnEnd, finishedCard);
        _effectTicker.TickEndOfTurn(finishedCard);
        _notifier.NotifyTurnEnded(finishedCard);
        ActiveCard = null;
    }

    private bool IsBattleOver()
    {
        var aliveTeams = AllCards
            .Where(card => card != null && card.IsAlive)
            .Select(card => card.Team)
            .Distinct()
            .Count();

        return aliveTeams <= 1;
    }

    private void SetPhase(TurnPhase phase, CardBase unit)
    {
        CurrentPhase = phase;
        _notifier.NotifyPhaseChanged(phase, unit);
    }
}
