using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardColonelsService
{
    Task<List<CardColonels>> GetAllEquipmentPowerAsync(string userId, List<CardColonels> cardColonelList);
    Task<List<CardColonels>> GetAllRankPowerAsync(string userId, List<CardColonels> cardColonelList);
    Task<List<CardColonels>> GetAllMasterPowerAsync(string userId, List<CardColonels> cardColonelList);
    Task<List<CardColonels>> GetUserCardColonelsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardColonels>> GetUserCardColonelsTeamAsync(string userId, string teamId, string position);
    Task<List<CardColonels>> GetUserCardColonelsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardColonels>> GetUserCardColonelsInTeamAsync(string userId);
    Task<List<CardColonels>> GetUserCardColonelsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardColonelsTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardColonelAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardColonelsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardColonelsTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardColonelsTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardColonelAsync(string userId, CardColonels cardColonel);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardColonelsBatchAsync(string userId, List<CardColonels> cardColonels);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelLevelAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelStarAsync(string userId, CardColonels cardColonel);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelQuantityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelAffinityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardColonels> GetUserCardColonelByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}