using System.Collections.Generic;
using System.Threading.Tasks;

public class UserRelicsService : IUserRelicsService
{
    private readonly IUserRelicsRepository _userRelicsRepository;
    private readonly IRelicsGalleryService _relicsGalleryService;
    private readonly IRelicsService _relicsService;

    public UserRelicsService(
        IUserRelicsRepository userRelicsRepository,
        IRelicsGalleryService relicsGalleryService,
        IRelicsService relicsService)
    {
        _userRelicsRepository = userRelicsRepository;
        _relicsGalleryService = relicsGalleryService;
        _relicsService = relicsService;
    }

    public static IUserRelicsService Create() => ServiceContainer.GetService<IUserRelicsService>();

    public async Task<List<Relics>> GetUserRelicsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Relics> result = await _userRelicsRepository.GetUserRelicsAsync(userId, search, type, pageSize, offset, rare);

        foreach (var item in result)
        {
            item.BaseStats = new BaseStats(item);
        }

        result = PowerEvaluatorHelper.EvaluatePower(result);
        ListSortHelper.SortByPower(result);
        return result;
    }

    public async Task<int> GetUserRelicsCountAsync(string userId, string search, string type, string rare)
    {
        return await _userRelicsRepository.GetUserRelicsCountAsync(userId, search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRelicAsync(string userId, Relics relic)
    {
        var checkRelicResult = await _relicsService.IsRelicDeletedOrInactiveAsync(relic.Id);
        if (checkRelicResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var insertOrUpdateResult = await _userRelicsRepository.InsertOrUpdateUserRelicAsync(userId, relic);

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

        await _relicsGalleryService.InsertRelicGalleryAsync(userId, relic.Id);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = true,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserRelicsBatchAsync(string userId, List<Relics> relics)
    {
        var insertOrUpdateResult = await _userRelicsRepository.InsertOrUpdateUserRelicsBatchAsync(userId, relics);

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
            await _relicsGalleryService.InsertBatchRelicsGalleryAsync(userId, newlyInsertedCards);
        }

        return insertOrUpdateResult.WithData(true);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicLevelAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (relic == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Relic is required.");
        }

        var checkResult = await _relicsService.IsRelicDeletedOrInactiveAsync(relic.Id);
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

        var updateResult = await _userRelicsRepository.UpdateUserRelicLevelAsync(
            userId,
            relic,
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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicStarAsync(string userId, Relics relic)
    {
        var checkRelicResult = await _relicsService.IsRelicDeletedOrInactiveAsync(relic.Id);
        if (checkRelicResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userRelicsRepository.UpdateUserRelicStarAsync(userId, relic);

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

        await _relicsGalleryService.UpdateTempStarRelicGalleryAsync(userId, relic.Id, relic.Star);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicQuantityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        var result = await _userRelicsRepository.UpdateUserRelicQuantityAsync(userId, relic, totalDeductions);

        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserRelicAffinityAsync(string userId, Relics relic, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (relic == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Relic is required.");
        }

        var checkResult = await _relicsService.IsRelicDeletedOrInactiveAsync(relic.Id);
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

        var updateResult = await _userRelicsRepository.UpdateUserRelicAffinityAsync(
            userId,
            relic,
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

    public async Task<Relics> GetUserRelicByIdAsync(string userId, string Id)
    {
        var result = await _userRelicsRepository.GetUserRelicByIdAsync(userId, Id);

        result.BaseStats = new BaseStats(result);

        result = PowerEvaluatorHelper.EvaluatePower(result);

        return result;
    }

    public async Task<Relics> SumPowerUserRelicsAsync(string userId)
    {
        return await _userRelicsRepository.SumPowerUserRelicsAsync(userId);
    }
}
