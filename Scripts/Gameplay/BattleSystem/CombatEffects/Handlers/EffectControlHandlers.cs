using System.Linq;

public class LockEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.LOCK;
    public void Execute(EffectExecutionContext ctx)
        => ctx.Target.LockedProperties.Add(ctx.Effect.EffectProperty.PropertyCode);
}

public class BreakEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.BREAK;
    public void Execute(EffectExecutionContext ctx)
    {
        ctx.Target.FriendlyEffects?.RemoveAll(e =>
            e.SourceEffect != null &&
            e.SourceEffect.EffectProperty.PropertyCode == ctx.Effect.EffectProperty.PropertyCode);
    }
}

public class RemoveEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.REMOVE;
    public void Execute(EffectExecutionContext ctx)
    {
        ctx.Target.HostileEffects?.RemoveAll(e =>
            e.SourceEffect != null &&
            e.SourceEffect.EffectProperty.PropertyCode == ctx.Effect.EffectProperty.PropertyCode);
    }
}

public class PreventEffectHandler : IEffectActionHandler
{
    public string ActionCode => AppConstants.EffectAction.PREVENT;
    public void Execute(EffectExecutionContext ctx)
    {
        for (int i = 0; i < ctx.Effect.Value; i++)
        {
            var effectToRemove = ctx.Target.HostileEffects.FirstOrDefault(e =>
                e.IsActive && e.SourceEffect?.EffectProperty?.PropertyCode == ctx.Effect.EffectProperty?.PropertyCode);

            if (effectToRemove == null) break;

            ctx.Target.HostileEffects.Remove(effectToRemove);
            effectToRemove.IsActive = false;
            effectToRemove.RemainingDuration = 0;
        }
    }
}

public class ImmunityEffectHandler : IEffectActionHandler
{
    public virtual string ActionCode => AppConstants.EffectAction.IMMUNITY;
    public void Execute(EffectExecutionContext ctx) => ctx.Target.HostileEffects.Clear();
}

public class TransferEffectHandler : ImmunityEffectHandler
{
    public override string ActionCode => AppConstants.EffectAction.TRANSFER;
}

public class ApplyEffectHandler : ImmunityEffectHandler
{
    public override string ActionCode => AppConstants.EffectAction.APPLY;
}
