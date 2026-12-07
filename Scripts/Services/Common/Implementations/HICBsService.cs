using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class HICBsService : IHICBsService
{
    private readonly IHICBsRepository _hicbsRepository;

    public HICBsService(IHICBsRepository hicbsRepository)
    {
        _hicbsRepository = hicbsRepository;
    }

    public static IHICBsService Create() => ServiceContainer.GetService<IHICBsService>();

    public async Task<HICBs> GetHICBByIdAsync(string id)
    {
        return await _hicbsRepository.GetHICBByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertHICBAsync(HICBCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HICBs entity = HICBMapperHelper.ToEntity(dto);

        var result = await _hicbsRepository.InsertHICBAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateHICBAsync(HICBUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        HICBs hicb = await _hicbsRepository.GetHICBByIdAsync(dto.Id);
        HICBs entity = HICBMapperHelper.UpdateEntity(hicb, dto);

        var result = await _hicbsRepository.UpdateHICBAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}