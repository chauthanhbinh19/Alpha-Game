using System.Threading.Tasks;

public interface IUniversesRepository
{
    Task<Universes> GetUniverseByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Universes>> InsertUniverseAsync(Universes universe);
    Task<DatabaseResponseResultDTO<Universes>> UpdateUniverseAsync(Universes universe);
}