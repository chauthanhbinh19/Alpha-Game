using System.Collections.Generic;
using System.Threading.Tasks;

public interface IWeaponsGalleryService
{
    Task<List<Weapons>> GetWeaponsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetWeaponsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertWeaponGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusWeaponGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusWeaponsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarWeaponGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarWeaponGalleryAsync(string userId, string weaponId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarWeaponsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchWeaponsGalleryAsync(string userId, List<Weapons> weapons);
    Task<Weapons> GetWeaponCollectionByIdAsync(string userId, string weaponId);
    Task<DatabaseResponseResultDTO<bool>> UpdateWeaponGalleryPowerAsync(string userId, string id);
    Task<Weapons> SumPowerWeaponsGalleryAsync(string userId);
}