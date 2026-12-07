using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCollaborationsRepository
{
    Task<List<Collaborations>> GetUserCollaborationsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserCollaborationsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Collaborations>> InsertOrUpdateUserCollaborationAsync(string userId, Collaborations collaboration);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Collaborations>>> InsertOrUpdateUserCollaborationsBatchAsync(string userId, List<Collaborations> collaborations);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationLevelAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationStarAsync(string userId, Collaborations collaboration);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationQuantityAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCollaborationAffinityAsync(string userId, Collaborations collaboration, List<RecipeItemDetailDTO> totalDeductions);
    Task<Collaborations> GetUserCollaborationByIdAsync(string userId, string Id);
    Task<Collaborations> SumPowerUserCollaborationsAsync(string userId);
}