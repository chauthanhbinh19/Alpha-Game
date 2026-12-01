using System.Threading.Tasks;

public interface IHICAsService
{
    Task<HICAs> GetHICAByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHICAAsync(HICACreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHICAAsync(HICAUpdateDTO dto);
}