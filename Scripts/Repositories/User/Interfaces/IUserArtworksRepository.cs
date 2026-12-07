using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserArtworksRepository
{
    Task<List<Artworks>> GetUserArtworksAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserArtworksCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Artworks>> InsertOrUpdateUserArtworkAsync(string userId, Artworks artwork);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Artworks>>> InsertOrUpdateUserArtworksBatchAsync(string userId, List<Artworks> artworks);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkLevelAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkStarAsync(string userId, Artworks artwork);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkQuantityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtworkAffinityAsync(string userId, Artworks artwork, List<RecipeItemDetailDTO> totalDeductions);
    Task<Artworks> GetUserArtworkByIdAsync(string userId, string Id);
    Task<Artworks> SumPowerUserArtworksAsync(string userId);
}
