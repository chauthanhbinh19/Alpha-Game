using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserArtifactsRepository
{
    Task<List<Artifacts>> GetUserArtifactsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserArtifactsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Artifacts>> InsertOrUpdateUserArtifactAsync(string userId, Artifacts artifact);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Artifacts>>> InsertOrUpdateUserArtifactsBatchAsync(string userId, List<Artifacts> artifacts);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactLevelAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactStarAsync(string userId, Artifacts artifact);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactQuantityAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserArtifactAffinityAsync(string userId, Artifacts artifact, List<RecipeItemDetailDTO> totalDeductions);
    Task<Artifacts> GetUserArtifactByIdAsync(string userId, string Id);
    Task<Artifacts> SumPowerUserArtifactsAsync(string userId);
}