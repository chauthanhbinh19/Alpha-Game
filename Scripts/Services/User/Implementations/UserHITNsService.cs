using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHITNsService : IUserHITNsService
{
    private readonly IUserHITNsRepository _userHITNsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHITNsService(IUserHITNsRepository userHITNsRepository, IStatsRepository statsRepository)
    {
        _userHITNsRepository = userHITNsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHITNsService Create() => ServiceContainer.GetService<IUserHITNsService>();

    public async Task<UserHITNs> GetUserHITNsAsync(string userId, string id)
    {
        var userHITNs = await _userHITNsRepository.GetUserHITNsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HITN);
        userHITNs = EnhanceHelper.CalculateHITNStats(userHITNs, stats);
        return userHITNs;
    }

    public async Task<UserHITNs> GetSumUserHITNsAsync(string userId)
    {
        var sumUserHITNs = await _userHITNsRepository.GetSumUserHITNsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HITN);
        sumUserHITNs = EnhanceHelper.CalculateHITNStats(sumUserHITNs, stats);
        return sumUserHITNs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHITNsAsync(string userId, UserHITNs HITNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHITNsRepository.InsertOrUpdateUserHITNsAsync(userId, HITNs, type, totalDeductions);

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