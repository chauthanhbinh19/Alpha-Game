using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserModulesRepository
{
    Task<UserModules> GetUserModulesAsync(string userId, string moduleId, string objectId, string userTable, string objectColumn);
    Task<DatabaseResponseResultDTO<UserModules>> InsertOrUpdateUserModulesAsync(string userId, UserModules module, string objectId, string userTable, string objectColumn, List<RecipeItemDetailDTO> totalDeductions = null);
    Task<UserModules> GetSumUserModulesAsync(string userId, string objectId, string userTable, string objectColumn);
}