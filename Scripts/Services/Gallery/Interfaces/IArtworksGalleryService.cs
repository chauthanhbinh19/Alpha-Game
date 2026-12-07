using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArtworksGalleryService
{
    Task<List<Artworks>> GetArtworksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetArtworksCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertArtworkGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtworkGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtworksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarArtworkGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarArtworkGalleryAsync(string userId, string artworkId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarArtworksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchArtworksGalleryAsync(string userId, List<Artworks> artworks);
    Task<Artworks> GetArtworkCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateArtworkGalleryPowerAsync(string userId, string Id);
    Task<Artworks> SumPowerArtworksGalleryAsync(string userId);
}
