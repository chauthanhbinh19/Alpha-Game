using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardLivesRepository
{
    Task<List<CardLives>> GetUserCardLivesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserCardLivesCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<CardLives>> InsertOrUpdateUserCardLifeAsync(string userId, CardLives cardLife);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardLives>>> InsertOrUpdateUserCardLivesBatchAsync(string userId, List<CardLives> cardLives);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeLevelAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeStarAsync(string userId, CardLives cardLife);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeQuantityAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeAffinityAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardLives> GetUserCardLifeByIdAsync(string userId, string Id);
    Task<CardLives> SumPowerUserCardLivesAsync(string userId);
}