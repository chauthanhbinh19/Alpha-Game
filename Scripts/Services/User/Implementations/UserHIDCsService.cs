using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHIDCsService : IUserHIDCsService
{
    private readonly IUserHIDCsRepository _userHIDCsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHIDCsService(IUserHIDCsRepository userHIDCsRepository, IStatsRepository statsRepository)
    {
        _userHIDCsRepository = userHIDCsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHIDCsService Create() => ServiceContainer.GetService<IUserHIDCsService>();

    public async Task<UserHIDCs> GetUserHIDCsAsync(string userId, string id)
    {
        var userHIDCs = await _userHIDCsRepository.GetUserHIDCsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIDC);
        userHIDCs = EnhanceHelper.CalculateHIDCStats(userHIDCs, stats);
        return userHIDCs;
    }

    public async Task<UserHIDCs> GetSumUserHIDCsAsync(string userId)
    {
        var sumUserHIDCs = await _userHIDCsRepository.GetSumUserHIDCsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIDC);
        sumUserHIDCs = EnhanceHelper.CalculateHIDCStats(sumUserHIDCs, stats);
        return sumUserHIDCs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIDCsAsync(string userId, UserHIDCs HIDCs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHIDCsRepository.InsertOrUpdateUserHIDCsAsync(userId, HIDCs, type, totalDeductions);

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