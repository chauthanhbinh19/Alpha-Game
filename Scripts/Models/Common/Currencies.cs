public class Currencies: FullAuditedEntity
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string CodeName { get; set; } = "";
    public string AvailabilityType { get; set; } = "";
    public string Image { get; set; }
    public double Quantity { get; set; }
    public Currencies()
    {
        
    }
}