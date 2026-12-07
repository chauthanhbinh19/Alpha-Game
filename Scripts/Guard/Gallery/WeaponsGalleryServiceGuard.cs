using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class WeaponsGalleryServiceGuard : IWeaponsGalleryService
{
    private readonly WeaponsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public WeaponsGalleryServiceGuard(WeaponsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Weapons>> GetWeaponsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.view.getWeaponsCollectionAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.VIEW),
            () => _inner.GetWeaponsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetWeaponsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "weapons_gallery.view.getWeaponsCountAsync",
            Perm.Of(Module.WEAPONS_GALLERY, Action.VIEW),
            () => _inner.GetWeaponsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertWeaponGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.create.insertWeaponGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.CREATE),
            () => _inner.InsertWeaponGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusWeaponGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateStatusWeaponGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusWeaponGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusWeaponsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateBatchStatusWeaponsGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusWeaponsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarWeaponGalleryAsync(string userId, string id, double star)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateTempStarWeaponGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarWeaponGalleryAsync(userId, id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarWeaponGalleryAsync(string userId, string weaponId)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateCurrentStarWeaponGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarWeaponGalleryAsync(userId, weaponId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarWeaponsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateBatchCurrentStarWeaponsGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarWeaponsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchWeaponsGalleryAsync(string userId, List<Weapons> weapons)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.create.insertBatchWeaponsGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchWeaponsGalleryAsync(userId, weapons),
            null);
    }

    public Task<Weapons> GetWeaponCollectionByIdAsync(string userId, string weaponId)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.view.getWeaponCollectionByIdAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.VIEW),
            () => _inner.GetWeaponCollectionByIdAsync(userId, weaponId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateWeaponGalleryPowerAsync(string userId, string id)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.update.updateWeaponGalleryPowerAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.UPDATE),
            () => _inner.UpdateWeaponGalleryPowerAsync(userId, id),
            null);
    }

    public Task<Weapons> SumPowerWeaponsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "weapons_gallery.view.sumPowerWeaponsGalleryAsync",
            userId,
            Perm.Of(Module.WEAPONS_GALLERY, Action.VIEW),
            () => _inner.SumPowerWeaponsGalleryAsync(userId),
            null);
    }

}
