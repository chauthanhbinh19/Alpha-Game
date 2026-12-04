using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserEquipmentsRankServiceGuard : IUserEquipmentsRankService
{
    private readonly UserEquipmentsRankService _inner;
    private readonly ServiceGuard _guard;

    public UserEquipmentsRankServiceGuard(UserEquipmentsRankService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<UserRanks> GetUserEquipmentRankAsync(string userId, string id, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_equipments_rank.view.getUserEquipmentRankAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS_RANK, Action.VIEW),
            () => _inner.GetUserEquipmentRankAsync(userId, id, cardId),
            null);
    }

    public async Task InsertOrUpdateUserEquipmentRankAsync(string userId, UserRanks rank, string cardId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments_rank.create.insertOrUpdateUserEquipmentRankAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS_RANK, Action.CREATE),
            async () => { await _inner.InsertOrUpdateUserEquipmentRankAsync(userId, rank, cardId); return true; },
            null);
    }

    public Task<UserRanks> GetSumUserEquipmentsRankAsync(string userId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_equipments_rank.view.getSumUserEquipmentsRankAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS_RANK, Action.VIEW),
            () => _inner.GetSumUserEquipmentsRankAsync(userId, cardId),
            null);
    }

}
