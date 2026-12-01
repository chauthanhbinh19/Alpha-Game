using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using MySqlConnector;
using System.Threading.Tasks;

public class ModulesService : IModulesService
{
    private readonly IModulesRepository _modulesRepository;

    public ModulesService(IModulesRepository modulesRepository)
    {
        _modulesRepository = modulesRepository;
    }

    public static IModulesService Create() => ServiceContainer.GetService<IModulesService>();

    public async Task<Modules> GetModuleByIdAsync(string id)
    {
        return await _modulesRepository.GetModuleByIdAsync(id);
    }
    public async Task<InsertOrUpdateResult<bool>> InsertModuleAsync(ModuleCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Modules entity = ModuleMapperHelper.ToEntity(dto);

        var result = await _modulesRepository.InsertModuleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Inserted(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }

    public async Task<InsertOrUpdateResult<bool>> UpdateModuleAsync(ModuleUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return InsertOrUpdateResult<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Modules module = await _modulesRepository.GetModuleByIdAsync(dto.Id);
        Modules entity = ModuleMapperHelper.UpdateEntity(module, dto);

        var result = await _modulesRepository.UpdateModuleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return InsertOrUpdateResult<bool>.Updated(true);
        }

        return InsertOrUpdateResult<bool>.Failure();
    }
}