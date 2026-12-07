using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class VehiclesGalleryServiceGuard : IVehiclesGalleryService
{
    private readonly VehiclesGalleryService _inner;
    private readonly ServiceGuard _guard;

    public VehiclesGalleryServiceGuard(VehiclesGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Vehicles>> GetVehiclesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.view.getVehiclesCollectionAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.VIEW),
            () => _inner.GetVehiclesCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetVehiclesCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "vehicles_gallery.view.getVehiclesCountAsync",
            Perm.Of(Module.VEHICLES_GALLERY, Action.VIEW),
            () => _inner.GetVehiclesCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertVehicleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.create.insertVehicleGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.CREATE),
            () => _inner.InsertVehicleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusVehicleGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateStatusVehicleGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusVehicleGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusVehiclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateBatchStatusVehiclesGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusVehiclesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarVehicleGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateTempStarVehicleGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarVehicleGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarVehicleGalleryAsync(string userId, string vehicleId)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateCurrentStarVehicleGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarVehicleGalleryAsync(userId, vehicleId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarVehiclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateBatchCurrentStarVehiclesGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarVehiclesGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchVehiclesGalleryAsync(string userId, List<Vehicles> vehicles)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.create.insertBatchVehiclesGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.CREATE),
            () => _inner.InsertBatchVehiclesGalleryAsync(userId, vehicles),
            null);
    }

    public Task<Vehicles> GetVehicleCollectionByIdAsync(string userId, string vehicleId)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.view.getVehicleCollectionByIdAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.VIEW),
            () => _inner.GetVehicleCollectionByIdAsync(userId, vehicleId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateVehicleGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.update.updateVehicleGalleryPowerAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.UPDATE),
            () => _inner.UpdateVehicleGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Vehicles> SumPowerVehiclesGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "vehicles_gallery.view.sumPowerVehiclesGalleryAsync",
            userId,
            Perm.Of(Module.VEHICLES_GALLERY, Action.VIEW),
            () => _inner.SumPowerVehiclesGalleryAsync(userId),
            null);
    }

}
