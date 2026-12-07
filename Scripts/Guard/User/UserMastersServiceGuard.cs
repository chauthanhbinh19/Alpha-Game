using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserMastersServiceGuard : IUserMastersService
{
    private readonly UserMastersService _inner;
    private readonly ServiceGuard _guard;

    public UserMastersServiceGuard(UserMastersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserMastersAsync(string userId, string masterId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_masters.view.getUserMastersAsync",
            userId,
            Perm.Of(Module.USER_MASTERS, Action.VIEW),
            () => _inner.GetUserMastersAsync(userId, masterId, stat),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMastersAsync(string userId, UserMasters Masters, IStats stat, List<RecipeItemDetailDTO> totalDeductions = null)
    {
        return _guard.RunForUserAsync(
            "user_masters.create.insertOrUpdateUserMastersAsync",
            userId,
            Perm.Of(Module.USER_MASTERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserMastersAsync(userId, Masters, stat, totalDeductions),
            null);
    }

    public Task<UserMasters> GetSumUserMastersAsync(string userId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_masters.view.getSumUserMastersAsync",
            userId,
            Perm.Of(Module.USER_MASTERS, Action.VIEW),
            () => _inner.GetSumUserMastersAsync(userId, stat),
            null);
    }

}
