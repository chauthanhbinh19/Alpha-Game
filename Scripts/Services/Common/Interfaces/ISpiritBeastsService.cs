using System.Collections.Generic;
using System.Threading.Tasks;

public interface ISpiritBeastsService
{
    Task<List<string>> GetUniqueSpiritBeastsIdAsync();
    Task<List<SpiritBeasts>> GetSpiritBeastsAsync(string search, string rare, int pageSize, int offset);
    Task<List<SpiritBeasts>> GetSpiritBeastsSimpleAsync();
    Task<List<SpiritBeasts>> GetSpiritBeastsWithoutLimitAsync();
    Task<int> GetSpiritBeastsCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastAsync(SpiritBeastCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastAsync(SpiritBeastUpdateDTO dto);
    Task<bool> IsSpiritBeastDeletedOrInactiveAsync(string id);
    Task<List<SpiritBeasts>> GetSpiritBeastsWithPriceAsync(int pageSize, int offset);
    Task<int> GetSpiritBeastsWithPriceCountAsync();
    Task<SpiritBeasts> GetSpiritBeastByIdAsync(string Id);
    Task<SpiritBeasts> SumPowerSpiritBeastsPercentAsync(string userId);
}
