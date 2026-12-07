using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserTitlesRepository
{
    Task<List<Titles>> GetUserTitlesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserTitlesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Titles>> InsertOrUpdateUserTitleAsync(string userId, Titles title);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Titles>>> InsertOrUpdateUserTitlesBatchAsync(string userId, List<Titles> titles);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleLevelAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleStarAsync(string userId, Titles title);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleQuantityAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleAffinityAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions);
    Task<Titles> GetUserTitleByIdAsync(string userId, string Id);
    Task<Titles> SumPowerUserTitlesAsync(string userId);
}