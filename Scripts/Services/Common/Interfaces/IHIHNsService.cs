using System.Threading.Tasks;

public interface IHIHNsService
{
    Task<HIHNs> GetHIHNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHIHNAsync(HIHNCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHIHNAsync(HIHNUpdateDTO dto);
}