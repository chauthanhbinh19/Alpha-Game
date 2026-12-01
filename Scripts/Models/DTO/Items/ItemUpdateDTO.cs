using System.ComponentModel.DataAnnotations;

public class ItemUpdateDTO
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

    [Required]
    [StringLength(500)]
    public string Type { get; set; }

    [Range(0, double.MaxValue)]
    public double Price { get; set; }

    [StringLength(2000)]
    public string Description { get; set; }

    [Range(0, double.MaxValue)]
    public double Quantity { get; set; }
    public ItemUpdateDTO()
    {

    }
}
