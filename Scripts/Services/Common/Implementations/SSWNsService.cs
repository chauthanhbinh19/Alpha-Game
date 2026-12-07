using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class SSWNsService : ISSWNsService
{
    private readonly ISSWNsRepository _sswnsRepository;

    public SSWNsService(ISSWNsRepository sswnsRepository)
    {
        _sswnsRepository = sswnsRepository;
    }

    public static ISSWNsService Create() => ServiceContainer.GetService<ISSWNsService>();

    public async Task<SSWNs> GetSSWNByIdAsync(string id)
    {
        return await _sswnsRepository.GetSSWNByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertSSWNAsync(SSWNCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SSWNs entity = SSWNMapperHelper.ToEntity(dto);

        var result = await _sswnsRepository.InsertSSWNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateSSWNAsync(SSWNUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        SSWNs sswn = await _sswnsRepository.GetSSWNByIdAsync(dto.Id);
        SSWNs entity = SSWNMapperHelper.UpdateEntity(sswn, dto);

        var result = await _sswnsRepository.UpdateSSWNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}