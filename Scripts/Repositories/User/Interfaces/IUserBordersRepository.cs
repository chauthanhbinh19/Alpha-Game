using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBordersRepository
{
    Task<List<Borders>> GetUserBordersAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserBordersCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Borders>> InsertOrUpdateUserBorderAsync(string userId, Borders border);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Borders>>> InsertOrUpdateUserBordersBatchAsync(string userId, List<Borders> borders);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderLevelAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderStarAsync(string userId, Borders border);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderQuantityAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderAffinityAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions);
    Task<Borders> GetUserBorderByUsedAsync(string userId);
    Task<Borders> GetUserBorderByIdAsync(string userId, string Id);
    Task UpdateIsUsedUserBorderAsync(string borderId, string userId, bool is_used);
    Task<Borders> SumPowerUserBordersAsync(string userId);
}