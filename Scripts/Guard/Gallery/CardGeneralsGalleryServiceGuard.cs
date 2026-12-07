using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardGeneralsGalleryServiceGuard : ICardGeneralsGalleryService
{
    private readonly CardGeneralsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardGeneralsGalleryServiceGuard(CardGeneralsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardGenerals>> GetCardGeneralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.view.getCardGeneralsCollectionAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.VIEW),
            () => _inner.GetCardGeneralsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardGeneralsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_generals_gallery.view.getCardGeneralsCountAsync",
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.VIEW),
            () => _inner.GetCardGeneralsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardGeneralGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.create.insertCardGeneralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.CREATE),
            () => _inner.InsertCardGeneralGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardGeneralGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateStatusCardGeneralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardGeneralGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardGeneralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateBatchStatusCardGeneralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardGeneralsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardGeneralGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateTempStarCardGeneralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardGeneralGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardGeneralGalleryAsync(string userId, string cardGeneralId)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateCurrentStarCardGeneralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardGeneralGalleryAsync(userId, cardGeneralId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardGeneralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateBatchCurrentStarCardGeneralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardGeneralsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardGeneralsGalleryAsync(string userId, List<CardGenerals> cardGenerals)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.create.insertBatchCardGeneralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardGeneralsGalleryAsync(userId, cardGenerals),
            null);
    }

    public Task<CardGenerals> GetCardGeneralCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.view.getCardGeneralCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.VIEW),
            () => _inner.GetCardGeneralCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardGeneralGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.update.updateCardGeneralGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardGeneralGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardGenerals> SumPowerCardGeneralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_generals_gallery.view.sumPowerCardGeneralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_GENERALS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardGeneralsGalleryAsync(userId),
            null);
    }

}
