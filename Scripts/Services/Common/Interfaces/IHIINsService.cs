using System.Threading.Tasks;

public interface IHIINsService
{
    Task<HIINs> GetHIINByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHIINAsync(HIINCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHIINAsync(HIINUpdateDTO dto);
}