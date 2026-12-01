using System.Threading.Tasks;

public interface IAnimesService
{
    Task<Animes> GetAnimeByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertAnimeAsync(AnimeCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateAnimeAsync(AnimeUpdateDTO dto);
}