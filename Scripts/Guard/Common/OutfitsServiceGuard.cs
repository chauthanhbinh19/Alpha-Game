using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class OutfitsServiceGuard : IOutfitsService
{
    private readonly OutfitsService _inner;
    private readonly ServiceGuard _guard;

    public OutfitsServiceGuard(OutfitsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniqueOutfitsTypesAsync()
    {
        return _guard.RunAsync(
            "outfits.view.getUniqueOutfitsTypesAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetUniqueOutfitsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniqueOutfitsIdAsync()
    {
        return _guard.RunAsync(
            "outfits.view.getUniqueOutfitsIdAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetUniqueOutfitsIdAsync(),
            null);
    }

    public Task<List<Outfits>> GetOutfitsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Outfits>> GetOutfitsSimpleAsync()
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsSimpleAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsSimpleAsync(),
            null);
    }

    public Task<List<Outfits>> GetOutfitsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsWithoutLimitAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetOutfitsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsCountAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOutfitAsync(OutfitCreateDTO dto)
    {
        return _guard.RunAsync(
            "outfits.create.insertOutfitAsync",
            Perm.Of(Module.OUTFITS, Action.CREATE),
            () => _inner.InsertOutfitAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateOutfitAsync(OutfitUpdateDTO dto)
    {
        return _guard.RunAsync(
            "outfits.update.updateOutfitAsync",
            Perm.Of(Module.OUTFITS, Action.UPDATE),
            () => _inner.UpdateOutfitAsync(dto),
            dto);
    }

    public Task<bool> IsOutfitDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "outfits.view.isOutfitDeletedOrInactiveAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.IsOutfitDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Outfits>> GetOutfitsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsWithPriceAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetOutfitsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitsWithPriceCountAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitsWithPriceCountAsync(type),
            null);
    }

    public Task<Outfits> GetOutfitByIdAsync(string id)
    {
        return _guard.RunAsync(
            "outfits.view.getOutfitByIdAsync",
            Perm.Of(Module.OUTFITS, Action.VIEW),
            () => _inner.GetOutfitByIdAsync(id),
            null);
    }

    public Task<Outfits> SumPowerOutfitsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "outfits.view.sumPowerOutfitsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerOutfitsPercentAsync(userId),
            null);
    }

}
