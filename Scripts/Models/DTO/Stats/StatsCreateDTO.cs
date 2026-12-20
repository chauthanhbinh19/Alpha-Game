using System.ComponentModel.DataAnnotations;

public class StatsCreateDTO : StatsBaseDTO
{
    [StringLength(36)]
    public string Id { get; set; }

    public bool IsActive { get; set; } = true;
}