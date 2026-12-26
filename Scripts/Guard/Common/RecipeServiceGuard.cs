using System.Collections.Generic;
using System.Threading.Tasks;
using Game.Core;
using Game.Core.Permissions;

public sealed class RecipeServiceGuard : IRecipeService
{
    private readonly RecipeService _inner;
    private readonly ServiceGuard _guard;

    public RecipeServiceGuard(RecipeService inner, ServiceGuard guard)
    {
        _inner = inner;
        _guard = guard;
    }

    public Task<RecipeResponseDTO> GetRecipeItemsAsync(string featureName, int level, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsAsync(featureName, level, userId),
            null);
    }

    public Task<RecipeResponseDTO> GetRecipeItemsByFeatureCodeNameAsync(string featureCodeName, int level, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsByFeatureCodeNameAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsByFeatureCodeNameAsync(featureCodeName, level, userId),
            null);
    }

    public Task<RecipeResponseDTO> GetRecipeItemsByRecipeCodeNameAsync(string recipeCodeName, int level, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsByRecipeCodeNameAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsByFeatureCodeNameAsync(recipeCodeName, level, userId),
            null);
    }

    public Task<RecipeResponseDTO> GetRecipeItemsByRecipeTypeAsync(string recipeType, int level, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsByRecipeTypeAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsByRecipeTypeAsync(recipeType, level, userId),
            null);
    }

    public Task<RecipeResponseDTO> GetRecipeItemsAsync(string featureName, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsAsync(featureName, userId),
            null);
    }

    public Task<RecipeResponseDTO> GetRecipeItemsByItemIdAsync(string itemId, int level, string userId)
    {
        return _guard.RunForUserAsync(
            "recipe.view.getRecipeItemsByItemIdAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.VIEW),
            () => _inner.GetRecipeItemsByItemIdAsync(itemId, level, userId),
            null);
    }

    public async Task DeductItemsAsync(string userId, List<RecipeItemDTO> items)
    {
        await _guard.RunForUserAsync<bool>(
            "recipe.update.deductItemsAsync",
            userId,
            Perm.Of(Module.RECIPE, Action.UPDATE),
            async () => { await _inner.DeductItemsAsync(userId, items); return true; },
            null);
    }

}
