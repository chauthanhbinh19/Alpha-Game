using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHIENsService : IUserHIENsService
{
    private readonly IUserHIENsRepository _userHIENsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserHIENsService(IUserHIENsRepository userHIENsRepository, IStatsRepository statsRepository)
    {
        _userHIENsRepository = userHIENsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserHIENsService Create() => ServiceContainer.GetService<IUserHIENsService>();

    public async Task<UserHIENs> GetUserHIENsAsync(string userId, string id)
    {
        var userHIENs = await _userHIENsRepository.GetUserHIENsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIEN);
        userHIENs = EnhanceHelper.CalculateHIENStats(userHIENs, stats);
        return userHIENs;
    }

    public async Task<UserHIENs> GetSumUserHIENsAsync(string userId)
    {
        var sumUserHIENs = await _userHIENsRepository.GetSumUserHIENsAsync(userId);
        
        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_HIEN);
        sumUserHIENs = EnhanceHelper.CalculateHIENStats(sumUserHIENs, stats);
        return sumUserHIENs;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHIENsAsync(string userId, UserHIENs HIENs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHIENsRepository.InsertOrUpdateUserHIENsAsync(userId, HIENs, type, totalDeductions);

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