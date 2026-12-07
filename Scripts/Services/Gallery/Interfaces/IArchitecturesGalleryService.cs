using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArchitecturesGalleryService
{
    Task<List<Architectures>> GetArchitecturesCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetArchitecturesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertArchitectureGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusArchitectureGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArchitecturesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArchitectureGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArchitectureGalleryAsync(string userId, string architectureId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArchitecturesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchArchitecturesGalleryAsync(string userId, List<Architectures> architectures);
    Task<Architectures> GetArchitectureCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateArchitectureGalleryPowerAsync(string userId, string id);
    Task<Architectures> SumPowerArchitecturesGalleryAsync(string userId);
}