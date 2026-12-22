using System;
using System.Collections.Generic;
using UnityEngine;

public class ActiveSkillExecutor
{
    private readonly ICombatBoardProvider _boardProvider;
    private readonly Action<CardBase, CardBase, string, string> _triggerPassive;

    public ActiveSkillExecutor(ICombatBoardProvider boardProvider, Action<CardBase, CardBase, string, string> triggerPassive)
    {
        _boardProvider = boardProvider ?? throw new ArgumentNullException(nameof(boardProvider));
        _triggerPassive = triggerPassive ?? throw new ArgumentNullException(nameof(triggerPassive));
    }

    public bool Execute(CardBase caster, GridCell casterCell, GridCell castTargetCell, Skills skill)
    {
        if (caster == null || casterCell == null || skill == null || skill.Effects == null || skill.Effects.Count == 0)
        {
            Debug.LogWarning("[CombatEngagementEngine] Cannot execute an active skill without a caster, cell, and effects.");
            return false;
        }

        if (!string.IsNullOrWhiteSpace(skill.SkillType)
            && !string.Equals(skill.SkillType, "ACTIVE", StringComparison.OrdinalIgnoreCase))
        {
            Debug.LogWarning($"[CombatEngagementEngine] Skill {skill.Name} is not active and cannot be manually executed.");
            return false;
        }

        bool previousSkillAttackState = caster.isSkillAttack;
        bool hasTriggeredDamageOutcome = false;
        caster.isSkillAttack = true;

        try
        {
            foreach (Effects effect in skill.Effects)
            {
                if (effect == null || !SkillTargetValidator.MatchesActiveSkillPhase(effect.TriggerPhase)) continue;

                List<CardBase> targets = _boardProvider.GetAffectedTargets(
                    effect.Target != null ? effect.Target.Id : null,
                    casterCell,
                    castTargetCell,
                    skill.Pattern);

                if (targets.Count > 0 && string.Equals(
                    effect.EffectAction != null ? effect.EffectAction.ActionCode : null,
                    AppConstants.EffectAction.DAMAGE,
                    StringComparison.OrdinalIgnoreCase))
                {
                    hasTriggeredDamageOutcome = true;
                }

                foreach (CardBase target in targets)
                {
                    if (!SkillTargetValidator.IsValidTarget(skill, caster, target)) continue;
                    CombatEffectProcessor.ApplyEffects(new List<Effects> { effect }, caster, target);
                }
            }

            if (!hasTriggeredDamageOutcome)
            {
                CardBase fallbackTarget = castTargetCell != null ? castTargetCell.OccupiedCard : null;
                _triggerPassive(caster, fallbackTarget, "MAIN", AppConstants.TriggerCondition.ON_ATTACK);
            }
        }
        finally
        {
            caster.isSkillAttack = previousSkillAttackState;
        }

        Debug.Log($"[Active Skill] {caster.Name} used {skill.Name}.");
        return true;
    }
}
