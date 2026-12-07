using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SpiritCardsGalleryServiceGuard : ISpiritCardsGalleryService
{
    private readonly SpiritCardsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public SpiritCardsGalleryServiceGuard(SpiritCardsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<SpiritCards>> GetSpiritCardsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.view.getSpiritCardsCollectionAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritCardsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetSpiritCardsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "spirit_cards_gallery.view.getSpiritCardsCountAsync",
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritCardsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSpiritCardGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.create.insertSpiritCardGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.CREATE),
            () => _inner.InsertSpiritCardGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritCardGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateStatusSpiritCardGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusSpiritCardGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritCardsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateBatchStatusSpiritCardsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusSpiritCardsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSpiritCardGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateTempStarSpiritCardGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarSpiritCardGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSpiritCardGalleryAsync(string userId, string spiritCardId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateCurrentStarSpiritCardGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarSpiritCardGalleryAsync(userId, spiritCardId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSpiritCardsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateBatchCurrentStarSpiritCardsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarSpiritCardsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchSpiritCardsGalleryAsync(string userId, List<SpiritCards> spiritCards)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.create.insertBatchSpiritCardsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchSpiritCardsGalleryAsync(userId, spiritCards),
            null);
    }

    public Task<SpiritCards> GetSpiritCardCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.view.getSpiritCardCollectionByIdAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.VIEW),
            () => _inner.GetSpiritCardCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSpiritCardGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.update.updateSpiritCardGalleryPowerAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.UPDATE),
            () => _inner.UpdateSpiritCardGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<SpiritCards> SumPowerSpiritCardsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "spirit_cards_gallery.view.sumPowerSpiritCardsGalleryAsync",
            userId,
            Perm.Of(Module.SPIRIT_CARDS_GALLERY, Action.VIEW),
            () => _inner.SumPowerSpiritCardsGalleryAsync(userId),
            null);
    }

}
