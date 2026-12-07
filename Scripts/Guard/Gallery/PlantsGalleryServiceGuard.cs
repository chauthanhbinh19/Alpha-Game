using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PlantsGalleryServiceGuard : IPlantsGalleryService
{
    private readonly PlantsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public PlantsGalleryServiceGuard(PlantsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Plants>> GetPlantsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.view.getPlantsCollectionAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.VIEW),
            () => _inner.GetPlantsCollectionAsync(userId, search, pageSize, offset, rare),
            null);
    }

    public Task<int> GetPlantsCountAsync(string search, string rare)
    {
        return _guard.RunAsync(
            "plants_gallery.view.getPlantsCountAsync",
            Perm.Of(Module.PLANTS_GALLERY, Action.VIEW),
            () => _inner.GetPlantsCountAsync(search, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPlantGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.create.insertPlantGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.CREATE),
            () => _inner.InsertPlantGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusPlantGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updateStatusPlantGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusPlantGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPlantsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updateBatchStatusPlantsGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusPlantsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPlantGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updateTempStarPlantGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarPlantGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPlantGalleryAsync(string userId, string plantId)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updateCurrentStarPlantGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarPlantGalleryAsync(userId, plantId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPlantsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updateBatchCurrentStarPlantsGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarPlantsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchPlantsGalleryAsync(string userId, List<Plants> plants)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.create.insertBatchPlantsGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchPlantsGalleryAsync(userId, plants),
            null);
    }

    public Task<Plants> GetPlantCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.view.getPlantCollectionByIdAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.VIEW),
            () => _inner.GetPlantCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePlantGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.update.updatePlantGalleryPowerAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.UPDATE),
            () => _inner.UpdatePlantGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Plants> SumPowerPlantsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "plants_gallery.view.sumPowerPlantsGalleryAsync",
            userId,
            Perm.Of(Module.PLANTS_GALLERY, Action.VIEW),
            () => _inner.SumPowerPlantsGalleryAsync(userId),
            null);
    }

}
