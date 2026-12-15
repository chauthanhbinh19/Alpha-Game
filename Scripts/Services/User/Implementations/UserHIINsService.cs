using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHIINsService : IUserHIINsService
{
    private readonly IUserHIINsRepository _userHIINsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHIINsService(IUserHIINsRepository userHIINsRepository, IStatsRepository statsRepository)
    {
        _userHIINsRepository = userHIINsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHIINsService Create() => ServiceContainer.GetService<IUserHIINsService>();

    public async Task<UserHIINs> GetUserHIINsAsync(string userId, string id)
    {
        var userHIINs = await _userHIINsRepository.GetUserHIINsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIIN);
        userHIINs = EnhanceHelper.CalculateHIINStats(userHIINs, stats);
        return userHIINs;
    }

    public async Task<UserHIINs> GetSumUserHIINsAsync(string userId)
    {
        var sumUserHIINs = await _userHIINsRepository.GetSumUserHIINsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIIN);
        sumUserHIINs = EnhanceHelper.CalculateHIINStats(sumUserHIINs, stats);
        return sumUserHIINs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIINsAsync(string userId, UserHIINs HIINs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHIINsRepository.InsertOrUpdateUserHIINsAsync(userId, HIINs, type, totalDeductions);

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