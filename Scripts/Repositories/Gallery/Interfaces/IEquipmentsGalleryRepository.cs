using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IEquipmentsGalleryRepository
{
    Task<List<Equipments>> GetEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetEquipmentsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Equipments>> InsertEquipmentGalleryAsync(string userId, string Id, Equipments EquipmentFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusEquipmentGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEquipmentsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarEquipmentGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarEquipmentGalleryAsync(string userId, string equipmentId);
    Task<DatabaseResponseResultDTO<List<(string EquipmentId, double CurrentStar)>>> UpdateBatchCurrentStarEquipmentsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Equipments>>> InsertBatchEquipmentsGalleryAsync(string userId, List<Equipments> equipments);
    Task<Equipments> GetEquipmentCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentGalleryPowerAsync(string userId, string Id, Equipments EquipmentFromDB);
    Task<Equipments> SumPowerEquipmentsGalleryAsync(string userId);
}