using System.Threading.Tasks;

public interface IHICAsService
{
    Task<HICAs> GetHICAByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHICAAsync(HICACreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHICAAsync(HICAUpdateDTO dto);
}