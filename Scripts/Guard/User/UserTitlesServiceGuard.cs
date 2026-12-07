using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserTitlesServiceGuard : IUserTitlesService
{
    private readonly UserTitlesService _inner;
    private readonly ServiceGuard _guard;

    public UserTitlesServiceGuard(UserTitlesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Titles>> GetUserTitlesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_titles.view.getUserTitlesAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.VIEW),
            () => _inner.GetUserTitlesAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserTitlesCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_titles.view.getUserTitlesCountAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.VIEW),
            () => _inner.GetUserTitlesCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTitleAsync(string userId, Titles title)
    {
        return _guard.RunForUserAsync(
            "user_titles.create.insertOrUpdateUserTitleAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserTitleAsync(userId, title),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTitlesBatchAsync(string userId, List<Titles> titles)
    {
        return _guard.RunForUserAsync(
            "user_titles.create.insertOrUpdateUserTitlesBatchAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.CREATE),
            () => _inner.InsertOrUpdateUserTitlesBatchAsync(userId, titles),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleLevelAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_titles.update.updateUserTitleLevelAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.UPDATE),
            () => _inner.UpdateUserTitleLevelAsync(userId, title, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleStarAsync(string userId, Titles title)
    {
        return _guard.RunForUserAsync(
            "user_titles.update.updateUserTitleStarAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.UPDATE),
            () => _inner.UpdateUserTitleStarAsync(userId, title),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleQuantityAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_titles.update.updateUserTitleQuantityAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.UPDATE),
            () => _inner.UpdateUserTitleQuantityAsync(userId, title, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserTitleAffinityAsync(string userId, Titles title, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_titles.update.updateUserTitleAffinityAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.UPDATE),
            () => _inner.UpdateUserTitleAffinityAsync(userId, title, totalDeductions),
            null);
    }

    public Task<Titles> GetUserTitleByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_titles.view.getUserTitleByIdAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.VIEW),
            () => _inner.GetUserTitleByIdAsync(userId, Id),
            null);
    }

    public Task<Titles> SumPowerUserTitlesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_titles.view.sumPowerUserTitlesAsync",
            userId,
            Perm.Of(Module.USER_TITLES, Action.VIEW),
            () => _inner.SumPowerUserTitlesAsync(userId),
            null);
    }

}
