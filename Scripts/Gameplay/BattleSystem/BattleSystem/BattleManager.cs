using System;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager Instance { get; private set; }

    public event Action<BattleState> OnBattleStateChanged;
    public event Action<CardBase, GridCell> OnCardDeployed;
    public event Action OnBattleReset;

    private readonly BattleRoster _roster = new BattleRoster();
    private readonly List<(CardBase Card, GridCell Cell)> _deployedCards = new List<(CardBase, GridCell)>();

    private IBattleBoardInitializer _boardInitializer;
    private IBattleTurnController _turnController;
    private IBattleResultEvaluator _resultEvaluator;

    public BattleState State { get; private set; } = BattleState.None;
    public IReadOnlyList<CardBase> PlayerCards => _roster.PlayerCards;
    public IReadOnlyList<CardBase> EnemyCards => _roster.EnemyCards;
    public CardBase ActiveCard => _turnController?.ActiveCard;
    public int RoundNumber => _turnController?.RoundNumber ?? 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            _boardInitializer = new GridBattleBoardInitializer();
            _turnController = new TurnManagerBattleController();
            _resultEvaluator = new EliminationResultEvaluator();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ConfigureDependencies(
        IBattleBoardInitializer boardInitializer,
        IBattleTurnController turnController,
        IBattleResultEvaluator resultEvaluator)
    {
        _boardInitializer = boardInitializer ?? _boardInitializer;
        _turnController = turnController ?? _turnController;
        _resultEvaluator = resultEvaluator ?? _resultEvaluator;
    }

    public void StartBattle(IEnumerable<CardBase> playerCards, IEnumerable<CardBase> enemyCards)
    {
        _deployedCards.Clear();
        OnBattleReset?.Invoke();

        _roster.Clear();
        AddRange(_roster.PlayerCards, playerCards);
        AddRange(_roster.EnemyCards, enemyCards);

        Debug.Log($"[BattleManager] StartBattle: Player={_roster.PlayerCards.Count}, Enemy={_roster.EnemyCards.Count}");

        SetState(BattleState.InitializingBoard);
        _boardInitializer.InitializeBoard(OnBoardReady);
    }

    private void OnBoardReady()
    {
        SetState(BattleState.DeployingUnits);
        _boardInitializer.DeployCards(_roster.PlayerCards, _roster.EnemyCards, (card, cell) =>
        {
            _deployedCards.Add((card, cell));
            OnCardDeployed?.Invoke(card, cell);
        });

        Debug.Log($"[BattleManager] Deployed {_deployedCards.Count} cards.");

        SetState(BattleState.BattleStart);
        SetState(BattleState.InProgress);
        _turnController.StartBattle(_roster.AllCards);
        EvaluateBattleResult();
    }

    public void ReplayDeployedCards(Action<CardBase, GridCell> receiver)
    {
        if (receiver == null) return;

        for (int i = 0; i < _deployedCards.Count; i++)
        {
            var entry = _deployedCards[i];
            if (entry.Card != null && entry.Cell != null)
            {
                receiver(entry.Card, entry.Cell);
            }
        }
    }

    public void RequestEndTurn()
    {
        if (State != BattleState.InProgress) return;

        _turnController.EndTurn();
        if (!EvaluateBattleResult())
        {
            _turnController.NextTurn();
            EvaluateBattleResult();
        }
    }

    public void RequestNextTurn()
    {
        if (State != BattleState.InProgress) return;

        _turnController.NextTurn();
        EvaluateBattleResult();
    }

    public bool EvaluateBattleResult()
    {
        if (State == BattleState.Victory || State == BattleState.Defeat || State == BattleState.Draw)
            return true;

        if (_resultEvaluator.TryEvaluateResult(_roster, out BattleState result))
        {
            GridManager.Instance?.ClearAllMovementRanges();
            SetState(result);
            return true;
        }

        return false;
    }

    private void SetState(BattleState nextState)
    {
        if (State == nextState) return;
        State = nextState;
        OnBattleStateChanged?.Invoke(State);
    }

    private static void AddRange(List<CardBase> destination, IEnumerable<CardBase> source)
    {
        if (source == null) return;
        foreach (CardBase card in source)
        {
            if (card != null && !destination.Contains(card))
                destination.Add(card);
        }
    }
}
