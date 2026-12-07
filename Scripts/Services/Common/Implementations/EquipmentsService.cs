using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class EquipmentsService : IEquipmentsService
{
    private readonly IEquipmentsRepository _equipmentsRepository;

    public EquipmentsService(IEquipmentsRepository equipmentsRepository)
    {
        _equipmentsRepository = equipmentsRepository;
    }

    public static IEquipmentsService Create() => ServiceContainer.GetService<IEquipmentsService>();

    public async Task<List<string>> GetUniqueEquipmentsTypesAsync()
    {
        return await _equipmentsRepository.GetUniqueEquipmentsTypesAsync();
    }

    public async Task<List<Equipments>> GetEquipmentsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Equipments> list = await _equipmentsRepository.GetEquipmentsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Equipments>> GetEquipmentsSimpleAsync()
    {
        return await _equipmentsRepository.GetEquipmentsSimpleAsync();
    }

    public async Task<int> GetEquipmentsCountAsync(string search, string type, string rare)
    {
        return await _equipmentsRepository.GetEquipmentsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertEquipmentAsync(EquipmentCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Equipments entity = EquipmentMapperHelper.ToEntity(dto);

        var result = await _equipmentsRepository.InsertEquipmentAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateEquipmentAsync(EquipmentUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Equipments equipment = await _equipmentsRepository.GetEquipmentByIdAsync(dto.Id);
        Equipments entity = EquipmentMapperHelper.UpdateEntity(equipment, dto);

        var result = await _equipmentsRepository.UpdateEquipmentAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsEquipmentDeletedOrInactiveAsync(string id)
    {
        return _equipmentsRepository.IsEquipmentDeletedOrInactiveAsync(id);
    }

    public async Task<List<Equipments>> GetEquipmentsWithCurrencyAsync(string type, int pageSize, int offset)
    {
        return await _equipmentsRepository.GetEquipmentsWithCurrencyAsync(type, pageSize, offset);
    }

    public async Task<List<string>> GetEquipmentsSetAsync(string type)
    {
        return await _equipmentsRepository.GetEquipmentsSetAsync(type);
    }

    public async Task<Equipments> GetEquipmentByIdAsync(string Id)
    {
        return await _equipmentsRepository.GetEquipmentByIdAsync(Id);
    }

    public async Task<List<string>> GetUniqueEquipmentsIdAsync()
    {
        return await _equipmentsRepository.GetUniqueEquipmentsIdAsync();
    }

    public async Task<List<Equipments>> GetEquipmentsWithoutLimitAsync()
    {
        return await _equipmentsRepository.GetEquipmentsWithoutLimitAsync();
    }
}
