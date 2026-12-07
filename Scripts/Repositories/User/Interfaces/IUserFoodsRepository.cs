using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserFoodsRepository
{
    Task<List<Foods>> GetUserFoodsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserFoodsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Foods>> InsertOrUpdateUserFoodAsync(string userId, Foods food);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Foods>>> InsertOrUpdateUserFoodsBatchAsync(string userId, List<Foods> foods);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodLevelAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodStarAsync(string userId, Foods food);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodQuantityAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFoodAffinityAsync(string userId, Foods food, List<RecipeItemDetailDTO> totalDeductions);
    Task<Foods> GetUserFoodByIdAsync(string userId, string Id);
    Task<Foods> SumPowerUserFoodsAsync(string userId);
}