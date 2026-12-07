using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardLivesServiceGuard : IUserCardLivesService
{
    private readonly UserCardLivesService _inner;
    private readonly ServiceGuard _guard;

    public UserCardLivesServiceGuard(UserCardLivesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardLives>> GetUserCardLivesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.view.getUserCardLivesAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.VIEW),
            () => _inner.GetUserCardLivesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserCardLivesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.view.getUserCardLivesCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.VIEW),
            () => _inner.GetUserCardLivesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardLifeAsync(string userId, CardLives cardLife)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.create.insertOrUpdateUserCardLifeAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardLifeAsync(userId, cardLife),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardLivesBatchAsync(string userId, List<CardLives> cardLives)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.create.insertOrUpdateUserCardLivesBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardLivesBatchAsync(userId, cardLives),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeLevelAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.update.updateUserCardLifeLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.UPDATE),
            () => _inner.UpdateUserCardLifeLevelAsync(userId, cardLife, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeStarAsync(string userId, CardLives cardLife)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.update.updateUserCardLifeStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.UPDATE),
            () => _inner.UpdateUserCardLifeStarAsync(userId, cardLife),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeQuantityAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.update.updateUserCardLifeQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.UPDATE),
            () => _inner.UpdateUserCardLifeQuantityAsync(userId, cardLife, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardLifeAffinityAsync(string userId, CardLives cardLife, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.update.updateUserCardLifeAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.UPDATE),
            () => _inner.UpdateUserCardLifeAffinityAsync(userId, cardLife, totalDeductions),
            null);
    }

    public Task<CardLives> GetUserCardLifeByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.view.getUserCardLifeByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.VIEW),
            () => _inner.GetUserCardLifeByIdAsync(userId, Id),
            null);
    }

    public Task<CardLives> SumPowerUserCardLivesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_lives.view.sumPowerUserCardLivesAsync",
            userId,
            Perm.Of(Module.USER_CARD_LIVES, Action.VIEW),
            () => _inner.SumPowerUserCardLivesAsync(userId),
            null);
    }

}
