using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserPuppetsRepository
{
    Task<List<Puppets>> GetUserPuppetsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserPuppetsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Puppets>> InsertOrUpdateUserPuppetAsync(string userId, Puppets puppet);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Puppets>>> InsertOrUpdateUserPuppetsBatchAsync(string userId, List<Puppets> puppets);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetLevelAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetStarAsync(string userId, Puppets puppet);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetQuantityAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserPuppetAffinityAsync(string userId, Puppets puppet, List<RecipeItemDetailDTO> totalDeductions);
    Task<Puppets> GetUserPuppetByIdAsync(string userId, string Id);
    Task<Puppets> SumPowerUserPuppetsAsync(string userId);
}