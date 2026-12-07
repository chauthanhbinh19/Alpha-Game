using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserForgesRepository
{
    Task<List<Forges>> GetUserForgesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserForgesCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Forges>> InsertOrUpdateUserForgeAsync(string userId, Forges forge);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Forges>>> InsertOrUpdateUserForgesBatchAsync(string userId, List<Forges> forges);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeLevelAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeStarAsync(string userId, Forges forge);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeQuantityAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserForgeAffinityAsync(string userId, Forges forge, List<RecipeItemDetailDTO> totalDeductions);
    Task<Forges> GetUserForgeByIdAsync(string userId, string Id);
    Task<Forges> SumPowerUserForgesAsync(string userId);
}