using System.Collections.Generic;
using System.Threading.Tasks;
public class UserPrimordialImprintsService : IUserPrimordialImprintsService
{
    private readonly IUserPrimordialImprintsRepository _userPrimordialImprintsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserPrimordialImprintsService(IUserPrimordialImprintsRepository userPrimordialImprintsRepository, IStatsRepository statsRepository)
    {
        _userPrimordialImprintsRepository = userPrimordialImprintsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserPrimordialImprintsService Create() => ServiceContainer.GetService<IUserPrimordialImprintsService>();

    public async Task<UserPrimordialImprints> GetUserPrimordialImprintsAsync(string userId, string id)
    {
        var userPrimordialImprints = await _userPrimordialImprintsRepository.GetUserPrimordialImprintsAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_PRIMORDIAL_IMPRINT);
        userPrimordialImprints = EnhanceHelper.CalculatePrimordialImprintStats(userPrimordialImprints, stat);
        return userPrimordialImprints;
    }

    public async Task<UserPrimordialImprints> GetSumUserPrimordialImprintsAsync(string userId)
    {
        var sumUserPrimordialImprints = await _userPrimordialImprintsRepository.GetSumUserPrimordialImprintsAsync(userId);
        
        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_PRIMORDIAL_IMPRINT);
        sumUserPrimordialImprints = EnhanceHelper.CalculatePrimordialImprintStats(sumUserPrimordialImprints, stat);
        return sumUserPrimordialImprints;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPrimordialImprintsAsync(string userId, UserPrimordialImprints PrimordialImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userPrimordialImprintsRepository.InsertOrUpdateUserPrimordialImprintsAsync(userId, PrimordialImprints, type, totalDeductions);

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