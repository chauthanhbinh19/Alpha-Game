using System.Threading.Tasks;

public interface IAnimesRepository
{
    Task<Animes> GetAnimeByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Animes>> InsertAnimeAsync(Animes anime);
    Task<DatabaseResponseResultDTO<Animes>> UpdateAnimeAsync(Animes anime);
}