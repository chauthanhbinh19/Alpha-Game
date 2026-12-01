using System.Threading.Tasks;

public interface IHIRNsService
{
    Task<HIRNs> GetHIRNByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHIRNAsync(HIRNCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHIRNAsync(HIRNUpdateDTO dto);
}