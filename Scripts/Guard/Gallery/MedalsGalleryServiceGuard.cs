using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MedalsGalleryServiceGuard : IMedalsGalleryService
{
    private readonly MedalsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public MedalsGalleryServiceGuard(MedalsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Medals>> GetMedalsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.view.getMedalsCollectionAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.VIEW),
            () => _inner.GetMedalsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetMedalsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "medals_gallery.view.getMedalsCountAsync",
            Perm.Of(Module.MEDALS_GALLERY, Action.VIEW),
            () => _inner.GetMedalsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMedalGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.create.insertMedalGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.CREATE),
            () => _inner.InsertMedalGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusMedalGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateStatusMedalGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusMedalGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMedalsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateBatchStatusMedalsGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusMedalsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMedalGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateTempStarMedalGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarMedalGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMedalGalleryAsync(string userId, string medalId)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateCurrentStarMedalGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarMedalGalleryAsync(userId, medalId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMedalsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateBatchCurrentStarMedalsGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarMedalsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchMedalsGalleryAsync(string userId, List<Medals> medals)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.create.insertBatchMedalsGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchMedalsGalleryAsync(userId, medals),
            null);
    }

    public Task<Medals> GetMedalCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.view.getMedalCollectionByIdAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.VIEW),
            () => _inner.GetMedalCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMedalGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.update.updateMedalGalleryPowerAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.UPDATE),
            () => _inner.UpdateMedalGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Medals> SumPowerMedalsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "medals_gallery.view.sumPowerMedalsGalleryAsync",
            userId,
            Perm.Of(Module.MEDALS_GALLERY, Action.VIEW),
            () => _inner.SumPowerMedalsGalleryAsync(userId),
            null);
    }

}
