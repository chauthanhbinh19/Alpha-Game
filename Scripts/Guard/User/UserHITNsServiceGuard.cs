using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHITNsServiceGuard : IUserHITNsService
{
    private readonly UserHITNsService _inner;
    private readonly ServiceGuard _guard;

    public UserHITNsServiceGuard(UserHITNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHITNs> GetUserHITNsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hitns.view.getUserHITNsAsync",
            userId,
            Perm.Of(Module.USER_HITNS, Action.VIEW),
            () => _inner.GetUserHITNsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHITNsAsync(string userId, UserHITNs HITNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hitns.create.insertOrUpdateUserHITNsAsync",
            userId,
            Perm.Of(Module.USER_HITNS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHITNsAsync(userId, HITNs, type, totalDeductions),
            null);
    }

    public Task<UserHITNs> GetSumUserHITNsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hitns.view.getSumUserHITNsAsync",
            userId,
            Perm.Of(Module.USER_HITNS, Action.VIEW),
            () => _inner.GetSumUserHITNsAsync(userId),
            null);
    }

}
