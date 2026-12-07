using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FurnituresService : IFurnituresService
{
    private readonly IFurnituresRepository _furnituresRepository;

    public FurnituresService(IFurnituresRepository furnituresRepository)
    {
        _furnituresRepository = furnituresRepository;
    }

    public static IFurnituresService Create() => ServiceContainer.GetService<IFurnituresService>();

    public async Task<List<string>> GetUniqueFurnituresTypesAsync()
    {
        return await _furnituresRepository.GetUniqueFurnituresTypesAsync();
    }

    public async Task<List<Furnitures>> GetFurnituresAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Furnitures> list = await _furnituresRepository.GetFurnituresAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Furnitures>> GetFurnituresSimpleAsync()
    {
        return await _furnituresRepository.GetFurnituresSimpleAsync();
    }

    public async Task<int> GetFurnituresCountAsync(string search, string type, string rare)
    {
        return await _furnituresRepository.GetFurnituresCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertFurnitureAsync(FurnitureCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Furnitures entity = FurnitureMapperHelper.ToEntity(dto);

        var result = await _furnituresRepository.InsertFurnitureAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateFurnitureAsync(FurnitureUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Furnitures furniture = await _furnituresRepository.GetFurnitureByIdAsync(dto.Id);
        Furnitures entity = FurnitureMapperHelper.UpdateEntity(furniture, dto);

        var result = await _furnituresRepository.UpdateFurnitureAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsFurnitureDeletedOrInactiveAsync(string id)
    {
        return _furnituresRepository.IsFurnitureDeletedOrInactiveAsync(id);
    }

    public async Task<List<Furnitures>> GetFurnituresWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Furnitures> list = await _furnituresRepository.GetFurnituresWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetFurnituresWithPriceCountAsync(string type)
    {
        return await _furnituresRepository.GetFurnituresWithPriceCountAsync(type);
    }

    public async Task<Furnitures> GetFurnitureByIdAsync(string Id)
    {
        return await _furnituresRepository.GetFurnitureByIdAsync(Id);
    }

    public async Task<Furnitures> SumPowerFurnituresPercentAsync(string userId)
    {
        return await _furnituresRepository.SumPowerFurnituresPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueFurnituresIdAsync()
    {
        return await _furnituresRepository.GetUniqueFurnituresIdAsync();
    }

    public async Task<List<Furnitures>> GetFurnituresWithoutLimitAsync()
    {
        return await _furnituresRepository.GetFurnituresWithoutLimitAsync();
    }
}
