using System;
using System.Collections.Generic;
using UnityEngine;

public class TurnManager : MonoBehaviour, ITurnEventNotifier
{
    public static TurnManager Instance { get; private set; }

    public event Action<int> OnRoundChanged;
    public event Action<CardBase> OnTurnStarted;
    public event Action<CardBase> OnTurnEnded;
    public event Action<TurnPhase, CardBase> OnPhaseChanged;

    private TurnStateMachine _stateMachine;

    public List<CardBase> AllCards => _stateMachine != null ? _stateMachine.AllCards : new List<CardBase>();
    public CardBase ActiveCard => _stateMachine?.ActiveCard;
    public int RoundNumber => _stateMachine?.RoundNumber ?? 0;
    public TurnPhase CurrentPhase => _stateMachine?.CurrentPhase ?? TurnPhase.None;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _stateMachine = new TurnStateMachine(
                new SpeedTurnOrderStrategy(),
                new TurnEffectTicker(),
                this);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartBattle(IEnumerable<CardBase> cards)
        => _stateMachine?.RegisterCombatants(cards);

    public void NextTurn()
        => _stateMachine?.AdvanceTurn();

    public void EndTurn()
        => _stateMachine?.EndCurrentTurn();

    public void NotifyRoundChanged(int round) => OnRoundChanged?.Invoke(round);
    public void NotifyTurnStarted(CardBase unit) => OnTurnStarted?.Invoke(unit);
    public void NotifyTurnEnded(CardBase unit) => OnTurnEnded?.Invoke(unit);
    public void NotifyPhaseChanged(TurnPhase phase, CardBase unit) => OnPhaseChanged?.Invoke(phase, unit);
}
