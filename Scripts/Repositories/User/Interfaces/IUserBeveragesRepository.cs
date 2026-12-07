using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBeveragesRepository
{
    Task<List<Beverages>> GetUserBeveragesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserBeveragesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Beverages>> InsertOrUpdateUserBeverageAsync(string userId, Beverages beverage);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Beverages>>> InsertOrUpdateUserBeveragesBatchAsync(string userId, List<Beverages> beverages);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageLevelAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageStarAsync(string userId, Beverages beverage);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageQuantityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageAffinityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<Beverages> GetUserBeverageByIdAsync(string userId, string Id);
    Task<Beverages> SumPowerUserBeveragesAsync(string userId);
}