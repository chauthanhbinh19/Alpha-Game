using System;
using UnityEngine;

public static class EffectValueHelper
{
    public static double GetMultiplier(Effects effect)
    {
        if (effect.MinValue == 0 && effect.MaxValue == 0) return 1;
        double min = Math.Min(effect.MinValue, effect.MaxValue);
        double max = Math.Max(effect.MinValue, effect.MaxValue);
        float pct = min == max ? (float)min : UnityEngine.Random.Range((float)min, (float)max + 1f);
        return Math.Max(0, pct / 100.0);
    }
}

public class DamageEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.DAMAGE;

    public void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Caster == null) return;

        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        AttackType attackType = ctx.Caster.isSkillAttack ? AttackType.Skill : AttackType.Normal;
        double multiplier = EffectValueHelper.GetMultiplier(ctx.Effect);
        DamageCalculator.AttackOutcome outcome;

        if (string.IsNullOrWhiteSpace(prop) || prop == AppConstants.EffectProperty.HEALTH)
        {
            outcome = DamageCalculator.CauseCombinedDamage(ctx.Caster, ctx.Target, attackType, multiplier);
        }
        else if (TryMapElement(prop, out var element))
        {
            outcome = DamageCalculator.CauseDamage(ctx.Caster, ctx.Target, attackType, element, multiplier);
        }
        else
        {
            Debug.LogWarning($"[DamageEffectHandler] Unsupported damage property '{prop}'.");
            return;
        }

        if (outcome.Damage > 0)
            GridManager.Instance?.SpawnDamagePopup(ctx.Target, outcome.Damage, DamageTextType.Default, false, 1f);

        if (ctx.TriggerCombatEvents)
        {
            CombatEngagementEngine.Instance?.HandleAttackOutcome(
                ctx.Caster, ctx.Target, outcome,
                string.IsNullOrWhiteSpace(ctx.Effect.TriggerPhase) ? "MAIN" : ctx.Effect.TriggerPhase);
        }
    }

    private static bool TryMapElement(string prop, out AttackElement element)
    {
        element = prop switch
        {
            AppConstants.EffectProperty.PHYSICAL => AttackElement.Physical,
            AppConstants.EffectProperty.MAGICAL => AttackElement.Magical,
            AppConstants.EffectProperty.CHEMICAL => AttackElement.Chemical,
            AppConstants.EffectProperty.ATOMIC => AttackElement.Atomic,
            AppConstants.EffectProperty.MENTAL => AttackElement.Mental,
            _ => AttackElement.Physical
        };
        return prop is AppConstants.EffectProperty.PHYSICAL or AppConstants.EffectProperty.MAGICAL
            or AppConstants.EffectProperty.CHEMICAL or AppConstants.EffectProperty.ATOMIC
            or AppConstants.EffectProperty.MENTAL;
    }
}

public class HealEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.HEAL;

    public void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Caster == null || !ctx.Target.IsAlive) return;

        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        double healAmount = prop switch
        {
            AppConstants.EffectProperty.PHYSICAL => HealCalculator.CausePhysicalSkillAttack(ctx.Caster, ctx.Target),
            AppConstants.EffectProperty.MAGICAL => HealCalculator.CauseMagicalSkillAttack(ctx.Caster, ctx.Target),
            AppConstants.EffectProperty.CHEMICAL => HealCalculator.CauseChemicalSkillAttack(ctx.Caster, ctx.Target),
            AppConstants.EffectProperty.ATOMIC => HealCalculator.CauseAtomicSkillAttack(ctx.Caster, ctx.Target),
            AppConstants.EffectProperty.MENTAL => HealCalculator.CauseMentalSkillAttack(ctx.Caster, ctx.Target),
            _ => -1
        };

        if (healAmount < 0)
        {
            Debug.LogWarning($"[HealEffectHandler] Unsupported heal property '{prop}'.");
            return;
        }

        if (healAmount <= 0) return;

        double prevHealth = ctx.Target.CurrentHealth;
        healAmount *= EffectValueHelper.GetMultiplier(ctx.Effect);
        ctx.Target.SetCurrentHealth(Math.Max(prevHealth, Math.Min(ctx.Target.Health, prevHealth + healAmount)), ctx.Caster);

        double applied = ctx.Target.CurrentHealth - prevHealth;
        if (applied > 0)
        {
            GridManager.Instance?.SpawnDamagePopup(ctx.Target, applied, DamageTextType.Default, true, 1f);
            CombatEngagementEngine.Instance?.HandleHealOutcome(
                ctx.Caster, ctx.Target,
                string.IsNullOrWhiteSpace(ctx.Effect.TriggerPhase) ? "MAIN" : ctx.Effect.TriggerPhase);
        }
    }
}

public class LimitActionEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.LIMIT_ACTION;
    public void Execute(EffectExecutionContext ctx)
        => Debug.Log($"{ctx.Target.Name} dính trạng thái LIMIT_ACTION.");
}
