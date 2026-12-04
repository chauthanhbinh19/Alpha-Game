using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSoldiersMasterServiceGuard : IUserCardSoldiersMasterService
{
    private readonly UserCardSoldiersMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSoldiersMasterServiceGuard(UserCardSoldiersMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardSoldierMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers_master.view.getUserCardSoldierMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_MASTER, Action.VIEW),
            () => _inner.GetUserCardSoldierMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardSoldierMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_soldiers_master.create.insertOrUpdateUserCardSoldierMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardSoldierMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardSoldiersMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers_master.view.getSumUserCardSoldiersMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardSoldiersMasterAsync(userId, cardId),
            null);
    }

}
