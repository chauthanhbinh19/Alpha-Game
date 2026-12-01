using System.ComponentModel.DataAnnotations;

public class PrimordialImprintCreateDTO
{
    [Required]
    [StringLength(100)]
    public string Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; }

    [Range(0, double.MaxValue)]
    public double BaseMultiplier { get; set; }

    [Range(0, int.MaxValue)]
    public int MaxLevel { get; set; }
}