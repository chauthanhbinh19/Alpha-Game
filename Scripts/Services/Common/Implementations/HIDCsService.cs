using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HIDCsService : IHIDCsService
{
    private readonly IHIDCsRepository _hidcsRepository;

    public HIDCsService(IHIDCsRepository hidcsRepository)
    {
        _hidcsRepository = hidcsRepository;
    }

    public static IHIDCsService Create() => ServiceContainer.GetService<IHIDCsService>();

    public async Task<HIDCs> GetHIDCByIdAsync(string id)
    {
        return await _hidcsRepository.GetHIDCByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertHIDCAsync(HIDCCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIDCs entity = HIDCMapperHelper.ToEntity(dto);

        var result = await _hidcsRepository.InsertHIDCAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateHIDCAsync(HIDCUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HIDCs hidc = await _hidcsRepository.GetHIDCByIdAsync(dto.Id);
        HIDCs entity = HIDCMapperHelper.UpdateEntity(hidc, dto);

        var result = await _hidcsRepository.UpdateHIDCAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}