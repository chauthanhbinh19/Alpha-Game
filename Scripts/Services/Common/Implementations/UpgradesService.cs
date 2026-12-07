using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class UpgradesService : IUpgradesService
{
    private readonly IUpgradesRepository _upgradesRepository;

    public UpgradesService(IUpgradesRepository upgradesRepository)
    {
        _upgradesRepository = upgradesRepository;
    }

    public static IUpgradesService Create() => ServiceContainer.GetService<IUpgradesService>();

    public async Task<Upgrades> GetUpgradeByIdAsync(string id)
    {
        return await _upgradesRepository.GetUpgradeByIdAsync(id);
    }
    public async Task<DatabaseResponseResultDTO<bool>> InsertUpgradeAsync(UpgradeCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Upgrades entity = UpgradeMapperHelper.ToEntity(dto);

        var result = await _upgradesRepository.InsertUpgradeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateUpgradeAsync(UpgradeUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Upgrades upgrade = await _upgradesRepository.GetUpgradeByIdAsync(dto.Id);
        Upgrades entity = UpgradeMapperHelper.UpdateEntity(upgrade, dto);

        var result = await _upgradesRepository.UpdateUpgradeAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}