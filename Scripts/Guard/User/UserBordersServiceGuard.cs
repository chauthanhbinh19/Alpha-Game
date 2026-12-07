using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserBordersServiceGuard : IUserBordersService
{
    private readonly UserBordersService _inner;
    private readonly ServiceGuard _guard;

    public UserBordersServiceGuard(UserBordersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Borders>> GetUserBordersAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_borders.view.getUserBordersAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.VIEW),
            () => _inner.GetUserBordersAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserBordersCountAsync(string userId, string search, string rare)
    {
        return _guard.RunForUserAsync(
            "user_borders.view.getUserBordersCountAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.VIEW),
            () => _inner.GetUserBordersCountAsync(userId, search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBorderAsync(string userId, Borders border)
    {
        return _guard.RunForUserAsync(
            "user_borders.create.insertOrUpdateUserBorderAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBorderAsync(userId, border),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertUserBorderByIdAsync(string borderId, string userId)
    {
        return _guard.RunForUserAsync(
            "user_borders.create.insertUserBorderByIdAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.CREATE),
            () => _inner.InsertUserBorderByIdAsync(borderId, userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBordersBatchAsync(string userId, List<Borders> borders)
    {
        return _guard.RunForUserAsync(
            "user_borders.create.insertOrUpdateUserBordersBatchAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserBordersBatchAsync(userId, borders),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderLevelAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_borders.update.updateUserBorderLevelAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.UPDATE),
            () => _inner.UpdateUserBorderLevelAsync(userId, border, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderStarAsync(string userId, Borders border)
    {
        return _guard.RunForUserAsync(
            "user_borders.update.updateUserBorderStarAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.UPDATE),
            () => _inner.UpdateUserBorderStarAsync(userId, border),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderQuantityAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_borders.update.updateUserBorderQuantityAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.UPDATE),
            () => _inner.UpdateUserBorderQuantityAsync(userId, border, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserBorderAffinityAsync(string userId, Borders border, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_borders.update.updateUserBorderAffinityAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.UPDATE),
            () => _inner.UpdateUserBorderAffinityAsync(userId, border, totalDeductions),
            null);
    }

    public Task<Borders> GetUserBorderByUsedAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_borders.view.getUserBorderByUsedAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.VIEW),
            () => _inner.GetUserBorderByUsedAsync(userId),
            null);
    }

    public Task<Borders> GetUserBorderByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_borders.view.getUserBorderByIdAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.VIEW),
            () => _inner.GetUserBorderByIdAsync(userId, Id),
            null);
    }

    public async Task UpdateIsUsedUserBorderAsync(string borderId, string userId, bool is_used)
    {
        await _guard.RunForUserAsync<bool>(
            "user_borders.update.updateIsUsedUserBorderAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.UPDATE),
            async () => { await _inner.UpdateIsUsedUserBorderAsync(borderId, userId, is_used); return true; },
            null);
    }

    public Task<Borders> SumPowerUserBordersAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_borders.view.sumPowerUserBordersAsync",
            userId,
            Perm.Of(Module.USER_BORDERS, Action.VIEW),
            () => _inner.SumPowerUserBordersAsync(userId),
            null);
    }

}
