using System.Collections.Generic;
using System.Threading.Tasks;

public class UserBeveragesService : IUserBeveragesService
{
    private readonly IUserBeveragesRepository _userBeveragesRepository;
    private readonly IBeveragesGalleryService _beveragesGalleryService;
    private readonly IBeveragesService _beveragesService;

    public UserBeveragesService(
        IUserBeveragesRepository userBeveragesRepository,
        IBeveragesGalleryService beveragesGalleryService,
        IBeveragesService beveragesService)
    {
        _userBeveragesRepository = userBeveragesRepository;
        _beveragesGalleryService = beveragesGalleryService;
        _beveragesService = beveragesService;
    }

    public static IUserBeveragesService Create() => ServiceContainer.GetService<IUserBeveragesService>();

    public async Task<List<Beverages>> GetUserBeveragesAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<Beverages> result = await _userBeveragesRepository.GetUserBeveragesAsync(userId, search, pageSize, offset, rare);

        foreach (var item in result)
        {
            item.BaseStats = new BaseStats(item);
        }

        result = PowerEvaluatorHelper.EvaluatePower(result);
        ListSortHelper.SortByPower(result);
        return result;
    }

    public async Task<int> GetUserBeveragesCountAsync(string userId, string search, string rare)
    {
        return await _userBeveragesRepository.GetUserBeveragesCountAsync(userId, search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeverageAsync(string userId, Beverages beverage)
    {
        var checkBeverageResult = await _beveragesService.IsBeverageDeletedOrInactiveAsync(beverage.Id);
        if (checkBeverageResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var insertOrUpdateResult = await _userBeveragesRepository.InsertOrUpdateUserBeverageAsync(userId, beverage);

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

        await _beveragesGalleryService.InsertBeverageGalleryAsync(userId, beverage.Id);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = true,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserBeveragesBatchAsync(string userId, List<Beverages> beverages)
    {
        var insertOrUpdateResult = await _userBeveragesRepository.InsertOrUpdateUserBeveragesBatchAsync(userId, beverages);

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
            await _beveragesGalleryService.InsertBatchBeveragesGalleryAsync(userId, newlyInsertedCards);
        }

        return insertOrUpdateResult.WithData(true);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageLevelAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (beverage == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Beverage is required.");
        }

        var checkResult = await _beveragesService.IsBeverageDeletedOrInactiveAsync(beverage.Id);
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

        var updateResult = await _userBeveragesRepository.UpdateUserBeverageLevelAsync(
            userId,
            beverage,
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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageStarAsync(string userId, Beverages beverage)
    {
        var checkBeverageResult = await _beveragesService.IsBeverageDeletedOrInactiveAsync(beverage.Id);
        if (checkBeverageResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userBeveragesRepository.UpdateUserBeverageStarAsync(userId, beverage);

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

        await _beveragesGalleryService.UpdateTempStarBeverageGalleryAsync(userId, beverage.Id, beverage.Star);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageQuantityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        var result = await _userBeveragesRepository.UpdateUserBeverageQuantityAsync(userId, beverage, totalDeductions);

        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserBeverageAffinityAsync(string userId, Beverages beverage, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (beverage == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("Beverage is required.");
        }

        var checkResult = await _beveragesService.IsBeverageDeletedOrInactiveAsync(beverage.Id);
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

        var updateResult = await _userBeveragesRepository.UpdateUserBeverageAffinityAsync(
            userId,
            beverage,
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
    
    public async Task<Beverages> GetUserBeverageByIdAsync(string userId, string Id)
    {
        var result = await _userBeveragesRepository.GetUserBeverageByIdAsync(userId, Id);

        result.BaseStats = new BaseStats(result);

        result = PowerEvaluatorHelper.EvaluatePower(result);

        return result;
    }

    public async Task<Beverages> SumPowerUserBeveragesAsync(string userId)
    {
        return await _userBeveragesRepository.SumPowerUserBeveragesAsync(userId);
    }
}
