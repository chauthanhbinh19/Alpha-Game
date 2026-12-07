using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserSSWNsRepository
{
    Task<UserSSWNs> GetUserSSWNsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<UserSSWNs>> InsertOrUpdateUserSSWNsAsync(string userId, UserSSWNs SSWNs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserSSWNs> GetSumUserSSWNsAsync(string userId);
}