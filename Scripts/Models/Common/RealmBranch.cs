public class RealmBranch
{
    public uint Id { get; set; }
    public string CodeName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public ushort OrderIndex { get; set; }
    public double StatMultiplier { get; set; } = 1;
    public double ExpMultiplier { get; set; } = 1;
    public string Description { get; set; }
    public bool IsActive { get; set; } = true;
}