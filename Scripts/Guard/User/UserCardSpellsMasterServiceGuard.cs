using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSpellsMasterServiceGuard : IUserCardSpellsMasterService
{
    private readonly UserCardSpellsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSpellsMasterServiceGuard(UserCardSpellsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardSpellMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells_master.view.getUserCardSpellMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_MASTER, Action.VIEW),
            () => _inner.GetUserCardSpellMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardSpellMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_spells_master.create.insertOrUpdateUserCardSpellMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardSpellMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardSpellsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells_master.view.getSumUserCardSpellsMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardSpellsMasterAsync(userId, cardId),
            null);
    }

}
