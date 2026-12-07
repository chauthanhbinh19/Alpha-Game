using System.Threading.Tasks;

public interface ISSWNsService
{
    Task<SSWNs> GetSSWNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertSSWNAsync(SSWNCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateSSWNAsync(SSWNUpdateDTO dto);
}