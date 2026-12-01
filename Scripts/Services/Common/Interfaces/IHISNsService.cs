using System.Threading.Tasks;

public interface IHISNsService
{
    Task<HISNs> GetHISNByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHISNAsync(HISNCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHISNAsync(HISNUpdateDTO dto);
}