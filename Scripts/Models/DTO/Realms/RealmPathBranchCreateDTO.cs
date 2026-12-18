using System.ComponentModel.DataAnnotations;
public class RealmPathBranchCreateDTO
{
    [Range(1, uint.MaxValue, ErrorMessage = "RealmPathId phải lớn hơn 0.")]
    public uint RealmPathId { get; set; }

    [Range(1, uint.MaxValue, ErrorMessage = "RealmBranchId phải lớn hơn 0.")]
    public uint RealmBranchId { get; set; }

    [Range(0, ushort.MaxValue, ErrorMessage = "OrderIndex phải nằm trong khoảng 0 đến 65535.")]
    public ushort OrderIndex { get; set; } = 0;

    [Range(0, double.MaxValue, ErrorMessage = "StatMultiplier không được âm.")]
    public double StatMultiplier { get; set; } = 1;

    [Range(0, double.MaxValue, ErrorMessage = "ExpMultiplier không được âm.")]
    public double ExpMultiplier { get; set; } = 1;
}