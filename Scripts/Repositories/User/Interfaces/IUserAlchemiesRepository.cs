using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserAlchemiesRepository
{
    Task<List<Alchemies>> GetUserAlchemiesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserAlchemiesCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Alchemies>> InsertOrUpdateUserAlchemyAsync(string userId, Alchemies alchemy);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Alchemies>>> InsertOrUpdateUserAlchemiesBatchAsync(string userId, List<Alchemies> alchemies);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyLevelAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyStarAsync(string userId, Alchemies alchemy);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyQuantityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyAffinityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions);
    Task<Alchemies> GetUserAlchemyByIdAsync(string userId, string Id);
    Task<Alchemies> SumPowerUserAlchemiesAsync(string userId);
}
