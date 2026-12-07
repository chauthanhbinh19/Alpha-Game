using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardColonelsGalleryServiceGuard : ICardColonelsGalleryService
{
    private readonly CardColonelsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardColonelsGalleryServiceGuard(CardColonelsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardColonels>> GetCardColonelsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.view.getCardColonelsCollectionAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.VIEW),
            () => _inner.GetCardColonelsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardColonelsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_colonels_gallery.view.getCardColonelsCountAsync",
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.VIEW),
            () => _inner.GetCardColonelsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardColonelGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.create.insertCardColonelGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.CREATE),
            () => _inner.InsertCardColonelGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardColonelGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateStatusCardColonelGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardColonelGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardColonelsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateBatchStatusCardColonelsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardColonelsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardColonelGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateTempStarCardColonelGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardColonelGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardColonelGalleryAsync(string userId, string cardColonelId)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateCurrentStarCardColonelGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardColonelGalleryAsync(userId, cardColonelId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardColonelsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateBatchCurrentStarCardColonelsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardColonelsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardColonelsGalleryAsync(string userId, List<CardColonels> cardColonels)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.create.insertBatchCardColonelsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardColonelsGalleryAsync(userId, cardColonels),
            null);
    }

    public Task<CardColonels> GetCardColonelCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.view.getCardColonelCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.VIEW),
            () => _inner.GetCardColonelCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardColonelGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.update.updateCardColonelGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardColonelGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardColonels> SumPowerCardColonelsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_colonels_gallery.view.sumPowerCardColonelsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_COLONELS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardColonelsGalleryAsync(userId),
            null);
    }

}
