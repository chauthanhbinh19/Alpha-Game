using System.Collections.Generic;

public interface ICombatBoardProvider
{
    GridCell GetCellOfCard(CardBase card);
    List<CardBase> GetAffectedTargets(string targetId, GridCell ownerCell, GridCell secondaryCell, object pattern);
}
