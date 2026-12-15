using System.Collections.Generic;
using System.Threading.Tasks;
public class UserArchivesService : IUserArchivesService
{
    private readonly IUserArchivesRepository _userArchivesRepository;
    private readonly IStatsRepository _statsRepository;

    public UserArchivesService(IUserArchivesRepository userArchivesRepository, IStatsRepository statsRepository)
    {
        _userArchivesRepository = userArchivesRepository;
        _statsRepository = statsRepository;
    }

    public static IUserArchivesService Create() => ServiceContainer.GetService<IUserArchivesService>();

    public async Task<UserArchives> GetUserArchivesAsync(string userId, string id)
    {
        var userArchives = await _userArchivesRepository.GetUserArchivesAsync(userId, id);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_ARCHIVE);
        userArchives = EnhanceHelper.CalculateArchiveStats(userArchives, stat);
        return userArchives;
    }

    public async Task<UserArchives> GetSumUserArchivesAsync(string userId)
    {
        var sumUserArchives = await _userArchivesRepository.GetSumUserArchivesAsync(userId);

        Stats stat = await _statsRepository.GetStatsByCodeNameAsync(AppConstants.Stats.CodeName.BASE_ARCHIVE);
        sumUserArchives = EnhanceHelper.CalculateArchiveStats(sumUserArchives, stat);
        return sumUserArchives;
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserArchivesAsync(string userId, UserArchives Archives, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userArchivesRepository.InsertOrUpdateUserArchivesAsync(userId, Archives, type, totalDeductions);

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