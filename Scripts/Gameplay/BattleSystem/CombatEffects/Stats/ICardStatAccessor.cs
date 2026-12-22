public interface ICardStatAccessor
{
    bool HasStat(string propertyCode);
    double GetBase(CardBase card, string propertyCode);
    double GetCurrent(CardBase card, string propertyCode);
    void SetCurrent(CardBase card, string propertyCode, double value, CardBase source = null);
}
