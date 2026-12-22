using System.Collections.Generic;

public class TurnEffectTicker : ITurnEffectTicker
{
    public void TickStartOfTurn(CardBase unit)
    {
        if (unit == null || !unit.IsAlive) return;

        TickList(unit.HostileEffects, unit);
        TickList(unit.FriendlyEffects, unit);
    }

    public void TickEndOfTurn(CardBase unit)
    {
        if (unit == null) return;

        DecrementAndCleanup(unit.HostileEffects, unit);
        DecrementAndCleanup(unit.FriendlyEffects, unit);
    }

    private static void TickList(List<RuntimeEffectInstance> list, CardBase target)
    {
        if (list == null || list.Count == 0) return;

        for (int i = list.Count - 1; i >= 0; i--)
        {
            RuntimeEffectInstance instance = list[i];
            if (instance == null || !instance.IsActive) continue;

            CombatEffectProcessor.TickPeriodicEffect(instance, target);
        }
    }

    private static void DecrementAndCleanup(List<RuntimeEffectInstance> list, CardBase target)
    {
        if (list == null || list.Count == 0) return;

        for (int i = list.Count - 1; i >= 0; i--)
        {
            RuntimeEffectInstance instance = list[i];
            if (instance == null)
            {
                list.RemoveAt(i);
                continue;
            }

            instance.RemainingDuration--;
            if (instance.RemainingDuration <= 0)
            {
                instance.IsActive = false;
                CombatEffectProcessor.RevertExpiredEffect(target, instance.SourceEffect);
                list.RemoveAt(i);
            }
        }
    }
}
