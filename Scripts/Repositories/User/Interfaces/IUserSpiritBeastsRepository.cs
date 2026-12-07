using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserSpiritBeastsRepository
{
    Task<List<SpiritBeasts>> GetUserSpiritBeastsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserSpiritBeastsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<SpiritBeasts>> InsertOrUpdateUserSpiritBeastAsync(string userId, SpiritBeasts spiritBeast);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<SpiritBeasts>>> InsertOrUpdateUserSpiritBeastsBatchAsync(string userId, List<SpiritBeasts> spiritBeasts);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastLevelAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastStarAsync(string userId, SpiritBeasts spiritBeast);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastQuantityAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritBeastAffinityAsync(string userId, SpiritBeasts spiritBeast, List<RecipeItemDetailDTO> totalDeductions);
    Task<SpiritBeasts> GetUserSpiritBeastByIdAsync(string userId, string Id);
    Task<SpiritBeasts> SumPowerUserSpiritBeastsAsync(string userId);
}