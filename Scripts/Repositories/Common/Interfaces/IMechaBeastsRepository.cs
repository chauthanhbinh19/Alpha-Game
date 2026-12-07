using System.Collections.Generic;
using System.Threading.Tasks;

public interface IMechaBeastsRepository
{
    Task<List<string>> GetUniqueMechaBeastsIdAsync();
    Task<List<MechaBeasts>> GetMechaBeastsAsync(string search, string rare, int pageSize, int offset);
    Task<List<MechaBeasts>> GetMechaBeastsSimpleAsync();
    Task<List<MechaBeasts>> GetMechaBeastsWithoutLimitAsync();
    Task<int> GetMechaBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<MechaBeasts>> InsertMechaBeastAsync(MechaBeasts entity);
    Task<DatabaseResponseResultDTO<MechaBeasts>> UpdateMechaBeastAsync(MechaBeasts entity);
    Task<bool> IsMechaBeastDeletedOrInactiveAsync(string id);
    Task<List<MechaBeasts>> GetMechaBeastsWithPriceAsync(int pageSize, int offset);
    Task<int> GetMechaBeastsWithPriceCountAsync();
    Task<MechaBeasts> GetMechaBeastByIdAsync(string Id);
    Task<MechaBeasts> SumPowerMechaBeastsPercentAsync(string userId);
}
