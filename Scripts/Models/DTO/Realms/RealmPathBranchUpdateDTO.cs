using System.ComponentModel.DataAnnotations;
public class RealmPathBranchUpdateDTO : RealmPathBranchCreateDTO
{
    [Range(1, uint.MaxValue, ErrorMessage = "Id phải lớn hơn 0.")]
    public uint Id { get; set; }
}