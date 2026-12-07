using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserSSWNsServiceGuard : IUserSSWNsService
{
    private readonly UserSSWNsService _inner;
    private readonly ServiceGuard _guard;

    public UserSSWNsServiceGuard(UserSSWNsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserSSWNs> GetUserSSWNsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_sswns.view.getUserSSWNsAsync",
            userId,
            Perm.Of(Module.USER_SSWNS, Action.VIEW),
            () => _inner.GetUserSSWNsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSSWNsAsync(string userId, UserSSWNs SSWNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_sswns.create.insertOrUpdateUserSSWNsAsync",
            userId,
            Perm.Of(Module.USER_SSWNS, Action.CREATE),
            () => _inner.InsertOrUpdateUserSSWNsAsync(userId, SSWNs, type, totalDeductions),
            null);
    }

    public Task<UserSSWNs> GetSumUserSSWNsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_sswns.view.getSumUserSSWNsAsync",
            userId,
            Perm.Of(Module.USER_SSWNS, Action.VIEW),
            () => _inner.GetSumUserSSWNsAsync(userId),
            null);
    }

}
