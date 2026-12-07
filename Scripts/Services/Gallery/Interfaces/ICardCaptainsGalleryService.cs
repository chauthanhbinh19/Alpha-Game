using System.Collections.Generic;
using System.Threading.Tasks;

public interface ICardCaptainsGalleryService
{
    Task<List<CardCaptains>> GetCardCaptainsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetCardCaptainsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertCardCaptainGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusCardCaptainGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusCardCaptainsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarCardCaptainGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarCardCaptainGalleryAsync(string userId, string cardCaptainId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarCardCaptainsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchCardCaptainsGalleryAsync(string userId, List<CardCaptains> cardCaptains);
    Task<CardCaptains> GetCardCaptainCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateCardCaptainGalleryPowerAsync(string userId, string Id);
    Task<CardCaptains> SumPowerCardCaptainsGalleryAsync(string userId);
}