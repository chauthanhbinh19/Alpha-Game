using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserMagicFormationCirclesRepository
{
    Task<List<MagicFormationCircles>> GetUserMagicFormationCirclesAsync(string userId, string search, string type, int pageSize, int offset, string rare);
    Task<int> GetUserMagicFormationCirclesCountAsync(string userId, string search, string type, string rare);
    Task<DatabaseResponseResultDTO<MagicFormationCircles>> InsertOrUpdateUserMagicFormationCircleAsync(string userId, MagicFormationCircles magicFormationCirlce);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<MagicFormationCircles>>> InsertOrUpdateUserMagicFormationCirclesBatchAsync(string userId, List<MagicFormationCircles> magicFormationCirlces);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleLevelAsync(string userId, MagicFormationCircles magicFormationCirlce, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleStarAsync(string userId, MagicFormationCircles magicFormationCirlce);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleQuantityAsync(string userId, MagicFormationCircles magicFormationCircle, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserMagicFormationCircleAffinityAsync(string userId, MagicFormationCircles magicFormationCirlce, List<RecipeItemDetailDTO> totalDeductions);
    Task<MagicFormationCircles> GetUserMagicFormationCircleByIdAsync(string userId, string Id);
    Task<MagicFormationCircles> SumPowerUserMagicFormationCirclesAsync(string userId);
}