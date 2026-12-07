using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserArchitecturesRepository
{
    Task<List<Architectures>> GetUserArchitecturesAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserArchitecturesCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Architectures>> InsertOrUpdateUserArchitectureAsync(string userId, Architectures architecture);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Architectures>>> InsertOrUpdateUserArchitecturesBatchAsync(string userId, List<Architectures> architectures);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureLevelAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureStarAsync(string userId, Architectures architecture);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureQuantityAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArchitectureAffinityAsync(string userId, Architectures architecture, List<RecipeItemDetailDTO> totalDeductions);
    Task<Architectures> GetUserArchitectureByIdAsync(string userId, string Id);
    Task<Architectures> SumPowerUserArchitecturesAsync(string userId);
}