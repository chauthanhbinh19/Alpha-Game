using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class AvatarsServiceGuard : IAvatarsService
{
    private readonly AvatarsService _inner;
    private readonly ServiceGuard _guard;

    public AvatarsServiceGuard(AvatarsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueAvatarsIdAsync()
    {
        return _guard.RunAsync(
            "avatars.view.getUniqueAvatarsIdAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetUniqueAvatarsIdAsync(),
            null);
    }

    public Task<List<Avatars>> GetAvatarsAsync(string search, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsAsync(search, rare, pageSize, offset),
            null);
    }

    public Task<List<Avatars>> GetAvatarsSimpleAsync()
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsSimpleAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsSimpleAsync(),
            null);
    }

    public Task<List<Avatars>> GetAvatarsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsWithoutLimitAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetAvatarsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsCountAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertAvatarAsync(AvatarCreateDTO dto)
    {
        return _guard.RunAsync(
            "avatars.create.insertAvatarAsync",
            Perm.Of(Module.AVATARS, Action.CREATE),
            () => _inner.InsertAvatarAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateAvatarAsync(AvatarUpdateDTO dto)
    {
        return _guard.RunAsync(
            "avatars.update.updateAvatarAsync",
            Perm.Of(Module.AVATARS, Action.UPDATE),
            () => _inner.UpdateAvatarAsync(dto),
            dto);
    }

    public Task<bool> IsAvatarDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "avatars.view.isAvatarDeletedOrInactiveAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.IsAvatarDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Avatars>> GetAvatarsWithPriceAsync(int pageSize, int offset)
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsWithPriceAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsWithPriceAsync(pageSize, offset),
            null);
    }

    public Task<int> GetAvatarsWithPriceCountAsync()
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarsWithPriceCountAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarsWithPriceCountAsync(),
            null);
    }

    public Task<Avatars> GetAvatarByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "avatars.view.getAvatarByIdAsync",
            Perm.Of(Module.AVATARS, Action.VIEW),
            () => _inner.GetAvatarByIdAsync(Id),
            null);
    }

    public Task<Avatars> SumPowerAvatarsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "avatars.view.sumPowerAvatarsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerAvatarsPercentAsync(userId),
            null);
    }

}
