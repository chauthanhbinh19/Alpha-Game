using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardColonelsMasterServiceGuard : IUserCardColonelsMasterService
{
    private readonly UserCardColonelsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserCardColonelsMasterServiceGuard(UserCardColonelsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserCardColonelMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels_master.view.getUserCardColonelMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_MASTER, Action.VIEW),
            () => _inner.GetUserCardColonelMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserCardColonelMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_card_colonels_master.create.insertOrUpdateUserCardColonelMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserCardColonelMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserCardColonelsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels_master.view.getSumUserCardColonelsMasterAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS_MASTER, Action.VIEW),
            () => _inner.GetSumUserCardColonelsMasterAsync(userId, cardId),
            null);
    }

}
