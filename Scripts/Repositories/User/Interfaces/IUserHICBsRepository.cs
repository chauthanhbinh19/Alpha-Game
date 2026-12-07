using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserHICBsRepository
{
    Task<UserHICBs> GetUserHICBsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<UserHICBs>> InsertOrUpdateUserHICBsAsync(string userId, UserHICBs HICBs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserHICBs> GetSumUserHICBsAsync(string userId);
}