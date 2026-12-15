using System.Collections.Generic;
using System.Threading.Tasks;
public class UserPathOfLordImprintsService : IUserPathOfLordImprintsService
{
    private readonly IUserPathOfLordImprintsRepository _userPathOfLordImprintsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserPathOfLordImprintsService(IUserPathOfLordImprintsRepository userPathOfLordImprintsRepository, IStatsRepository statsRepository)
    {
        _userPathOfLordImprintsRepository = userPathOfLordImprintsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserPathOfLordImprintsService Create() => ServiceContainer.GetService<IUserPathOfLordImprintsService>();

    public async Task<UserPathOfLordImprints> GetUserPathOfLordImprintsAsync(string userId, string id)
    {
        var userPathOfLordImprints = await _userPathOfLordImprintsRepository.GetUserPathOfLordImprintsAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_PATH_OF_LORD_IMPRINT);
        userPathOfLordImprints = EnhanceHelper.CalculatePathOfLordImprintStats(userPathOfLordImprints, stat);
        return userPathOfLordImprints;
    }

    public async Task<UserPathOfLordImprints> GetSumUserPathOfLordImprintsAsync(string userId)
    {
        var sumUserPathOfLordImprints = await _userPathOfLordImprintsRepository.GetSumUserPathOfLordImprintsAsync(userId);
        
        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_PATH_OF_LORD_IMPRINT);
        sumUserPathOfLordImprints = EnhanceHelper.CalculatePathOfLordImprintStats(sumUserPathOfLordImprints, stat);
        return sumUserPathOfLordImprints;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPathOfLordImprintsAsync(string userId, UserPathOfLordImprints PathOfLordImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userPathOfLordImprintsRepository.InsertOrUpdateUserPathOfLordImprintsAsync(userId, PathOfLordImprints, type, totalDeductions);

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