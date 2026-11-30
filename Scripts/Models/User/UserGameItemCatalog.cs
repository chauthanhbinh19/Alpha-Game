public class UserGameItemCatalog : BaseEntity
{
    public string UserId { get; set; }
    public string ObjectId { get; set; }
    public string ObjectType { get; set; }
    public string ObjectName { get; set; }
    public string ObjectImage { get; set; }
    public double Quality { get; set; }
    public double Quantity { get; set; }
}