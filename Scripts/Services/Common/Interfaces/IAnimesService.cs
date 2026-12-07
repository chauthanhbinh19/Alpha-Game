using System.Threading.Tasks;

public interface IAnimesService
{
    Task<Animes> GetAnimeByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertAnimeAsync(AnimeCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateAnimeAsync(AnimeUpdateDTO dto);
}