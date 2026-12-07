using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserHITNsService
{ 
    Task<UserHITNs> GetUserHITNsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHITNsAsync(string userId, UserHITNs HITNs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserHITNs> GetSumUserHITNsAsync(string userId);
}