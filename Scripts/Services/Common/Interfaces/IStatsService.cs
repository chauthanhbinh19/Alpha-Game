using System.Collections.Generic;
using System.Threading.Tasks;

public interface IStatsService
{
    Task<Stats> GetStatByIdAsync(string id);
    Task<List<Stats>> GetAllStatsAsync();
    Task<Stats> GetStatsByCodeNameAsync(string codeName);
    Task<DatabaseResponseResultDTO<bool>> InsertStatsAsync(StatsCreateDTO stat);
    Task<DatabaseResponseResultDTO<bool>> UpdateStatsAsync(StatsUpdateDTO stat);
    Task<DatabaseResponseResultDTO<bool>> DeleteStatsAsync(string id);
}