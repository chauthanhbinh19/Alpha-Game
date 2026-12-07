using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardCaptainsServiceGuard : IUserCardCaptainsService
{
    private readonly UserCardCaptainsService _inner;
    private readonly ServiceGuard _guard;

    public UserCardCaptainsServiceGuard(UserCardCaptainsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardCaptains>> GetAllEquipmentPowerAsync(string userId, List<CardCaptains> cardCaptainList)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardCaptainList),
            null);
    }

    public Task<List<CardCaptains>> GetAllRankPowerAsync(string userId, List<CardCaptains> cardCaptainList)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardCaptainList),
            null);
    }

    public Task<List<CardCaptains>> GetAllMasterPowerAsync(string userId, List<CardCaptains> cardCaptainList)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardCaptainList),
            null);
    }

    public Task<List<CardCaptains>> GetUserCardCaptainsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardCaptains>> GetUserCardCaptainsTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardCaptains>> GetUserCardCaptainsTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardCaptains>> GetUserCardCaptainsInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsInTeamAsync(userId),
            null);
    }

    public Task<List<CardCaptains>> GetUserCardCaptainsInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardCaptainsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUniqueUserCardCaptainsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUniqueUserCardCaptainsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardCaptainAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.update.updateTeamUserCardCaptainAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardCaptainAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardCaptainsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardCaptainsTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardCaptainsTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainsTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainsTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardCaptainAsync(string userId, CardCaptains cardCaptain)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.create.insertOrUpdateUserCardCaptainAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardCaptainAsync(userId, cardCaptain),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardCaptainsBatchAsync(string userId, List<CardCaptains> cardCaptains)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.create.insertOrUpdateUserCardCaptainsBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardCaptainsBatchAsync(userId, cardCaptains),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainLevelAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.update.updateUserCardCaptainLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateUserCardCaptainLevelAsync(userId, cardCaptain, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainStarAsync(string userId, CardCaptains cardCaptain)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.update.updateUserCardCaptainStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateUserCardCaptainStarAsync(userId, cardCaptain),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainQuantityAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.update.updateUserCardCaptainQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateUserCardCaptainQuantityAsync(userId, cardCaptain, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardCaptainAffinityAsync(string userId, CardCaptains cardCaptain, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.update.updateUserCardCaptainAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.UPDATE),
            () => _inner.UpdateUserCardCaptainAffinityAsync(userId, cardCaptain, totalDeductions),
            null);
    }

    public Task<CardCaptains> GetUserCardCaptainByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getUserCardCaptainByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetUserCardCaptainByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_captains.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_CAPTAINS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
