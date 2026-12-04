using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMonstersRankServiceGuard : IUserCardMonstersRankService
{
    private readonly UserCardMonstersRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMonstersRankServiceGuard(UserCardMonstersRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardMonsterRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters_rank.view.getUserCardMonsterRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_RANK, Action.VIEW),
            () => _inner.GetUserCardMonsterRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardMonsterRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_monsters_rank.create.insertOrUpdateUserCardMonsterRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardMonsterRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardMonstersRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters_rank.view.getSumUserCardMonstersRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardMonstersRankAsync(userId, cardId),
            null);
    }

}
