using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserRunesService
{
    Task<List<Runes>> GetUserRunesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserRunesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRuneAsync(string userId, Runes rune);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRunesBatchAsync(string userId, List<Runes> runes);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneLevelAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneStarAsync(string userId, Runes rune);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneQuantityAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneAffinityAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions);
    Task<Runes> GetUserRuneByIdAsync(string userId, string Id);
    Task<Runes> SumPowerUserRunesAsync(string userId);
}