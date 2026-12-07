using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CollaborationEquipmentsService : ICollaborationEquipmentsService
{
    private readonly ICollaborationEquipmentsRepository _collaborationEquipmentsRepository;

    public CollaborationEquipmentsService(ICollaborationEquipmentsRepository collaborationEquipmentsRepository)
    {
        _collaborationEquipmentsRepository = collaborationEquipmentsRepository;
    }

    public static ICollaborationEquipmentsService Create() => ServiceContainer.GetService<ICollaborationEquipmentsService>();

    public async Task<List<string>> GetUniqueCollaborationEquipmentsTypesAsync()
    {
        return await _collaborationEquipmentsRepository.GetUniqueCollaborationEquipmentsTypesAsync();
    }

    public async Task<List<CollaborationEquipments>> GetCollaborationEquipmentsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CollaborationEquipments> list = await _collaborationEquipmentsRepository.GetCollaborationEquipmentsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CollaborationEquipments>> GetCollaborationEquipmentsSimpleAsync()
    {
        return await _collaborationEquipmentsRepository.GetCollaborationEquipmentsSimpleAsync();
    }

    public async Task<int> GetCollaborationEquipmentsCountAsync(string search, string type, string rare)
    {
        return await _collaborationEquipmentsRepository.GetCollaborationEquipmentsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCollaborationEquipmentAsync(CollaborationEquipmentCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CollaborationEquipments entity = CollaborationEquipmentMapperHelper.ToEntity(dto);

        var result = await _collaborationEquipmentsRepository.InsertCollaborationEquipmentAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCollaborationEquipmentAsync(CollaborationEquipmentUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CollaborationEquipments collaborationEquipment = await _collaborationEquipmentsRepository.GetCollaborationEquipmentByIdAsync(dto.Id);
        CollaborationEquipments entity = CollaborationEquipmentMapperHelper.UpdateEntity(collaborationEquipment, dto);

        var result = await _collaborationEquipmentsRepository.UpdateCollaborationEquipmentAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCollaborationEquipmentDeletedOrInactiveAsync(string id)
    {
        return _collaborationEquipmentsRepository.IsCollaborationEquipmentDeletedOrInactiveAsync(id);
    }

    public async Task<List<CollaborationEquipments>> GetCollaborationEquipmentsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CollaborationEquipments> list = await _collaborationEquipmentsRepository.GetCollaborationEquipmentsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCollaborationEquipmentsWithPriceCountAsync(string type)
    {
        return await _collaborationEquipmentsRepository.GetCollaborationEquipmentsWithPriceCountAsync(type);
    }

    public async Task<CollaborationEquipments> GetCollaborationEquipmentByIdAsync(string Id)
    {
        return await _collaborationEquipmentsRepository.GetCollaborationEquipmentByIdAsync(Id);
    }

    public async Task<List<string>> GetUniqueCollaborationEquipmentsIdAsync()
    {
        return await _collaborationEquipmentsRepository.GetUniqueCollaborationEquipmentsIdAsync();
    }

    public async Task<List<CollaborationEquipments>> GetCollaborationEquipmentsWithoutLimitAsync()
    {
        return await _collaborationEquipmentsRepository.GetCollaborationEquipmentsWithoutLimitAsync();
    }

    public async Task<CollaborationEquipments> SumPowerCollaborationEquipmentsPercentAsync(string userId)
    {
        return await _collaborationEquipmentsRepository.SumPowerCollaborationEquipmentsPercentAsync(userId);
    }
}
