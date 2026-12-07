using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserRanksServiceGuard : IUserRanksService
{
    private readonly UserRanksService _inner;
    private readonly ServiceGuard _guard;

    public UserRanksServiceGuard(UserRanksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserRanksAsync(string userId, string rankId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_ranks.view.getUserRanksAsync",
            userId,
            Perm.Of(Module.USER_RANKS, Action.VIEW),
            () => _inner.GetUserRanksAsync(userId, rankId, stat),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRanksAsync(string userId, UserRanks Ranks, IStats stat, List<RecipeItemDetailDTO> totalDeductions = null)
    {
        return _guard.RunForUserAsync(
            "user_ranks.create.insertOrUpdateUserRanksAsync",
            userId,
            Perm.Of(Module.USER_RANKS, Action.CREATE),
            () => _inner.InsertOrUpdateUserRanksAsync(userId, Ranks, stat, totalDeductions),
            null);
    }

    public Task<UserRanks> GetSumUserRanksAsync(string userId, IStats stat)
    {
        return _guard.RunForUserAsync(
            "user_ranks.view.getSumUserRanksAsync",
            userId,
            Perm.Of(Module.USER_RANKS, Action.VIEW),
            () => _inner.GetSumUserRanksAsync(userId, stat),
            null);
    }

}
