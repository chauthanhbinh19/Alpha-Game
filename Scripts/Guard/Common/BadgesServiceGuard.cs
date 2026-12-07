using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BadgesServiceGuard : IBadgesService
{
    private readonly BadgesService _inner;
    private readonly ServiceGuard _guard;

    public BadgesServiceGuard(BadgesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBadgesIdAsync()
    {
        return _guard.RunAsync(
            "badges.view.getUniqueBadgesIdAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetUniqueBadgesIdAsync(),
            null);
    }

    public Task<List<Badges>> GetBadgesAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "badges.view.getBadgesAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Badges>> GetBadgesSimpleAsync()
    {
        return _guard.RunAsync(
            "badges.view.getBadgesSimpleAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesSimpleAsync(),
            null);
    }

    public Task<List<Badges>> GetBadgesWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "badges.view.getBadgesWithoutLimitAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesWithoutLimitAsync(),
            null);
    }

    public Task<int> GetBadgesCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "badges.view.getBadgesCountAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBadgeAsync(BadgeCreateDTO dto)
    {
        return _guard.RunAsync(
            "badges.create.insertBadgeAsync",
            Perm.Of(Module.BADGES, Action.CREATE),
            () => _inner.InsertBadgeAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBadgeAsync(BadgeUpdateDTO dto)
    {
        return _guard.RunAsync(
            "badges.update.updateBadgeAsync",
            Perm.Of(Module.BADGES, Action.UPDATE),
            () => _inner.UpdateBadgeAsync(dto),
            dto);
    }

    public Task<bool> IsBadgeDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "badges.view.isBadgeDeletedOrInactiveAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.IsBadgeDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Badges>> GetBadgesWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "badges.view.getBadgesWithPriceAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetBadgesWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "badges.view.getBadgesWithPriceCountAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgesWithPriceCountAsync(),
            null);
    }

    public Task<Badges> GetBadgeByIdAsync(string id)
    {
        return _guard.RunAsync(
            "badges.view.getBadgeByIdAsync",
            Perm.Of(Module.BADGES, Action.VIEW),
            () => _inner.GetBadgeByIdAsync(id),
            null);
    }

    public Task<Badges> SumPowerBadgesPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "badges.view.sumPowerBadgesPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBadgesPercentAsync(userId),
            null);
    }

}
