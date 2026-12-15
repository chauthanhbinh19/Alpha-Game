using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHIHNsService : IUserHIHNsService
{
    private readonly IUserHIHNsRepository _userHIHNsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHIHNsService(IUserHIHNsRepository userHIHNsRepository, IStatsRepository statsRepository)
    {
        _userHIHNsRepository = userHIHNsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHIHNsService Create() => ServiceContainer.GetService<IUserHIHNsService>();

    public async Task<UserHIHNs> GetUserHIHNsAsync(string userId, string id)
    {
        var userHIHNs = await _userHIHNsRepository.GetUserHIHNsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIHN);
        userHIHNs = EnhanceHelper.CalculateHIHNStats(userHIHNs, stats);
        return userHIHNs;
    }

    public async Task<UserHIHNs> GetSumUserHIHNsAsync(string userId)
    {
        var sumUserHIHNs = await _userHIHNsRepository.GetSumUserHIHNsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIHN);
        sumUserHIHNs = EnhanceHelper.CalculateHIHNStats(sumUserHIHNs, stats);
        return sumUserHIHNs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIHNsAsync(string userId, UserHIHNs HIHNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHIHNsRepository.InsertOrUpdateUserHIHNsAsync(userId, HIHNs, type, totalDeductions);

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