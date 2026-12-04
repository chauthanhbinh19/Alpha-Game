using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardHeroesRankServiceGuard : IUserCardHeroesRankService
{
    private readonly UserCardHeroesRankService _inner;
    private readonly ServiceGuard _guard;

    public UserCardHeroesRankServiceGuard(UserCardHeroesRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserCardHeroRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes_rank.view.getUserCardHeroRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_RANK, Action.VIEW),
            () => _inner.GetUserCardHeroRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardHeroRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_heroes_rank.create.insertOrUpdateUserCardHeroRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardHeroRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserCardHeroesRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes_rank.view.getSumUserCardHeroesRankAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_RANK, Action.VIEW),
            () => _inner.GetSumUserCardHeroesRankAsync(userId, cardId),
            null);
    }

}
