public class BeverageResponseDTO
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Image { get; set; }
    public string Rare { get; set; }
    public double Quality { get; set; }
    public string Description { get; set; }
    
    public BeverageStatsDTO Stats { get; set; } = new();
}
