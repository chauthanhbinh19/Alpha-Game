using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHIENsServiceGuard : IUserHIENsService
{
    private readonly UserHIENsService _inner;
    private readonly ServiceGuard _guard;

    public UserHIENsServiceGuard(UserHIENsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHIENs> GetUserHIENsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hiens.view.getUserHIENsAsync",
            userId,
            Perm.Of(Module.USER_HIENS, Action.VIEW),
            () => _inner.GetUserHIENsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIENsAsync(string userId, UserHIENs HIENs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hiens.create.insertOrUpdateUserHIENsAsync",
            userId,
            Perm.Of(Module.USER_HIENS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHIENsAsync(userId, HIENs, type, totalDeductions),
            null);
    }

    public Task<UserHIENs> GetSumUserHIENsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hiens.view.getSumUserHIENsAsync",
            userId,
            Perm.Of(Module.USER_HIENS, Action.VIEW),
            () => _inner.GetSumUserHIENsAsync(userId),
            null);
    }

}
