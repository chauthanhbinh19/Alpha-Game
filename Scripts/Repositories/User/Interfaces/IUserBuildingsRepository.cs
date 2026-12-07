using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBuildingsRepository
{
    Task<List<Buildings>> GetUserBuildingsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserBuildingsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Buildings>> InsertOrUpdateUserBuildingAsync(string userId, Buildings building);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Buildings>>> InsertOrUpdateUserBuildingsBatchAsync(string userId, List<Buildings> buildings);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingLevelAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingStarAsync(string userId, Buildings building);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingQuantityAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBuildingAffinityAsync(string userId, Buildings building, List<RecipeItemDetailDTO> totalDeductions);
    Task<Buildings> GetUserBuildingByIdAsync(string userId, string Id);
    Task<Buildings> SumPowerUserBuildingsAsync(string userId);
}