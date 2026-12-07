using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserHISNsService
{ 
    Task<UserHISNs> GetUserHISNsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHISNsAsync(string userId, UserHISNs HISNs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserHISNs> GetSumUserHISNsAsync(string userId);
}