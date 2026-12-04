using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardGeneralsMasterServiceGuard : IUserCardGeneralsMasterService
{
    private readonly UserCardGeneralsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardGeneralsMasterServiceGuard(UserCardGeneralsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardGeneralMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals_master.view.getUserCardGeneralMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_MASTER, Action.VIEW),
            () => _inner.GetUserCardGeneralMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardGeneralMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_generals_master.create.insertOrUpdateUserCardGeneralMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardGeneralMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardGeneralsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals_master.view.getSumUserCardGeneralsMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardGeneralsMasterAsync(userId, cardId),
            null);
    }

}
