using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardCaptainsMasterServiceGuard : IUserCardCaptainsMasterService
{
    private readonly UserCardCaptainsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardCaptainsMasterServiceGuard(UserCardCaptainsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardCaptainMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains_master.view.getUserCardCaptainMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_MASTER, Action.VIEW),
            () => _inner.GetUserCardCaptainMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardCaptainMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_captains_master.create.insertOrUpdateUserCardCaptainMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardCaptainMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardCaptainsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains_master.view.getSumUserCardCaptainsMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardCaptainsMasterAsync(userId, cardId),
            null);
    }

}
