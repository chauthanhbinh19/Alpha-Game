using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class PetsServiceGuard : IPetsService
{
    private readonly PetsService _inner;
    private readonly ServiceGuard _guard;

    public PetsServiceGuard(PetsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<string>> GetUniquePetsTypesAsync()
    {
        return _guard.RunAsync(
            "pets.view.getUniquePetsTypesAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetUniquePetsTypesAsync(),
            null);
    }

    public Task<List<string>> GetUniquePetsIdAsync()
    {
        return _guard.RunAsync(
            "pets.view.getUniquePetsIdAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetUniquePetsIdAsync(),
            null);
    }

    public Task<List<Pets>> GetPetsAsync(string search, string type, string rare, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "pets.view.getPetsAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsAsync(search, type, rare, pageSize, offset),
            null);
    }

    public Task<List<Pets>> GetPetsSimpleAsync()
    {
        return _guard.RunAsync(
            "pets.view.getPetsSimpleAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsSimpleAsync(),
            null);
    }

    public Task<List<Pets>> GetPetsWithoutLimitAsync()
    {
        return _guard.RunAsync(
            "pets.view.getPetsWithoutLimitAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsWithoutLimitAsync(),
            null);
    }

    public Task<int> GetPetsCountAsync(string search, string type, string rare)
    {
        return _guard.RunAsync(
            "pets.view.getPetsCountAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsCountAsync(search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertPetAsync(PetCreateDTO dto)
    {
        return _guard.RunAsync(
            "pets.create.insertPetAsync",
            Perm.Of(Module.PETS, Action.CREATE),
            () => _inner.InsertPetAsync(dto),
            dto);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdatePetAsync(PetUpdateDTO dto)
    {
        return _guard.RunAsync(
            "pets.update.updatePetAsync",
            Perm.Of(Module.PETS, Action.UPDATE),
            () => _inner.UpdatePetAsync(dto),
            dto);
    }

    public Task<bool> IsPetDeletedOrInactiveAsync(string id)
    {
        return _guard.RunAsync(
            "pets.view.isPetDeletedOrInactiveAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.IsPetDeletedOrInactiveAsync(id),
            null);
    }

    public Task<List<Pets>> GetPetsWithPriceAsync(string type, int pageSize, int offset)
    {
        return _guard.RunAsync(
            "pets.view.getPetsWithPriceAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsWithPriceAsync(type, pageSize, offset),
            null);
    }

    public Task<int> GetPetsWithPriceCountAsync(string type)
    {
        return _guard.RunAsync(
            "pets.view.getPetsWithPriceCountAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetsWithPriceCountAsync(type),
            null);
    }

    public Task<Pets> GetPetByIdAsync(string Id)
    {
        return _guard.RunAsync(
            "pets.view.getPetByIdAsync",
            Perm.Of(Module.PETS, Action.VIEW),
            () => _inner.GetPetByIdAsync(Id),
            null);
    }

    public Task<Pets> SumPowerPetsPercentAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "pets.view.sumPowerPetsPercentAsync",
            userId,
            _guard.IsCurrentUser(userId) ? null : Perm.View(Module.USER),
            () => _inner.SumPowerPetsPercentAsync(userId),
            null);
    }

}
