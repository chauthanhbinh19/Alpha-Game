using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardHeroesMasterServiceGuard : IUserCardHeroesMasterService
{
    private readonly UserCardHeroesMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardHeroesMasterServiceGuard(UserCardHeroesMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardHeroMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes_master.view.getUserCardHeroMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_MASTER, Action.VIEW),
            () => _inner.GetUserCardHeroMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardHeroMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_heroes_master.create.insertOrUpdateUserCardHeroMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardHeroMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardHeroesMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_heroes_master.view.getSumUserCardHeroesMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_HEROES_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardHeroesMasterAsync(userId, cardId),
            null);
    }

}
