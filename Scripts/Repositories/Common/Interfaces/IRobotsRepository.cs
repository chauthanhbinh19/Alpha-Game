using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRobotsRepository
{
    Task<List<string>> GetUniqueRobotsIdAsync();
    Task<List<Robots>> GetRobotsAsync(string search, string rare, int pageSize, int offset);
    Task<List<Robots>> GetRobotsSimpleAsync();
    Task<List<Robots>> GetRobotsWithoutLimitAsync();
    Task<int> GetRobotsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Robots>> InsertRobotAsync(Robots entity);
    Task<DatabaseResponseResultDTO<Robots>> UpdateRobotAsync(Robots entity);
    Task<bool> IsRobotDeletedOrInactiveAsync(string id);
    Task<List<Robots>> GetRobotsWithPriceAsync(int pageSize, int offset);
    Task<int> GetRobotsWithPriceCountAsync();
    Task<Robots> GetRobotByIdAsync(string Id);
    Task<Robots> SumPowerRobotsPercentAsync(string userId);
}
