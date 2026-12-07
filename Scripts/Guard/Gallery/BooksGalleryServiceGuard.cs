using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class BooksGalleryServiceGuard : IBooksGalleryService
{
    private readonly BooksGalleryService _inner;
    private readonly ServiceGuard _guard;

    public BooksGalleryServiceGuard(BooksGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Books>> GetBooksCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "books_gallery.view.getBooksCollectionAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.VIEW),
            () => _inner.GetBooksCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetBooksCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "books_gallery.view.getBooksCountAsync",
            Perm.Of(Module.BOOKS_GALLERY, Action.VIEW),
            () => _inner.GetBooksCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBookGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "books_gallery.create.insertBookGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.CREATE),
            () => _inner.InsertBookGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusBookGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateStatusBookGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusBookGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusBooksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateBatchStatusBooksGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusBooksGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarBookGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateTempStarBookGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarBookGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarBookGalleryAsync(string userId, string bookId)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateCurrentStarBookGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarBookGalleryAsync(userId, bookId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarBooksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateBatchCurrentStarBooksGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarBooksGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchBooksGalleryAsync(string userId, List<Books> books)
    {
        return _guard.RunForUserAsync(
            "books_gallery.create.insertBatchBooksGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchBooksGalleryAsync(userId, books),
            null);
    }

    public Task<Books> GetBookCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "books_gallery.view.getBookCollectionByIdAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.VIEW),
            () => _inner.GetBookCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBookGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "books_gallery.update.updateBookGalleryPowerAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBookGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Books> SumPowerBooksGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "books_gallery.view.sumPowerBooksGalleryAsync",
            userId,
            Perm.Of(Module.BOOKS_GALLERY, Action.VIEW),
            () => _inner.SumPowerBooksGalleryAsync(userId),
            null);
    }

}
