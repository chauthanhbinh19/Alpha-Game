using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HIHNsService : IHIHNsService
{
    private readonly IHIHNsRepository _hihnsRepository;

    public HIHNsService(IHIHNsRepository hihnsRepository)
    {
        _hihnsRepository = hihnsRepository;
    }

    public static IHIHNsService Create() => ServiceContainer.GetService<IHIHNsService>();

    public async Task<HIHNs> GetHIHNByIdAsync(string id)
    {
        return await _hihnsRepository.GetHIHNByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertHIHNAsync(HIHNCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIHNs entity = HIHNMapperHelper.ToEntity(dto);

        var result = await _hihnsRepository.InsertHIHNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateHIHNAsync(HIHNUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIHNs hihn = await _hihnsRepository.GetHIHNByIdAsync(dto.Id);
        HIHNs entity = HIHNMapperHelper.UpdateEntity(hihn, dto);

        var result = await _hihnsRepository.UpdateHIHNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}