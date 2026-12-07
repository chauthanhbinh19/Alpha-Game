using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardAdmiralsGalleryService
{
    Task<List<CardAdmirals>> GetCardAdmiralsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardAdmiralsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardAdmiralGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardAdmiralGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardAdmiralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardAdmiralGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardAdmiralGalleryAsync(string userId, string cardAdmiralId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardAdmiralsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardAdmiralsGalleryAsync(string userId, List<CardAdmirals> cardAdmirals);
    Task<CardAdmirals> GetCardAdmiralCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardAdmiralGalleryPowerAsync(string userId, string Id);
    Task<CardAdmirals> SumPowerCardAdmiralsGalleryAsync(string userId);
}