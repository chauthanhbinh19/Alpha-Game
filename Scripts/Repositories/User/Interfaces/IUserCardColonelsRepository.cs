using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardColonelsRepository
{
    Task<List<CardColonels>> GetUserCardColonelsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardColonels>> GetUserCardColonelsTeamAsync(string userId, string teamId, string position);
    Task<List<CardColonels>> GetUserCardColonelsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardColonels>> GetUserCardColonelsInTeamAsync(string userId);
    Task<List<CardColonels>> GetUserCardColonelsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardColonelsTypesTeamAsync(string userId, string teamId);
    Task<bool> UpdateTeamUserCardColonelAsync(string userId, string team_id, string position, string cardId);
    Task<bool> IsCardInTeamAsync(string userId, string cardId);
    Task<int> GetUserCardColonelsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardColonelsTeamsPositionCountAsync(string userId, string team_id, string position);
    Task<int> GetUserCardColonelsTeamsCountAsync(string userId, string team_id);
    Task<DatabaseResponseResultDTO<CardColonels>> InsertOrUpdateUserCardColonelAsync(string userId, CardColonels cardColonel);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardColonels>>> InsertOrUpdateUserCardColonelsBatchAsync(string userId, List<CardColonels> cardColonels);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelLevelAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelStarAsync(string userId, CardColonels cardColonel);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelQuantityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelAffinityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardColonels> GetUserCardColonelByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
}