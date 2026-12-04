using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSettingsServiceGuard : IUserSettingsService
{
    private readonly UserSettingsService _inner;
    private readonly ServiceGuard _guard;

    public UserSettingsServiceGuard(UserSettingsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<UserSettings>> GetUserSettingsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_settings.view.getUserSettingsAsync",
            userId,
            Perm.Of(Module.USER_SETTINGS, Action.VIEW),
            () => _inner.GetUserSettingsAsync(userId),
            null);
    }

    public async Task InsertUserSettingAsync(string userId, UserSettings userSetting)
    {
        await _guard.RunForUserAsync<bool>(
            "user_settings.create.insertUserSettingAsync",
            userId,
            Perm.Of(Module.USER_SETTINGS, Action.CREATE),
            async () => { await _inner.InsertUserSettingAsync(userId, userSetting); return true; },
            null);
    }

    public async Task UpdateUserSettingAsync(string userId, UserSettings userSetting)
    {
        await _guard.RunForUserAsync<bool>(
            "user_settings.update.updateUserSettingAsync",
            userId,
            Perm.Of(Module.USER_SETTINGS, Action.UPDATE),
            async () => { await _inner.UpdateUserSettingAsync(userId, userSetting); return true; },
            null);
    }

    public async Task CreateInitiateUserSettingsAsync(string userId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_settings.create.createInitiateUserSettingsAsync",
            userId,
            Perm.Of(Module.USER_SETTINGS, Action.CREATE),
            async () => { await _inner.CreateInitiateUserSettingsAsync(userId); return true; },
            null);
    }

}
