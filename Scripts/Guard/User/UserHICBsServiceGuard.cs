using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHICBsServiceGuard : IUserHICBsService
{
    private readonly UserHICBsService _inner;
    private readonly ServiceGuard _guard;

    public UserHICBsServiceGuard(UserHICBsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHICBs> GetUserHICBsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hicbs.view.getUserHICBsAsync",
            userId,
            Perm.Of(Module.USER_HICBS, Action.VIEW),
            () => _inner.GetUserHICBsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHICBsAsync(string userId, UserHICBs HICBs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hicbs.create.insertOrUpdateUserHICBsAsync",
            userId,
            Perm.Of(Module.USER_HICBS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHICBsAsync(userId, HICBs, type, totalDeductions),
            null);
    }

    public Task<UserHICBs> GetSumUserHICBsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hicbs.view.getSumUserHICBsAsync",
            userId,
            Perm.Of(Module.USER_HICBS, Action.VIEW),
            () => _inner.GetSumUserHICBsAsync(userId),
            null);
    }

}
