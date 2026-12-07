using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserAnimesServiceGuard : IUserAnimesService
{
    private readonly UserAnimesService _inner;
    private readonly ServiceGuard _guard;

    public UserAnimesServiceGuard(UserAnimesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserAnimes> GetUserAnimesAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_animes.view.getUserAnimesAsync",
            userId,
            Perm.Of(Module.USER_ANIMES, Action.VIEW),
            () => _inner.GetUserAnimesAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAnimesAsync(string userId, UserAnimes Animes, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_animes.create.insertOrUpdateUserAnimesAsync",
            userId,
            Perm.Of(Module.USER_ANIMES, Action.CREATE),
            () => _inner.InsertOrUpdateUserAnimesAsync(userId, Animes, type, totalDeductions),
            null);
    }

    public Task<UserAnimes> GetSumUserAnimesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_animes.view.getSumUserAnimesAsync",
            userId,
            Perm.Of(Module.USER_ANIMES, Action.VIEW),
            () => _inner.GetSumUserAnimesAsync(userId),
            null);
    }

}
