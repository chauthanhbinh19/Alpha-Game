using System;

public static class SkillTargetValidator
{
    public static bool MatchesActiveSkillPhase(string phase)
    {
        return string.IsNullOrWhiteSpace(phase)
            || string.Equals(phase, "MAIN", StringComparison.OrdinalIgnoreCase);
    }

    public static bool IsValidTarget(Skills skill, CardBase caster, CardBase target)
    {
        if (skill == null || caster == null || target == null) return false;

        string subtype = skill.SkillSubType != null ? skill.SkillSubType.SubTypeCode : null;
        if (string.Equals(subtype, AppConstants.SkillType.DAMAGE, StringComparison.OrdinalIgnoreCase)
            || string.Equals(subtype, AppConstants.SkillType.DEBUFF, StringComparison.OrdinalIgnoreCase)
            || string.Equals(subtype, AppConstants.SkillType.CONTROL, StringComparison.OrdinalIgnoreCase))
        {
            return caster.Team != target.Team;
        }

        if (string.Equals(subtype, AppConstants.SkillType.HEAL, StringComparison.OrdinalIgnoreCase)
            || string.Equals(subtype, AppConstants.SkillType.BUFF, StringComparison.OrdinalIgnoreCase)
            || string.Equals(subtype, AppConstants.SkillType.CLEANSE, StringComparison.OrdinalIgnoreCase))
        {
            return caster.Team == target.Team;
        }

        return true;
    }
}
