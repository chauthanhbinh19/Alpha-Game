using System.Threading.Tasks;

public interface IHIINsRepository
{
    Task<HIINs> GetHIINByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HIINs>> InsertHIINAsync(HIINs hiin);
    Task<DatabaseResponseResultDTO<HIINs>> UpdateHIINAsync(HIINs hiin);
}