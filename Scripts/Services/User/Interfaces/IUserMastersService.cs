using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserMastersService
{ 
    Task<UserMasters> GetUserMastersAsync(string userId, string masterId, IStats stat);
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserMastersAsync(string userId, UserMasters Masters, IStats stat, List<RecipeItemDetailDTO> totalDeductions = null);
    Task<UserMasters> GetSumUserMastersAsync(string userId, IStats stat);
}