using System.Collections.Generic;
using System.Threading.Tasks;

public interface IStatsRepository
{
    Task<Stats> GetStatsByCodeNameAsync(string codeName);
}