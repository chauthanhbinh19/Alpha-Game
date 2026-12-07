using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserVehiclesService
{
    Task<List<Vehicles>> GetUserVehiclesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserVehiclesCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserVehicleAsync(string userId, Vehicles vehicle);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserVehiclesBatchAsync(string userId, List<Vehicles> vehicles);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleLevelAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleStarAsync(string userId, Vehicles vehicle);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleQuantityAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserVehicleAffinityAsync(string userId, Vehicles vehicle, List<RecipeItemDetailDTO> totalDeductions);
    Task<Vehicles> GetUserVehicleByIdAsync(string userId, string Id);
    Task<Vehicles> SumPowerUserVehiclesAsync(string userId);
}