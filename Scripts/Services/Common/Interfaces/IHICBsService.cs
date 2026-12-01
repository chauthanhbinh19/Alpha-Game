using System.Threading.Tasks;

public interface IHICBsService
{
    Task<HICBs> GetHICBByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHICBAsync(HICBCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHICBAsync(HICBUpdateDTO dto);
}