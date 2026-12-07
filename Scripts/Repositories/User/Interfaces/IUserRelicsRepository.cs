using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserRelicsRepository
{
    Task<List<Relics>> GetUserRelicsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserRelicsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Relics>> InsertOrUpdateUserRelicAsync(string userId, Relics relic);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Relics>>> InsertOrUpdateUserRelicsBatchAsync(string userId, List<Relics> relics);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicLevelAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicStarAsync(string userId, Relics relic);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicQuantityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicAffinityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions);
    Task<Relics> GetUserRelicByIdAsync(string userId, string Id);
    Task<Relics> SumPowerUserRelicsAsync(string userId);
}