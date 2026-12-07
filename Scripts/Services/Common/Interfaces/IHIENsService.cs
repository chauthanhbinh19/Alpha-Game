using System.Threading.Tasks;

public interface IHIENsService
{
    Task<HIENs> GetHIENByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHIENAsync(HIENCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHIENAsync(HIENUpdateDTO dto);
}