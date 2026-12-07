using System.Collections.Generic;
using System.Threading.Tasks;

public interface IVehiclesGalleryService
{
    Task<List<Vehicles>> GetVehiclesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetVehiclesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertVehicleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusVehicleGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusVehiclesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarVehicleGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarVehicleGalleryAsync(string userId, string vehicleId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarVehiclesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchVehiclesGalleryAsync(string userId, List<Vehicles> vehicles);
    Task<Vehicles> GetVehicleCollectionByIdAsync(string userId, string vehicleId);
    Task<DatabaseResponseResultDTO<bool>> UpdateVehicleGalleryPowerAsync(string userId, string Id);
    Task<Vehicles> SumPowerVehiclesGalleryAsync(string userId);
}