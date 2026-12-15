using System.Collections.Generic;
using System.Threading.Tasks;
public class UserScienceFictionsService : IUserScienceFictionsService
{
    private readonly IUserScienceFictionsRepository _userScienceFictionsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserScienceFictionsService(IUserScienceFictionsRepository scienceFictionsRepository, IStatsRepository statsRepository)
    {
        _userScienceFictionsRepository = scienceFictionsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserScienceFictionsService Create() => ServiceContainer.GetService<IUserScienceFictionsService>();

    public async Task<UserScienceFictions> GetUserScienceFictionsAsync(string userId, string id)
    {
        var userScienceFictions = await _userScienceFictionsRepository.GetUserScienceFictionsAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_SCIENCE_FICTION);
        userScienceFictions = EnhanceHelper.CalculateScienceFictionStats(userScienceFictions, stat);
        return userScienceFictions;
    }

    public async Task<UserScienceFictions> GetSumUserScienceFictionsAsync(string userId)
    {
        var sumUserScienceFictions = await _userScienceFictionsRepository.GetSumUserScienceFictionsAsync(userId);
        
        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_SCIENCE_FICTION);
        sumUserScienceFictions = EnhanceHelper.CalculateScienceFictionStats(sumUserScienceFictions, stat);
        return sumUserScienceFictions;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserScienceFictionsAsync(string userId, UserScienceFictions ScienceFictions, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userScienceFictionsRepository.InsertOrUpdateUserScienceFictionsAsync(userId, ScienceFictions, type, totalDeductions);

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