using System.Collections.Generic;
using System.Threading.Tasks;

public interface IUserAvatarsRepository
{
    Task<List<Avatars>> GetUserAvatarsAsync(string userId, string search, int pageSize, int offset, string rare);
    Task<int> GetUserAvatarsCountAsync(string userId, string search, string rare);
    Task<DatabaseResponseResultDTO<Avatars>> InsertOrUpdateUserAvatarAsync(string userId, Avatars avatar);
    Task<DatabaseResponseResultDTO<BatchOperationResultDTO<Avatars>>> InsertOrUpdateUserAvatarsBatchAsync(string userId, List<Avatars> avatars);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarLevelAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarStarAsync(string userId, Avatars avatar);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarQuantityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions);
    Task<DatabaseResponseResultDTO<bool>> UpdateUserAvatarAffinityAsync(string userId, Avatars avatar, List<RecipeItemDetailDTO> totalDeductions);
    Task<Avatars> GetUserAvatarByUsedAsync(string userId);
    Task<Avatars> GetUserAvatarByIdAsync(string userId, string Id);
    Task UpdateIsUsedUserAvatarAsync(string avatarId, string userId, bool is_used);
    Task<Avatars> SumPowerUserAvatarsAsync(string userId);
}