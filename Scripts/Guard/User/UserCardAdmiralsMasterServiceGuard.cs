using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardAdmiralsMasterServiceGuard : IUserCardAdmiralsMasterService
{
    private readonly UserCardAdmiralsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardAdmiralsMasterServiceGuard(UserCardAdmiralsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardAdmiralMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals_master.view.getUserCardAdmiralMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_MASTER, Action.VIEW),
            () => _inner.GetUserCardAdmiralMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardAdmiralMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_admirals_master.create.insertOrUpdateUserCardAdmiralMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardAdmiralMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardAdmiralsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals_master.view.getSumUserCardAdmiralsMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardAdmiralsMasterAsync(userId, cardId),
            null);
    }

}
