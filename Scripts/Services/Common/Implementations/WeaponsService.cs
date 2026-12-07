using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class WeaponsService : IWeaponsService
{
    private readonly IWeaponsRepository _weaponsRepository;

    public WeaponsService(IWeaponsRepository weaponsRepository)
    {
        _weaponsRepository = weaponsRepository;
    }

    public static IWeaponsService Create() => ServiceContainer.GetService<IWeaponsService>();

    public async Task<List<string>> GetUniqueWeaponsTypesAsync()
    {
        return await _weaponsRepository.GetUniqueWeaponsTypesAsync();
    }

    public async Task<List<Weapons>> GetWeaponsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Weapons> list = await _weaponsRepository.GetWeaponsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Weapons>> GetWeaponsSimpleAsync()
    {
        return await _weaponsRepository.GetWeaponsSimpleAsync();
    }

    public async Task<int> GetWeaponsCountAsync(string search, string type, string rare)
    {
        return await _weaponsRepository.GetWeaponsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertWeaponAsync(WeaponCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Weapons entity = WeaponMapperHelper.ToEntity(dto);

        var result = await _weaponsRepository.InsertWeaponAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateWeaponAsync(WeaponUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Weapons weapon = await _weaponsRepository.GetWeaponByIdAsync(dto.Id);
        Weapons entity = WeaponMapperHelper.UpdateEntity(weapon, dto);

        var result = await _weaponsRepository.UpdateWeaponAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsWeaponDeletedOrInactiveAsync(string id)
    {
        return _weaponsRepository.IsWeaponDeletedOrInactiveAsync(id);
    }

    public async Task<List<Weapons>> GetWeaponsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Weapons> list = await _weaponsRepository.GetWeaponsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetWeaponsWithPriceCountAsync(string type)
    {
        return await _weaponsRepository.GetWeaponsWithPriceCountAsync(type);
    }

    public async Task<Weapons> GetWeaponByIdAsync(string Id)
    {
        return await _weaponsRepository.GetWeaponByIdAsync(Id);
    }

    public async Task<Weapons> SumPowerWeaponsPercentAsync(string userId)
    {
        return await _weaponsRepository.SumPowerWeaponsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueWeaponsIdAsync()
    {
        return await _weaponsRepository.GetUniqueWeaponsIdAsync();
    }

    public async Task<List<Weapons>> GetWeaponsWithoutLimitAsync()
    {
        return await _weaponsRepository.GetWeaponsWithoutLimitAsync();
    }
}
