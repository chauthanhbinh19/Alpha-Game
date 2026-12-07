using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCoresService
{
    Task<List<Cores>> GetUserCoresAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserCoresCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCoreAsync(string userId, Cores core);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCoresBatchAsync(string userId, List<Cores> cores);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreLevelAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreStarAsync(string userId, Cores core);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreQuantityAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCoreAffinityAsync(string userId, Cores core, List<RecipeItemDetailDTO> totalDeductions);
    Task<Cores> GetUserCoreByIdAsync(string userId, string Id);
    Task<Cores> SumPowerUserCoresAsync(string userId);
}