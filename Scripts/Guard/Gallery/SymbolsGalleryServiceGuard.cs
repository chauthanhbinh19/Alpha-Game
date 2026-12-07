using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class SymbolsGalleryServiceGuard : ISymbolsGalleryService
{
    private readonly SymbolsGalleryService _inner;
    private readonly ServiceGuard _guard;

    public SymbolsGalleryServiceGuard(SymbolsGalleryService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Symbols>> GetSymbolsCollectionAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.view.getSymbolsCollectionAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.VIEW),
            () => _inner.GetSymbolsCollectionAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<int> GetSymbolsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "symbols_gallery.view.getSymbolsCountAsync",
            Perm.Of(Module.SYMBOLS_GALLERY, Action.VIEW),
            () => _inner.GetSymbolsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertSymbolGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.create.insertSymbolGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.CREATE),
            () => _inner.InsertSymbolGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateStatusSymbolGalleryAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateStatusSymbolGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateStatusSymbolGalleryAsync(userId, Id),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchStatusSymbolsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateBatchStatusSymbolsGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchStatusSymbolsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTempStarSymbolGalleryAsync(string userId, string Id, double star)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateTempStarSymbolGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateTempStarSymbolGalleryAsync(userId, Id, star),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateCurrentStarSymbolGalleryAsync(string userId, string symbolId)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateCurrentStarSymbolGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateCurrentStarSymbolGalleryAsync(userId, symbolId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateBatchCurrentStarSymbolsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateBatchCurrentStarSymbolsGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateBatchCurrentStarSymbolsGalleryAsync(userId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertBatchSymbolsGalleryAsync(string userId, List<Symbols> symbols)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.create.insertBatchSymbolsGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.CREATE),
            () => _inner.InsertBatchSymbolsGalleryAsync(userId, symbols),
            null);
    }

    public Task<Symbols> GetSymbolCollectionByIdAsync(string userId, string objectId)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.view.getSymbolCollectionByIdAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.VIEW),
            () => _inner.GetSymbolCollectionByIdAsync(userId, objectId),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateSymbolGalleryPowerAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.update.updateSymbolGalleryPowerAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.UPDATE),
            () => _inner.UpdateSymbolGalleryPowerAsync(userId, Id),
            null);
    }

    public Task<Symbols> SumPowerSymbolsGalleryAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "symbols_gallery.view.sumPowerSymbolsGalleryAsync",
            userId,
            Perm.Of(Module.SYMBOLS_GALLERY, Action.VIEW),
            () => _inner.SumPowerSymbolsGalleryAsync(userId),
            null);
    }

}
