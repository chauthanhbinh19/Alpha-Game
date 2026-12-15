using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHICBsService : IUserHICBsService
{
    private readonly IUserHICBsRepository _userHICBsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHICBsService(IUserHICBsRepository userHICBsRepository, IStatsRepository statsRepository)
    {
        _userHICBsRepository = userHICBsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHICBsService Create() => ServiceContainer.GetService<IUserHICBsService>();

    public async Task<UserHICBs> GetUserHICBsAsync(string userId, string id)
    {
        var userHICBs = await _userHICBsRepository.GetUserHICBsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HICB);
        userHICBs = EnhanceHelper.CalculateHICBStats(userHICBs, stats);
        return userHICBs;
    }

    public async Task<UserHICBs> GetSumUserHICBsAsync(string userId)
    {
        var sumUserHICBs = await _userHICBsRepository.GetSumUserHICBsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HICB);
        sumUserHICBs = EnhanceHelper.CalculateHICBStats(sumUserHICBs, stats);
        return sumUserHICBs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHICBsAsync(string userId, UserHICBs HICBs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHICBsRepository.InsertOrUpdateUserHICBsAsync(userId, HICBs, type, totalDeductions);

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