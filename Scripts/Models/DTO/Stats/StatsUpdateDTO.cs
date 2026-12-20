using System.ComponentModel.DataAnnotations;

public class StatsUpdateDTO : StatsBaseDTO
{
    [Required]
    [StringLength(36)]
    public string Id { get; set; }

    public bool IsActive { get; set; } = true;
}
