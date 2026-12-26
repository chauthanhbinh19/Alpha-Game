using System.Collections.Generic;
using System.Threading.Tasks;

public interface IRecipeRepository
{
    Task<RecipeResponseDTO> GetRecipeItemsAsync(string featureName, int level, string userId);
    Task<RecipeResponseDTO> GetRecipeItemsByFeatureCodeNameAsync(string featureCodeName, int level, string userId);
    Task<RecipeResponseDTO> GetRecipeItemsByRecipeCodeNameAsync(string recipeCodeName, int level, string userId);
    Task<RecipeResponseDTO> GetRecipeItemsByRecipeTypeAsync(string recipeType, int level, string userId);
    Task<RecipeResponseDTO> GetRecipeItemsAsync(string featureName, string userId);
    Task<RecipeResponseDTO> GetRecipeItemsByItemIdAsync(string itemId, int level, string userId);
    Task DeductItemsAsync(string userId, List<RecipeItemDTO> items);
}