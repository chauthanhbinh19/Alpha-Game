using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserHIHNsService
{ 
    Task<UserHIHNs> GetUserHIHNsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIHNsAsync(string userId, UserHIHNs HIHNs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserHIHNs> GetSumUserHIHNsAsync(string userId);
}