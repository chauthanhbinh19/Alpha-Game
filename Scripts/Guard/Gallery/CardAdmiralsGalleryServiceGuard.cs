using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class CardAdmiralsGalleryServiceGuard : ICardAdmiralsGalleryService
{
    private readonly CardAdmiralsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public CardAdmiralsGalleryServiceGuard(CardAdmiralsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<CardAdmirals>> GetCardAdmiralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.view.getCardAdmiralsCollectionAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.VIEW),
            () => _inner.GetCardAdmiralsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetCardAdmiralsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "card_admirals_gallery.view.getCardAdmiralsCountAsync",
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.VIEW),
            () => _inner.GetCardAdmiralsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertCardAdmiralGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.create.insertCardAdmiralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.CREATE),
            () => _inner.InsertCardAdmiralGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardAdmiralGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateStatusCardAdmiralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusCardAdmiralGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardAdmiralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateBatchStatusCardAdmiralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusCardAdmiralsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardAdmiralGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateTempStarCardAdmiralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarCardAdmiralGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardAdmiralGalleryAsync(string userId, string cardAdmiralId)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateCurrentStarCardAdmiralGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarCardAdmiralGalleryAsync(userId, cardAdmiralId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardAdmiralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateBatchCurrentStarCardAdmiralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarCardAdmiralsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchCardAdmiralsGalleryAsync(string userId, List<CardAdmirals> cardAdmirals)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.create.insertBatchCardAdmiralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchCardAdmiralsGalleryAsync(userId, cardAdmirals),
            null);
    }

    public Task<CardAdmirals> GetCardAdmiralCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.view.getCardAdmiralCollectionByIdAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.VIEW),
            () => _inner.GetCardAdmiralCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCardAdmiralGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.update.updateCardAdmiralGalleryPowerAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCardAdmiralGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<CardAdmirals> SumPowerCardAdmiralsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "card_admirals_gallery.view.sumPowerCardAdmiralsGalleryAsync",
            userId,
            Perm.Of(Module.CARD_ADMIRALS_GALLERY, Action.VIEW),
            () => _inner.SumPowerCardAdmiralsGalleryAsync(userId),
            null);
    }

}
