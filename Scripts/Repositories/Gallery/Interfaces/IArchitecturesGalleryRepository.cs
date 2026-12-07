using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArchitecturesGalleryRepository
{
    Task<List<Architectures>> GetArchitecturesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetArchitecturesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Architectures>> InsertArchitectureGalleryAsync(string userId, string Id, Architectures ArchitectureFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusArchitectureGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArchitecturesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarArchitectureGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarArchitectureGalleryAsync(string userId, string architectureId);
    Task<DatabaseResponseResultDTO<List<(string ArchitectureId, double CurrentStar)>>> UpdateBatchCurrentStarArchitecturesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Architectures>>> InsertBatchArchitecturesGalleryAsync(string userId, List<Architectures> architectures);
    Task<Architectures> GetArchitectureCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateArchitectureGalleryPowerAsync(string userId, string id, Architectures ArchitectureFromDB);
    Task<Architectures> SumPowerArchitecturesGalleryAsync(string userId);
}