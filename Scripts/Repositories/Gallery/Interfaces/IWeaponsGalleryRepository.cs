using System.Collections.Generic;
using System.Threading.Tasks;

public interface IWeaponsGalleryRepository
{
    Task<List<Weapons>> GetWeaponsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetWeaponsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Weapons>> InsertWeaponGalleryAsync(string userId, string Id, Weapons WeaponFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusWeaponGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusWeaponsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarWeaponGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarWeaponGalleryAsync(string userId, string weaponId);
    Task<DatabaseResponseResultDTO<List<(string WeaponId, double CurrentStar)>>> UpdateBatchCurrentStarWeaponsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Weapons>>> InsertBatchWeaponsGalleryAsync(string userId, List<Weapons> weapons);
    Task<Weapons> GetWeaponCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateWeaponGalleryPowerAsync(string userId, string id, Weapons WeaponFromDB);
    Task<Weapons> SumPowerWeaponsGalleryAsync(string userId);
}