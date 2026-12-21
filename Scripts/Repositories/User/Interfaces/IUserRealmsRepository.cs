using System.Threading;
using System.Threading.Tasks;

public interface IUserRealmsRepository
{
    Task<UserRealmsDTO> SumAsync(
        string userId,
        string objectType,
        CancellationToken cancellationToken = default);
}