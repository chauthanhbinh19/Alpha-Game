
using System.ComponentModel.DataAnnotations;

public class CollaborationEquipmentUpdateDTO
{
    [Required]
    [StringLength(100)]
    public string Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; }

    [Required]
    [StringLength(500)]
    public string Image { get; set; }

    [Required]
    [StringLength(500)]
    public string Rare { get; set; }

    [Range(0, double.MaxValue)]
    public double Quality { get; set; }

    [StringLength(2000)]
    public string Description { get; set; }

    [Required]
    public CollaborationEquipmentStatsDTO Stats { get; set; } = new();
}
