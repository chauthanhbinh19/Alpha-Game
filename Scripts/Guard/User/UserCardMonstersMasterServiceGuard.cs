using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMonstersMasterServiceGuard : IUserCardMonstersMasterService
{
    private readonly UserCardMonstersMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMonstersMasterServiceGuard(UserCardMonstersMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardMonsterMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters_master.view.getUserCardMonsterMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_MASTER, Action.VIEW),
            () => _inner.GetUserCardMonsterMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardMonsterMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_monsters_master.create.insertOrUpdateUserCardMonsterMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardMonsterMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardMonstersMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters_master.view.getSumUserCardMonstersMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardMonstersMasterAsync(userId, cardId),
            null);
    }

}
