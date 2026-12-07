using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardAdmiralsRepository
{
    Task<List<CardAdmirals>> GetUserCardAdmiralsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardAdmirals>> GetUserCardAdmiralsTeamAsync(string userId, string teamId, string position);
    Task<List<CardAdmirals>> GetUserCardAdmiralsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamAsync(string userId);
    Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardAdmiralsTypesTeamAsync(string userId, string teamId);
    Task<bool> UpdateTeamUserCardAdmiralAsync(string userId, string team_id, string position, string cardId);
    Task<bool> IsCardInTeamAsync(string userId, string cardId);
    Task<int> GetUserCardAdmiralsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardAdmiralsTeamsPositionCountAsync(string userId, string team_id, string position);
    Task<int> GetUserCardAdmiralsTeamsCountAsync(string userId, string team_id);
    Task<DatabaseResponseResultDTO<CardAdmirals>> InsertOrUpdateUserCardAdmiralAsync(string userId, CardAdmirals cardAdmiral);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardAdmirals>>> InsertOrUpdateUserCardAdmiralsBatchAsync(string userId, List<CardAdmirals> cardAdmirals);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralLevelAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralStarAsync(string userId, CardAdmirals cardAdmiral);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralQuantityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralAffinityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardAdmirals> GetUserCardAdmiralByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
}