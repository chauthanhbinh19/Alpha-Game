using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArtworksGalleryRepository
{
    Task<List<Artworks>> GetArtworksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetArtworksCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Artworks>> InsertArtworkGalleryAsync(string userId, string Id, Artworks ArtworkFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusArtworkGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusArtworksGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarArtworkGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarArtworkGalleryAsync(string userId, string artworkId);
    Task<DatabaseResponseResultDTO<List<(string ArtworkId, double CurrentStar)>>> UpdateBatchCurrentStarArtworksGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Artworks>>> InsertBatchArtworksGalleryAsync(string userId, List<Artworks> artworks);
    Task<Artworks> GetArtworkCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateArtworkGalleryPowerAsync(string userId, string Id, Artworks ArtworkFromDB);
    Task<Artworks> SumPowerArtworksGalleryAsync(string userId);
}
