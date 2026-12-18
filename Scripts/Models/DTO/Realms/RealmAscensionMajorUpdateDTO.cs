using System.ComponentModel.DataAnnotations;
public class RealmAscensionMajorUpdateDTO : RealmAscensionMajorCreateDTO
{
    [Range(1, uint.MaxValue, ErrorMessage = "Id phải lớn hơn 0.")]
    public uint Id { get; set; }
}