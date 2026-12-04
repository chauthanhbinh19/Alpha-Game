using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardGeneralsRankServiceGuard : IUserCardGeneralsRankService
{
    private readonly UserCardGeneralsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardGeneralsRankServiceGuard(UserCardGeneralsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardGeneralRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals_rank.view.getUserCardGeneralRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_RANK, Action.VIEW),
            () => _inner.GetUserCardGeneralRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardGeneralRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_generals_rank.create.insertOrUpdateUserCardGeneralRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardGeneralRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardGeneralsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals_rank.view.getSumUserCardGeneralsRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardGeneralsRankAsync(userId, cardId),
            null);
    }

}
