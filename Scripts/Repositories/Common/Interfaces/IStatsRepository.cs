using System.Collections.Generic;
using System.Threading.Tasks;

public interface IStatsRepository
{
    Task<Stats> GetStatByIdAsync(string id);
    Task<List<Stats>> GetAllStatsAsync();
    Task<Stats> GetStatsByCodeNameAsync(string codeName);
    Task<DatabaseResponseResultDTO<Stats>> InsertStatsAsync(Stats stat);
    Task<DatabaseResponseResultDTO<Stats>> UpdateStatsAsync(Stats stat);
    Task<DatabaseResponseResultDTO<bool>> DeleteStatsAsync(string id);
}