using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class RunesGalleryService : IRunesGalleryService
{
    private readonly IRunesGalleryRepository _runesGalleryRepository;
    private readonly IRunesService _runesService;

    public RunesGalleryService(
        IRunesGalleryRepository runesGalleryRepository,
        IRunesService runesService)
    {
        _runesGalleryRepository = runesGalleryRepository;
        _runesService = runesService;
    }

    public static IRunesGalleryService Create() => ServiceContainer.GetService<IRunesGalleryService>();

    public async Task<List<Runes>> GetRunesCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<Runes> list = await _runesGalleryRepository.GetRunesCollectionAsync(userId, search, pageSize, offset, rare);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetRunesCountAsync(string search, string rare)
    {
        return await _runesGalleryRepository.GetRunesCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertRuneGalleryAsync(string userId, string Id)
    {
        var checkResult = await _runesService.IsRuneDeletedOrInactiveAsync(Id);
        if(checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var insertResult = await _runesGalleryRepository.InsertRuneGalleryAsync(userId, Id, await _runesService.GetRuneByIdAsync(Id));

        if (insertResult == null || insertResult.OperationType != DatabaseOperationType.Inserted)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = insertResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = false,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusRuneGalleryAsync(string userId, string runeId)
    {
        var checkResult = await _runesService.IsRuneDeletedOrInactiveAsync(runeId);
        if(checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _runesGalleryRepository.UpdateStatusRuneGalleryAsync(userId, runeId);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated || !updateResult.Data)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusRunesGalleryAsync(string userId)
    {
        var updateResult = await _runesGalleryRepository.UpdateBatchStatusRunesGalleryAsync(userId);

        if (updateResult == null ||
        updateResult.OperationType != DatabaseOperationType.Updated ||
        !updateResult.Data)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<Runes> SumPowerRunesGalleryAsync(string userId)
    {
        return await _runesGalleryRepository.SumPowerRunesGalleryAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTempStarRuneGalleryAsync(string userId, string Id, double star)
    {
        var checkResult = await _runesService.IsRuneDeletedOrInactiveAsync(Id);
        if(checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _runesGalleryRepository.UpdateTempStarRuneGalleryAsync(userId, Id, star);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarRuneGalleryAsync(string userId, string runeId)
    {
        var checkResult = await _runesService.IsRuneDeletedOrInactiveAsync(runeId);
        if(checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        var updateResult = await _runesGalleryRepository.UpdateCurrentStarRuneGalleryAsync(userId, runeId);

        if (updateResult == null || updateResult.OperationType != DatabaseOperationType.Updated)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarRunesGalleryAsync(string userId)
    {
        var updateResult = await _runesGalleryRepository.UpdateBatchCurrentStarRunesGalleryAsync(userId);

        if (updateResult == null ||
            updateResult.OperationType != DatabaseOperationType.Updated ||
            updateResult.Data == null ||
            !updateResult.Data.Any())
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = updateResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = true,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertBatchRunesGalleryAsync(string userId, List<Runes> runes)
    {
        var insertResult = await _runesGalleryRepository.InsertBatchRunesGalleryAsync(userId, runes);

        if (insertResult == null || insertResult.OperationType != DatabaseOperationType.Inserted)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = insertResult?.Message ?? MessageConstants.NOTHING_WAS_UPDATED
            };
        }

        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Inserted,
            IsChangePower = false,
            Message = MessageConstants.INSERTED_SUCCESSFULLY
        };
    }

    public async Task<Runes> GetRuneCollectionByIdAsync(string userId, string runeId)
    {
        var result = await _runesGalleryRepository.GetRuneCollectionByIdAsync(userId, runeId);
        result = StarEvaluatorHelper.GetStarGalleryPower(result);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateRuneGalleryPowerAsync(string userId, string Id)
    {
        var checkResult = await _runesService.IsRuneDeletedOrInactiveAsync(Id);
        if(checkResult)
        {
            return new DatabaseResponseResultDTO<bool>
            {
                Data = false,
                OperationType = DatabaseOperationType.None,
                IsChangePower =false,
                Message = MessageConstants.THE_DATA_WAS_DELETED_OR_INACTIVE
            };
        }

        IRunesRepository _repository = new RunesRepository();
        RunesService _service = new RunesService(_repository);
        await _runesGalleryRepository.UpdateRuneGalleryPowerAsync(userId, Id, await _service.GetRuneByIdAsync(Id));
        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
}
