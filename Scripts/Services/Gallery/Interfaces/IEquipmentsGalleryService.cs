using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEquipmentsGalleryService
{
    Task<List<Equipments>> GetEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetEquipmentsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertEquipmentGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusEquipmentGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEquipmentsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarEquipmentGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarEquipmentGalleryAsync(string userId, string equipmentId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarEquipmentsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchEquipmentsGalleryAsync(string userId, List<Equipments> equipments);
    Task<Equipments> GetEquipmentCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentGalleryPowerAsync(string userId, string Id);
    Task<Equipments> SumPowerEquipmentsGalleryAsync(string userId);
}