using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserRobotsService
{
    Task<List<Robots>> GetUserRobotsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserRobotsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRobotAsync(string userId, Robots robot);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRobotsBatchAsync(string userId, List<Robots> robots);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotLevelAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotStarAsync(string userId, Robots robot); 
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotQuantityAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions); 
    Task<DatabaseResponseResultDTO<bool>> UpdateUserRobotAffinityAsync(string userId, Robots robot, List<RecipeItemDetailDTO> totalDeductions);
    Task<Robots> GetUserRobotByIdAsync(string userId, string Id);
    Task<Robots> SumPowerUserRobotsAsync(string userId);
}