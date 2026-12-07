using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCardMonstersServiceGuard : IUserCardMonstersService
{
    private readonly UserCardMonstersService _inner;
    private readonly ServiceGuard _guard;

    public UserCardMonstersServiceGuard(UserCardMonstersService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardMonsters>> GetAllEquipmentPowerAsync(string userId, List<CardMonsters> cardMonsterList)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getAllEquipmentPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetAllEquipmentPowerAsync(userId, cardMonsterList),
            null);
    }

    public Task<List<CardMonsters>> GetAllRankPowerAsync(string userId, List<CardMonsters> cardMonsterList)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, cardMonsterList),
            null);
    }

    public Task<List<CardMonsters>> GetAllMasterPowerAsync(string userId, List<CardMonsters> cardMonsterList)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getAllMasterPowerAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetAllMasterPowerAsync(userId, cardMonsterList),
            null);
    }

    public Task<List<CardMonsters>> GetUserCardMonstersAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<CardMonsters>> GetUserCardMonstersTeamAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersTeamAsync(userId, teamId, position),
            null);
    }

    public Task<List<CardMonsters>> GetUserCardMonstersTeamWithoutPositionAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersTeamWithoutPositionAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersTeamWithoutPositionAsync(userId, teamId),
            null);
    }

    public Task<List<CardMonsters>> GetUserCardMonstersInTeamAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersInTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersInTeamAsync(userId),
            null);
    }

    public Task<List<CardMonsters>> GetUserCardMonstersInTeamSimpleAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersInTeamSimpleAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersInTeamSimpleAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserCardMonstersTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUniqueUserCardMonstersTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUniqueUserCardMonstersTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserCardMonsterAsync(string userId, string teamId, string position, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.update.updateTeamUserCardMonsterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateTeamUserCardMonsterAsync(userId, teamId, position, cardId),
            null);
    }

    public Task<int> GetUserCardMonstersCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersCountAsync(userId, search, type, rare),
            null);
    }

    public Task<int> GetUserCardMonstersTeamsPositionCountAsync(string userId, string teamId, string position)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersTeamsPositionCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersTeamsPositionCountAsync(userId, teamId, position),
            null);
    }

    public Task<int> GetUserCardMonstersTeamsCountAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonstersTeamsCountAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonstersTeamsCountAsync(userId, teamId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMonsterAsync(string userId, CardMonsters cardMonster)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.create.insertOrUpdateUserCardMonsterAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMonsterAsync(userId, cardMonster),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMonstersBatchAsync(string userId, List<CardMonsters> cardMonsters)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.create.insertOrUpdateUserCardMonstersBatchAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMonstersBatchAsync(userId, cardMonsters),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterLevelAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.update.updateUserCardMonsterLevelAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateUserCardMonsterLevelAsync(userId, cardMonster, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterStarAsync(string userId, CardMonsters cardMonster)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.update.updateUserCardMonsterStarAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateUserCardMonsterStarAsync(userId, cardMonster),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterQuantityAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.update.updateUserCardMonsterQuantityAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateUserCardMonsterQuantityAsync(userId, cardMonster, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserCardMonsterAffinityAsync(string userId, CardMonsters cardMonster, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.update.updateUserCardMonsterAffinityAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.UPDATE),
            () => _inner.UpdateUserCardMonsterAffinityAsync(userId, cardMonster, totalDeductions),
            null);
    }

    public Task<CardMonsters> GetUserCardMonsterByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getUserCardMonsterByIdAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetUserCardMonsterByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_card_monsters.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_CARD_MONSTERS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId),
            null);
    }

}
