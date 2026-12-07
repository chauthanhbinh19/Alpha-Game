using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class ArchivesService : IArchivesService
{
    private readonly IArchivesRepository _archivesRepository;

    public ArchivesService(IArchivesRepository archivesRepository)
    {
        _archivesRepository = archivesRepository;
    }

    public static IArchivesService Create() => ServiceContainer.GetService<IArchivesService>();

    public async Task<Archives> GetArchiveByIdAsync(string id)
    {
        return await _archivesRepository.GetArchiveByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertArchiveAsync(ArchiveCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Archives entity = ArchiveMapperHelper.ToEntity(dto);

        var result = await _archivesRepository.InsertArchiveAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateArchiveAsync(ArchiveUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Archives archive = await _archivesRepository.GetArchiveByIdAsync(dto.Id);
        Archives entity = ArchiveMapperHelper.UpdateEntity(archive, dto);

        var result = await _archivesRepository.UpdateArchiveAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}