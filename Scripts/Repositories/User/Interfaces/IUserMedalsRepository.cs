using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserMedalsRepository
{
    Task<List<Medals>> GetUserMedalsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserMedalsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Medals>> InsertOrUpdateUserMedalAsync(string userId, Medals medal);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Medals>>> InsertOrUpdateUserMedalsBatchAsync(string userId, List<Medals> medals);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalLevelAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalStarAsync(string userId, Medals medal);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalQuantityAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMedalAffinityAsync(string userId, Medals medal, List<RecipeItemDetailDTO> totalDeductions);
    Task<Medals> GetUserMedalByIdAsync(string userId, string Id);
    Task<Medals> SumPowerUserMedalsAsync(string userId);

}