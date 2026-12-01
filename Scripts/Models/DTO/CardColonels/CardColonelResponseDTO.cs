public class CardColonelResponseDTO
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }
    public string Rare { get; set; }
    public double Quality { get; set; }
    public string Description { get; set; }
    
    public CardColonelStatsDTO Stats { get; set; } = new();
}
