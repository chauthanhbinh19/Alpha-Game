using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class MastersService : IMastersService
{
    private readonly IMastersRepository _mastersRepository;

    public MastersService(IMastersRepository mastersRepository)
    {
        _mastersRepository = mastersRepository;
    }

    public static IMastersService Create() => ServiceContainer.GetService<IMastersService>();

    public async Task<Masters> GetMasterByIdAsync(string id)
    {
        return await _mastersRepository.GetMasterByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertMasterAsync(MasterCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Masters entity = MasterMapperHelper.ToEntity(dto);

        var result = await _mastersRepository.InsertMasterAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateMasterAsync(MasterUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Masters master = await _mastersRepository.GetMasterByIdAsync(dto.Id);
        Masters entity = MasterMapperHelper.UpdateEntity(master, dto);

        var result = await _mastersRepository.UpdateMasterAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}