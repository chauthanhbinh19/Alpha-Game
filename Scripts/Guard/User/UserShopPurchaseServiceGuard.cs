using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserShopPurchaseServiceGuard : IUserShopPurchaseService
{
    private readonly UserShopPurchaseService _inner;
    private readonly ServiceGuard _guard;

    public UserShopPurchaseServiceGuard(UserShopPurchaseService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<DatabaseResponseResultDTO<bool>> PurchaseObjectFromShop(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.update.purchaseObjectFromShop",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.UPDATE),
            () => _inner.PurchaseObjectFromShop(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardHeroAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardHeroAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardHeroAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAchievementAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserAchievementAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserAchievementAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBookAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserBookAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserBookAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPetAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserPetAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserPetAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardCaptainAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardCaptainAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardCaptainAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationEquipmentAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCollaborationEquipmentAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationEquipmentAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMilitaryAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardMilitaryAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMilitaryAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSpellAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardSpellAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSpellAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCollaborationAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCollaborationAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCollaborationAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardMonsterAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardMonsterAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardMonsterAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEquipmentAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserEquipmentAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserEquipmentAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMedalAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserMedalAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserMedalAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSkillAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserSkillAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserSkillAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSymbolAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserSymbolAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserSymbolAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTitleAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserTitleAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserTitleAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMagicFormationCircleAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserMagicFormationCircleAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserMagicFormationCircleAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRelicAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserRelicAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserRelicAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardColonelAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardColonelAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardColonelAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardGeneralAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardGeneralAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardGeneralAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardAdmiralAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardAdmiralAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardAdmiralAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardSoldierAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardSoldierAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardSoldierAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBorderAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserBorderAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserBorderAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTalismanAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserTalismanAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserTalismanAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPuppetAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserPuppetAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserPuppetAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAlchemyAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserAlchemyAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserAlchemyAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserForgeAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserForgeAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserForgeAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCardLifeAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCardLifeAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCardLifeAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtworkAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserArtworkAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtworkAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritBeastAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserSpiritBeastAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritBeastAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAvatarAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserAvatarAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserAvatarAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritCardAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserSpiritCardAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserSpiritCardAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArtifactAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserArtifactAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserArtifactAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArchitectureAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserArchitectureAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserArchitectureAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserTechnologyAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserTechnologyAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserTechnologyAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserVehicleAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserVehicleAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserVehicleAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCoreAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserCoreAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserCoreAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserWeaponAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserWeaponAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserWeaponAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRobotAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserRobotAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserRobotAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBadgeAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserBadgeAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserBadgeAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMechaBeastAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserMechaBeastAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserMechaBeastAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRuneAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserRuneAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserRuneAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFurnitureAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserFurnitureAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserFurnitureAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFoodAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserFoodAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserFoodAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeverageAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserBeverageAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserBeverageAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBuildingAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserBuildingAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserBuildingAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPlantAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserPlantAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserPlantAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserFashionAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserFashionAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserFashionAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserEmojiAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserEmojiAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserEmojiAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserOutfitAsync(string userId, ShopDTO shopDTO, int purchaseCount)
    {
        return _guard.RunForUserAsync(
            "user_shop_purchase.create.insertOrUpdateUserOutfitAsync",
            userId,
            Perm.Of(Module.USER_SHOP_PURCHASE, Action.CREATE),
            () => _inner.InsertOrUpdateUserOutfitAsync(userId, shopDTO, purchaseCount),
            shopDTO);
    }

}
