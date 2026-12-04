using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPowersServiceGuard : IUserPowersService
{
    private readonly UserPowersService _inner;
    private readonly ServiceGuard _guard;

    public UserPowersServiceGuard(UserPowersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserPowers> GetSumUserPowersAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_powers.view.getSumUserPowersAsync",
            userId,
            Perm.Of(Module.USER_POWERS, Action.VIEW),
            () => _inner.GetSumUserPowersAsync(userId),
            null);
    }

}
