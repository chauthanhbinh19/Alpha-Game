using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHICAsService : IUserHICAsService
{
    private readonly IUserHICAsRepository _userHICAsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHICAsService(IUserHICAsRepository userHICAsRepository, IStatsRepository statsRepository)
    {
        _userHICAsRepository = userHICAsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHICAsService Create() => ServiceContainer.GetService<IUserHICAsService>();

    public async Task<UserHICAs> GetUserHICAsAsync(string userId, string id)
    {
        var userHICAs = await _userHICAsRepository.GetUserHICAsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HICA);
        userHICAs = EnhanceHelper.CalculateHICAStats(userHICAs, stats);
        return userHICAs;
    }

    public async Task<UserHICAs> GetSumUserHICAsAsync(string userId)
    {
        var sumUserHICAs = await _userHICAsRepository.GetSumUserHICAsAsync(userId);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HICA);
        sumUserHICAs = EnhanceHelper.CalculateHICAStats(sumUserHICAs, stats);
        return sumUserHICAs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHICAsAsync(string userId, UserHICAs HICAs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHICAsRepository.InsertOrUpdateUserHICAsAsync(userId, HICAs, type, totalDeductions);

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