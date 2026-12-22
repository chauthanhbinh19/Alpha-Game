using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class CombatEffectProcessor
{
    private static readonly ICardStatAccessor StatAccessor = new CardStatRegistry();
    private static readonly Dictionary<string, IEffectActionHandler> Handlers = BuildHandlers();

    private static Dictionary<string, IEffectActionHandler> BuildHandlers()
    {
        var list = new IEffectActionHandler[]
        {
            new IncreaseStatHandler(StatAccessor),
            new DecreaseStatHandler(StatAccessor),
            new RestoreStatHandler(StatAccessor),
            new SetStatHandler(StatAccessor),
            new StealStatHandler(StatAccessor),
            new CopyStatHandler(StatAccessor),
            new LockEffectHandler(),
            new BreakEffectHandler(),
            new RemoveEffectHandler(),
            new PreventEffectHandler(),
            new ImmunityEffectHandler(),
            new TransferEffectHandler(),
            new ApplyEffectHandler(),
            new ConvertEffectHandler(),
            new ReverseEffectHandler(),
            new ReflectEffectHandler(),
            new ExtendEffectHandler(),
            new ShortenEffectHandler(),
            new DamageEffectHandler(),
            new HealEffectHandler(),
            new LimitActionEffectHandler()
        };

        return list.ToDictionary(h => h.ActionCode.ToUpperInvariant(), h => h);
    }

    public static void ApplyEffects(List<Effects> effectsList, CardBase caster, CardBase target)
    {
        if (effectsList == null || effectsList.Count == 0 || target == null) return;

        var sortedEffects = effectsList
            .Where(e => e != null)
            .OrderBy(e => EffectPriorityProvider.GetPriority(e.EffectAction?.ActionCode))
            .ToList();

        foreach (var effect in sortedEffects)
            EffectLifecycleManager.RegisterEffectInstance(effect, caster, target);

        foreach (var effect in sortedEffects)
            ExecuteActionLogic(effect, caster, target);
    }

    public static void ExecuteActionLogic(Effects effect, CardBase caster, CardBase target, bool triggerCombatEvents = true)
    {
        if (effect == null || target == null) return;

        string actionCode = effect.EffectAction?.ActionCode?.ToUpperInvariant();
        if (string.IsNullOrEmpty(actionCode)) return;
        if (triggerCombatEvents && EffectExecutionContext.IsDamageOverTime(effect)) return;

        if (Handlers.TryGetValue(actionCode, out var handler))
            handler.Execute(new EffectExecutionContext(effect, caster, target, triggerCombatEvents));
        else
            Debug.LogWarning($"[Effect Engine] ActionCode [{actionCode}] đang được phát triển hoặc chưa kích hoạt logic.");
    }

    public static void TickPeriodicEffect(RuntimeEffectInstance instance, CardBase target)
    {
        if (instance == null || !instance.IsActive || instance.SourceEffect == null || target == null) return;
        if (!EffectExecutionContext.IsDamageOverTime(instance.SourceEffect)) return;

        ExecuteActionLogic(instance.SourceEffect, instance.Caster, target, triggerCombatEvents: false);
    }

    public static void RevertExpiredEffect(CardBase target, Effects effect)
        => EffectLifecycleManager.RevertExpiredEffect(target, effect);
}
