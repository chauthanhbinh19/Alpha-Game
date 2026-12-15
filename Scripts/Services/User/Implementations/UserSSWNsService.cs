using System.Collections.Generic;
using System.Threading.Tasks;
public class UserSSWNsService : IUserSSWNsService
{
    private readonly IUserSSWNsRepository _userSSWNsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserSSWNsService(IUserSSWNsRepository userSSWNsRepository, IStatsRepository statsRepository)
    {
        _userSSWNsRepository = userSSWNsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserSSWNsService Create() => ServiceContainer.GetService<IUserSSWNsService>();

    public async Task<UserSSWNs> GetUserSSWNsAsync(string userId, string id)
    {
        var userSSWNs = await _userSSWNsRepository.GetUserSSWNsAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_SSWN);
        userSSWNs = EnhanceHelper.CalculateSSWNStats(userSSWNs, stat);
        return userSSWNs;
    }

    public async Task<UserSSWNs> GetSumUserSSWNsAsync(string userId)
    {
        var sumUserSSWNs = await _userSSWNsRepository.GetSumUserSSWNsAsync(userId);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_SSWN);
        sumUserSSWNs = EnhanceHelper.CalculateSSWNStats(sumUserSSWNs, stat);
        return sumUserSSWNs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSSWNsAsync(string userId, UserSSWNs SSWNs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userSSWNsRepository.InsertOrUpdateUserSSWNsAsync(userId, SSWNs, type, totalDeductions);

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