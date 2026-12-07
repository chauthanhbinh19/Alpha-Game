using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserHIINsServiceGuard : IUserHIINsService
{
    private readonly UserHIINsService _inner;
    private readonly ServiceGuard _guard;

    public UserHIINsServiceGuard(UserHIINsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserHIINs> GetUserHIINsAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_hiins.view.getUserHIINsAsync",
            userId,
            Perm.Of(Module.USER_HIINS, Action.VIEW),
            () => _inner.GetUserHIINsAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIINsAsync(string userId, UserHIINs HIINs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_hiins.create.insertOrUpdateUserHIINsAsync",
            userId,
            Perm.Of(Module.USER_HIINS, Action.CREATE),
            () => _inner.InsertOrUpdateUserHIINsAsync(userId, HIINs, type, totalDeductions),
            null);
    }

    public Task<UserHIINs> GetSumUserHIINsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_hiins.view.getSumUserHIINsAsync",
            userId,
            Perm.Of(Module.USER_HIINS, Action.VIEW),
            () => _inner.GetSumUserHIINsAsync(userId),
            null);
    }

}
