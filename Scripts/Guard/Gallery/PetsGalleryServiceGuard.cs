using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PetsGalleryServiceGuard : IPetsGalleryService
{
    private readonly PetsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public PetsGalleryServiceGuard(PetsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Pets>> GetPetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.view.getPetsCollectionAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.VIEW),
            () => _inner.GetPetsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetPetsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "pets_gallery.view.getPetsCountAsync",
            Perm.Of(Module.PETS_GALLERY, Action.VIEW),
            () => _inner.GetPetsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPetGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.create.insertPetGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.CREATE),
            () => _inner.InsertPetGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusPetGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updateStatusPetGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusPetGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updateBatchStatusPetsGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusPetsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarPetGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updateTempStarPetGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarPetGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarPetGalleryAsync(string userId, string petId)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updateCurrentStarPetGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarPetGalleryAsync(userId, petId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarPetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updateBatchCurrentStarPetsGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarPetsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchPetsGalleryAsync(string userId, List<Pets> pets)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.create.insertBatchPetsGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchPetsGalleryAsync(userId, pets),
            null);
    }

    public Task<Pets> GetPetCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.view.getPetCollectionByIdAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.VIEW),
            () => _inner.GetPetCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePetGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.update.updatePetGalleryPowerAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.UPDATE),
            () => _inner.UpdatePetGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Pets> SumPowerPetsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "pets_gallery.view.sumPowerPetsGalleryAsync",
            userId,
            Perm.Of(Module.PETS_GALLERY, Action.VIEW),
            () => _inner.SumPowerPetsGalleryAsync(userId),
            null);
    }

}
