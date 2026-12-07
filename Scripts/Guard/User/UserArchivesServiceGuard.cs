using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserArchivesServiceGuard : IUserArchivesService
{
    private readonly UserArchivesService _inner;
    private readonly ServiceGuard _guard;

    public UserArchivesServiceGuard(UserArchivesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserArchives> GetUserArchivesAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "user_archives.view.getUserArchivesAsync",
            userId,
            Perm.Of(Module.USER_ARCHIVES, Action.VIEW),
            () => _inner.GetUserArchivesAsync(userId, id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArchivesAsync(string userId, UserArchives Archives, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_archives.create.insertOrUpdateUserArchivesAsync",
            userId,
            Perm.Of(Module.USER_ARCHIVES, Action.CREATE),
            () => _inner.InsertOrUpdateUserArchivesAsync(userId, Archives, type, totalDeductions),
            null);
    }

    public Task<UserArchives> GetSumUserArchivesAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_archives.view.getSumUserArchivesAsync",
            userId,
            Perm.Of(Module.USER_ARCHIVES, Action.VIEW),
            () => _inner.GetSumUserArchivesAsync(userId),
            null);
    }

}
