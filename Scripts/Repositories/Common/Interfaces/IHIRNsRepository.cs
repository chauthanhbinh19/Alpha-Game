using System.Threading.Tasks;

public interface IHIRNsRepository
{
    Task<HIRNs> GetHIRNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HIRNs>> InsertHIRNAsync(HIRNs hirn);
    Task<DatabaseResponseResultDTO<HIRNs>> UpdateHIRNAsync(HIRNs hirn);
}