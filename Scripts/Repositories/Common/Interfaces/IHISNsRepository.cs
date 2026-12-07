using System.Threading.Tasks;

public interface IHISNsRepository
{
    Task<HISNs> GetHISNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HISNs>> InsertHISNAsync(HISNs hisn);
    Task<DatabaseResponseResultDTO<HISNs>> UpdateHISNAsync(HISNs hisn);
}