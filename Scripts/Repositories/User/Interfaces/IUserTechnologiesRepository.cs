using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserTechnologiesRepository
{
    Task<List<Technologies>> GetUserTechnologiesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserTechnologiesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Technologies>> InsertOrUpdateUserTechnologyAsync(string userId, Technologies technology);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Technologies>>> InsertOrUpdateUserTechnologiesBatchAsync(string userId, List<Technologies> technologies);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyLevelAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyStarAsync(string userId, Technologies technology);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyQuantityAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserTechnologyAffinityAsync(string userId, Technologies technology, List<RecipeItemDetailDTO> totalDeductions);
    Task<Technologies> GetUserTechnologyByIdAsync(string userId, string Id);
    Task<Technologies> SumPowerUserTechnologiesAsync(string userId);
}