using System.Threading.Tasks;

public interface IHICAsRepository
{
    Task<HICAs> GetHICAByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HICAs>> InsertHICAAsync(HICAs hica);
    Task<DatabaseResponseResultDTO<HICAs>> UpdateHICAAsync(HICAs hica);
}