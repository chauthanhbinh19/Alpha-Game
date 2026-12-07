using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardSoldiersService
{
    Task<List<CardSoldiers>> GetAllEquipmentPowerAsync(string userId, List<CardSoldiers> cardSoldierList);
    Task<List<CardSoldiers>> GetAllRankPowerAsync(string userId, List<CardSoldiers> cardSoldierList);
    Task<List<CardSoldiers>> GetAllMasterPowerAsync(string userId, List<CardSoldiers> cardSoldierList);
    Task<List<CardSoldiers>> GetUserCardSoldiersAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardSoldiers>> GetUserCardSoldiersTeamAsync(string userId, string teamId, string position);
    Task<List<CardSoldiers>> GetUserCardSoldiersTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardSoldiers>> GetUserCardSoldiersInTeamAsync(string userId);
    Task<List<CardSoldiers>> GetUserCardSoldiersInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardSoldiersTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardSoldierAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardSoldiersCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardSoldiersTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardSoldiersTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSoldierAsync(string userId, CardSoldiers cardSoldier);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSoldiersBatchAsync(string userId, List<CardSoldiers> cardSolders);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierLevelAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierStarAsync(string userId, CardSoldiers cardSoldier);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierQuantityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierAffinityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardSoldiers> GetUserCardSoldierByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}