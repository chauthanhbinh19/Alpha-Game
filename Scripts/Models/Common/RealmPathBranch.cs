public class RealmPathBranch
{
    public uint Id { get; set; }
    public uint RealmPathId { get; set; }
    public uint RealmBranchId { get; set; }
    public ushort OrderIndex { get; set; }
    public double StatMultiplier { get; set; } = 1;
    public double ExpMultiplier { get; set; } = 1;
}