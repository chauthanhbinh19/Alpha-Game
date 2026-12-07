using System.Collections.Generic;
using System.Threading.Tasks;

public interface IWeaponsService
{
    Task<List<string>> GetUniqueWeaponsTypesAsync();
    Task<List<string>> GetUniqueWeaponsIdAsync();
    Task<List<Weapons>> GetWeaponsAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Weapons>> GetWeaponsSimpleAsync();
    Task<List<Weapons>> GetWeaponsWithoutLimitAsync();
    Task<int> GetWeaponsCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertWeaponAsync(WeaponCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateWeaponAsync(WeaponUpdateDTO dto);
    Task<bool> IsWeaponDeletedOrInactiveAsync(string id);
    Task<List<Weapons>> GetWeaponsWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetWeaponsWithPriceCountAsync(string type);
    Task<Weapons> GetWeaponByIdAsync(string id);
    Task<Weapons> SumPowerWeaponsPercentAsync(string userId);
}
