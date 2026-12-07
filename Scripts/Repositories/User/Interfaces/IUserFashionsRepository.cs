using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserFashionsRepository
{
    Task<List<Fashions>> GetUserFashionsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserFashionsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Fashions>> InsertOrUpdateUserFashionAsync(string userId, Fashions fashion);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Fashions>>> InsertOrUpdateUserFashionsBatchAsync(string userId, List<Fashions> fashions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionLevelAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionStarAsync(string userId, Fashions fashion);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionQuantityAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserFashionAffinityAsync(string userId, Fashions fashion, List<RecipeItemDetailDTO> totalDeductions);
    Task<Fashions> GetUserFashionByIdAsync(string userId, string Id);
    Task<Fashions> SumPowerUserFashionsAsync(string userId);
}