using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPetsMasterServiceGuard : IUserPetsMasterService
{
    private readonly UserPetsMasterService _inner;
    private readonly ServiceGuard _guard;

    public UserPetsMasterServiceGuard(UserPetsMasterService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserMasters> GetUserPetMasterAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_pets_master.view.getUserPetMasterAsync",
            userId,
            Perm.Of(Module.USER_PETS_MASTER, Action.VIEW),
            () => _inner.GetUserPetMasterAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserPetMasterAsync(string userId, UserMasters userMaster, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_pets_master.create.insertOrUpdateUserPetMasterAsync",
            userId,
            Perm.Of(Module.USER_PETS_MASTER, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserPetMasterAsync(userId, userMaster, cardId); return true; },
            null);
    }

    public Task<UserMasters> GetSumUserPetsMasterAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_pets_master.view.getSumUserPetsMasterAsync",
            userId,
            Perm.Of(Module.USER_PETS_MASTER, Action.VIEW),
            () => _inner.GetSumUserPetsMasterAsync(userId, cardId),
            null);
    }

}
