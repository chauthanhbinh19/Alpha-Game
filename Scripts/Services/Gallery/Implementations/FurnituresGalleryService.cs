using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class FurnituresGalleryService : IFurnituresGalleryService
{
    private readonly IFurnituresGalleryRepository _furnituresGalleryRepository;
    private readonly IFurnituresService _furnituresService;

    public FurnituresGalleryService(
        IFurnituresGalleryRepository furnituresGalleryRepository,
        IFurnituresService furnituresService)
    {
        _furnituresGalleryRepository = furnituresGalleryRepository;
        _furnituresService = furnituresService;
    }

    public static IFurnituresGalleryService Create() => ServiceContainer.GetService<IFurnituresGalleryService>();

    public async Task<List<Furnitures>> GetFurnituresCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Furnitures> list = await _furnituresGalleryRepository.GetFurnituresCollectionAsync(userId, search, type, pageSize, offset, rare);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetFurnituresCountAsync(string search, string type, string rare)
    {
        return await _furnituresGalleryRepository.GetFurnituresCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertFurnitureGalleryAsync(string userId, string Id)
    {
        var checkResult = await _furnituresService.IsFurnitureDeletedOrInactiveAsync(Id);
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

        var insertResult = await _furnituresGalleryRepository.InsertFurnitureGalleryAsync(userId, Id, await _furnituresService.GetFurnitureByIdAsync(Id));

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusFurnitureGalleryAsync(string userId, string furnitureId)
    {
        var checkResult = await _furnituresService.IsFurnitureDeletedOrInactiveAsync(furnitureId);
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

        var updateResult = await _furnituresGalleryRepository.UpdateStatusFurnitureGalleryAsync(userId, furnitureId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusFurnituresGalleryAsync(string userId)
    {
        var updateResult = await _furnituresGalleryRepository.UpdateBatchStatusFurnituresGalleryAsync(userId);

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

    public async Task<Furnitures> SumPowerFurnituresGalleryAsync(string userId)
    {
        return await _furnituresGalleryRepository.SumPowerFurnituresGalleryAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTempStarFurnitureGalleryAsync(string userId, string Id, double star)
    {
        var checkResult = await _furnituresService.IsFurnitureDeletedOrInactiveAsync(Id);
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

        var updateResult = await _furnituresGalleryRepository.UpdateTempStarFurnitureGalleryAsync(userId, Id, star);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarFurnitureGalleryAsync(string userId, string furnitureId)
    {
        var checkResult = await _furnituresService.IsFurnitureDeletedOrInactiveAsync(furnitureId);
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

        var updateResult = await _furnituresGalleryRepository.UpdateCurrentStarFurnitureGalleryAsync(userId, furnitureId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarFurnituresGalleryAsync(string userId)
    {
        var updateResult = await _furnituresGalleryRepository.UpdateBatchCurrentStarFurnituresGalleryAsync(userId);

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

    public async Task<DatabaseResponseResultDTO<bool>> InsertBatchFurnituresGalleryAsync(string userId, List<Furnitures> furnitures)
    {
        var insertResult = await _furnituresGalleryRepository.InsertBatchFurnituresGalleryAsync(userId, furnitures);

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

    public async Task<Furnitures> GetFurnitureCollectionByIdAsync(string userId, string furnitureId)
    {
        var result = await _furnituresGalleryRepository.GetFurnitureCollectionByIdAsync(userId, furnitureId);
        result = StarEvaluatorHelper.GetStarGalleryPower(result);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureGalleryPowerAsync(string userId, string Id)
    {
        var checkResult = await _furnituresService.IsFurnitureDeletedOrInactiveAsync(Id);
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

        IFurnituresRepository _repository = new FurnituresRepository();
        FurnituresService _service = new FurnituresService(_repository);
        await _furnituresGalleryRepository.UpdateFurnitureGalleryPowerAsync(userId, Id, await _service.GetFurnitureByIdAsync(Id));
        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
}
