using System.Threading.Tasks;

public interface IUniversesService
{
    Task<Universes> GetUniverseByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertUniverseAsync(UniverseCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateUniverseAsync(UniverseUpdateDTO dto);
}