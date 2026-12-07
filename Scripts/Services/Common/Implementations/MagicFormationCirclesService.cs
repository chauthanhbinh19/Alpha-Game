using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class MagicFormationCirclesService : IMagicFormationCirclesService
{
    private readonly IMagicFormationCirclesRepository _magicFormationCirclesRepository;

    public MagicFormationCirclesService(IMagicFormationCirclesRepository magicFormationCirclesRepository)
    {
        _magicFormationCirclesRepository = magicFormationCirclesRepository;
    }

    public static IMagicFormationCirclesService Create() => ServiceContainer.GetService<IMagicFormationCirclesService>();

    public async Task<List<string>> GetUniqueMagicFormationCirclesTypesAsync()
    {
        return await _magicFormationCirclesRepository.GetUniqueMagicFormationCirclesTypesAsync();
    }

    public async Task<List<MagicFormationCircles>> GetMagicFormationCirclesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<MagicFormationCircles> list = await _magicFormationCirclesRepository.GetMagicFormationCirclesAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<MagicFormationCircles>> GetMagicFormationCirclesSimpleAsync()
    {
        return await _magicFormationCirclesRepository.GetMagicFormationCirclesSimpleAsync();
    }

    public async Task<int> GetMagicFormationCirclesCountAsync(string search, string type, string rare)
    {
        return await _magicFormationCirclesRepository.GetMagicFormationCirclesCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertMagicFormationCircleAsync(MagicFormationCircleCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        MagicFormationCircles entity = MagicFormationCircleMapperHelper.ToEntity(dto);

        var result = await _magicFormationCirclesRepository.InsertMagicFormationCircleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateMagicFormationCircleAsync(MagicFormationCircleUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        MagicFormationCircles magicFormationCircle = await _magicFormationCirclesRepository.GetMagicFormationCircleByIdAsync(dto.Id);
        MagicFormationCircles entity = MagicFormationCircleMapperHelper.UpdateEntity(magicFormationCircle, dto);

        var result = await _magicFormationCirclesRepository.UpdateMagicFormationCircleAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsMagicFormationCircleDeletedOrInactiveAsync(string id)
    {
        return _magicFormationCirclesRepository.IsMagicFormationCircleDeletedOrInactiveAsync(id);
    }

    public async Task<List<MagicFormationCircles>> GetMagicFormationCirclesWithPriceAsync(string type, int pageSize, int offset)
    {
        List<MagicFormationCircles> list = await _magicFormationCirclesRepository.GetMagicFormationCirclesWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetMagicFormationCirclesWithPriceCountAsync(string type)
    {
        return await _magicFormationCirclesRepository.GetMagicFormationCirclesWithPriceCountAsync(type);
    }

    public async Task<MagicFormationCircles> GetMagicFormationCircleByIdAsync(string Id)
    {
        return await _magicFormationCirclesRepository.GetMagicFormationCircleByIdAsync(Id);
    }

    public async Task<MagicFormationCircles> SumPowerMagicFormationCirclesPercentAsync(string userId)
    {
        return await _magicFormationCirclesRepository.SumPowerMagicFormationCirclesPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueMagicFormationCirclesIdAsync()
    {
        return await _magicFormationCirclesRepository.GetUniqueMagicFormationCirclesIdAsync();
    }

    public async Task<List<MagicFormationCircles>> GetMagicFormationCirclesWithoutLimitAsync()
    {
        return await _magicFormationCirclesRepository.GetMagicFormationCirclesWithoutLimitAsync();
    }
}
