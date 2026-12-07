using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserPlantsRepository
{
    Task<List<Plants>> GetUserPlantsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserPlantsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Plants>> InsertOrUpdateUserPlantAsync(string userId, Plants plant);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Plants>>> InsertOrUpdateUserPlantsBatchAsync(string userId, List<Plants> plants);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantLevelAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantStarAsync(string userId, Plants plant);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantQuantityAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPlantAffinityAsync(string userId, Plants plant, List<RecipeItemDetailDTO> totalDeductions);
    Task<Plants> GetUserPlantByIdAsync(string userId, string Id);
    Task<Plants> SumPowerUserPlantsAsync(string userId);
}