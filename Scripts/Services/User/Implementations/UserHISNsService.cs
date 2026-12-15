using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHISNsService : IUserHISNsService
{
    private readonly IUserHISNsRepository _userHISNsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHISNsService(IUserHISNsRepository userHISNsRepository, IStatsRepository statsRepository)
    {
        _userHISNsRepository = userHISNsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHISNsService Create() => ServiceContainer.GetService<IUserHISNsService>();

    public async Task<UserHISNs> GetUserHISNsAsync(string userId, string id)
    {
        var userHISNs = await _userHISNsRepository.GetUserHISNsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HISN);
        userHISNs = EnhanceHelper.CalculateHISNStats(userHISNs, stats);
        return userHISNs;
    }

    public async Task<UserHISNs> GetSumUserHISNsAsync(string userId)
    {
        var sumUserHISNs = await _userHISNsRepository.GetSumUserHISNsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HISN);
        sumUserHISNs = EnhanceHelper.CalculateHISNStats(sumUserHISNs, stats);
        return sumUserHISNs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHISNsAsync(string userId, UserHISNs HISNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHISNsRepository.InsertOrUpdateUserHISNsAsync(userId, HISNs, type, totalDeductions);

        if (insertOrUpdateResult == null || insertOrUpdateResult.OperationType == DatabaseOperationType.None)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = insertOrUpdateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        if (insertOrUpdateResult.OperationType == DatabaseOperationType.Updated)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = true,
                OperationType = DatabaseOperationType.Updated,
                IsChangePower = true,
                Message = MessageConstants.UPDATED_SUCCESSFULLY
            };
        }

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = true,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }
}