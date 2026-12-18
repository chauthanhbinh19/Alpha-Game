using System.ComponentModel.DataAnnotations;
public class RealmPathUpdateDTO : RealmPathCreateDTO
{
    [Range(1, uint.MaxValue, ErrorMessage = "Id phải lớn hơn 0.")]
    public uint Id { get; set; }
}