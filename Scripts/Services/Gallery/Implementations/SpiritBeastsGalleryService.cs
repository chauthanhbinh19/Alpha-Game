using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class SpiritBeastsGalleryService : ISpiritBeastsGalleryService
{
    private readonly ISpiritBeastsGalleryRepository _spiritBeastsGalleryRepository;
    private readonly ISpiritBeastsService _spiritBeastsService;

    public SpiritBeastsGalleryService(
        ISpiritBeastsGalleryRepository spiritBeastsGalleryRepository,
        ISpiritBeastsService spiritBeastsService)
    {
        _spiritBeastsGalleryRepository = spiritBeastsGalleryRepository;
        _spiritBeastsService = spiritBeastsService;
    }

    public static ISpiritBeastsGalleryService Create() => ServiceContainer.GetService<ISpiritBeastsGalleryService>();

    public async Task<List<SpiritBeasts>> GetSpiritBeastsCollectionAsync(string userId, string search, int pageSize, int offset, string rare)
    {
        List<SpiritBeasts> list = await _spiritBeastsGalleryRepository.GetSpiritBeastsCollectionAsync(userId, search, pageSize, offset, rare);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetSpiritBeastsCountAsync(string search, string rare)
    {
        return await _spiritBeastsGalleryRepository.GetSpiritBeastsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertSpiritBeastGalleryAsync(string userId, string Id)
    {
        var checkResult = await _spiritBeastsService.IsSpiritBeastDeletedOrInactiveAsync(Id);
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

        var insertResult = await _spiritBeastsGalleryRepository.InsertSpiritBeastGalleryAsync(userId, Id, await _spiritBeastsService.GetSpiritBeastByIdAsync(Id));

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusSpiritBeastGalleryAsync(string userId, string spiritBeastId)
    {
        var checkResult = await _spiritBeastsService.IsSpiritBeastDeletedOrInactiveAsync(spiritBeastId);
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

        var updateResult = await _spiritBeastsGalleryRepository.UpdateStatusSpiritBeastGalleryAsync(userId, spiritBeastId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSpiritBeastsGalleryAsync(string userId)
    {
        var updateResult = await _spiritBeastsGalleryRepository.UpdateBatchStatusSpiritBeastsGalleryAsync(userId);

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

    public async Task<SpiritBeasts> SumPowerSpiritBeastsGalleryAsync(string userId)
    {
        return await _spiritBeastsGalleryRepository.SumPowerSpiritBeastsGalleryAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSpiritBeastGalleryAsync(string userId, string Id, double star)
    {
        var checkResult = await _spiritBeastsService.IsSpiritBeastDeletedOrInactiveAsync(Id);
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

        var updateResult = await _spiritBeastsGalleryRepository.UpdateTempStarSpiritBeastGalleryAsync(userId, Id, star);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSpiritBeastGalleryAsync(string userId, string spiritBeastId)
    {
        var checkResult = await _spiritBeastsService.IsSpiritBeastDeletedOrInactiveAsync(spiritBeastId);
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

        var updateResult = await _spiritBeastsGalleryRepository.UpdateCurrentStarSpiritBeastGalleryAsync(userId, spiritBeastId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSpiritBeastsGalleryAsync(string userId)
    {
        var updateResult = await _spiritBeastsGalleryRepository.UpdateBatchCurrentStarSpiritBeastsGalleryAsync(userId);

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

    public async Task<DatabaseResponseResultDTO<bool>> InsertBatchSpiritBeastsGalleryAsync(string userId, List<SpiritBeasts> spiritBeasts)
    {
        var insertResult = await _spiritBeastsGalleryRepository.InsertBatchSpiritBeastsGalleryAsync(userId, spiritBeasts);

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

    public async Task<SpiritBeasts> GetSpiritBeastCollectionByIdAsync(string userId, string spiritBeastId)
    {
        var result = await _spiritBeastsGalleryRepository.GetSpiritBeastCollectionByIdAsync(userId, spiritBeastId);
        result = StarEvaluatorHelper.GetStarGalleryPower(result);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateSpiritBeastGalleryPowerAsync(string userId, string Id)
    {
        var checkResult = await _spiritBeastsService.IsSpiritBeastDeletedOrInactiveAsync(Id);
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

        ISpiritBeastsRepository _repository = new SpiritBeastsRepository();
        SpiritBeastsService _service = new SpiritBeastsService(_repository);
        await _spiritBeastsGalleryRepository.UpdateSpiritBeastGalleryPowerAsync(userId, Id, await _service.GetSpiritBeastByIdAsync(Id));
        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
}
