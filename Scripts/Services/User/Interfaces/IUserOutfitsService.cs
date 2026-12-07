using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserOutfitsService
{
    Task<List<Outfits>> GetUserOutfitsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserOutfitsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserOutfitAsync(string userId, Outfits outfit);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserOutfitsBatchAsync(string userId, List<Outfits> outfits);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitLevelAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitStarAsync(string userId, Outfits outfit);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitQuantityAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserOutfitAffinityAsync(string userId, Outfits outfit, List<RecipeItemDetailDTO> totalDeductions);
    Task<Outfits> GetUserOutfitByIdAsync(string userId, string Id);
    Task<Outfits> SumPowerUserOutfitsAsync(string userId);
}