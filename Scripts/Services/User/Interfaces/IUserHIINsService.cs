using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserHIINsService
{ 
    Task<UserHIINs> GetUserHIINsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIINsAsync(string userId, UserHIINs HIINs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserHIINs> GetSumUserHIINsAsync(string userId);
}