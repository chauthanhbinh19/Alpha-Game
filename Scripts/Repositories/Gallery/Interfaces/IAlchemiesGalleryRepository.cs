using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IAlchemiesGalleryRepository
{
    Task<List<Alchemies>> GetAlchemiesCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetAlchemyCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Alchemies>> InsertAlchemyGalleryAsync(string userId, string Id, Alchemies AlchemyFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusAlchemyGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusAlchemiesGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarAlchemyGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarAlchemyGalleryAsync(string userId, string alchemyId);
    Task<DatabaseResponseResultDTO<List<(string AlchemyId, double CurrentStar)>>> UpdateBatchCurrentStarAlchemiesGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Alchemies>>> InsertBatchAlchemiesGalleryAsync(string userId, List<Alchemies> alchemies);
    Task<Alchemies> GetAlchemyCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateAlchemyGalleryPowerAsync(string userId, string Id, Alchemies AlchemyFromDB);
    Task<Alchemies> SumPowerAlchemyGalleryAsync(string userId);
}
