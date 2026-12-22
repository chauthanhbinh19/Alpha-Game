public interface IBattleResultEvaluator
{
    bool TryEvaluateResult(BattleRoster roster, out BattleState resultState);
}
