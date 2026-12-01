using System.Threading.Tasks;

public interface IHIENsService
{
    Task<HIENs> GetHIENByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHIENAsync(HIENCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHIENAsync(HIENUpdateDTO dto);
}