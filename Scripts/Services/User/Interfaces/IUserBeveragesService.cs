using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBeveragesService
{
    Task<List<Beverages>> GetUserBeveragesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserBeveragesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeverageAsync(string userId, Beverages beverage);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeveragesBatchAsync(string userId, List<Beverages> beverages);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageLevelAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageStarAsync(string userId, Beverages beverage);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageQuantityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageAffinityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions);
    Task<Beverages> GetUserBeverageByIdAsync(string userId, string Id);
    Task<Beverages> SumPowerUserBeveragesAsync(string userId);
}