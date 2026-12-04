using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserDailyCheckinServiceGuard : IUserDailyCheckinService
{
    private readonly UserDailyCheckinService _inner;
    private readonly ServiceGuard _guard;

    public UserDailyCheckinServiceGuard(UserDailyCheckinService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public async Task InsertUserDailyCheckinAsync(string userId, UserDailyCheckin userDailyCheckin)
    {
        await _guard.RunForUserAsync<bool>(
            "user_daily_checkin.create.insertUserDailyCheckinAsync",
            userId,
            Perm.Of(Module.USER_DAILY_CHECKIN, Action.CREATE),
            async () => { await _inner.InsertUserDailyCheckinAsync(userId, userDailyCheckin); return true; },
            null);
    }

    public async Task DeleteUserDailyCheckinAsync(string userId, string dailyCheckinId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_daily_checkin.delete.deleteUserDailyCheckinAsync",
            userId,
            Perm.Of(Module.USER_DAILY_CHECKIN, Action.DELETE),
            async () => { await _inner.DeleteUserDailyCheckinAsync(userId, dailyCheckinId); return true; },
            null);
    }

    public Task<bool> CheckUserDailyCheckinStatusAsync(string userId, int month, int year)
    {
        return _guard.RunForUserAsync(
            "user_daily_checkin.view.checkUserDailyCheckinStatusAsync",
            userId,
            Perm.Of(Module.USER_DAILY_CHECKIN, Action.VIEW),
            () => _inner.CheckUserDailyCheckinStatusAsync(userId, month, year),
            null);
    }

    public Task<List<UserDailyCheckin>> GetUserDailyCheckinAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_daily_checkin.view.getUserDailyCheckinAsync",
            userId,
            Perm.Of(Module.USER_DAILY_CHECKIN, Action.VIEW),
            () => _inner.GetUserDailyCheckinAsync(userId),
            null);
    }

}
