using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardAdmiralsRankServiceGuard : IUserCardAdmiralsRankService
{
    private readonly UserCardAdmiralsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardAdmiralsRankServiceGuard(UserCardAdmiralsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardAdmiralRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals_rank.view.getUserCardAdmiralRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_RANK, Action.VIEW),
            () => _inner.GetUserCardAdmiralRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardAdmiralRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_admirals_rank.create.insertOrUpdateUserCardAdmiralRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardAdmiralRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardAdmiralsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals_rank.view.getSumUserCardAdmiralsRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardAdmiralsRankAsync(userId, cardId),
            null);
    }

}
