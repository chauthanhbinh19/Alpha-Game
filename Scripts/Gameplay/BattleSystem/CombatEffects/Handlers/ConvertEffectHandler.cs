using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ConvertEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.CONVERT;
    public void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Effect.Value <= 0) return;
        var allProperties = AppConstants.EffectProperty.AllProperties;
        if (allProperties.Count <= 1) return;

        var activeHostile = ctx.Target.HostileEffects
            .Where(e => e.IsActive && e.SourceEffect?.EffectProperty != null).ToList();
        if (activeHostile.Count == 0) return;

        var rand = new System.Random();
        var targets = activeHostile.OrderBy(_ => rand.Next()).Take(Math.Min(ctx.Effect.Value, activeHostile.Count));

        foreach (var runtimeEffect in targets)
        {
            string currentProp = runtimeEffect.SourceEffect.EffectProperty.PropertyCode;
            var validProps = allProperties.Where(p => p != currentProp).ToList();
            if (validProps.Count > 0)
                runtimeEffect.SourceEffect.EffectProperty.PropertyCode = validProps[rand.Next(validProps.Count)];
        }
    }
}

public class ReverseEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.REVERSE;
    public void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Effect.Value <= 0) return;
        var rand = new System.Random();
        var reversed = new HashSet<RuntimeEffectInstance>();

        for (int i = 0; i < ctx.Effect.Value; i++)
        {
            var candidates = ctx.Target.FriendlyEffects
                .Where(e => e.IsActive && e.SourceEffect?.EffectAction?.ActionCode == AppConstants.EffectAction.INCREASE)
                .Concat(ctx.Target.HostileEffects
                    .Where(e => e.IsActive && e.SourceEffect?.EffectAction?.ActionCode == AppConstants.EffectAction.DECREASE))
                .Except(reversed)
                .ToList();

            if (candidates.Count == 0) break;

            var chosen = candidates[rand.Next(candidates.Count)];
            reversed.Add(chosen);

            if (ctx.Target.FriendlyEffects.Remove(chosen))
            {
                chosen.SourceEffect.EffectAction.ActionCode = AppConstants.EffectAction.DECREASE;
                ctx.Target.HostileEffects.Add(chosen);
            }
            else if (ctx.Target.HostileEffects.Remove(chosen))
            {
                chosen.SourceEffect.EffectAction.ActionCode = AppConstants.EffectAction.INCREASE;
                ctx.Target.FriendlyEffects.Add(chosen);
            }
        }
    }
}

public class ReflectEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.REFLECT;
    public void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Caster == null || ctx.Effect.Value <= 0 || ctx.Caster.HostileEffects == null) return;
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (string.IsNullOrEmpty(prop)) return;

        for (int i = 0; i < ctx.Effect.Value; i++)
        {
            var toReflect = ctx.Caster.HostileEffects.FirstOrDefault(e =>
                e.IsActive && e.SourceEffect?.EffectProperty?.PropertyCode == prop);
            if (toReflect == null) break;

            ctx.Caster.HostileEffects.Remove(toReflect);
            ctx.Target.HostileEffects ??= new List<RuntimeEffectInstance>();
            ctx.Target.HostileEffects.Add(toReflect);
        }
    }
}

public class ExtendEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.EXTEND;
    public void Execute(EffectExecutionContext ctx)
    {
        AdjustDuration(ctx.Target.FriendlyEffects, ctx.Effect, 1);
        AdjustDuration(ctx.Target.HostileEffects, ctx.Effect, 1);
    }

    protected void AdjustDuration(List<RuntimeEffectInstance> list, Effects effect, int sign)
    {
        if (list == null) return;
        string prop = effect.EffectProperty.PropertyCode;

        foreach (var instance in list)
        {
            if (instance.SourceEffect?.EffectProperty.PropertyCode != prop) continue;

            if (effect.ValueType.Equals(AppConstants.EffectPropertyAction.FLAT))
                instance.RemainingDuration += sign * effect.Value;
            else if (effect.ValueType.Equals(AppConstants.EffectPropertyAction.PERCENTAGE))
                instance.RemainingDuration += sign * Mathf.RoundToInt(instance.RemainingDuration + effect.Value / 100);
        }
    }
}

public class ShortenEffectHandler : ExtendEffectHandler
{
    public new string ActionCode => AppConstants.EffectAction.SHORTEN;
    public new void Execute(EffectExecutionContext ctx)
    {
        AdjustDuration(ctx.Target.FriendlyEffects, ctx.Effect, -1);
        ctx.Target.FriendlyEffects?.RemoveAll(i => i.RemainingDuration <= 0);

        AdjustDuration(ctx.Target.HostileEffects, ctx.Effect, -1);
        ctx.Target.HostileEffects?.RemoveAll(i => i.RemainingDuration <= 0);
    }
}
