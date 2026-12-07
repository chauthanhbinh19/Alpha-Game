using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class CurrenciesService : ICurrenciesService
{
    private readonly ICurrenciesRepository _currenciesRepository;

    public CurrenciesService(ICurrenciesRepository currenciesRepository)
    {
        _currenciesRepository = currenciesRepository;
    }

    public static ICurrenciesService Create() => ServiceContainer.GetService<ICurrenciesService>();

    public async Task<Currencies> GetCurrencyByIdAsync(string id)
    {
        return await _currenciesRepository.GetCurrencyByIdAsync(id);
    }

    public async Task<List<Currencies>> GetCurrencyListAsync()
    {
        return await _currenciesRepository.GetCurrencyListAsync();
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCurrencyAsync(CurrencyCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Currencies entity = CurrencyMapperHelper.ToEntity(dto);

        var result = await _currenciesRepository.InsertCurrencyAsync(entity);

        if (result.IsSuccess && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCurrencyAsync(CurrencyUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Currencies currency = await _currenciesRepository.GetCurrencyByIdAsync(dto.Id);
        Currencies entity = CurrencyMapperHelper.UpdateEntity(currency, dto);

        var result = await _currenciesRepository.UpdateCurrencyAsync(entity);

        if (result.IsSuccess && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }
}
