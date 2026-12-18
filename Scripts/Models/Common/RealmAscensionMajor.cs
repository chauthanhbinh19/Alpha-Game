public class RealmAscensionMajor
{
    public uint Id { get; set; }
    public uint RealmAscensionId { get; set; }
    public uint RealmMajorId { get; set; }
    public ushort OrderIndex { get; set; }
    public double StatMultiplier { get; set; } = 1;
    public double ExpMultiplier { get; set; } = 1;
}