using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IUserRealmsRepository
{
    // id = 0 nghĩa là không thay đổi cột đó
    Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateAsync(string userId, string objectType, string objectId, string realmType, uint pathId, uint branchId, uint stepId, uint ascensionId, uint majorId, List<RecipeItemDetailDTO> totalDeductions, CancellationToken cancellationToken = default);
    Task<List<UserRealms>> GetAllAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default);
    Task<UserRealmsDTO> SumAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default);
}