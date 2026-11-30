using System.Collections.Generic;
using System.Threading.Tasks;
public interface IUserGameItemCatalogRepository
{
    Task<List<UserGameItemCatalog>> GetUserGameItemCatalogAsync(string userId, string search, string objectType, string rare, int pageSize, int offset);
    Task<int> GetUserGameItemCatalogCountAsync(string userId, string search, string objectType, string rare);
    Task<List<UserGameItemCatalog>> GetUserGameItemCatalogSimpleAsync();
    Task<List<UserGameItemCatalog>> GetUserGameItemCatalogWithoutLimitAsync();
    Task<UserGameItemCatalog> GetUserGameItemCatalogByIdAsync(string objectId, string objectType);
}