using System.Threading.Tasks;

public interface ISSWNsService
{
    Task<SSWNs> GetSSWNByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertSSWNAsync(SSWNCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateSSWNAsync(SSWNUpdateDTO dto);
}