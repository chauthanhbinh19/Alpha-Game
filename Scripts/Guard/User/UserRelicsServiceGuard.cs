using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserRelicsServiceGuard : IUserRelicsService
{
    private readonly UserRelicsService _inner;
    private readonly ServiceGuard _guard;

    public UserRelicsServiceGuard(UserRelicsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Relics>> GetUserRelicsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_relics.view.getUserRelicsAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.VIEW),
            () => _inner.GetUserRelicsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetUserRelicsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_relics.view.getUserRelicsCountAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.VIEW),
            () => _inner.GetUserRelicsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRelicAsync(string userId, Relics relic)
    {
        return _guard.RunForUserAsync(
            "user_relics.create.insertOrUpdateUserRelicAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.CREATE),
            () => _inner.InsertOrUpdateUserRelicAsync(userId, relic),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRelicsBatchAsync(string userId, List<Relics> relics)
    {
        return _guard.RunForUserAsync(
            "user_relics.create.insertOrUpdateUserRelicsBatchAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.CREATE),
            () => _inner.InsertOrUpdateUserRelicsBatchAsync(userId, relics),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicLevelAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_relics.update.updateUserRelicLevelAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.UPDATE),
            () => _inner.UpdateUserRelicLevelAsync(userId, relic, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicStarAsync(string userId, Relics relic)
    {
        return _guard.RunForUserAsync(
            "user_relics.update.updateUserRelicStarAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.UPDATE),
            () => _inner.UpdateUserRelicStarAsync(userId, relic),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicQuantityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_relics.update.updateUserRelicQuantityAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.UPDATE),
            () => _inner.UpdateUserRelicQuantityAsync(userId, relic, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicAffinityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_relics.update.updateUserRelicAffinityAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.UPDATE),
            () => _inner.UpdateUserRelicAffinityAsync(userId, relic, totalDeductions),
            null);
    }

    public Task<Relics> GetUserRelicByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_relics.view.getUserRelicByIdAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.VIEW),
            () => _inner.GetUserRelicByIdAsync(userId, Id),
            null);
    }

    public Task<Relics> SumPowerUserRelicsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_relics.view.sumPowerUserRelicsAsync",
            userId,
            Perm.Of(Module.USER_RELICS, Action.VIEW),
            () => _inner.SumPowerUserRelicsAsync(userId),
            null);
    }

}
