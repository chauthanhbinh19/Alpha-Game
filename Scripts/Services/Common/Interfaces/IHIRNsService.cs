using System.Threading.Tasks;

public interface IHIRNsService
{
    Task<HIRNs> GetHIRNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHIRNAsync(HIRNCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHIRNAsync(HIRNUpdateDTO dto);
}