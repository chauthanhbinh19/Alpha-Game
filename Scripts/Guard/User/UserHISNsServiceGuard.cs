using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHISNsServiceGuard : IUserHISNsService
{
    private readonly UserHISNsService _inner;
    private readonly ServiceGuard _guard;

    public UserHISNsServiceGuard(UserHISNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHISNs> GetUserHISNsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hisns.view.getUserHISNsAsync",
            userId,
            Perm.Of(Module.USER_HISNS, Action.VIEW),
            () => _inner.GetUserHISNsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHISNsAsync(string userId, UserHISNs HISNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hisns.create.insertOrUpdateUserHISNsAsync",
            userId,
            Perm.Of(Module.USER_HISNS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHISNsAsync(userId, HISNs, type, totalDeductions),
            null);
    }

    public Task<UserHISNs> GetSumUserHISNsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hisns.view.getSumUserHISNsAsync",
            userId,
            Perm.Of(Module.USER_HISNS, Action.VIEW),
            () => _inner.GetSumUserHISNsAsync(userId),
            null);
    }

}
