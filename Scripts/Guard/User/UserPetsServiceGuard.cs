using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class UserPetsServiceGuard : IUserPetsService
{
    private readonly UserPetsService _inner;
    private readonly ServiceGuard _guard;

    public UserPetsServiceGuard(UserPetsService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<List<Pets>> GetUserPetsAsync(string userId, string search, string type, int pageSize, int offset, string rare)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getUserPetsAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetUserPetsAsync(userId, search, type, pageSize, offset, rare),
            null);
    }

    public Task<List<Pets>> GetUserPetsTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getUserPetsTeamAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetUserPetsTeamAsync(userId, teamId),
            null);
    }

    public Task<Dictionary<string, int>> GetUniqueUserPetsTypesTeamAsync(string userId, string teamId)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getUniqueUserPetsTypesTeamAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetUniqueUserPetsTypesTeamAsync(userId, teamId),
            null);
    }

    public Task<int> GetUserPetsCountAsync(string userId, string search, string type, string rare)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getUserPetsCountAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetUserPetsCountAsync(userId, search, type, rare),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPetAsync(string userId, Pets pet)
    {
        return _guard.RunForUserAsync(
            "user_pets.create.insertOrUpdateUserPetAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPetAsync(userId, pet),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> InsertOrUpdateUserPetsBatchAsync(string userId, List<Pets> pets)
    {
        return _guard.RunForUserAsync(
            "user_pets.create.insertOrUpdateUserPetsBatchAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.CREATE),
            () => _inner.InsertOrUpdateUserPetsBatchAsync(userId, pets),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPetLevelAsync(string userId, Pets pet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_pets.update.updateUserPetLevelAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.UPDATE),
            () => _inner.UpdateUserPetLevelAsync(userId, pet, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPetStarAsync(string userId, Pets pet)
    {
        return _guard.RunForUserAsync(
            "user_pets.update.updateUserPetStarAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.UPDATE),
            () => _inner.UpdateUserPetStarAsync(userId, pet),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPetQuantityAsync(string userId, Pets pet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_pets.update.updateUserPetQuantityAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.UPDATE),
            () => _inner.UpdateUserPetQuantityAsync(userId, pet, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateUserPetAffinityAsync(string userId, Pets pet, List<RecipeItemDetailDTO> totalDeductions)
    {
        return _guard.RunForUserAsync(
            "user_pets.update.updateUserPetAffinityAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.UPDATE),
            () => _inner.UpdateUserPetAffinityAsync(userId, pet, totalDeductions),
            null);
    }

    public Task<DatabaseResponseResultDTO<bool>> UpdateTeamUserPetAsync(string userId, string teamId, string cardId)
    {
        return _guard.RunForUserAsync(
            "user_pets.update.updateTeamUserPetAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.UPDATE),
            () => _inner.UpdateTeamUserPetAsync(userId, teamId, cardId),
            null);
    }

    public Task<Pets> GetUserPetByIdAsync(string userId, string Id)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getUserPetByIdAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetUserPetByIdAsync(userId, Id),
            null);
    }

    public Task<BaseStats> GetTeamTotalStatsAsync(string userId, UserStatsContextDTO sharedContext = null)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.getTeamTotalStatsAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.GetTeamTotalStatsAsync(userId, sharedContext),
            sharedContext);
    }

    public Task<Pets> SumPowerUserPetsAsync(string userId)
    {
        return _guard.RunForUserAsync(
            "user_pets.view.sumPowerUserPetsAsync",
            userId,
            Perm.Of(Module.USER_PETS, Action.VIEW),
            () => _inner.SumPowerUserPetsAsync(userId),
            null);
    }

}
