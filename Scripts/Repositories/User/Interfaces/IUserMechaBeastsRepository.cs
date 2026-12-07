using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserMechaBeastsRepository
{
    Task<List<MechaBeasts>> GetUserMechaBeastsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserMechaBeastsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<MechaBeasts>> InsertOrUpdateUserMechaBeastAsync(string userId, MechaBeasts mechaBeast);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<MechaBeasts>>> InsertOrUpdateUserMechaBeastsBatchAsync(string userId, List<MechaBeasts> mechaBeasts);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastLevelAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastStarAsync(string userId, MechaBeasts mechaBeast);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastQuantityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMechaBeastAffinityAsync(string userId, MechaBeasts mechaBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<MechaBeasts> GetUserMechaBeastByIdAsync(string userId, string Id);
    Task<MechaBeasts> SumPowerUserMechaBeastsAsync(string userId);
}