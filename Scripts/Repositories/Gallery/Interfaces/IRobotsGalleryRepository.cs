using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRobotsGalleryRepository
{
    Task<List<Robots>> GetRobotsCollectionAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetRobotsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Robots>> InsertRobotGalleryAsync(string userId, string Id, Robots RobotFromDB);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatusRobotGalleryAsync(string userId, string id, string status = "available");
    Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRobotsGalleryAsync(string userId, string status = "available");
    Task<DatabaseResponseResultDTO<double>> UpdateTempStarRobotGalleryAsync(string userId, string id, double star);
    Task<DatabaseResponseResultDTO<double>> UpdateCurrentStarRobotGalleryAsync(string userId, string robotId);
    Task<DatabaseResponseResultDTO<List<(string RobotId, double CurrentStar)>>> UpdateBatchCurrentStarRobotsGalleryAsync(string userId);
    Task<DatabaseResponseResultDTO<List<Robots>>> InsertBatchRobotsGalleryAsync(string userId, List<Robots> robots);
    Task<Robots> GetRobotCollectionByIdAsync(string userId, string objectId);
    Task<DatabaseResponseResultDTO<bool>> UpdateRobotGalleryPowerAsync(string userId, string id, Robots RobotFromDB);
    Task<Robots> SumPowerRobotsGalleryAsync(string userId);
}