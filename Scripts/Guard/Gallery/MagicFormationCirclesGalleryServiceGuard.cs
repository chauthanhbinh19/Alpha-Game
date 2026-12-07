using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class MagicFormationCirclesGalleryServiceGuard : IMagicFormationCirclesGalleryService
{
    private readonly MagicFormationCirclesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public MagicFormationCirclesGalleryServiceGuard(MagicFormationCirclesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<MagicFormationCircles>> GetMagicFormationCirclesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.view.getMagicFormationCirclesCollectionAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.VIEW),
            () => _inner.GetMagicFormationCirclesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetMagicFormationCirclesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "magic_formation_circles_gallery.view.getMagicFormationCirclesCountAsync",
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.VIEW),
            () => _inner.GetMagicFormationCirclesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertMagicFormationCircleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.create.insertMagicFormationCircleGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.CREATE),
            () => _inner.InsertMagicFormationCircleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusMagicFormationCircleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateStatusMagicFormationCircleGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusMagicFormationCircleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMagicFormationCirclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateBatchStatusMagicFormationCirclesGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusMagicFormationCirclesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarMagicFormationCircleGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateTempStarMagicFormationCircleGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarMagicFormationCircleGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarMagicFormationCircleGalleryAsync(string userId, string magicFormationCircleId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateCurrentStarMagicFormationCircleGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarMagicFormationCircleGalleryAsync(userId, magicFormationCircleId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarMagicFormationCirclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateBatchCurrentStarMagicFormationCirclesGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarMagicFormationCirclesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchMagicFormationCirclesGalleryAsync(string userId, List<MagicFormationCircles> magicFormationCircles)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.create.insertBatchMagicFormationCirclesGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchMagicFormationCirclesGalleryAsync(userId, magicFormationCircles),
            null);
    }

    public Task<MagicFormationCircles> GetMagicFormationCircleCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.view.getMagicFormationCircleCollectionByIdAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.VIEW),
            () => _inner.GetMagicFormationCircleCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateMagicFormationCircleGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.update.updateMagicFormationCircleGalleryPowerAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateMagicFormationCircleGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<MagicFormationCircles> SumPowerMagicFormationCirclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "magic_formation_circles_gallery.view.sumPowerMagicFormationCirclesGalleryAsync",
            userId,
            Perm.Of(Module.MAGIC_FORMATION_CIRCLES_GALLERY, Action.VIEW),
            () => _inner.SumPowerMagicFormationCirclesGalleryAsync(userId),
            null);
    }

}
