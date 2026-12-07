
using System.Collections.Generic;
using System.Threading.Tasks;

public class UserAlchemiesService : IUserAlchemiesService
{
    private readonly IUserAlchemiesRepository _userAlchemiesRepository;
    private readonly IAlchemiesGalleryService _alchemiesGalleryService;
    private readonly IAlchemiesService _alchemiesService;

    public UserAlchemiesService(
        IUserAlchemiesRepository userAlchemiesRepository,
        IAlchemiesGalleryService alchemiesGalleryService,
        IAlchemiesService alchemiesService)
    {
        _userAlchemiesRepository = userAlchemiesRepository;
        _alchemiesGalleryService = alchemiesGalleryService;
        _alchemiesService = alchemiesService;
    }

    public static IUserAlchemiesService Create() => ServiceContainer.GetService<IUserAlchemiesService>();

    public async Task<List<Alchemies>> GetUserAlchemiesAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Alchemies> result = await _userAlchemiesRepository.GetUserAlchemiesAsync(userId, search, type, pageSize, offset, rare);

        foreach (var item in result)
        {
            item.BaseStats = new BaseStats(item);
        }

        result = PowerEvaluatorHelper.EvaluatePower(result);
        ListSortHelper.SortByPower(result);
        return result;
    }

    public async Task<int> GetUserAlchemiesCountAsync(string userId, string search, string type, string rare)
    {
        return await _userAlchemiesRepository.GetUserAlchemiesCountAsync(userId, search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAlchemyAsync(string userId, Alchemies alchemy)
    {
        var checkAlchemyResult = await _alchemiesService.IsAlchemyDeletedOrInactiveAsync(alchemy.Id);
        if (checkAlchemyResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var insertOrUpdateResult = await _userAlchemiesRepository.InsertOrUpdateUserAlchemyAsync(userId, alchemy);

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
                IsChangePower = false,
                Message = MessageConstants.UPDATED_SUCCESSFULLY
            };
        }

        await _alchemiesGalleryService.InsertAlchemyGalleryAsync(userId, alchemy.Id);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = false,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserAlchemiesBatchAsync(string userId, List<Alchemies> alchemies)
    {
        var insertOrUpdateResult = await _userAlchemiesRepository.InsertOrUpdateUserAlchemiesBatchAsync(userId, alchemies);

        if (insertOrUpdateResult?.Data == null || !insertOrUpdateResult.IsSuccess)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = insertOrUpdateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        var newlyInsertedCards = insertOrUpdateResult.Data.InsertedItems;
        bool hasNewInserts = newlyInsertedCards != null && newlyInsertedCards.Count > 0;

        if (hasNewInserts)
        {
            await _alchemiesGalleryService.InsertBatchAlchemiesGalleryAsync(userId, newlyInsertedCards);
        }

        return insertOrUpdateResult.WithData(true);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyLevelAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (alchemy == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Alchemy is required.");
        }

        var checkResult = await _alchemiesService.IsAlchemyDeletedOrInactiveAsync(alchemy.Id);
        if (checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userAlchemiesRepository.UpdateUserAlchemyLevelAsync(
            userId,
            alchemy,
            totalDeductions);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated || !updateResult.Data)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyStarAsync(string userId, Alchemies alchemy)
    {
        var checkAlchemyResult = await _alchemiesService.IsAlchemyDeletedOrInactiveAsync(alchemy.Id);
        if (checkAlchemyResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userAlchemiesRepository.UpdateUserAlchemyStarAsync(userId, alchemy);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated || !updateResult.Data)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        await _alchemiesGalleryService.UpdateTempStarAlchemyGalleryAsync(userId, alchemy.Id, alchemy.Star);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyQuantityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        var result = await _userAlchemiesRepository.UpdateUserAlchemyQuantityAsync(userId, alchemy, totalDeductions);

        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserAlchemyAffinityAsync(string userId, Alchemies alchemy, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (alchemy == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Alchemy is required.");
        }

        var checkResult = await _alchemiesService.IsAlchemyDeletedOrInactiveAsync(alchemy.Id);
        if (checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userAlchemiesRepository.UpdateUserAlchemyAffinityAsync(
            userId,
            alchemy,
            totalDeductions);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated || !updateResult.Data)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
    
    public async Task<Alchemies> GetUserAlchemyByIdAsync(string userId, string Id)
    {
        var result = await _userAlchemiesRepository.GetUserAlchemyByIdAsync(userId, Id);

        result.BaseStats = new BaseStats(result);

        result = PowerEvaluatorHelper.EvaluatePower(result);

        return result;
    }

    public async Task<Alchemies> SumPowerUserAlchemiesAsync(string userId)
    {
        return await _userAlchemiesRepository.SumPowerUserAlchemiesAsync(userId);
    }
}
