using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardHeroesRepository
{
    Task<List<CardHeroes>> GetUserCardHeroesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardHeroes>> GetUserCardHeroesTeamAsync(string userId, string teamId, string position);
    Task<List<CardHeroes>> GetUserCardHeroesTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardHeroes>> GetUserCardHeroesInTeamAsync(string userId);
    Task<List<CardHeroes>> GetUserCardHeroesInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardHeroesTypesTeamAsync(string userId, string teamId);
    Task<bool> UpdateTeamUserCardHeroAsync(string userId, string team_id, string position, string cardId);
    Task<bool> IsCardInTeamAsync(string userId, string cardId);
    Task<int> GetUserCardHeroesCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardHeroesTeamsPositionCountAsync(string userId, string team_id, string position);
    Task<int> GetUserCardHeroesTeamsCountAsync(string userId, string team_id);
    Task<DatabaseResponseResultDTO<CardHeroes>> InsertOrUpdateUserCardHeroAsync(string userId, CardHeroes cardHero);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<CardHeroes>>> InsertOrUpdateUserCardHeroesBatchAsync(string userId, List<CardHeroes> cardHeroes);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroLevelAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroStarAsync(string userId, CardHeroes cardHero);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroQuantityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroAffinityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardHeroes> GetUserCardHeroByIdAsync(string userId, string Id);
    Task<List<string>> GetTeamIdsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
    Task<BaseStats> GetTeamTotalStatsWithoutQualityAsync(string userId);
}