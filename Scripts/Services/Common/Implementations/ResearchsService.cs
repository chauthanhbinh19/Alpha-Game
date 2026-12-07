using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class ResearchsService : IResearchsService
{
    private readonly IResearchsRepository _researchsRepository;

    public ResearchsService(IResearchsRepository researchsRepository)
    {
        _researchsRepository = researchsRepository;
    }

    public static IResearchsService Create() => ServiceContainer.GetService<IResearchsService>();

    public async Task<Researchs> GetResearchByIdAsync(string id)
    {
        return await _researchsRepository.GetResearchByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertResearchAsync(ResearchCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Researchs entity = ResearchMapperHelper.ToEntity(dto);

        var result = await _researchsRepository.InsertResearchAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateResearchAsync(ResearchUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Researchs research = await _researchsRepository.GetResearchByIdAsync(dto.Id);
        Researchs entity = ResearchMapperHelper.UpdateEntity(research, dto);

        var result = await _researchsRepository.UpdateResearchAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}