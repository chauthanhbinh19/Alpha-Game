public abstract class BaseStatHandler : IEffectActionHandler
{
    protected readonly ICardStatAccessor Stats;
    public abstract string ActionCode { get; }

    protected BaseStatHandler(ICardStatAccessor stats) => Stats = stats;

    protected double CalculateDelta(Effects effect, CardBase target, string prop)
    {
        if (effect.ValueType.Equals(AppConstants.EffectPropertyAction.PERCENTAGE))
            return Stats.GetBase(target, prop) * effect.Value / 100.0;
        if (effect.ValueType.Equals(AppConstants.EffectPropertyAction.FLAT))
            return effect.Value;
        return 0;
    }

    public abstract void Execute(EffectExecutionContext ctx);
}

public class IncreaseStatHandler : BaseStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.INCREASE;
    public IncreaseStatHandler(ICardStatAccessor stats) : base(stats) { }

    public override void Execute(EffectExecutionContext ctx)
    {
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (!Stats.HasStat(prop) || ctx.Target.LockedProperties.Contains(prop)) return;

        double newValue = Stats.GetCurrent(ctx.Target, prop) + CalculateDelta(ctx.Effect, ctx.Target, prop);
        Stats.SetCurrent(ctx.Target, prop, newValue);
    }
}

public class DecreaseStatHandler : BaseStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.DECREASE;
    public DecreaseStatHandler(ICardStatAccessor stats) : base(stats) { }

    public override void Execute(EffectExecutionContext ctx)
    {
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (!Stats.HasStat(prop) || ctx.Target.LockedProperties.Contains(prop)) return;

        double newValue = Stats.GetCurrent(ctx.Target, prop) - CalculateDelta(ctx.Effect, ctx.Target, prop);
        Stats.SetCurrent(ctx.Target, prop, newValue);
    }
}

public class SetStatHandler : BaseStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.SET;
    public SetStatHandler(ICardStatAccessor stats) : base(stats) { }

    public override void Execute(EffectExecutionContext ctx)
    {
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (!Stats.HasStat(prop) || ctx.Target.LockedProperties.Contains(prop)) return;

        Stats.SetCurrent(ctx.Target, prop, CalculateDelta(ctx.Effect, ctx.Target, prop));
    }
}

public class RestoreStatHandler : SetStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.RESTORE;
    public RestoreStatHandler(ICardStatAccessor stats) : base(stats) { }
}

public class StealStatHandler : BaseStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.STEAL;
    public StealStatHandler(ICardStatAccessor stats) : base(stats) { }

    public override void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Caster == null) return;
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (!Stats.HasStat(prop)) return;

        double stealValue = CalculateDelta(ctx.Effect, ctx.Target, prop);
        Stats.SetCurrent(ctx.Target, prop, Stats.GetCurrent(ctx.Target, prop) - stealValue, ctx.Caster);
        Stats.SetCurrent(ctx.Caster, prop, Stats.GetCurrent(ctx.Caster, prop) + stealValue, ctx.Target);
    }
}

public class CopyStatHandler : BaseStatHandler
{
    public override string ActionCode => AppConstants.EffectAction.COPY;
    public CopyStatHandler(ICardStatAccessor stats) : base(stats) { }

    public override void Execute(EffectExecutionContext ctx)
    {
        if (ctx.Caster == null) return;
        string prop = ctx.Effect.EffectProperty?.PropertyCode;
        if (!Stats.HasStat(prop)) return;

        Stats.SetCurrent(ctx.Caster, prop, Stats.GetCurrent(ctx.Target, prop), ctx.Target);
    }
}
