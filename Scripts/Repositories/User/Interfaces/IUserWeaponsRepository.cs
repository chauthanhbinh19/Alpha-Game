using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserWeaponsRepository
{
    Task<List<Weapons>> GetUserWeaponsAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserWeaponsCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<Weapons>> InsertOrUpdateUserWeaponAsync(string userId, Weapons weapon);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Weapons>>> InsertOrUpdateUserWeaponsBatchAsync(string userId, List<Weapons> weapons);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponLevelAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponStarAsync(string userId, Weapons weapon);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponQuantityAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserWeaponAffinityAsync(string userId, Weapons weapon, List<RecipeItemDetailDTO> totalDeductions);
    Task<Weapons> GetUserWeaponByIdAsync(string userId, string Id);
    Task<Weapons> SumPowerUserWeaponsAsync(string userId);
}