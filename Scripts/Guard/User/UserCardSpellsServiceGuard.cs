using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardSpellsServiceGuard : IUserCardSpellsService
{
    private readonly UserCardSpellsService _inner;
    private readonly ServiceGuard _guard;

    public UserCardSpellsServiceGuard(UserCardSpellsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardSpells>> GetAllEquipmentPowerAsync(string userId, List<CardSpells> cardSpellList)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardSpellList),
            null);
    }

    public Task<List<CardSpells>> GetAllRankPowerAsync(string userId, List<CardSpells> cardSpellList)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardSpellList),
            null);
    }

    public Task<List<CardSpells>> GetAllMasterPowerAsync(string userId, List<CardSpells> cardSpellList)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardSpellList),
            null);
    }

    public Task<List<CardSpells>> GetUserCardSpellsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardSpells>> GetUserCardSpellsTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardSpells>> GetUserCardSpellsTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardSpells>> GetUserCardSpellsInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsInTeamAsync(userId),
            null);
    }

    public Task<List<CardSpells>> GetUserCardSpellsInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardSpellsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUniqueUserCardSpellsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUniqueUserCardSpellsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardSpellAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.update.updateTeamUserCardSpellAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardSpellAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardSpellsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardSpellsTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardSpellsTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellsTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellsTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSpellAsync(string userId, CardSpells cardSpell)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.create.insertOrUpdateUserCardSpellAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSpellAsync(userId, cardSpell),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSpellsBatchAsync(string userId, List<CardSpells> cardSpells)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.create.insertOrUpdateUserCardSpellsBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSpellsBatchAsync(userId, cardSpells),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellLevelAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.update.updateUserCardSpellLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateUserCardSpellLevelAsync(userId, cardSpell, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellStarAsync(string userId, CardSpells cardSpell)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.update.updateUserCardSpellStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateUserCardSpellStarAsync(userId, cardSpell),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellQuantityAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.update.updateUserCardSpellQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateUserCardSpellQuantityAsync(userId, cardSpell, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardSpellAffinityAsync(string userId, CardSpells cardSpell, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.update.updateUserCardSpellAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.UPDATE),
            () => _inner.UpdateUserCardSpellAffinityAsync(userId, cardSpell, totalDeductions),
            null);
    }

    public Task<CardSpells> GetUserCardSpellByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getUserCardSpellByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetUserCardSpellByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_spells.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_SPELLS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
