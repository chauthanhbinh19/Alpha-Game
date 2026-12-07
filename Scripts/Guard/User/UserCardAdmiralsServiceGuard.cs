using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardAdmiralsServiceGuard : IUserCardAdmiralsService
{
    private readonly UserCardAdmiralsService _inner;
    private readonly ServiceGuard _guard;

    public UserCardAdmiralsServiceGuard(UserCardAdmiralsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardAdmirals>> GetAllEquipmentPowerAsync(string userId, List<CardAdmirals> cardAdmiralList)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardAdmiralList),
            null);
    }

    public Task<List<CardAdmirals>> GetAllRankPowerAsync(string userId, List<CardAdmirals> cardAdmiralList)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardAdmiralList),
            null);
    }

    public Task<List<CardAdmirals>> GetAllMasterPowerAsync(string userId, List<CardAdmirals> cardAdmiralList)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardAdmiralList),
            null);
    }

    public Task<List<CardAdmirals>> GetUserCardAdmiralsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardAdmirals>> GetUserCardAdmiralsTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardAdmirals>> GetUserCardAdmiralsTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsInTeamAsync(userId),
            null);
    }

    public Task<List<CardAdmirals>> GetUserCardAdmiralsInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardAdmiralsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUniqueUserCardAdmiralsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUniqueUserCardAdmiralsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardAdmiralAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.update.updateTeamUserCardAdmiralAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardAdmiralAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardAdmiralsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardAdmiralsTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardAdmiralsTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralsTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardAdmiralAsync(string userId, CardAdmirals cardAdmiral)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.create.insertOrUpdateUserCardAdmiralAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardAdmiralAsync(userId, cardAdmiral),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardAdmiralsBatchAsync(string userId, List<CardAdmirals> cardAdmirals)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.create.insertOrUpdateUserCardAdmiralsBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardAdmiralsBatchAsync(userId, cardAdmirals),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralLevelAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.update.updateUserCardAdmiralLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateUserCardAdmiralLevelAsync(userId, cardAdmiral, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralStarAsync(string userId, CardAdmirals cardAdmiral)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.update.updateUserCardAdmiralStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateUserCardAdmiralStarAsync(userId, cardAdmiral),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralQuantityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.update.updateUserCardAdmiralQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateUserCardAdmiralQuantityAsync(userId, cardAdmiral, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardAdmiralAffinityAsync(string userId, CardAdmirals cardAdmiral, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.update.updateUserCardAdmiralAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.UPDATE),
            () => _inner.UpdateUserCardAdmiralAffinityAsync(userId, cardAdmiral, totalDeductions),
            null);
    }

    public Task<CardAdmirals> GetUserCardAdmiralByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getUserCardAdmiralByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetUserCardAdmiralByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_admirals.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_ADMIRALS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
