using System.Collections.Generic;
using System.Threading.Tasks;
public class UserHICBsService : IUserHICBsService
{
    private readonly IUserHICBsRepository _userHICBsRepository;

    public UserHICBsService(IUserHICBsRepository userHICBsRepository)
    {
        _userHICBsRepository = userHICBsRepository;
    }

    public static IUserHICBsService Create() => ServiceContainer.GetService<IUserHICBsService>();

    public async Task<UserHICBs> GetUserHICBsAsync(string userId, string id)
    {
        return await _userHICBsRepository.GetUserHICBsAsync(userId, id);
    }

    public async Task<UserHICBs> GetSumUserHICBsAsync(string userId)
    {
        return await _userHICBsRepository.GetSumUserHICBsAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserHICBsAsync(string userId, UserHICBs HICBs, string type, List<RecipeItemDetailDTO> totalDeductions)
    {
        var insertOrUpdateResult = await _userHICBsRepository.InsertOrUpdateUserHICBsAsync(userId, HICBs, type, totalDeductions);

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