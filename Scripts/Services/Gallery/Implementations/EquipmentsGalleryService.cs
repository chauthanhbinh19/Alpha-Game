using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class EquipmentsGalleryService : IEquipmentsGalleryService
{
    private readonly IEquipmentsGalleryRepository _equipmentsGalleryRepository;
    private readonly IEquipmentsService _equipmentsService;

    public EquipmentsGalleryService(
        IEquipmentsGalleryRepository equipmentsGalleryRepository,
        IEquipmentsService equipmentsService)
    {
        _equipmentsGalleryRepository = equipmentsGalleryRepository;
        _equipmentsService = equipmentsService;
    }

    public static IEquipmentsGalleryService Create() => ServiceContainer.GetService<IEquipmentsGalleryService>();

    public async Task<List<Equipments>> GetEquipmentsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        List<Equipments> list = await _equipmentsGalleryRepository.GetEquipmentsCollectionAsync(userId, search, type, pageSize, offset, rare);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetEquipmentsCountAsync(string search, string type, string rare)
    {
        return await _equipmentsGalleryRepository.GetEquipmentsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertEquipmentGalleryAsync(string userId, string Id)
    {
        var checkResult = await _equipmentsService.IsEquipmentDeletedOrInactiveAsync(Id);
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

        var insertResult = await _equipmentsGalleryRepository.InsertEquipmentGalleryAsync(userId, Id, await _equipmentsService.GetEquipmentByIdAsync(Id));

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateStatusEquipmentGalleryAsync(string userId, string equipmentId)
    {
        var checkResult = await _equipmentsService.IsEquipmentDeletedOrInactiveAsync(equipmentId);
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

        var updateResult = await _equipmentsGalleryRepository.UpdateStatusEquipmentGalleryAsync(userId, equipmentId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusEquipmentsGalleryAsync(string userId)
    {
        var updateResult = await _equipmentsGalleryRepository.UpdateBatchStatusEquipmentsGalleryAsync(userId);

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

    public async Task<Equipments> SumPowerEquipmentsGalleryAsync(string userId)
    {
        return await _equipmentsGalleryRepository.SumPowerEquipmentsGalleryAsync(userId);
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateTempStarEquipmentGalleryAsync(string userId, string Id, double star)
    {
        var checkResult = await _equipmentsService.IsEquipmentDeletedOrInactiveAsync(Id);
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

        var updateResult = await _equipmentsGalleryRepository.UpdateTempStarEquipmentGalleryAsync(userId, Id, star);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarEquipmentGalleryAsync(string userId, string equipmentId)
    {
        var checkResult = await _equipmentsService.IsEquipmentDeletedOrInactiveAsync(equipmentId);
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

        var updateResult = await _equipmentsGalleryRepository.UpdateCurrentStarEquipmentGalleryAsync(userId, equipmentId);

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

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarEquipmentsGalleryAsync(string userId)
    {
        var updateResult = await _equipmentsGalleryRepository.UpdateBatchCurrentStarEquipmentsGalleryAsync(userId);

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

    public async Task<DatabaseResponseResultDTO<bool>> InsertBatchEquipmentsGalleryAsync(string userId, List<Equipments> equipments)
    {
        var insertResult = await _equipmentsGalleryRepository.InsertBatchEquipmentsGalleryAsync(userId, equipments);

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

    public async Task<Equipments> GetEquipmentCollectionByIdAsync(string userId, string equipmentId)
    {
        var result = await _equipmentsGalleryRepository.GetEquipmentCollectionByIdAsync(userId, equipmentId);
        result = StarEvaluatorHelper.GetStarGalleryPower(result);
        return result;
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentGalleryPowerAsync(string userId, string Id)
    {
        var checkResult = await _equipmentsService.IsEquipmentDeletedOrInactiveAsync(Id);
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

        IEquipmentsRepository _repository = new EquipmentsRepository();
        EquipmentsService _service = new EquipmentsService(_repository);
        await _equipmentsGalleryRepository.UpdateEquipmentGalleryPowerAsync(userId, Id, await _service.GetEquipmentByIdAsync(Id));
        return new DatabaseResponseResultDTO<bool>{
            Data = true,
            OperationType = DatabaseOperationType.Updated,
            IsChangePower = false,
            Message = MessageConstants.UPDATED_SUCCESSFULLY
        };
    }
}
