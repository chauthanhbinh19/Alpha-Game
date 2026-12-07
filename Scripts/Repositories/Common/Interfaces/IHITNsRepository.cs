using System.Threading.Tasks;

public interface IHITNsRepository
{
    Task<HITNs> GetHITNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HITNs>> InsertHITNAsync(HITNs hitn);
    Task<DatabaseResponseResultDTO<HITNs>> UpdateHITNAsync(HITNs hitn);
}