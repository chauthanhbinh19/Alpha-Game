using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardColonelsRankServiceGuard : IUserCardColonelsRankService
{
    private readonly UserCardColonelsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardColonelsRankServiceGuard(UserCardColonelsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardColonelRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels_rank.view.getUserCardColonelRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_RANK, Action.VIEW),
            () => _inner.GetUserCardColonelRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardColonelRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_colonels_rank.create.insertOrUpdateUserCardColonelRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardColonelRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardColonelsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels_rank.view.getSumUserCardColonelsRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardColonelsRankAsync(userId, cardId),
            null);
    }

}
