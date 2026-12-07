using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardColonelsServiceGuard : IUserCardColonelsService
{
    private readonly UserCardColonelsService _inner;
    private readonly ServiceGuard _guard;

    public UserCardColonelsServiceGuard(UserCardColonelsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardColonels>> GetAllEquipmentPowerAsync(string userId, List<CardColonels> cardColonelList)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardColonelList),
            null);
    }

    public Task<List<CardColonels>> GetAllRankPowerAsync(string userId, List<CardColonels> cardColonelList)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardColonelList),
            null);
    }

    public Task<List<CardColonels>> GetAllMasterPowerAsync(string userId, List<CardColonels> cardColonelList)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardColonelList),
            null);
    }

    public Task<List<CardColonels>> GetUserCardColonelsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardColonels>> GetUserCardColonelsTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardColonels>> GetUserCardColonelsTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardColonels>> GetUserCardColonelsInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsInTeamAsync(userId),
            null);
    }

    public Task<List<CardColonels>> GetUserCardColonelsInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardColonelsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUniqueUserCardColonelsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUniqueUserCardColonelsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardColonelAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.update.updateTeamUserCardColonelAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardColonelAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardColonelsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardColonelsTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardColonelsTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelsTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelsTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardColonelAsync(string userId, CardColonels cardColonel)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.create.insertOrUpdateUserCardColonelAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardColonelAsync(userId, cardColonel),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardColonelsBatchAsync(string userId, List<CardColonels> cardColonels)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.create.insertOrUpdateUserCardColonelsBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardColonelsBatchAsync(userId, cardColonels),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelLevelAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.update.updateUserCardColonelLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateUserCardColonelLevelAsync(userId, cardColonel, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelStarAsync(string userId, CardColonels cardColonel)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.update.updateUserCardColonelStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateUserCardColonelStarAsync(userId, cardColonel),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelQuantityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.update.updateUserCardColonelQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateUserCardColonelQuantityAsync(userId, cardColonel, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardColonelAffinityAsync(string userId, CardColonels cardColonel, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.update.updateUserCardColonelAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.UPDATE),
            () => _inner.UpdateUserCardColonelAffinityAsync(userId, cardColonel, totalDeductions),
            null);
    }

    public Task<CardColonels> GetUserCardColonelByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getUserCardColonelByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetUserCardColonelByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_colonels.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_COLONELS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
