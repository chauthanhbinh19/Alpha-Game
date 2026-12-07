using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHICAsServiceGuard : IUserHICAsService
{
    private readonly UserHICAsService _inner;
    private readonly ServiceGuard _guard;

    public UserHICAsServiceGuard(UserHICAsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHICAs> GetUserHICAsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hicas.view.getUserHICAsAsync",
            userId,
            Perm.Of(Module.USER_HICAS, Action.VIEW),
            () => _inner.GetUserHICAsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHICAsAsync(string userId, UserHICAs HICAs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hicas.create.insertOrUpdateUserHICAsAsync",
            userId,
            Perm.Of(Module.USER_HICAS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHICAsAsync(userId, HICAs, type, totalDeductions),
            null);
    }

    public Task<UserHICAs> GetSumUserHICAsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hicas.view.getSumUserHICAsAsync",
            userId,
            Perm.Of(Module.USER_HICAS, Action.VIEW),
            () => _inner.GetSumUserHICAsAsync(userId),
            null);
    }

}
