using System.Collections.Generic;

public class UnityCombatBoardProvider : ICombatBoardProvider
{
    public GridCell GetCellOfCard(CardBase card)
    {
        return GridManager.Instance != null ? GridManager.Instance.GetCellOfCard(card) : null;
    }

    public List<CardBase> GetAffectedTargets(string targetId, GridCell ownerCell, GridCell secondaryCell, object pattern)
    {
        return CombatTargetSelector.GetAffectedTargets(
            targetId,
            ownerCell,
            secondaryCell,
            pattern as Patterns); // Giữ tương thích kiểu pattern của CombatTargetSelector
    }
}
