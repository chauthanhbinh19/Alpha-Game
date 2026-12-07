using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHIRNsServiceGuard : IUserHIRNsService
{
    private readonly UserHIRNsService _inner;
    private readonly ServiceGuard _guard;

    public UserHIRNsServiceGuard(UserHIRNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHIRNs> GetUserHIRNsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hirns.view.getUserHIRNsAsync",
            userId,
            Perm.Of(Module.USER_HIRNS, Action.VIEW),
            () => _inner.GetUserHIRNsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIRNsAsync(string userId, UserHIRNs HIRNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hirns.create.insertOrUpdateUserHIRNsAsync",
            userId,
            Perm.Of(Module.USER_HIRNS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHIRNsAsync(userId, HIRNs, type, totalDeductions),
            null);
    }

    public Task<UserHIRNs> GetSumUserHIRNsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hirns.view.getSumUserHIRNsAsync",
            userId,
            Perm.Of(Module.USER_HIRNS, Action.VIEW),
            () => _inner.GetSumUserHIRNsAsync(userId),
            null);
    }

}
