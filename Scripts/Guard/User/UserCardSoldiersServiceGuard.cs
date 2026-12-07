using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSoldiersServiceGuard : IUserCardSoldiersService
{
    private readonly UserCardSoldiersService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSoldiersServiceGuard(UserCardSoldiersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardSoldiers>> GetAllEquipmentPowerAsync(string userId, List<CardSoldiers> cardSoldierList)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardSoldierList),
            null);
    }

    public Task<List<CardSoldiers>> GetAllRankPowerAsync(string userId, List<CardSoldiers> cardSoldierList)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardSoldierList),
            null);
    }

    public Task<List<CardSoldiers>> GetAllMasterPowerAsync(string userId, List<CardSoldiers> cardSoldierList)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardSoldierList),
            null);
    }

    public Task<List<CardSoldiers>> GetUserCardSoldiersAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardSoldiers>> GetUserCardSoldiersTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardSoldiers>> GetUserCardSoldiersTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardSoldiers>> GetUserCardSoldiersInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersInTeamAsync(userId),
            null);
    }

    public Task<List<CardSoldiers>> GetUserCardSoldiersInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardSoldiersTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUniqueUserCardSoldiersTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUniqueUserCardSoldiersTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardSoldierAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.update.updateTeamUserCardSoldierAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardSoldierAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardSoldiersCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardSoldiersTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardSoldiersTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldiersTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldiersTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSoldierAsync(string userId, CardSoldiers cardSoldier)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.create.insertOrUpdateUserCardSoldierAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSoldierAsync(userId, cardSoldier),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSoldiersBatchAsync(string userId, List<CardSoldiers> cardSolders)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.create.insertOrUpdateUserCardSoldiersBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSoldiersBatchAsync(userId, cardSolders),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierLevelAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.update.updateUserCardSoldierLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateUserCardSoldierLevelAsync(userId, cardSoldier, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierStarAsync(string userId, CardSoldiers cardSoldier)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.update.updateUserCardSoldierStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateUserCardSoldierStarAsync(userId, cardSoldier),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierQuantityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.update.updateUserCardSoldierQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateUserCardSoldierQuantityAsync(userId, cardSoldier, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSoldierAffinityAsync(string userId, CardSoldiers cardSoldier, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.update.updateUserCardSoldierAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.UPDATE),
            () => _inner.UpdateUserCardSoldierAffinityAsync(userId, cardSoldier, totalDeductions),
            null);
    }

    public Task<CardSoldiers> GetUserCardSoldierByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getUserCardSoldierByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetUserCardSoldierByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_soldiers.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_SOLDIERS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
