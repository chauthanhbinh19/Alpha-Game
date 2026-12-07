using System.Collections.Generic;
using System.Threading.Tasks;

public class UserSpiritCardsService : IUserSpiritCardsService
{
    private readonly IUserSpiritCardsRepository _userSpiritCardsRepository;
    private readonly ISpiritCardsGalleryService _spiritCardsGalleryService;
    private readonly ISpiritCardsService _spiritCardsService;

    public UserSpiritCardsService(
        IUserSpiritCardsRepository userSpiritCardsRepository,
        ISpiritCardsGalleryService spiritCardsGalleryService,
        ISpiritCardsService spiritCardsService)
    {
        _userSpiritCardsRepository = userSpiritCardsRepository;
        _spiritCardsGalleryService = spiritCardsGalleryService;
        _spiritCardsService = spiritCardsService;
    }

    public static IUserSpiritCardsService Create() => ServiceContainer.GetService<IUserSpiritCardsService>();

    public async Task<List<SpiritCards>> GetUserSpiritCardAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<SpiritCards> result = await _userSpiritCardsRepository.GetUserSpiritCardsAsync(userId, search, type, pageSize, offset, rare);

        foreach (var item in result)
        {
            item.BaseStats = new BaseStats(item);
        }

        result = PowerEvaluatorHelper.EvaluatePower(result);
        ListSortHelper.SortByPower(result);
        return result;
    }

    public async Task<int> GetUserSpiritCardCountAsync(string userId, string search, string type, string rare)
    {
        return await _userSpiritCardsRepository.GetUserSpiritCardsCountAsync(userId, search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritCardAsync(string userId, SpiritCards spiritCard)
    {
        var checkSpiritCardResult = await _spiritCardsService.IsSpiritCardDeletedOrInactiveAsync(spiritCard.Id);
        if (checkSpiritCardResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var insertOrUpdateResult = await _userSpiritCardsRepository.InsertOrUpdateUserSpiritCardAsync(userId, spiritCard);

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

        await _spiritCardsGalleryService.InsertSpiritCardGalleryAsync(userId, spiritCard.Id);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = true,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserSpiritCardsBatchAsync(string userId, List<SpiritCards> spiritCards)
    {
        var insertOrUpdateResult = await _userSpiritCardsRepository.InsertOrUpdateUserSpiritCardsBatchAsync(userId, spiritCards);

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
            await _spiritCardsGalleryService.InsertBatchSpiritCardsGalleryAsync(userId, newlyInsertedCards);
        }

        return insertOrUpdateResult.WithData(true);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardLevelAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (spiritCard == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("SpiritCard is required.");
        }

        var checkResult = await _spiritCardsService.IsSpiritCardDeletedOrInactiveAsync(spiritCard.Id);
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

        var updateResult = await _userSpiritCardsRepository.UpdateUserSpiritCardLevelAsync(
            userId,
            spiritCard,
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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardStarAsync(string userId, SpiritCards spiritCard)
    {
        var checkSpiritCardResult = await _spiritCardsService.IsSpiritCardDeletedOrInactiveAsync(spiritCard.Id);
        if (checkSpiritCardResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower = false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _userSpiritCardsRepository.UpdateUserSpiritCardStarAsync(userId, spiritCard);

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

        await _spiritCardsGalleryService.UpdateTempStarSpiritCardGalleryAsync(userId, spiritCard.Id, spiritCard.Star);

        return new DatabaseResponseResultDTO<bool>
        {
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardQuantityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        var result = await _userSpiritCardsRepository.UpdateUserSpiritCardQuantityAsync(userId, spiritCard, totalDeductions);

        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUserSpiritCardAffinityAsync(string userId, SpiritCards spiritCard, List<RecipeItemDetailDTO> totalDeductions)
    {
        if (spiritCard == null)
        {
            return DatabaseResponseResultDTO<bool>.Failure("SpiritCard is required.");
        }

        var checkResult = await _spiritCardsService.IsSpiritCardDeletedOrInactiveAsync(spiritCard.Id);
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

        var updateResult = await _userSpiritCardsRepository.UpdateUserSpiritCardAffinityAsync(
            userId,
            spiritCard,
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

    public async Task<SpiritCards> GetUserSpiritCardByIdAsync(string userId, string Id)
    {
        var result = await _userSpiritCardsRepository.GetUserSpiritCardByIdAsync(userId, Id);

        result.BaseStats = new BaseStats(result);

        result = PowerEvaluatorHelper.EvaluatePower(result);

        return result;
    }

    public async Task<SpiritCards> SumPowerUserSpiritCardsAsync(string userId)
    {
        return await _userSpiritCardsRepository.SumPowerUserSpiritCardsAsync(userId);
    }
}
