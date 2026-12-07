using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPuppetsService
{
    Task<List<string>> GetUniquePuppetsTypesAsync();
    Task<List<string>> GetUniquePuppetsIdAsync();
    Task<List<Puppets>> GetPuppetsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Puppets>> GetPuppetsSimpleAsync();
    Task<List<Puppets>> GetPuppetsWithoutLimitAsync();
    Task<int> GetPuppetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertPuppetAsync(PuppetCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdatePuppetAsync(PuppetUpdateDTO dto);
    Task<bool> IsPuppetDeletedOrInactiveAsync(string id);
    Task<List<Puppets>> GetPuppetsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetPuppetsWithPriceCountAsync(string type);
    Task<Puppets> GetPuppetByIdAsync(string Id);
    Task<Puppets> SumPowerPuppetsPercentAsync(string userId);
}
