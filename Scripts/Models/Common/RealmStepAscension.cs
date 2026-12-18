public class RealmStepAscension
{
    public uint Id { get; set; }
    public uint RealmStepId { get; set; }
    public uint RealmAscensionId { get; set; }
    public ushort OrderIndex { get; set; }
    public double StatMultiplier { get; set; } = 1;
    public double ExpMultiplier { get; set; } = 1;
}