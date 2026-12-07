using System.Collections.Generic;
using System.Threading.Tasks;

public interface IVehiclesService
{
    Task<List<string>> GetUniqueVehiclesTypesAsync();
    Task<List<string>> GetUniqueVehiclesIdAsync();
    Task<List<Vehicles>> GetVehiclesAsync(string search, string type, string rare, int pageSize, int offset);
    Task<List<Vehicles>> GetVehiclesSimpleAsync();
    Task<List<Vehicles>> GetVehiclesWithoutLimitAsync();
    Task<int> GetVehiclesCountAsync(string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertVehicleAsync(VehicleCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateVehicleAsync(VehicleUpdateDTO dto);
    Task<bool> IsVehicleDeletedOrInactiveAsync(string id);
    Task<List<Vehicles>> GetVehiclesWithPriceAsync(string type, int pageSize, int offset);
    Task<int> GetVehiclesWithPriceCountAsync(string type);
    Task<Vehicles> GetVehicleByIdAsync(string Id);
    Task<Vehicles> SumPowerVehiclesPercentAsync(string userId);
}
