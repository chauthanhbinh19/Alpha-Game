using System.Linq;

public class EliminationResultEvaluator : IBattleResultEvaluator
{
    public bool TryEvaluateResult(BattleRoster roster, out BattleState resultState)
    {
        resultState = BattleState.InProgress;
        if (roster == null) return false;

        bool playerAlive = roster.PlayerCards.Any(c => c != null && c.IsAlive);
        bool enemyAlive = roster.EnemyCards.Any(c => c != null && c.IsAlive);

        if (!playerAlive && !enemyAlive)
        {
            resultState = BattleState.Draw;
            return true;
        }

        if (!enemyAlive)
        {
            resultState = BattleState.Victory;
            return true;
        }

        if (!playerAlive)
        {
            resultState = BattleState.Defeat;
            return true;
        }

        return false;
    }
}
