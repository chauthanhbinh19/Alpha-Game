using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardSpellsRepository
{
    Task<List<CardSpells>> GetUserCardSpellsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardSpells>> GetUserCardSpellsTeamAsync(string userId, string teamId, string position);
    Task<List<CardSpells>> GetUserCardSpellsTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardSpells>> GetUserCardSpellsInTeamAsync(string userId);
    Task<List<CardSpells>> GetUserCardSpellsInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardSpellsTypesTeamAsync(string userId, string teamId);
    Task<bool> UpdateTeamUserCardSpellAsync(string userId, string team_id, string position, string cardId);
    Task<bool> IsCardInTeamAsync(string userId, string cardId);
    Task<int> GetUserCardSpellsCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardSpellsTeamsPositionCountAsync(string userId, string team_id, string position);
    Task<int> GetUserCardSpellsTeamsCountAsync(string userId, string team_id);
    Task<DatabaseResponseResultDTO<CardSpells>> InsertOrUpdateUserCardSpellAsync(string userId, CardSpells cardSpell);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardSpells>>> InsertOrUpdateUserCardSpellsBatchAsync(string userId, List<CardSpells> cardSpells);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellLevelAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellStarAsync(string userId, CardSpells cardSpell);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellQuantityAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellAffinityAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardSpells> GetUserCardSpellByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
}