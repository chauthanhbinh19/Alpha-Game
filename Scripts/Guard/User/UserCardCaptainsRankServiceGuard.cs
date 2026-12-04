using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardCaptainsRankServiceGuard : IUserCardCaptainsRankService
{
    private readonly UserCardCaptainsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardCaptainsRankServiceGuard(UserCardCaptainsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardCaptainRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains_rank.view.getUserCardCaptainRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_RANK, Action.VIEW),
            () => _inner.GetUserCardCaptainRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardCaptainRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_captains_rank.create.insertOrUpdateUserCardCaptainRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardCaptainRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardCaptainsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains_rank.view.getSumUserCardCaptainsRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardCaptainsRankAsync(userId, cardId),
            null);
    }

}
