using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserCardHeroesService
{
    Task<List<CardHeroes>> GetAllRankPowerAsync(string userId, List<CardHeroes> cardHeroList);
    Task<List<CardHeroes>> GetAllMasterPowerAsync(string userId, List<CardHeroes> cardHeroList);
    Task<List<CardHeroes>> GetUserCardHeroesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<List<CardHeroes>> GetUserCardHeroesTeamAsync(string userId, string teamId, string position);
    Task<List<CardHeroes>> GetUserCardHeroesTeamWithoutPositionAsync(string userId, string teamId);
    Task<List<CardHeroes>> GetUserCardHeroesInTeamAsync(string userId);
    Task<List<CardHeroes>> GetUserCardHeroesInTeamSimpleAsync(string userId, string teamId);
    Task<Dictionary<string, int>> GetUniqueUserCardHeroesTypesTeamAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardHeroAsync(string userId, string teamId, string position, string cardId);
    Task<int> GetUserCardHeroesCountAsync(string userId, string search, string type, string rare);
    Task<int> GetUserCardHeroesTeamsPositionCountAsync(string userId, string teamId, string position);
    Task<int> GetUserCardHeroesTeamsCountAsync(string userId, string teamId);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardHeroAsync(string userId, CardHeroes cardHero);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardHeroesBatchAsync(string userId, List<CardHeroes> cardHeroes);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroLevelAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroStarAsync(string userId, CardHeroes cardHero);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroQuantityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroAffinityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions);
    Task<CardHeroes> GetUserCardHeroByIdAsync(string userId, string Id);
    Task<BaseStats> GetTeamTotalStatsAsync(string userId);
}