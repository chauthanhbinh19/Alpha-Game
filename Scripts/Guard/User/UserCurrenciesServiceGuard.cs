using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserCurrenciesServiceGuard : IUserCurrenciesService
{
    private readonly UserCurrenciesService _inner;
    private readonly ServiceGuard _guard;

    public UserCurrenciesServiceGuard(UserCurrenciesService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Currencies>> GetUserCurrencyAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_currencies.view.getUserCurrencyAsync",
            userId,
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCurrencyAsync(userId),
            null);
    }

    public Task<Currencies> GetUserCurrencyByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_currencies.view.getUserCurrencyByIdAsync",
            userId,
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCurrencyByIdAsync(userId, Id),
            null);
    }

    public Task<Currencies> GetUserCurrencyByNameAsync(string userId, string currencyName)
    {
        return _guard.RunForUserAsync(
            "user_currencies.view.getUserCurrencyByNameAsync",
            userId,
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCurrencyByNameAsync(userId, currencyName),
            null);
    }

    public async Task InitiateUserCurrencyAsync(string userId)
    {
        await _guard.RunForUserAsync<bool>(
            "user_currencies.update.initiateUserCurrencyAsync",
            userId,
            Perm.Of(Module.USER_CURRENCIES, Action.UPDATE),
            async () => { await _inner.InitiateUserCurrencyAsync(userId); return true; },
            null);
    }

    public async Task UpdateUserCurrencyAsync(string userId, string currency_id, double price)
    {
        await _guard.RunForUserAsync<bool>(
            "user_currencies.update.updateUserCurrencyAsync",
            userId,
            Perm.Of(Module.USER_CURRENCIES, Action.UPDATE),
            async () => { await _inner.UpdateUserCurrencyAsync(userId, currency_id, price); return true; },
            null);
    }

    public Task<List<Currencies>> GetEquipmentsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getEquipmentsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetEquipmentsCurrencyAsync(type),
            null);
    }

    public Task<Currencies> GetEquipmentsPriceAsync(string type, string equipment_id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getEquipmentsPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetEquipmentsPriceAsync(type, equipment_id),
            null);
    }

    public Task<Currencies> GetUserEquipmentsPriceAsync(string type, string equipment_id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserEquipmentsPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserEquipmentsPriceAsync(type, equipment_id),
            null);
    }

    public Task<Currencies> GetUserAvatarPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserAvatarPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserAvatarPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardHeroPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardHeroPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardHeroPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardCaptainPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardCaptainPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardCaptainPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardColonelPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardColonelPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardColonelPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardGeneralPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardGeneralPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardGeneralPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardAdmiralPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardAdmiralPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardAdmiralPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardMonsterPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardMonsterPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardMonsterPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardMilitaryPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardMilitaryPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardMilitaryPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardSpellPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardSpellPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardSpellPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserBookPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserBookPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserBookPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserAchievementPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserAchievementPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserAchievementPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserBorderPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserBorderPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserBorderPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCollaborationPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCollaborationPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCollaborationPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCollaborationEquipmentPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCollaborationEquipmentPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCollaborationEquipmentPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserItemPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserItemPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserItemPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserMagicFormationCirclePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserMagicFormationCirclePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserMagicFormationCirclePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserMedalPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserMedalPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserMedalPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserPetPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserPetPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserPetPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserRelicPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserRelicPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserRelicPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserSkillPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserSkillPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserSkillPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserSymbolPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserSymbolPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserSymbolPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserTitlePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserTitlePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserTitlePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserTalismanPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserTalismanPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserTalismanPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserPuppetPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserPuppetPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserPuppetPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserAlchemyPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserAlchemyPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserAlchemyPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserForgePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserForgePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserForgePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardLifePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardLifePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardLifePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserArtworkPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserArtworkPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserArtworkPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserSpiritBeastPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserSpiritBeastPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserSpiritBeastPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserSpiritCardPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserSpiritCardPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserSpiritCardPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserArtifactPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserArtifactPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserArtifactPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserArchitecturePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserArchitecturePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserArchitecturePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserTechnologyPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserTechnologyPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserTechnologyPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserVehiclePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserVehiclePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserVehiclePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCorePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCorePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCorePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserWeaponPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserWeaponPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserWeaponPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserRobotPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserRobotPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserRobotPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserBadgePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserBadgePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserBadgePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserMechaBeastPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserMechaBeastPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserMechaBeastPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserRunePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserRunePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserRunePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserFurniturePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserFurniturePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserFurniturePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserFoodPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserFoodPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserFoodPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserBeveragePriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserBeveragePriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserBeveragePriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserBuildingPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserBuildingPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserBuildingPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserPlantPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserPlantPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserPlantPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserFashionPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserFashionPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserFashionPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserEmojiPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserEmojiPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserEmojiPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserCardSoldierPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserCardSoldierPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserCardSoldierPriceAsync(Id),
            null);
    }

    public Task<Currencies> GetUserOutfitPriceAsync(string Id)
    {
        return _guard.RunAsync(
            "user_currencies.view.getUserOutfitPriceAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetUserOutfitPriceAsync(Id),
            null);
    }

    public Task<List<Currencies>> GetAchievementsCurrencyAsync()
    {
        return _guard.RunAsync(
            "user_currencies.view.getAchievementsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetAchievementsCurrencyAsync(),
            null);
    }

    public Task<List<Currencies>> GetAvatarsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getAvatarsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetAvatarsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetBooksCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getBooksCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetBooksCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardHeroesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardHeroesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardHeroesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardCaptainsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardCaptainsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardCaptainsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardColonelsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardColonelsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardColonelsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardGeneralsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardGeneralsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardGeneralsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardAdmiralsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardAdmiralsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardAdmiralsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardMonstersCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardMonstersCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardMonstersCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardMilitariesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardMilitariesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardMilitariesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardSpellsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardSpellsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardSpellsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCollaborationsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCollaborationsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCollaborationsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCollaborationEquipmentsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCollaborationEquipmentsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCollaborationEquipmentsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetBordersCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getBordersCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetBordersCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetItemsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getItemsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetItemsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetMagicFormationCirclesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getMagicFormationCirclesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetMagicFormationCirclesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetMedalsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getMedalsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetMedalsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetPetsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getPetsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetPetsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetRelicsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getRelicsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetRelicsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetSkillsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getSkillsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetSkillsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetSymbolsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getSymbolsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetSymbolsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetTitlesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getTitlesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetTitlesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetTalismansCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getTalismansCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetTalismansCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetPuppetsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getPuppetsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetPuppetsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetAlchemiesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getAlchemiesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetAlchemiesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetForgesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getForgesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetForgesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardLivesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardLivesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardLivesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetArtworksCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getArtworksCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetArtworksCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetSpiritBeastsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getSpiritBeastsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetSpiritBeastsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetSpiritCardsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getSpiritCardsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetSpiritCardsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetArtifactsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getArtifactsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetArtifactsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetArchitecturesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getArchitecturesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetArchitecturesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetTechnologiesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getTechnologiesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetTechnologiesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetVehiclesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getVehiclesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetVehiclesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCoresCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCoresCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCoresCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetWeaponsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getWeaponsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetWeaponsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetRobotsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getRobotsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetRobotsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetBadgesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getBadgesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetBadgesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetMechaBeastsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getMechaBeastsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetMechaBeastsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetRunesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getRunesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetRunesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetFurnituresCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getFurnituresCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetFurnituresCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetFoodsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getFoodsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetFoodsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetBeveragesCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getBeveragesCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetBeveragesCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetBuildingsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getBuildingsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetBuildingsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetPlantsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getPlantsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetPlantsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetFashionsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getFashionsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetFashionsCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetEmojisCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getEmojisCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetEmojisCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetCardSoldiersCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getCardSoldiersCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetCardSoldiersCurrencyAsync(type),
            null);
    }

    public Task<List<Currencies>> GetOutfitsCurrencyAsync(string type)
    {
        return _guard.RunAsync(
            "user_currencies.view.getOutfitsCurrencyAsync",
            Perm.Of(Module.USER_CURRENCIES, Action.VIEW),
            () => _inner.GetOutfitsCurrencyAsync(type),
            null);
    }

}
