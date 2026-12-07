using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class OutfitsGalleryServiceGuard : IOutfitsGalleryService
{
    private readonly OutfitsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public OutfitsGalleryServiceGuard(OutfitsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Outfits>> GetOutfitsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.view.getOutfitsCollectionAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.VIEW),
            () => _inner.GetOutfitsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetOutfitsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "outfits_gallery.view.getOutfitsCountAsync",
            Perm.Of(Module.OUTFITS_GALLERY, Action.VIEW),
            () => _inner.GetOutfitsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOutfitGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.create.insertOutfitGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.CREATE),
            () => _inner.InsertOutfitGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusOutfitGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateStatusOutfitGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusOutfitGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusOutfitsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateBatchStatusOutfitsGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusOutfitsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarOutfitGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateTempStarOutfitGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarOutfitGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarOutfitGalleryAsync(string userId, string outfitId)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateCurrentStarOutfitGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarOutfitGalleryAsync(userId, outfitId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarOutfitsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateBatchCurrentStarOutfitsGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarOutfitsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchOutfitsGalleryAsync(string userId, List<Outfits> outfits)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.create.insertBatchOutfitsGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchOutfitsGalleryAsync(userId, outfits),
            null);
    }

    public Task<Outfits> GetOutfitCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.view.getOutfitCollectionByIdAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.VIEW),
            () => _inner.GetOutfitCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateOutfitGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.update.updateOutfitGalleryPowerAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.UPDATE),
            () => _inner.UpdateOutfitGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Outfits> SumPowerOutfitsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "outfits_gallery.view.sumPowerOutfitsGalleryAsync",
            userId,
            Perm.Of(Module.OUTFITS_GALLERY, Action.VIEW),
            () => _inner.SumPowerOutfitsGalleryAsync(userId),
            null);
    }

}
