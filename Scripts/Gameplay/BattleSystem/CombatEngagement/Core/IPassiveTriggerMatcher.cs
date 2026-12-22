public interface IPassiveTriggerMatcher
{
    bool MatchesPhase(string effectPhase, string currentPhase);
    bool MatchesCondition(string effectCondition, string requestedCondition);
    bool IsBattleStartEffect(Effects effect);
}
