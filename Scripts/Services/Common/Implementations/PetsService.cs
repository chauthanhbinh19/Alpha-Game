using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class PetsService : IPetsService
{
    private readonly IPetsRepository _petsRepository;

    public PetsService(IPetsRepository petsRepository)
    {
        _petsRepository = petsRepository;
    }

    public static IPetsService Create() => ServiceContainer.GetService<IPetsService>();

    public async Task<List<string>> GetUniquePetsTypesAsync()
    {
        return await _petsRepository.GetUniquePetsTypesAsync();
    }

    public async Task<List<Pets>> GetPetsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Pets> list = await _petsRepository.GetPetsAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Pets>> GetPetsSimpleAsync()
    {
        return await _petsRepository.GetPetsSimpleAsync();
    }

    public async Task<int> GetPetsCountAsync(string search, string type, string rare)
    {
        return await _petsRepository.GetPetsCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertPetAsync(PetCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Pets entity = PetMapperHelper.ToEntity(dto);

        var result = await _petsRepository.InsertPetAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdatePetAsync(PetUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Pets pet = await _petsRepository.GetPetByIdAsync(dto.Id);
        Pets entity = PetMapperHelper.UpdateEntity(pet, dto);

        var result = await _petsRepository.UpdatePetAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsPetDeletedOrInactiveAsync(string id)
    {
        return _petsRepository.IsPetDeletedOrInactiveAsync(id);
    }

    public async Task<List<Pets>> GetPetsWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Pets> list = await _petsRepository.GetPetsWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetPetsWithPriceCountAsync(string type)
    {
        return await _petsRepository.GetPetsWithPriceCountAsync(type);
    }

    public async Task<Pets> GetPetByIdAsync(string Id)
    {
        return await _petsRepository.GetPetByIdAsync(Id);
    }

    public async Task<List<string>> GetUniquePetsIdAsync()
    {
        return await _petsRepository.GetUniquePetsIdAsync();
    }

    public async Task<List<Pets>> GetPetsWithoutLimitAsync()
    {
        return await _petsRepository.GetPetsWithoutLimitAsync();
    }

    public async Task<Pets> SumPowerPetsPercentAsync(string userId)
    {
        return await _petsRepository.SumPowerPetsPercentAsync(userId);
    }
}
