using System;

public class CombatOutcomeDispatcher : ICombatEventDispatcher
{
    private readonly Action<CardBase, CardBase, string, string> _triggerPassive;

    public CombatOutcomeDispatcher(Action<CardBase, CardBase, string, string> triggerPassive)
    {
        _triggerPassive = triggerPassive ?? throw new ArgumentNullException(nameof(triggerPassive));
    }

    public void DispatchAttackOutcome(CardBase attacker, CardBase target, DamageCalculator.AttackOutcome attackOutcome, string phase)
    {
        _triggerPassive(attacker, target, phase, AppConstants.TriggerCondition.ON_ATTACK);
        _triggerPassive(target, attacker, phase, AppConstants.TriggerCondition.ON_BE_ATTACKED);

        if (attackOutcome.IsMiss)
        {
            _triggerPassive(attacker, target, phase, AppConstants.TriggerCondition.ON_MISS);
            _triggerPassive(target, attacker, phase, AppConstants.TriggerCondition.ON_DODGE);
        }

        if (attackOutcome.IsHit)
        {
            _triggerPassive(attacker, target, phase, AppConstants.TriggerCondition.ON_HIT);
            _triggerPassive(target, attacker, phase, AppConstants.TriggerCondition.ON_BE_HIT);

            if (attackOutcome.IsCrit)
            {
                _triggerPassive(attacker, target, phase, AppConstants.TriggerCondition.ON_CRIT);
                _triggerPassive(target, attacker, phase, AppConstants.TriggerCondition.ON_BE_CRIT);
            }
        }

        if (attackOutcome.Damage > 0 && !target.IsAlive)
        {
            _triggerPassive(attacker, target, phase, AppConstants.TriggerCondition.ON_KILL);
            _triggerPassive(target, attacker, phase, AppConstants.TriggerCondition.ON_DEATH);
        }
    }

    public void DispatchHealOutcome(CardBase caster, CardBase target, string phase)
    {
        _triggerPassive(caster, target, phase, AppConstants.TriggerCondition.ON_HEAL);
        _triggerPassive(target, caster, phase, AppConstants.TriggerCondition.ON_BE_HEALED);
    }
}
