using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPuppetsGalleryRepository
{
    Task<List<Puppets>> GetPuppetsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetPuppetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Puppets>> InsertPuppetGalleryAsync(string userId, string Id, Puppets PuppetFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusPuppetGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusPuppetsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarPuppetGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarPuppetGalleryAsync(string userId, string puppetId);
    Task<DatabaseResponseResultDTO<List<(string PuppetId, double CurrentStar)>>> UpdateBatchCurrentStarPuppetsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Puppets>>> InsertBatchPuppetsGalleryAsync(string userId, List<Puppets> puppets);
    Task<Puppets> GetPuppetCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdatePuppetGalleryPowerAsync(string userId, string Id, Puppets PuppetFromDB);
    Task<Puppets> SumPowerPuppetsGalleryAsync(string userId);
}