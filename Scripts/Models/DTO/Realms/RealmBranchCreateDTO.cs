using System.ComponentModel.DataAnnotations;
public class RealmBranchCreateDTO
{
    [Required(ErrorMessage = "CodeName không được để trống.")]
    [StringLength(100, ErrorMessage = "CodeName tối đa 100 ký tự.")]
    public string CodeName { get; set; } = string.Empty;

    [Required(ErrorMessage = "DisplayName không được để trống.")]
    [StringLength(255, ErrorMessage = "DisplayName tối đa 255 ký tự.")]
    public string DisplayName { get; set; } = string.Empty;

    [Range(0, ushort.MaxValue, ErrorMessage = "OrderIndex phải nằm trong khoảng 0 đến 65535.")]
    public ushort OrderIndex { get; set; } = 0;

    [Range(0, double.MaxValue, ErrorMessage = "StatMultiplier không được âm.")]
    public double StatMultiplier { get; set; } = 1;

    [Range(0, double.MaxValue, ErrorMessage = "ExpMultiplier không được âm.")]
    public double ExpMultiplier { get; set; } = 1;

    public string Description { get; set; }

    public bool IsActive { get; set; } = true;
}