using System.Threading.Tasks;

public interface IHIHNsService
{
    Task<HIHNs> GetHIHNByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHIHNAsync(HIHNCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHIHNAsync(HIHNUpdateDTO dto);
}