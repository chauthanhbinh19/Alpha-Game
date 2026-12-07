using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardSoldiersGalleryServiceGuard : ICardSoldiersGalleryService
{
    private readonly CardSoldiersGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardSoldiersGalleryServiceGuard(CardSoldiersGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardSoldiers>> GetCardSoldiersCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.view.getCardSoldiersCollectionAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.VIEW),
            () => _inner.GetCardSoldiersCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardSoldiersCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_soldiers_gallery.view.getCardSoldiersCountAsync",
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.VIEW),
            () => _inner.GetCardSoldiersCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardSoldierGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.create.insertCardSoldierGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.CREATE),
            () => _inner.InsertCardSoldierGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardSoldierGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateStatusCardSoldierGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardSoldierGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardSoldiersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateBatchStatusCardSoldiersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardSoldiersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardSoldierGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateTempStarCardSoldierGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardSoldierGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardSoldierGalleryAsync(string userId, string cardSoldierId)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateCurrentStarCardSoldierGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardSoldierGalleryAsync(userId, cardSoldierId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardSoldiersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateBatchCurrentStarCardSoldiersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardSoldiersGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardSoldiersGalleryAsync(string userId, List<CardSoldiers> cardSoldiers)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.create.insertBatchCardSoldiersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardSoldiersGalleryAsync(userId, cardSoldiers),
            null);
    }

    public Task<CardSoldiers> GetCardSoldierCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.view.getCardSoldierCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.VIEW),
            () => _inner.GetCardSoldierCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardSoldierGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.update.updateCardSoldierGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardSoldierGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardSoldiers> SumPowerCardSoldiersGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_soldiers_gallery.view.sumPowerCardSoldiersGalleryAsync",
            userId,
            Perm.Of(Module.CARD_SOLDIERS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardSoldiersGalleryAsync(userId),
            null);
    }

}
