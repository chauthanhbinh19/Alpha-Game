using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAlchemiesGalleryService
{
    Task<List<Alchemies>> GetAlchemiesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetAlchemyCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertAlchemyGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAlchemyGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAlchemiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarAlchemyGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarAlchemyGalleryAsync(string userId, string alchemyId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarAlchemiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchAlchemiesGalleryAsync(string userId, List<Alchemies> alchemies);
    Task<Alchemies> GetAlchemyCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAlchemyGalleryPowerAsync(string userId, string Id);
    Task<Alchemies> SumPowerAlchemiesGalleryAsync(string userId);
}
