using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserBooksRepository
{
    Task<List<Books>> GetUserBooksAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<Books>> GetUserBooksTeamAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserBooksTypesTeamAsync(string userId, string teamId);
    Task<int> GetUserBooksCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Books>> InsertOrUpdateUserBookAsync(string userId, Books book);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Books>>> InsertOrUpdateUserBooksBatchAsync(string userId, List<Books> books);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBookLevelAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBookStarAsync(string userId, Books book);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBookQuantityAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserBookAffinityAsync(string userId, Books book, List<RecipeItemDetailDTO> totalDeductions);
    Task<bool> UpdateTeamUserBookAsync(string userId, string team_id, string position, string book_id);
    Task<Books> GetUserBookByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
    Task<Books> SumPowerUserBooksAsync(string userId);
}