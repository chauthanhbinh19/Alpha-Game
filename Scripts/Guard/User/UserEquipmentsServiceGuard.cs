using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserEquipmentsServiceGuard : IUserEquipmentsService
{
    private readonly UserEquipmentsService _inner;
    private readonly ServiceGuard _guard;

    public UserEquipmentsServiceGuard(UserEquipmentsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Equipments>> GetAllRankPowerAsync(string userId, List<Equipments> EquipmentsList)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllRankPowerAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllRankPowerAsync(userId, EquipmentsList),
            null);
    }

    public Task<List<Equipments>> GetUserEquipmentsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserEquipmentsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<Equipments>> GetUserAllEquipmentsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserAllEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserAllEquipmentsAsync(userId),
            null);
    }

    public Task<int> GetUserEquipmentsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserEquipmentsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<Equipments> GetUserEquipmentsByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserEquipmentsByIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserEquipmentsByIdAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEquipmentAsync(string userId, Equipments equipment)
    {
        return _guard.RunForUserAsync(
            "user_equipments.create.insertOrUpdateUserEquipmentAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserEquipmentAsync(userId, equipment),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEquipmentsBatchAsync(string userId, List<(Equipments data, double quantity)> list)
    {
        return _guard.RunForUserAsync(
            "user_equipments.create.insertOrUpdateUserEquipmentsBatchAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            () => _inner.InsertOrUpdateUserEquipmentsBatchAsync(userId, list),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentLevelAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_equipments.update.updateUserEquipmentLevelAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserEquipmentLevelAsync(userId, equipment, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentStarAsync(string userId, Equipments equipment)
    {
        return _guard.RunForUserAsync(
            "user_equipments.update.updateUserEquipmentStarAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserEquipmentStarAsync(userId, equipment),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentQuantityAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_equipments.update.updateUserEquipmentQuantityAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserEquipmentQuantityAsync(userId, equipment, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserEquipmentAffinityAsync(string userId, Equipments equipment, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_equipments.update.updateUserEquipmentAffinityAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.UPDATE),
            () => _inner.UpdateUserEquipmentAffinityAsync(userId, equipment, totalDeductions),
            null);
    }

    public async Task UpdateUserCurrencyAsync(string userId, string Id, double amount)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.update.updateUserCurrencyAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.UPDATE),
            async () => { await _inner.UpdateUserCurrencyAsync(userId, Id, amount); return true; },
            null);
    }

    public async Task InsertUserCardHeroEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardHeroEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardHeroEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardCaptainEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardCaptainEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardCaptainEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardColonelEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardColonelEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardColonelEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardGeneralEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardGeneralEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardGeneralEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardAdmiralEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardAdmiralEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardAdmiralEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardMonsterEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardMonsterEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardMonsterEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardMilitaryEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardMilitaryEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardMilitaryEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardSpellEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardSpellEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardSpellEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserBookEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserBookEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserBookEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserPetEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserPetEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserPetEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public async Task InsertUserCardSoldierEquipmentsAsync(string userId, string Id, Equipments equipment, int position)
    {
        await _guard.RunForUserAsync<bool>(
            "user_equipments.create.insertUserCardSoldierEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.CREATE),
            async () => { await _inner.InsertUserCardSoldierEquipmentsAsync(userId, Id, equipment, position); return true; },
            null);
    }

    public Task<List<Equipments>> GetUserCardHeroesEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardHeroesEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardHeroesEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardCaptainsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardCaptainsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardCaptainsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardColonelsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardColonelsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardColonelsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardGeneralsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardGeneralsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardGeneralsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardAdmiralsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardAdmiralsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardMonstersEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardMonstersEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardMonstersEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardMilitariesEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardMilitariesEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardMilitariesEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardSpellsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardSpellsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardSpellsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserBooksEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserBooksEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserBooksEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserPetsEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserPetsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserPetsEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetUserCardSoldiersEquipmentsAsync(string userId, List<string> cardIdList, string type)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardSoldiersEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardSoldiersEquipmentsAsync(userId, cardIdList, type),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardHeroesEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardHeroesEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardHeroesEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardCaptainsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardCaptainsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardCaptainsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardColonelsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardColonelsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardColonelsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardGeneralsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardGeneralsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardGeneralsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardAdmiralsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardAdmiralsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardAdmiralsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardMonstersEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardMonstersEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardMonstersEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardMilitariesEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardMilitariesEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardMilitariesEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardSpellsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardSpellsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardSpellsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserBooksEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserBooksEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserBooksEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserPetsEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserPetsEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserPetsEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<List<Equipments>> GetAllUserCardSoldiersEquipmentsAsync(string userId, string search, string type, string rare, string set, int limit, int offset, string status)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserCardSoldiersEquipmentsAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserCardSoldiersEquipmentsAsync(userId, search, type, rare, set, limit, offset, status),
            null);
    }

    public Task<int> GetUserCardHeroesEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardHeroesEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardHeroesEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardCaptainsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardCaptainsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardCaptainsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardColonelsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardColonelsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardColonelsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardGeneralsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardGeneralsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardGeneralsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardAdmiralsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardAdmiralsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardAdmiralsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardMonstersEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardMonstersEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardMonstersEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardMilitariesEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardMilitariesEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardMilitariesEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardSoldiersEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardSoldiersEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardSoldiersEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserCardSpellsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserCardSpellsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserCardSpellsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserBooksEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserBooksEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserBooksEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<int> GetUserPetsEquipmentsCountAsync(string userId, string search, string type, string rare, string set)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getUserPetsEquipmentsCountAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetUserPetsEquipmentsCountAsync(userId, search, type, rare, set),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardHeorIdAsync(string userId, string cardHeroId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardHeorIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardHeorIdAsync(userId, cardHeroId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardCaptainIdAsync(string userId, string cardCaptainId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardCaptainIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardCaptainIdAsync(userId, cardCaptainId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardColonelIdAsync(string userId, string cardColonelId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardColonelIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardColonelIdAsync(userId, cardColonelId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardGeneralIdAsync(string userId, string cardGeneralId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardGeneralIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardGeneralIdAsync(userId, cardGeneralId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardAdmiralIdAsync(string userId, string cardAdmiralId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardAdmiralIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardAdmiralIdAsync(userId, cardAdmiralId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardMonsterIdAsync(string userId, string cardMonsterId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardMonsterIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardMonsterIdAsync(userId, cardMonsterId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardMilitaryIdAsync(string userId, string cardMilitaryId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardMilitaryIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardMilitaryIdAsync(userId, cardMilitaryId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardSpellIdAsync(string userId, string cardSpellId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardSpellIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardSpellIdAsync(userId, cardSpellId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByBookIdAsync(string userId, string bookId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByBookIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByBookIdAsync(userId, bookId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByPetIdAsync(string userId, string petId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByPetIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByPetIdAsync(userId, petId),
            null);
    }

    public Task<Equipments> GetAllUserEquipmentsByCardSoldierIdAsync(string userId, string cardSoldierId)
    {
        return _guard.RunForUserAsync(
            "user_equipments.view.getAllUserEquipmentsByCardSoldierIdAsync",
            userId,
            Perm.Of(Module.USER_EQUIPMENTS, Action.VIEW),
            () => _inner.GetAllUserEquipmentsByCardSoldierIdAsync(userId, cardSoldierId),
            null);
    }

}
