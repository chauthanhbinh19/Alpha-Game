using System;

public class PassiveTriggerMatcher : IPassiveTriggerMatcher
{
    public bool MatchesPhase(string effectPhase, string currentPhase)
    {
        return string.IsNullOrWhiteSpace(effectPhase)
            || string.Equals(effectPhase, currentPhase, StringComparison.OrdinalIgnoreCase);
    }

    public bool MatchesCondition(string effectCondition, string requestedCondition)
    {
        if (string.Equals(effectCondition, requestedCondition, StringComparison.OrdinalIgnoreCase))
            return true;

        return string.Equals(requestedCondition, AppConstants.TriggerCondition.ON_TURN_START, StringComparison.OrdinalIgnoreCase)
            && string.Equals(effectCondition, "TURN_START", StringComparison.OrdinalIgnoreCase);
    }

    public bool IsBattleStartEffect(Effects effect)
    {
        return string.IsNullOrWhiteSpace(effect.TriggerCondition)
            || string.Equals(effect.TriggerCondition, AppConstants.TriggerCondition.ON_BATTLE_START, StringComparison.OrdinalIgnoreCase);
    }
}
