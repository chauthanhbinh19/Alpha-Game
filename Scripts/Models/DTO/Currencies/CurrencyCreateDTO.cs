using System.ComponentModel.DataAnnotations;

public class CurrencyCreateDTO
{
    [Required]
    [StringLength(100)]
    public string Id { get; set; }

    [Required]
    [StringLength(255)]
    public string Name { get; set; }

    [Required]
    [StringLength(255)]
    public string CodeName { get; set; }

    [Required]
    [StringLength(500)]
    public string Image { get; set; }

    public CurrencyCreateDTO()
    {

    }
}