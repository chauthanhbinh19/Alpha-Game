using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardGeneralsServiceGuard : IUserCardGeneralsService
{
    private readonly UserCardGeneralsService _inner;
    private readonly ServiceGuard _guard;

    public UserCardGeneralsServiceGuard(UserCardGeneralsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardGenerals>> GetAllEquipmentPowerAsync(string userId, List<CardGenerals> cardGeneralList)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardGeneralList),
            null);
    }

    public Task<List<CardGenerals>> GetAllRankPowerAsync(string userId, List<CardGenerals> cardGeneralList)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardGeneralList),
            null);
    }

    public Task<List<CardGenerals>> GetAllMasterPowerAsync(string userId, List<CardGenerals> cardGeneralList)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardGeneralList),
            null);
    }

    public Task<List<CardGenerals>> GetUserCardGeneralsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardGenerals>> GetUserCardGeneralsTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardGenerals>> GetUserCardGeneralsTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardGenerals>> GetUserCardGeneralsInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsInTeamAsync(userId),
            null);
    }

    public Task<List<CardGenerals>> GetUserCardGeneralsInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardGeneralsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUniqueUserCardGeneralsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUniqueUserCardGeneralsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardGeneralAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.update.updateTeamUserCardGeneralAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardGeneralAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardGeneralsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardGeneralsTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardGeneralsTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralsTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralsTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardGeneralAsync(string userId, CardGenerals cardGeneral)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.create.insertOrUpdateUserCardGeneralAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardGeneralAsync(userId, cardGeneral),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardGeneralsBatchAsync(string userId, List<CardGenerals> cardGenerals)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.create.insertOrUpdateUserCardGeneralsBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardGeneralsBatchAsync(userId, cardGenerals),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardGeneralLevelAsync(string userId, CardGenerals cardGeneral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.update.updateUserCardGeneralLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateUserCardGeneralLevelAsync(userId, cardGeneral, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardGeneralStarAsync(string userId, CardGenerals cardGeneral)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.update.updateUserCardGeneralStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateUserCardGeneralStarAsync(userId, cardGeneral),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardGeneralQuantityAsync(string userId, CardGenerals cardGeneral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.update.updateUserCardGeneralQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateUserCardGeneralQuantityAsync(userId, cardGeneral, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardGeneralAffinityAsync(string userId, CardGenerals cardGeneral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.update.updateUserCardGeneralAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.UPDATE),
            () => _inner.UpdateUserCardGeneralAffinityAsync(userId, cardGeneral, totalDeductions),
            null);
    }

    public Task<CardGenerals> GetUserCardGeneralByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getUserCardGeneralByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetUserCardGeneralByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_generals.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_GENERALS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
