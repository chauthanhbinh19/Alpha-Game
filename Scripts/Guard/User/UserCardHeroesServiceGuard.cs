using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardHeroesServiceGuard : IUserCardHeroesService
{
    private readonly UserCardHeroesService _inner;
    private readonly ServiceGuard _guard;

    public UserCardHeroesServiceGuard(UserCardHeroesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardHeroes>> GetAllRankPowerAsync(string userId, List<CardHeroes> cardHeroList)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardHeroList),
            null);
    }

    public Task<List<CardHeroes>> GetAllMasterPowerAsync(string userId, List<CardHeroes> cardHeroList)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardHeroList),
            null);
    }

    public Task<List<CardHeroes>> GetUserCardHeroesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardHeroes>> GetUserCardHeroesTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardHeroes>> GetUserCardHeroesTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardHeroes>> GetUserCardHeroesInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesInTeamAsync(userId),
            null);
    }

    public Task<List<CardHeroes>> GetUserCardHeroesInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardHeroesTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUniqueUserCardHeroesTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUniqueUserCardHeroesTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardHeroAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.update.updateTeamUserCardHeroAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateTeamUserCardHeroAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardHeroesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardHeroesTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardHeroesTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroesTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroesTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardHeroAsync(string userId, CardHeroes cardHero)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.create.insertOrUpdateUserCardHeroAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardHeroAsync(userId, cardHero),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardHeroesBatchAsync(string userId, List<CardHeroes> cardHeroes)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.create.insertOrUpdateUserCardHeroesBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardHeroesBatchAsync(userId, cardHeroes),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroLevelAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.update.updateUserCardHeroLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateUserCardHeroLevelAsync(userId, cardHero, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroStarAsync(string userId, CardHeroes cardHero)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.update.updateUserCardHeroStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateUserCardHeroStarAsync(userId, cardHero),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroQuantityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.update.updateUserCardHeroQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateUserCardHeroQuantityAsync(userId, cardHero, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardHeroAffinityAsync(string userId, CardHeroes cardHero, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.update.updateUserCardHeroAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.UPDATE),
            () => _inner.UpdateUserCardHeroAffinityAsync(userId, cardHero, totalDeductions),
            null);
    }

    public Task<CardHeroes> GetUserCardHeroByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getUserCardHeroByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetUserCardHeroByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
