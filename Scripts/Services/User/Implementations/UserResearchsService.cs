using System.Collections.Generic;
using System.Threading.Tasks;
public class UserResearchsService : IUserResearchsService
{
    private readonly IUserResearchsRepository _userResearchsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserResearchsService(IUserResearchsRepository userResearchsRepository, IStatsRepository statsRepository)
    {
        _userResearchsRepository = userResearchsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserResearchsService Create() => ServiceContainer.GetService<IUserResearchsService>();

    public async Task<UserResearchs> GetUserResearchsAsync(string userId, string id)
    {
        var userResearchs = await _userResearchsRepository.GetUserResearchsAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_RESEARCH);
        userResearchs = EnhanceHelper.CalculateResearchStats(userResearchs, stat);
        return userResearchs;
    }

    public async Task<UserResearchs> GetSumUserResearchsAsync(string userId)
    {
        var sumUserResearchs = await _userResearchsRepository.GetSumUserResearchsAsync(userId);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_RESEARCH);
        sumUserResearchs = EnhanceHelper.CalculateResearchStats(sumUserResearchs, stat);
        return sumUserResearchs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserResearchsAsync(string userId, UserResearchs Researchs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userResearchsRepository.InsertOrUpdateUserResearchsAsync(userId, Researchs, type, totalDeductions);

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