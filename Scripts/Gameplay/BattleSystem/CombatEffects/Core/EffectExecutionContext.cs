using System;

public class EffectExecutionContext
{
    public Effects Effect { get; }
    public CardBase Caster { get; }
    public CardBase Target { get; }
    public bool TriggerCombatEvents { get; }

    public EffectExecutionContext(Effects effect, CardBase caster, CardBase target, bool triggerCombatEvents = true)
    {
        Effect = effect;
        Caster = caster;
        Target = target;
        TriggerCombatEvents = triggerCombatEvents;
    }

    public static bool IsDamageOverTime(Effects effect)
    {
        return effect != null
            && string.Equals(effect.EffectType, AppConstants.EffectType.DAMAGE_OVER_TIME, StringComparison.OrdinalIgnoreCase)
            && string.Equals(effect.EffectAction?.ActionCode, AppConstants.EffectAction.DAMAGE, StringComparison.OrdinalIgnoreCase);
    }
}
