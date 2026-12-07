using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserFurnituresService
{
    Task<List<Furnitures>> GetUserFurnituresAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserFurnituresCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFurnitureAsync(string userId, Furnitures furniture);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFurnituresBatchAsync(string userId, List<Furnitures> furnitures);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureLevelAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureStarAsync(string userId, Furnitures furniture);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureQuantityAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFurnitureAffinityAsync(string userId, Furnitures furniture, List<RecipeItemDetailDTO> totalDeductions);
    Task<Furnitures> GetUserFurnitureByIdAsync(string userId, string Id);
    Task<Furnitures> SumPowerUserFurnituresAsync(string userId);
}