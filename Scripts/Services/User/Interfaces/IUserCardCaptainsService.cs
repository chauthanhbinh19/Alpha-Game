using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardCaptainsService
{
    Task<List<CardCaptains>> GetAllEquipmentPowerAsync(string userId, List<CardCaptains> cardCaptainList);
    Task<List<CardCaptains>> GetAllRankPowerAsync(string userId, List<CardCaptains> cardCaptainList);
    Task<List<CardCaptains>> GetAllMasterPowerAsync(string userId, List<CardCaptains> cardCaptainList);
    Task<List<CardCaptains>> GetUserCardCaptainsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardCaptains>> GetUserCardCaptainsTeamAsync(string userId, string teamId, string position);
    Task<List<CardCaptains>> GetUserCardCaptainsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardCaptains>> GetUserCardCaptainsInTeamAsync(string userId);
    Task<List<CardCaptains>> GetUserCardCaptainsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardCaptainsTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardCaptainAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardCaptainsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardCaptainsTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardCaptainsTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardCaptainAsync(string userId, CardCaptains cardCaptain);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardCaptainsBatchAsync(string userId, List<CardCaptains> cardCaptains);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainLevelAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainStarAsync(string userId, CardCaptains cardCaptain);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainQuantityAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainAffinityAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardCaptains> GetUserCardCaptainByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}