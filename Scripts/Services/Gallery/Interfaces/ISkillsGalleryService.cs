using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISkillsGalleryService
{
    Task<List<Skills>> GetSkillsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetSkillsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSkillGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusSkillGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSkillsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSkillGalleryAsync(string userId, string Id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSkillGalleryAsync(string userId, string skillId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSkillsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchSkillsGalleryAsync(string userId, List<Skills> skills);
    Task<Skills> GetSkillCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateSkillGalleryPowerAsync(string userId, string Id);
    Task<Skills> SumPowerSkillsGalleryAsync(string userId);
}