using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardAdmiralsService
{
    Task<List<CardAdmirals>> GetAllEquipmentPowerAsync(string userId, List<CardAdmirals> cardAdmiralList);
    Task<List<CardAdmirals>> GetAllRankPowerAsync(string userId, List<CardAdmirals> cardAdmiralList);
    Task<List<CardAdmirals>> GetAllMasterPowerAsync(string userId, List<CardAdmirals> cardAdmiralList);
    Task<List<CardAdmirals>> GetUserCardAdmiralsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardAdmirals>> GetUserCardAdmiralsTeamAsync(string userId, string teamId, string position);
    Task<List<CardAdmirals>> GetUserCardAdmiralsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamAsync(string userId);
    Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardAdmiralsTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardAdmiralAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardAdmiralsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardAdmiralsTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardAdmiralsTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardAdmiralAsync(string userId, CardAdmirals cardAdmiral);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardAdmiralsBatchAsync(string userId, List<CardAdmirals> cardAdmirals);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralLevelAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralStarAsync(string userId, CardAdmirals cardAdmiral);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralQuantityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralAffinityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardAdmirals> GetUserCardAdmiralByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}