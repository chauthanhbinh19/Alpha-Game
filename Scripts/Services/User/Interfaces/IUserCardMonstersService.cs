using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardMonstersService
{
    Task<List<CardMonsters>> GetAllEquipmentPowerAsync(string userId, List<CardMonsters> cardMonsterList);
    Task<List<CardMonsters>> GetAllRankPowerAsync(string userId, List<CardMonsters> cardMonsterList);
    Task<List<CardMonsters>> GetAllMasterPowerAsync(string userId, List<CardMonsters> cardMonsterList);
    Task<List<CardMonsters>> GetUserCardMonstersAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardMonsters>> GetUserCardMonstersTeamAsync(string userId, string teamId, string position);
    Task<List<CardMonsters>> GetUserCardMonstersTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardMonsters>> GetUserCardMonstersInTeamAsync(string userId);
    Task<List<CardMonsters>> GetUserCardMonstersInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardMonstersTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardMonsterAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardMonstersCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardMonstersTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardMonstersTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMonsterAsync(string userId, CardMonsters cardMonster);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMonstersBatchAsync(string userId, List<CardMonsters> cardMonsters);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterLevelAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterStarAsync(string userId, CardMonsters cardMonster);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterQuantityAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterAffinityAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardMonsters> GetUserCardMonsterByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}