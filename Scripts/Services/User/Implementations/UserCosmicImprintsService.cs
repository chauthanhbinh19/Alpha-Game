using System.Collections.Generic;
using System.Threading.Tasks;
public class UserCosmicImprintsService : IUserCosmicImprintsService
{
    private readonly IUserCosmicImprintsRepository _userCosmicImprintsRepository;
    private readonly IStatsRepository _statsRepository;

    public UserCosmicImprintsService(IUserCosmicImprintsRepository userCosmicImprintsRepository, IStatsRepository statsRepository)
    {
        _userCosmicImprintsRepository = userCosmicImprintsRepository;
        _statsRepository = statsRepository;
    }

    public static IUserCosmicImprintsService Create() => ServiceContainer.GetService<IUserCosmicImprintsService>();

    public async Task<UserCosmicImprints> GetUserCosmicImprintsAsync(string userId, string id)
    {
        var userCosmicImprints = await _userCosmicImprintsRepository.GetUserCosmicImprintsAsync(userId, id);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_COSMIC_IMPRINT);
        userCosmicImprints = EnhanceHelper.CalculateCosmicImprintStats(userCosmicImprints, stats);
        return userCosmicImprints;
    }

    public async Task<UserCosmicImprints> GetSumUserCosmicImprintsAsync(string userId)
    {
        var sumUserCosmicImprints = await _userCosmicImprintsRepository.GetSumUserCosmicImprintsAsync(userId);

        Stats stats = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_COSMIC_IMPRINT);
        sumUserCosmicImprints = EnhanceHelper.CalculateCosmicImprintStats(sumUserCosmicImprints, stats);
        return sumUserCosmicImprints;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserCosmicImprintsAsync(string userId, UserCosmicImprints CosmicImprints, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userCosmicImprintsRepository.InsertOrUpdateUserCosmicImprintsAsync(userId, CosmicImprints, type, totalDeductions);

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