using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public interface IUserRealmsRepository
{
    Task<List<UserRealms>> GetAllAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default);
    Task<UserRealmsDTO> SumAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default);
}