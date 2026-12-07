using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHIDCsServiceGuard : IUserHIDCsService
{
    private readonly UserHIDCsService _inner;
    private readonly ServiceGuard _guard;

    public UserHIDCsServiceGuard(UserHIDCsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHIDCs> GetUserHIDCsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hidcs.view.getUserHIDCsAsync",
            userId,
            Perm.Of(Module.USER_HIDCS, Action.VIEW),
            () => _inner.GetUserHIDCsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIDCsAsync(string userId, UserHIDCs HIDCs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hidcs.create.insertOrUpdateUserHIDCsAsync",
            userId,
            Perm.Of(Module.USER_HIDCS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHIDCsAsync(userId, HIDCs, type, totalDeductions),
            null);
    }

    public Task<UserHIDCs> GetSumUserHIDCsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hidcs.view.getSumUserHIDCsAsync",
            userId,
            Perm.Of(Module.USER_HIDCS, Action.VIEW),
            () => _inner.GetSumUserHIDCsAsync(userId),
            null);
    }

}
