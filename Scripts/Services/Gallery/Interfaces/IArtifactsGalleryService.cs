using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArtifactsGalleryService
{
    Task<List<Artifacts>> GetArtifactsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetArtifactsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertArtifactGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtifactGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtifactsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArtifactGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArtifactGalleryAsync(string userId, string artifactId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArtifactsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchArtifactsGalleryAsync(string userId, List<Artifacts> artifacts);
    Task<Artifacts> GetArtifactCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateArtifactGalleryPowerAsync(string userId, string id);
    Task<Artifacts> SumPowerArtifactsGalleryAsync(string userId);
}