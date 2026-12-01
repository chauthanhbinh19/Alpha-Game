using System.Threading.Tasks;

public interface IHITNsService
{
    Task<HITNs> GetHITNByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHITNAsync(HITNCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHITNAsync(HITNUpdateDTO dto);
}