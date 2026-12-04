using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPetsRankServiceGuard : IUserPetsRankService
{
    private readonly UserPetsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserPetsRankServiceGuard(UserPetsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserPetRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_pets_rank.view.getUserPetRankAsync",
            userId,
            Perm.Of(Module.USER_PETS_RANK, Action.VIEW),
            () => _inner.GetUserPetRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserPetRankAsync(string userId, UserRanks userRank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_pets_rank.create.insertOrUpdateUserPetRankAsync",
            userId,
            Perm.Of(Module.USER_PETS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserPetRankAsync(userId, userRank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserPetsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_pets_rank.view.getSumUserPetsRankAsync",
            userId,
            Perm.Of(Module.USER_PETS_RANK, Action.VIEW),
            () => _inner.GetSumUserPetsRankAsync(userId, cardId),
            null);
    }

}
