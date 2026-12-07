using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHIHNsServiceGuard : IUserHIHNsService
{
    private readonly UserHIHNsService _inner;
    private readonly ServiceGuard _guard;

    public UserHIHNsServiceGuard(UserHIHNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHIHNs> GetUserHIHNsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hihns.view.getUserHIHNsAsync",
            userId,
            Perm.Of(Module.USER_HIHNS, Action.VIEW),
            () => _inner.GetUserHIHNsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIHNsAsync(string userId, UserHIHNs HIHNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hihns.create.insertOrUpdateUserHIHNsAsync",
            userId,
            Perm.Of(Module.USER_HIHNS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHIHNsAsync(userId, HIHNs, type, totalDeductions),
            null);
    }

    public Task<UserHIHNs> GetSumUserHIHNsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hihns.view.getSumUserHIHNsAsync",
            userId,
            Perm.Of(Module.USER_HIHNS, Action.VIEW),
            () => _inner.GetSumUserHIHNsAsync(userId),
            null);
    }

}
