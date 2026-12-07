using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserSymbolsRepository
{
    Task<List<Symbols>> GetUserSymbolsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserSymbolsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Symbols>> InsertOrUpdateUserSymbolAsync(string userId, Symbols symbol);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Symbols>>> InsertOrUpdateUserSymbolsBatchAsync(string userId, List<Symbols> symbols);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolLevelAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolStarAsync(string userId, Symbols symbol);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolQuantityAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSymbolAffinityAsync(string userId, Symbols symbol, List<RecipeItemDetailDTO> totalDeductions);
    Task<Symbols> GetUserSymbolByIdAsync(string userId, string Id);
    Task<Symbols> SumPowerUserSymbolsAsync(string userId);
}