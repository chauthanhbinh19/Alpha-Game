using System.Threading.Tasks;

public interface IHIINsService
{
    Task<HIINs> GetHIINByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHIINAsync(HIINCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHIINAsync(HIINUpdateDTO dto);
}