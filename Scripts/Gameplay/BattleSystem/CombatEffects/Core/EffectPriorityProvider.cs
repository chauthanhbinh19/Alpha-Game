using System.Collections.Generic;

public static class EffectPriorityProvider
{
    private static readonly Dictionary<string, int> Priorities = new()
    {
        { AppConstants.EffectAction.IMMUNITY,     1 },
        { AppConstants.EffectAction.BREAK,        2 },
        { AppConstants.EffectAction.REMOVE,       3 },
        { AppConstants.EffectAction.EXTEND,       4 },
        { AppConstants.EffectAction.SHORTEN,      5 },
        { AppConstants.EffectAction.LOCK,         6 },
        { AppConstants.EffectAction.PREVENT,      7 },
        { AppConstants.EffectAction.COPY,         8 },
        { AppConstants.EffectAction.STEAL,        9 },
        { AppConstants.EffectAction.TRANSFER,     10 },
        { AppConstants.EffectAction.CONVERT,      11 },
        { AppConstants.EffectAction.REFLECT,      12 },
        { AppConstants.EffectAction.REVERSE,      13 },
        { AppConstants.EffectAction.SET,          14 },
        { AppConstants.EffectAction.INCREASE,     15 },
        { AppConstants.EffectAction.DECREASE,     16 },
        { AppConstants.EffectAction.RESTORE,      17 },
        { AppConstants.EffectAction.DAMAGE,       18 },
        { AppConstants.EffectAction.HEAL,         19 },
        { AppConstants.EffectAction.APPLY,        20 },
        { AppConstants.EffectAction.LIMIT_ACTION, 21 }
    };

    public static int GetPriority(string actionCode)
    {
        if (string.IsNullOrEmpty(actionCode)) return 99;
        return Priorities.TryGetValue(actionCode, out int priority) ? priority : 50;
    }
}
