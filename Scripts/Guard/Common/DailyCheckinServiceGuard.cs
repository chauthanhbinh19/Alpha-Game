using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class DailyCheckinServiceGuard : IDailyCheckinService
{
    private readonly DailyCheckinService _inner;
    private readonly ServiceGuard _guard;

    public DailyCheckinServiceGuard(DailyCheckinService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public async Task InsertDailyCheckinAsync(DailyCheckin dailyCheckin)
    {
        await _guard.RunAsync<bool>(
            "daily_checkin.create.insertDailyCheckinAsync",
            Perm.Of(Module.DAILY_CHECKIN, Action.CREATE),
            async () => { await _inner.InsertDailyCheckinAsync(dailyCheckin); return true; },
            null);
    }

    public async Task DeleteDailyCheckinAsync(string dailyCheckinId)
    {
        await _guard.RunAsync<bool>(
            "daily_checkin.delete.deleteDailyCheckinAsync",
            Perm.Of(Module.DAILY_CHECKIN, Action.DELETE),
            async () => { await _inner.DeleteDailyCheckinAsync(dailyCheckinId); return true; },
            null);
    }

}
