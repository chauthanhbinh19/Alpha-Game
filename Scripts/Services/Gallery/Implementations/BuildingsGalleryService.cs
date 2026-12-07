using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class BuildingsGalleryService : IBuildingsGalleryService
{
    private readonly IBuildingsGalleryRepository _buildingsGalleryRepository;
    private readonly IBuildingsService _buildingsService;

    public BuildingsGalleryService(
        IBuildingsGalleryRepository buildingsGalleryRepository,
        IBuildingsService buildingsService)
    {
        _buildingsGalleryRepository = buildingsGalleryRepository;
        _buildingsService = buildingsService;
    }

    public static IBuildingsGalleryService Create() => ServiceContainer.GetService<IBuildingsGalleryService>();

    public async Task<List<Buildings>> GetBuildingsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Buildings> list = await _buildingsGalleryRepository.GetBuildingsCollectionAsync(userId, search, type, pageSize, offset, rare);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetBuildingsCountAsync(string search, string type, string rare)
    {
        return await _buildingsGalleryRepository.GetBuildingsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertBuildingGalleryAsync(string userId, string Id)
    {
        var checkResult = await _buildingsService.IsBuildingDeletedOrInactiveAsync(Id);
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

        var insertResult = await _buildingsGalleryRepository.InsertBuildingGalleryAsync(userId, Id, await _buildingsService.GetBuildingByIdAsync(Id));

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusBuildingGalleryAsync(string userId, string buildingId)
    {
        var checkResult = await _buildingsService.IsBuildingDeletedOrInactiveAsync(buildingId);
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

        var updateResult = await _buildingsGalleryRepository.UpdateStatusBuildingGalleryAsync(userId, buildingId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBuildingsGalleryAsync(string userId)
    {
        var updateResult = await _buildingsGalleryRepository.UpdateBatchStatusBuildingsGalleryAsync(userId);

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

    public async Task<Buildings> SumPowerBuildingsGalleryAsync(string userId)
    {
        return await _buildingsGalleryRepository.SumPowerBuildingsGalleryAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBuildingGalleryAsync(string userId, string Id, double star)
    {
        var checkResult = await _buildingsService.IsBuildingDeletedOrInactiveAsync(Id);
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

        var updateResult = await _buildingsGalleryRepository.UpdateTempStarBuildingGalleryAsync(userId, Id, star);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBuildingGalleryAsync(string userId, string buildingId)
    {
        var checkResult = await _buildingsService.IsBuildingDeletedOrInactiveAsync(buildingId);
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

        var updateResult = await _buildingsGalleryRepository.UpdateCurrentStarBuildingGalleryAsync(userId, buildingId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBuildingsGalleryAsync(string userId)
    {
        var updateResult = await _buildingsGalleryRepository.UpdateBatchCurrentStarBuildingsGalleryAsync(userId);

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

    public async Task<DatabaseResponseResultDTO<bool>> InsertBatchBuildingsGalleryAsync(string userId, List<Buildings> buildings)
    {
        var insertResult = await _buildingsGalleryRepository.InsertBatchBuildingsGalleryAsync(userId, buildings);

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

    public async Task<Buildings> GetBuildingCollectionByIdAsync(string userId, string buildingId)
    {
        var result = await _buildingsGalleryRepository.GetBuildingCollectionByIdAsync(userId, buildingId);
        result = StarEvaluatorHelper.GetStarGalleryPower(result);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBuildingGalleryPowerAsync(string userId, string Id)
    {
        var checkResult = await _buildingsService.IsBuildingDeletedOrInactiveAsync(Id);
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

        IBuildingsRepository _repository = new BuildingsRepository();
        BuildingsService _service = new BuildingsService(_repository);
        await _buildingsGalleryRepository.UpdateBuildingGalleryPowerAsync(userId, Id, await _service.GetBuildingByIdAsync(Id));
        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
}
