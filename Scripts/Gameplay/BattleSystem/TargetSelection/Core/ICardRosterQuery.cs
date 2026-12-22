using System.Collections.Generic;

public interface ICardRosterQuery
{
    IReadOnlyList<CardBase> GetAllCards();
}
