using System.Collections.Generic;
using System.Threading.Tasks;

public interface IBuildingsRepository
{
    Task<List<string>> GetUniqueBuildingsTypesAsync();
    Task<List<string>> GetUniqueBuildingsIdAsync();
    Task<List<Buildings>> GetBuildingsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Buildings>> GetBuildingsSimpleAsync();
    Task<List<Buildings>> GetBuildingsWithoutLimitAsync();
    Task<int> GetBuildingsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Buildings>> InsertBuildingAsync(Buildings entity);
    Task<DatabaseResponseResultDTO<Buildings>> UpdateBuildingAsync(Buildings entity);
    Task<bool> IsBuildingDeletedOrInactiveAsync(string id);
    Task<List<Buildings>> GetBuildingsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetBuildingsWithPriceCountAsync(string type);
    Task<Buildings> GetBuildingByIdAsync(string Id);
    Task<Buildings> SumPowerBuildingsPercentAsync(string userId);
}
