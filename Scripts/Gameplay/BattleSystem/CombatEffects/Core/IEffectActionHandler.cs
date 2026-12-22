public interface IEffectActionHandler
{
    string ActionCode { get; }
    void Execute(EffectExecutionContext context);
}
