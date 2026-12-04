using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSoldiersRankServiceGuard : IUserCardSoldiersRankService
{
    private readonly UserCardSoldiersRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSoldiersRankServiceGuard(UserCardSoldiersRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardSoldierRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers_rank.view.getUserCardSoldierRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_RANK, Action.VIEW),
            () => _inner.GetUserCardSoldierRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardSoldierRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_soldiers_rank.create.insertOrUpdateUserCardSoldierRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardSoldierRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardSoldiersRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers_rank.view.getSumUserCardSoldiersRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardSoldiersRankAsync(userId, cardId),
            null);
    }

}
