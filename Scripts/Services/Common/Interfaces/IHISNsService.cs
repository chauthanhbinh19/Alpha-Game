using System.Threading.Tasks;

public interface IHISNsService
{
    Task<HISNs> GetHISNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHISNAsync(HISNCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHISNAsync(HISNUpdateDTO dto);
}