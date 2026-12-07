using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserUniversesServiceGuard : IUserUniversesService
{
    private readonly UserUniversesService _inner;
    private readonly ServiceGuard _guard;

    public UserUniversesServiceGuard(UserUniversesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserUniverses> GetUserUniversesAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_universes.view.getUserUniversesAsync",
            userId,
            Perm.Of(Module.USER_UNIVERSES, Action.VIEW),
            () => _inner.GetUserUniversesAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserUniversesAsync(string userId, UserUniverses userUniverse, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_universes.create.insertOrUpdateUserUniversesAsync",
            userId,
            Perm.Of(Module.USER_UNIVERSES, Action.CREATE),
            () => _inner.InsertOrUpdateUserUniversesAsync(userId, userUniverse, type, totalDeductions),
            null);
    }

    public Task<UserUniverses> GetSumUserUniversesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_universes.view.getSumUserUniversesAsync",
            userId,
            Perm.Of(Module.USER_UNIVERSES, Action.VIEW),
            () => _inner.GetSumUserUniversesAsync(userId),
            null);
    }

}
