using System.Collections.Generic;
using System.Threading.Tasks;

public interface IVehiclesGalleryRepository
{
    Task<List<Vehicles>> GetVehiclesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetVehiclesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Vehicles>> InsertVehicleGalleryAsync(string userId, string Id, Vehicles VehicleFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusVehicleGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusVehiclesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarVehicleGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarVehicleGalleryAsync(string userId, string vehicleId);
    Task<DatabaseResponseResultDTO<List<(string VehicleId, double CurrentStar)>>> UpdateBatchCurrentStarVehiclesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Vehicles>>> InsertBatchVehiclesGalleryAsync(string userId, List<Vehicles> vehicles);
    Task<Vehicles> GetVehicleCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateVehicleGalleryPowerAsync(string userId, string Id, Vehicles VehicleFromDB);
    Task<Vehicles> SumPowerVehiclesGalleryAsync(string userId);
}