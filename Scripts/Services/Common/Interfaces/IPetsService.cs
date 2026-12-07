using System.Collections.Generic;
using System.Threading.Tasks;

public interface IPetsService
{
    Task<List<string>> GetUniquePetsTypesAsync();
    Task<List<string>> GetUniquePetsIdAsync();
    Task<List<Pets>> GetPetsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Pets>> GetPetsSimpleAsync();
    Task<List<Pets>> GetPetsWithoutLimitAsync();
    Task<int> GetPetsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertPetAsync(PetCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdatePetAsync(PetUpdateDTO dto);
    Task<bool> IsPetDeletedOrInactiveAsync(string id);
    Task<List<Pets>> GetPetsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetPetsWithPriceCountAsync(string type);
    Task<Pets> GetPetByIdAsync(string Id);
    Task<Pets> SumPowerPetsPercentAsync(string userId);
}
