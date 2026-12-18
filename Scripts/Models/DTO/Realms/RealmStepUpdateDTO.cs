using System.ComponentModel.DataAnnotations;
public class RealmStepUpdateDTO : RealmStepCreateDTO
{
    [Range(1, uint.MaxValue, ErrorMessage = "Id phải lớn hơn 0.")]
    public uint Id { get; set; }
}