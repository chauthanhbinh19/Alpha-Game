using System.ComponentModel.DataAnnotations;

public class ClassCreateDTO
{
    [StringLength(36)]
    public string Id { get; set; }

    [Required, StringLength(100)]
    public string SubType { get; set; }

    [Required, StringLength(255)]
    public string SubImage { get; set; }

    [Required, StringLength(100)]
    public string MainType { get; set; }

    [Required, StringLength(255)]
    public string MainImage { get; set; }

    // Giá trị mặc định khớp với DEFAULT trong bảng classes
    [Range(0, int.MaxValue)]
    public int MovementRange { get; set; } = 2;

    [Range(0, int.MaxValue)]
    public int MovementPoint { get; set; } = 4;

    [Range(0, int.MaxValue)]
    public int AttackRange { get; set; } = 1;

    [Required, RegularExpression("^(RHOMBUS|SQUARE|LINE|CROSS)$")]
    public string AttackShape { get; set; } = "RHOMBUS";

    public string Description { get; set; }
}