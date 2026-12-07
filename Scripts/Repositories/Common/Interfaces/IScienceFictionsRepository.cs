using System.Threading.Tasks;

public interface IScienceFictionsRepository
{
    Task<ScienceFictions> GetScienceFictionByIdAsync(string id);
    Task<DatabaseResponseResultDTO<ScienceFictions>> InsertScienceFictionAsync(ScienceFictions scienceFiction);
    Task<DatabaseResponseResultDTO<ScienceFictions>> UpdateScienceFictionAsync(ScienceFictions scienceFiction);
}