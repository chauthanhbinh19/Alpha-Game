using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HISNsService : IHISNsService
{
    private readonly IHISNsRepository _hisnsRepository;

    public HISNsService(IHISNsRepository hisnsRepository)
    {
        _hisnsRepository = hisnsRepository;
    }

    public static IHISNsService Create() => ServiceContainer.GetService<IHISNsService>();

    public async Task<HISNs> GetHISNByIdAsync(string id)
    {
        return await _hisnsRepository.GetHISNByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertHISNAsync(HISNCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HISNs entity = HISNMapperHelper.ToEntity(dto);

        var result = await _hisnsRepository.InsertHISNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateHISNAsync(HISNUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HISNs hisn = await _hisnsRepository.GetHISNByIdAsync(dto.Id);
        HISNs entity = HISNMapperHelper.UpdateEntity(hisn, dto);

        var result = await _hisnsRepository.UpdateHISNAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}