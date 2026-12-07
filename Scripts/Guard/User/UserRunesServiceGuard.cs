using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserRunesServiceGuard : IUserRunesService
{
    private readonly UserRunesService _inner;
    private readonly ServiceGuard _guard;

    public UserRunesServiceGuard(UserRunesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Runes>> GetUserRunesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_runes.view.getUserRunesAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.VIEW),
            () => _inner.GetUserRunesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserRunesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_runes.view.getUserRunesCountAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.VIEW),
            () => _inner.GetUserRunesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRuneAsync(string userId, Runes rune)
    {
        return _guard.RunForUserAsync(
            "user_runes.create.insertOrUpdateUserRuneAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.CREATE),
            () => _inner.InsertOrUpdateUserRuneAsync(userId, rune),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRunesBatchAsync(string userId, List<Runes> runes)
    {
        return _guard.RunForUserAsync(
            "user_runes.create.insertOrUpdateUserRunesBatchAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.CREATE),
            () => _inner.InsertOrUpdateUserRunesBatchAsync(userId, runes),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneLevelAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_runes.update.updateUserRuneLevelAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.UPDATE),
            () => _inner.UpdateUserRuneLevelAsync(userId, rune, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneStarAsync(string userId, Runes rune)
    {
        return _guard.RunForUserAsync(
            "user_runes.update.updateUserRuneStarAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.UPDATE),
            () => _inner.UpdateUserRuneStarAsync(userId, rune),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneQuantityAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_runes.update.updateUserRuneQuantityAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.UPDATE),
            () => _inner.UpdateUserRuneQuantityAsync(userId, rune, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRuneAffinityAsync(string userId, Runes rune, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_runes.update.updateUserRuneAffinityAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.UPDATE),
            () => _inner.UpdateUserRuneAffinityAsync(userId, rune, totalDeductions),
            null);
    }

    public Task<Runes> GetUserRuneByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_runes.view.getUserRuneByIdAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.VIEW),
            () => _inner.GetUserRuneByIdAsync(userId, Id),
            null);
    }

    public Task<Runes> SumPowerUserRunesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_runes.view.sumPowerUserRunesAsync",
            userId,
            Perm.Of(Module.USER_RUNES, Action.VIEW),
            () => _inner.SumPowerUserRunesAsync(userId),
            null);
    }

}
