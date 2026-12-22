public interface ICombatEventDispatcher
{
    void DispatchAttackOutcome(CardBase attacker, CardBase target, DamageCalculator.AttackOutcome outcome, string phase);
    void DispatchHealOutcome(CardBase caster, CardBase target, string phase);
}
