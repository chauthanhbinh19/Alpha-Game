using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMilitariesRankServiceGuard : IUserCardMilitariesRankService
{
    private readonly UserCardMilitariesRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMilitariesRankServiceGuard(UserCardMilitariesRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardMilitaryRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries_rank.view.getUserCardMilitaryRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_RANK, Action.VIEW),
            () => _inner.GetUserCardMilitaryRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardMilitaryRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_militaries_rank.create.insertOrUpdateUserCardMilitaryRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardMilitaryRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardMilitariesRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries_rank.view.getSumUserCardMilitariesRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_RANK, Action.VIEW),
            () => _inner.GetSumUserCardMilitariesRankAsync(userId, cardId),
            null);
    }

}
