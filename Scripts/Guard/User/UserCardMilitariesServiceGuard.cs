using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMilitariesServiceGuard : IUserCardMilitariesService
{
    private readonly UserCardMilitariesService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMilitariesServiceGuard(UserCardMilitariesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardMilitaries>> GetAllEquipmentPowerAsync(string userId, List<CardMilitaries> cardMilitaryList)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardMilitaryList),
            null);
    }

    public Task<List<CardMilitaries>> GetAllRankPowerAsync(string userId, List<CardMilitaries> cardMilitaryList)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardMilitaryList),
            null);
    }

    public Task<List<CardMilitaries>> GetAllMasterPowerAsync(string userId, List<CardMilitaries> cardMilitaryList)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardMilitaryList),
            null);
    }

    public Task<List<CardMilitaries>> GetUserCardMilitariesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardMilitaries>> GetUserCardMilitariesTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardMilitaries>> GetUserCardMilitariesTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardMilitaries>> GetUserCardMilitariesInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesInTeamAsync(userId),
            null);
    }

    public Task<List<CardMilitaries>> GetUserCardMilitariesInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardMilitariesTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUniqueUserCardMilitariesTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUniqueUserCardMilitariesTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardMilitaryAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.update.updateTeamUserCardMilitaryAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateTeamUserCardMilitaryAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardMilitariesCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardMilitariesTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardMilitariesTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitariesTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitariesTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMilitaryAsync(string userId, CardMilitaries cardMilitary)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.create.insertOrUpdateUserCardMilitaryAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMilitaryAsync(userId, cardMilitary),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMilitariesBatchAsync(string userId, List<CardMilitaries> cardMilitaries)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.create.insertOrUpdateUserCardMilitariesBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMilitariesBatchAsync(userId, cardMilitaries),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMilitaryLevelAsync(string userId, CardMilitaries cardMilitary, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.update.updateUserCardMilitaryLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateUserCardMilitaryLevelAsync(userId, cardMilitary, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMilitaryStarAsync(string userId, CardMilitaries cardMilitary)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.update.updateUserCardMilitaryStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateUserCardMilitaryStarAsync(userId, cardMilitary),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMilitaryQuantityAsync(string userId, CardMilitaries cardMilitary, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.update.updateUserCardMilitaryQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateUserCardMilitaryQuantityAsync(userId, cardMilitary, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMilitaryAffinityAsync(string userId, CardMilitaries cardMilitary, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.update.updateUserCardMilitaryAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.UPDATE),
            () => _inner.UpdateUserCardMilitaryAffinityAsync(userId, cardMilitary, totalDeductions),
            null);
    }

    public Task<CardMilitaries> GetUserCardMilitaryByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getUserCardMilitaryByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetUserCardMilitaryByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_militaries.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_MILITARIES, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
