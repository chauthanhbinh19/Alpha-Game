using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class CardHeroesService : ICardHeroesService
{
    private readonly ICardHeroesRepository _cardHeroesRepository;
    private const string BaseUrl = "https://localhost:7116/api/CardHeroes";

    public CardHeroesService(ICardHeroesRepository cardHeroesRepository)
    {
        _cardHeroesRepository = cardHeroesRepository;
    }

    public static ICardHeroesService Create() => ServiceContainer.GetService<ICardHeroesService>();

    public async Task<List<string>> GetUniqueCardHeroesTypesAsync()
    {
        return await _cardHeroesRepository.GetUniqueCardHeroesTypesAsync();
    }

    public async Task<List<CardHeroes>> GetCardHeroesAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<CardHeroes> list = await _cardHeroesRepository.GetCardHeroesAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<CardHeroes>> GetCardHeroesSimpleAsync()
    {
        return await _cardHeroesRepository.GetCardHeroesSimpleAsync();
    }
    // public async Task<List<CardHeroes>> GetCardHeroesAsync(string search, string type, string rare, int pageSize, int offset)
    // {
    //     string url =
    //         $"{BaseUrl}" +
    //         $"?search={UnityWebRequest.EscapeURL(search ?? "")}" +
    //         $"&type={UnityWebRequest.EscapeURL(type ?? "")}" +
    //         $"&rare={UnityWebRequest.EscapeURL(rare ?? "")}" +
    //         $"&pageSize={pageSize}" +
    //         $"&offset={offset}";

    //     using UnityWebRequest request = UnityWebRequest.Get(url);

    //     var operation = request.SendWebRequest();

    //     while (!operation.isDone)
    //     {
    //         await Task.Yield();
    //     }

    //     if (request.result != UnityWebRequest.Result.Success)
    //     {
    //         Debug.LogError(
    //             $"GetCardHeroesAsync Error: {request.error}"
    //         );

    //         return new List<CardHeroes>();
    //     }

    //     try
    //     {
    //         List<CardHeroes> list =
    //             JsonConvert.DeserializeObject<List<CardHeroes>>(
    //                 request.downloadHandler.text
    //             );

    //         list ??= new List<CardHeroes>();

    //         list = QualityEvaluatorHelper.GetQualityPower(list);

    //         return list;
    //     }
    //     catch (Exception ex)
    //     {
    //         Debug.LogError(
    //             $"Deserialize CardHeroes Error: {ex.Message}"
    //         );

    //         return new List<CardHeroes>();
    //     }
    // }

    public async Task<int> GetCardHeroesCountAsync(string search, string type, string rare)
    {
        return await _cardHeroesRepository.GetCardHeroesCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertCardHeroAsync(CardHeroCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardHeroes entity = CardHeroMapperHelper.ToEntity(dto);

        var result = await _cardHeroesRepository.InsertCardHeroAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateCardHeroAsync(CardHeroUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        CardHeroes cardHero = await _cardHeroesRepository.GetCardHeroByIdAsync(dto.Id);
        CardHeroes entity = CardHeroMapperHelper.UpdateEntity(cardHero, dto);

        var result = await _cardHeroesRepository.UpdateCardHeroAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsCardHeroDeletedOrInactiveAsync(string id)
    {
        return _cardHeroesRepository.IsCardHeroDeletedOrInactiveAsync(id);
    }

    public async Task<List<CardHeroes>> GetCardHeroesRandomAsync(string type, int pageSize)
    {
        return await _cardHeroesRepository.GetCardHeroesRandomAsync(type, pageSize);
    }

    public async Task<List<CardHeroes>> GetAllCardHeroesAsync(string type)
    {
        return await _cardHeroesRepository.GetAllCardHeroesAsync(type);
    }

    public async Task<int> GetMaxQuantityAsync(string Id)
    {
        return await _cardHeroesRepository.GetMaxQuantityAsync(Id);
    }

    public async Task<CardHeroes> GetCardHeroByIdAsync(string Id)
    {
        return await _cardHeroesRepository.GetCardHeroByIdAsync(Id);
    }

    public async Task<List<CardHeroes>> GetCardHeroesWithPriceAsync(string type, int pageSize, int offset)
    {
        List<CardHeroes> list = await _cardHeroesRepository.GetCardHeroesWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetCardHeroesWithPriceCountAsync(string type)
    {
        return await _cardHeroesRepository.GetCardHeroesWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueCardHeroesIdAsync()
    {
        return await _cardHeroesRepository.GetUniqueCardHeroesIdAsync();
    }

    public async Task<List<CardHeroes>> GetCardHeroesWithoutLimitAsync()
    {
        return await _cardHeroesRepository.GetCardHeroesWithoutLimitAsync();
    }
}