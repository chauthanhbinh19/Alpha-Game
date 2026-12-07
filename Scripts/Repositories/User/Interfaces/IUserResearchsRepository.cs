using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserResearchsRepository
{
    Task<UserResearchs> GetUserResearchsAsync(string userId, string id);
    Task<DatabaseResponseResultDTO<UserResearchs>> InsertOrUpdateUserResearchsAsync(string userId, UserResearchs Researchs, string type, List<RecipeItemDetailDTO> totalDeductions);
    Task<UserResearchs> GetSumUserResearchsAsync(string userId);
}