using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMilitariesMasterServiceGuard : IUserCardMilitariesMasterService
{
    private readonly UserCardMilitariesMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMilitariesMasterServiceGuard(UserCardMilitariesMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardMilitaryMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries_master.view.getUserCardMilitaryMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_MASTER, Action.VIEW),
            () => _inner.GetUserCardMilitaryMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardMilitaryMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_militaries_master.create.insertOrUpdateUserCardMilitaryMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardMilitaryMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardMilitariesMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries_master.view.getSumUserCardMilitariesMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardMilitariesMasterAsync(userId, cardId),
            null);
    }

}
