using System.Collections.Generic;
using UnityEngine;

public class CombatEngagementEngine : MonoBehaviour
{
    private const int MaxDeferredCombatEvents = 128;

    public static CombatEngagementEngine Instance { get; private set; }

    private readonly HashSet<CardBase> _battleStartPassivesApplied = new HashSet<CardBase>();
    private readonly BattlePassiveInitializer _passiveInitializer = new BattlePassiveInitializer();
    private readonly ICombatBoardProvider _boardProvider = new UnityCombatBoardProvider();
    private readonly IPassiveTriggerMatcher _triggerMatcher = new PassiveTriggerMatcher();

    private CombatEventQueue _eventQueue;
    private ICombatEventDispatcher _outcomeDispatcher;
    private ActiveSkillExecutor _skillExecutor;
    private bool _isResolvingPassiveEffects;

    private void Awake()
    {
        Instance = this;
        _eventQueue = new CombatEventQueue(() => _isResolvingPassiveEffects, MaxDeferredCombatEvents);
        _outcomeDispatcher = new CombatOutcomeDispatcher(TriggerPassiveEffects);
        _skillExecutor = new ActiveSkillExecutor(_boardProvider, TriggerPassiveEffects);
    }

    public void InitializeBattlePassives(IEnumerable<CardBase> cards)
        => _passiveInitializer.Initialize(cards);

    public void ApplyBattleStartPassives(IEnumerable<CardBase> cards)
    {
        if (cards == null) return;

        foreach (CardBase owner in cards)
        {
            if (owner == null || !owner.IsAlive || owner.PassiveEffects == null
                || !_battleStartPassivesApplied.Add(owner))
            {
                continue;
            }

            GridCell ownerCell = _boardProvider.GetCellOfCard(owner);
            foreach (Effects effect in owner.PassiveEffects)
            {
                if (effect == null || !_triggerMatcher.IsBattleStartEffect(effect)) continue;

                List<CardBase> targets = _boardProvider.GetAffectedTargets(
                    effect.Target != null ? effect.Target.Id : null,
                    ownerCell,
                    null,
                    null);

                foreach (CardBase target in targets)
                    CombatEffectProcessor.ApplyEffects(new List<Effects> { effect }, owner, target);
            }
        }
    }

    public bool ExecuteActiveSkill(CardBase caster, GridCell casterCell, GridCell castTargetCell, Skills skill)
        => _skillExecutor.Execute(caster, casterCell, castTargetCell, skill);

    public void HandleAttackOutcome(CardBase attacker, CardBase target, DamageCalculator.AttackOutcome attackOutcome, string phase = "MAIN")
    {
        if (attacker == null || target == null) return;
        _eventQueue.EnqueueOrRun(() => _outcomeDispatcher.DispatchAttackOutcome(attacker, target, attackOutcome, phase));
    }

    public void HandleHealOutcome(CardBase caster, CardBase target, string phase = "MAIN")
    {
        if (caster == null || target == null) return;
        _eventQueue.EnqueueOrRun(() => _outcomeDispatcher.DispatchHealOutcome(caster, target, phase));
    }

    public void TriggerPassiveEffects(CardBase owner, CardBase attacker, string currentPhase, string condition)
    {
        if (owner == null || owner.PassiveEffects == null || owner.PassiveEffects.Count == 0
            || string.IsNullOrWhiteSpace(currentPhase) || string.IsNullOrWhiteSpace(condition))
        {
            return;
        }

        GridCell ownerCell = _boardProvider.GetCellOfCard(owner);
        GridCell attackerCell = attacker != null ? _boardProvider.GetCellOfCard(attacker) : null;

        _isResolvingPassiveEffects = true;
        try
        {
            foreach (Effects effect in owner.PassiveEffects)
            {
                if (effect == null
                    || !_triggerMatcher.MatchesPhase(effect.TriggerPhase, currentPhase)
                    || !_triggerMatcher.MatchesCondition(effect.TriggerCondition, condition))
                {
                    continue;
                }

                List<CardBase> targets = _boardProvider.GetAffectedTargets(
                    effect.Target != null ? effect.Target.Id : null,
                    ownerCell,
                    attackerCell,
                    null);

                foreach (CardBase target in targets)
                    CombatEffectProcessor.ApplyEffects(new List<Effects> { effect }, owner, target);
            }
        }
        finally
        {
            _isResolvingPassiveEffects = false;
            _eventQueue.DrainDeferred();
        }
    }
}
