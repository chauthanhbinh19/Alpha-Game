using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserUpgradesServiceGuard : IUserUpgradesService
{
    private readonly UserUpgradesService _inner;
    private readonly ServiceGuard _guard;

    public UserUpgradesServiceGuard(UserUpgradesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserUpgrades> GetUserUpgradesAsync(string userId, string upgradeId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_upgrades.view.getUserUpgradesAsync",
            userId,
            Perm.Of(Module.USER_UPGRADES, Action.VIEW),
            () => _inner.GetUserUpgradesAsync(userId, upgradeId, stat),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserUpgradesAsync(string userId, UserUpgrades upgrade, IStats stat, List<RecipeItemDetailDTO> totalDeductions = null)
    {
        return _guard.RunForUserAsync(
            "user_upgrades.create.insertOrUpdateUserUpgradesAsync",
            userId,
            Perm.Of(Module.USER_UPGRADES, Action.CREATE),
            () => _inner.InsertOrUpdateUserUpgradesAsync(userId, upgrade, stat, totalDeductions),
            null);
    }

    public Task<UserUpgrades> GetSumUserUpgradesAsync(string userId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_upgrades.view.getSumUserUpgradesAsync",
            userId,
            Perm.Of(Module.USER_UPGRADES, Action.VIEW),
            () => _inner.GetSumUserUpgradesAsync(userId, stat),
            null);
    }

}
