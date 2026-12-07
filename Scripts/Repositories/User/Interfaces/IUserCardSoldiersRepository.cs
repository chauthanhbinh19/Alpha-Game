using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardSoldiersRepository
{
    Task<List<CardSoldiers>> GetUserCardSoldiersAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardSoldiers>> GetUserCardSoldiersTeamAsync(string userId, string teamId, string position);
    Task<List<CardSoldiers>> GetUserCardSoldiersTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardSoldiers>> GetUserCardSoldiersInTeamAsync(string userId);
    Task<List<CardSoldiers>> GetUserCardSoldiersInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueCardSoldiersTypesTeamAsync(string userId, string teamId);
    Task<bool> UpdateTeamCardSoldierAsync(string userId, string team_id, string position, string cardId);
    Task<bool> IsCardInTeamAsync(string userId, string cardId);
    Task<int> GetUserCardSoldiersCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardSoldiersTeamsPositionCountAsync(string userId, string team_id, string position);
    Task<int> GetUserCardSoldiersTeamsCountAsync(string userId, string team_id);
    Task<DatabaseResponseResultDTO<CardSoldiers>> InsertOrUpdateUserCardSoldierAsync(string userId, CardSoldiers cardSoldier);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardSoldiers>>> InsertOrUpdateUserCardSoldiersBatchAsync(string userId, List<CardSoldiers> cardSoldiers);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierLevelAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierStarAsync(string userId, CardSoldiers cardSoldier);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierQuantityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierAffinityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardSoldiers> GetUserCardSoldierByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
}