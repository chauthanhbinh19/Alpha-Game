using System.Threading.Tasks;

public interface IHITNsService
{
    Task<HITNs> GetHITNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHITNAsync(HITNCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHITNAsync(HITNUpdateDTO dto);
}