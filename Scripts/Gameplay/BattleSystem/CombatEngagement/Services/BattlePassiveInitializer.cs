using System;
using System.Collections.Generic;

public class BattlePassiveInitializer
{
    public void Initialize(IEnumerable<CardBase> cards)
    {
        if (cards == null) return;

        foreach (CardBase card in cards)
        {
            if (card == null) continue;

            card.ActiveSkillEffects ??= new List<Effects>();
            card.PassiveEffects ??= new List<Effects>();

            if (card.Skills == null) continue;
            foreach (Skills skill in card.Skills)
            {
                if (skill == null || skill.Effects == null) continue;

                if (string.Equals(skill.SkillType, "ACTIVE", StringComparison.OrdinalIgnoreCase))
                    AddUniqueEffects(card.ActiveSkillEffects, skill.Effects);
                else if (string.Equals(skill.SkillType, "PASSIVE", StringComparison.OrdinalIgnoreCase))
                    AddUniqueEffects(card.PassiveEffects, skill.Effects);
            }
        }
    }

    private static void AddUniqueEffects(List<Effects> destination, IEnumerable<Effects> effects)
    {
        foreach (Effects effect in effects)
        {
            if (effect == null || destination.Contains(effect)) continue;
            if (!string.IsNullOrEmpty(effect.Id)
                && destination.Exists(existing => existing != null && existing.Id == effect.Id))
            {
                continue;
            }

            destination.Add(effect);
        }
    }
}
