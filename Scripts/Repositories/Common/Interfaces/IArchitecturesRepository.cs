using System.Collections.Generic;
using System.Threading.Tasks;

public interface IArchitecturesRepository
{
    Task<List<string>> GetUniqueArchitecturesIdAsync();
    Task<List<Architectures>> GetArchitecturesAsync(string search, string rare, int pageSize, int offset);
    Task<List<Architectures>> GetArchitecturesSimpleAsync();
    Task<List<Architectures>> GetArchitecturesWithoutLimitAsync();
    Task<int> GetArchitecturesCountAsync(string search, string rare);
    Task<DatabaseResponseResultDTO<Architectures>> InsertArchitectureAsync(Architectures entity);
    Task<DatabaseResponseResultDTO<Architectures>> UpdateArchitectureAsync(Architectures entity);
    Task<bool> IsArchitectureDeletedOrInactiveAsync(string id);
    Task<List<Architectures>> GetArchitecturesWithPriceAsync(int pageSize, int offset);
    Task<int> GetArchitecturesWithPriceCountAsync();
    Task<Architectures> GetArchitectureByIdAsync(string id);
    Task<Architectures> SumPowerArchitecturesPercentAsync(string userId);
}
