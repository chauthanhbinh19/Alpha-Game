using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BooksServiceGuard : IBooksService
{
    private readonly BooksService _inner;
    private readonly ServiceGuard _guard;

    public BooksServiceGuard(BooksService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueBooksTypesAsync()
    {
        return _guard.RunAsync(
            "books.view.getUniqueBooksTypesAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetUniqueBooksTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueBooksIdAsync()
    {
        return _guard.RunAsync(
            "books.view.getUniqueBooksIdAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetUniqueBooksIdAsync(),
            null);
    }

    public Task<List<Books>> GetBooksAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "books.view.getBooksAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Books>> GetBooksSimpleAsync()
    {
        return _guard.RunAsync(
            "books.view.getBooksSimpleAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksSimpleAsync(),
            null);
    }

    public Task<List<Books>> GetBooksWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "books.view.getBooksWithoutLimitAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksWithoutLimitAsync(),
            null);
    }

    public Task<int> GetBooksCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "books.view.getBooksCountAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBookAsync(BookCreateDTO dto)
    {
        return _guard.RunAsync(
            "books.create.insertBookAsync",
            Perm.Of(Module.BOOKS, Action.CREATE),
            () => _inner.InsertBookAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBookAsync(BookUpdateDTO dto)
    {
        return _guard.RunAsync(
            "books.update.updateBookAsync",
            Perm.Of(Module.BOOKS, Action.UPDATE),
            () => _inner.UpdateBookAsync(dto),
            dto);
    }

    public Task<bool> IsBookDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "books.view.isBookDeletedOrInactiveAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.IsBookDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Books>> GetBooksRandomAsync(string type, int pageSize)
    {
        return _guard.RunAsync(
            "books.view.getBooksRandomAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksRandomAsync(type, pageSize),
            null);
    }

    public Task<List<Books>> GetAllBooksAsync(string type)
    {
        return _guard.RunAsync(
            "books.view.getAllBooksAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetAllBooksAsync(type),
            null);
    }

    public Task<Books> GetBookByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "books.view.getBookByIdAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBookByIdAsync(Id),
            null);
    }

    public Task<List<Books>> GetBooksWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "books.view.getBooksWithPriceAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetBooksWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "books.view.getBooksWithPriceCountAsync",
            Perm.Of(Module.BOOKS, Action.VIEW),
            () => _inner.GetBooksWithPriceCountAsync(type),
            null);
    }

    public Task<Books> SumPowerBooksPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "books.view.sumPowerBooksPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerBooksPercentAsync(userId),
            null);
    }

}
