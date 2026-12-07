using System;
using System.Collections.Generic;
using System.Threading.Tasks;

public class BooksService : IBooksService
{
    private readonly IBooksRepository _booksRepository;

    public BooksService(IBooksRepository booksRepository)
    {
        _booksRepository = booksRepository;
    }

    public static IBooksService Create() => ServiceContainer.GetService<IBooksService>();

    public async Task<List<string>> GetUniqueBooksTypesAsync()
    {
        return await _booksRepository.GetUniqueBooksTypesAsync();
    }

    public async Task<List<Books>> GetBooksAsync(string search, string type, string rare, int pageSize, int offset)
    {
        List<Books> list = await _booksRepository.GetBooksAsync(search, type, rare, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<List<Books>> GetBooksSimpleAsync()
    {
        return await _booksRepository.GetBooksSimpleAsync();
    }

    public async Task<int> GetBooksCountAsync(string search, string type, string rare)
    {
        return await _booksRepository.GetBooksCountAsync(search, type, rare);
    }

    public async Task<DatabaseResponseResultDTO<bool>> InsertBookAsync(BookCreateDTO dto)
    {
        dto.Id = Guid.NewGuid().ToString("N");
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Inserted(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Books entity = BookMapperHelper.ToEntity(dto);

        var result = await _booksRepository.InsertBookAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Inserted(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public async Task<DatabaseResponseResultDTO<bool>> UpdateBookAsync(BookUpdateDTO dto)
    {
        if (!ValidationHelper.Validate(dto, out var errors))
        {
            return DatabaseResponseResultDTO<bool>.Updated(
                false,
                ValidationHelper.GetErrorMessage(errors)
            );
        }

        Books book = await _booksRepository.GetBookByIdAsync(dto.Id);
        Books entity = BookMapperHelper.UpdateEntity(book, dto);

        var result = await _booksRepository.UpdateBookAsync(entity);

        if (result.Data != null && result.OperationType == DatabaseOperationType.Inserted)
        {
            return DatabaseResponseResultDTO<bool>.Updated(true);
        }

        return DatabaseResponseResultDTO<bool>.Failure();
    }

    public Task<bool> IsBookDeletedOrInactiveAsync(string id)
    {
        return _booksRepository.IsBookDeletedOrInactiveAsync(id);
    }

    public async Task<List<Books>> GetBooksRandomAsync(string type, int pageSize)
    {
        return await _booksRepository.GetBooksRandomAsync(type, pageSize);
    }

    public async Task<List<Books>> GetAllBooksAsync(string type)
    {
        return await _booksRepository.GetAllBooksAsync(type);
    }

    public async Task<Books> GetBookByIdAsync(string Id)
    {
        return await _booksRepository.GetBookByIdAsync(Id);
    }

    public async Task<List<Books>> GetBooksWithPriceAsync(string type, int pageSize, int offset)
    {
        List<Books> list = await _booksRepository.GetBooksWithPriceAsync(type, pageSize, offset);
        list = QualityEvaluatorHelper.GetQualityPower(list);
        return list;
    }

    public async Task<int> GetBooksWithPriceCountAsync(string type)
    {
        return await _booksRepository.GetBooksWithPriceCountAsync(type);
    }

    public async Task<List<string>> GetUniqueBooksIdAsync()
    {
        return await _booksRepository.GetUniqueBooksIdAsync();
    }

    public async Task<List<Books>> GetBooksWithoutLimitAsync()
    {
        return await _booksRepository.GetBooksWithoutLimitAsync();
    }

    public async Task<Books> SumPowerBooksPercentAsync(string userId)
    {
        return await _booksRepository.SumPowerBooksPercentAsync(userId);
    }
}