using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMedalsGalleryRepository
{
    Task<List<Medals>> GetMedalsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetMedalsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Medals>> InsertMedalGalleryAsync(string userId, string Id, Medals MedalFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusMedalGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusMedalsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarMedalGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarMedalGalleryAsync(string userId, string medalId);
    Task<DatabaseResponseResultDTO<List<(string MedalId, double CurrentStar)>>> UpdateBatchCurrentStarMedalsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Medals>>> InsertBatchMedalsGalleryAsync(string userId, List<Medals> medals);
    Task<Medals> GetMedalCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateMedalGalleryPowerAsync(string userId, string id, Medals MedalFromDB);
    Task<Medals> SumPowerMedalsGalleryAsync(string userId);
}