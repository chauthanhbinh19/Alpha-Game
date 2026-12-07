using System.Threading.Tasks;

public interface IHIHNsRepository
{
    Task<HIHNs> GetHIHNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HIHNs>> InsertHIHNAsync(HIHNs hihn);
    Task<DatabaseResponseResultDTO<HIHNs>> UpdateHIHNAsync(HIHNs hihn);
}