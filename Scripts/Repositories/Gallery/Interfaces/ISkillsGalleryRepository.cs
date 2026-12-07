using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISkillsGalleryRepository
{
    Task<List<Skills>> GetSkillsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSkillsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Skills>> InsertSkillGalleryAsync(string userId, string Id, Skills SkillFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSkillGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSkillsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarSkillGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarSkillGalleryAsync(string userId, string skillId);
    Task<DatabaseResponseResultDTO<List<(string SkillId, double CurrentStar)>>> UpdateBatchCurrentStarSkillsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Skills>>> InsertBatchSkillsGalleryAsync(string userId, List<Skills> skills);
    Task<Skills> GetSkillCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSkillGalleryPowerAsync(string userId, string Id, Skills SkillFromDB);
    Task<Skills> SumPowerSkillsGalleryAsync(string userId);
}