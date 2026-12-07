using System.Collections.Generic;
using System.Threading.Tasks;

public interface IOutfitsGalleryService
{
    Task<List<Outfits>> GetOutfitsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetOutfitsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOutfitGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusOutfitGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusOutfitsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarOutfitGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarOutfitGalleryAsync(string userId, string outfitId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarOutfitsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchOutfitsGalleryAsync(string userId, List<Outfits> outfits);
    Task<Outfits> GetOutfitCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateOutfitGalleryPowerAsync(string userId, string id);
    Task<Outfits> SumPowerOutfitsGalleryAsync(string userId);
}