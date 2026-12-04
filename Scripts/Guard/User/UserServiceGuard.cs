using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserServiceGuard : IUserService
{
    private readonly UserService _inner;
    private readonly ServiceGuard _guard;

    public UserServiceGuard(UserService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<AuthResult> RegisterUserAsync(string username, string email, string password)
    {
        return _guard.RunUserBootstrapAsync(
            "user.create.registerUserAsync",
            () => _inner.RegisterUserAsync(username, email, password));
    }

    public Task<AuthResult> SignInWithUsernameAndPasswordAsync(string username, string password)
    {
        return _guard.RunUserBootstrapAsync(
            "user.update.signInWithUsernameAndPasswordAsync",
            () => _inner.SignInWithUsernameAndPasswordAsync(username, password));
    }

    public Task<AuthResult> SignInWithoutUsernameAndPasswordAsync(string userId)
    {
        return _guard.RunForUserAuthenticationAsync(
            "user.update.signInWithoutUsernameAndPasswordAsync",
            userId,
            () => _inner.SignInWithoutUsernameAndPasswordAsync(userId));
    }

    public Task<User> GetUserByIdAsync(string Id)
    {
        return _guard.RunForUserAsync(
            "user.view.getUserByIdAsync",
            Id,
            Perm.Of(Module.USER, Action.VIEW),
            () => _inner.GetUserByIdAsync(Id),
            null);
    }

    public async Task UpdateUserNameAsync(string userId, string new_name)
    {
        await _guard.RunForUserAsync<bool>(
            "user.update.updateUserNameAsync",
            userId,
            Perm.Of(Module.USER, Action.UPDATE),
            async () => { await _inner.UpdateUserNameAsync(userId, new_name); return true; },
            null);
    }

    public async Task UpdateUserPowerAsync(string userId, double power)
    {
        await _guard.RunForUserAsync<bool>(
            "user.update.updateUserPowerAsync",
            userId,
            Perm.Of(Module.USER, Action.UPDATE),
            async () => { await _inner.UpdateUserPowerAsync(userId, power); return true; },
            null);
    }

    public async Task CreateUserCurrencyAsync(string Id)
    {
        await _guard.RunForUserAsync<bool>(
            "user.create.createUserCurrencyAsync",
            Id,
            Perm.Of(Module.USER, Action.CREATE),
            async () => { await _inner.CreateUserCurrencyAsync(Id); return true; },
            null);
    }

    public Task<bool> CheckNameExistsAsync(string name)
    {
        return _guard.RunAsync(
            "user.view.checkNameExistsAsync",
            null,
            () => _inner.CheckNameExistsAsync(name),
            null, true);
    }

    public Task<List<UserRankDTO>> GetTop100LeaderboardAsync()
    {
        return _guard.RunAsync(
            "user.view.getTop100LeaderboardAsync",
            Perm.Of(Module.USER, Action.VIEW),
            () => _inner.GetTop100LeaderboardAsync(),
            null);
    }

    public Task<UserRankDTO> GetUserRankAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user.view.getUserRankAsync",
            userId,
            Perm.Of(Module.USER, Action.VIEW),
            () => _inner.GetUserRankAsync(userId),
            null);
    }

}
