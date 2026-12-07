using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class FoodsService : IFoodsService
{
    private readonly IFoodsRepository _foodsRepository;

    public FoodsService(IFoodsRepository foodsRepository)
    {
        _foodsRepository = foodsRepository;
    }

    public static IFoodsService Create() => ServiceContainer.GetService<IFoodsService>();

    public async Task<List<Foods>> GetFoodsAsync(string search, string rare, int pageSize, int offset)
    {
        List<Foods> list = await _foodsRepository.GetFoodsAsync(search, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Foods>> GetFoodsSimpleAsync()
    {
        return await _foodsRepository.GetFoodsSimpleAsync();
    }

    public async Task<int> GetFoodsCountAsync(string search, string rare)
    {
        return await _foodsRepository.GetFoodsCountAsync(search, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertFoodAsync(FoodCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Foods entity = FoodMapperHelper.ToEntity(dto);

        var result = await _foodsRepository.InsertFoodAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateFoodAsync(FoodUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Foods food = await _foodsRepository.GetFoodByIdAsync(dto.Id);
        Foods entity = FoodMapperHelper.UpdateEntity(food, dto);

        var result = await _foodsRepository.UpdateFoodAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsFoodDeletedOrInactiveAsync(string id)
    {
        return _foodsRepository.IsFoodDeletedOrInactiveAsync(id);
    }

    public async Task<List<Foods>> GetFoodsWithPriceAsync(int pageSize, int offset)
    {
        List<Foods> list = await _foodsRepository.GetFoodsWithPriceAsync(pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetFoodsWithPriceCountAsync()
    {
        return await _foodsRepository.GetFoodsWithPriceCountAsync();
    }

    public async Task<Foods> GetFoodByIdAsync(string Id)
    {
        return await _foodsRepository.GetFoodByIdAsync(Id);
    }

    public async Task<Foods> SumPowerFoodsPercentAsync(string userId)
    {
        return await _foodsRepository.SumPowerFoodsPercentAsync(userId);
    }

    public async Task<List<string>> GetUniqueFoodsIdAsync()
    {
        return await _foodsRepository.GetUniqueFoodsIdAsync();
    }

    public async Task<List<Foods>> GetFoodsWithoutLimitAsync()
    {
        return await _foodsRepository.GetFoodsWithoutLimitAsync();
    }
}
