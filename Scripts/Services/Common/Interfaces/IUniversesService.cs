using System.Threading.Tasks;

public interface IUniversesService
{
    Task<Universes> GetUniverseByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertUniverseAsync(UniverseCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateUniverseAsync(UniverseUpdateDTO dto);
}