using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSpellsRankServiceGuard : IUserCardSpellsRankService
{
    private readonly UserCardSpellsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSpellsRankServiceGuard(UserCardSpellsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardSpellRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells_rank.view.getUserCardSpellRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_RANK, Action.VIEW),
            () => _inner.GetUserCardSpellRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardSpellRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_spells_rank.create.insertOrUpdateUserCardSpellRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardSpellRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardSpellsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells_rank.view.getSumUserCardSpellsRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_RANK, Action.VIEW),
            () => _inner.GetSumUserCardSpellsRankAsync(userId, cardId),
            null);
    }

}
