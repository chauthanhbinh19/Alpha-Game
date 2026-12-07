using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRobotsGalleryService
{
    Task<List<Robots>> GetRobotsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetRobotsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertRobotGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRobotGalleryAsync(string userId, string Id);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRobotsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRobotGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRobotGalleryAsync(string userId, string robotId);
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRobotsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<bool>> InsertBatchRobotsGalleryAsync(string userId, List<Robots> robots);
    Task<Robots> GetRobotCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRobotGalleryPowerAsync(string userId, string id);
    Task<Robots> SumPowerRobotsGalleryAsync(string userId);
}