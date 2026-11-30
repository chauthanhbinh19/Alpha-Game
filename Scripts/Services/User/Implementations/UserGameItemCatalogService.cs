using System.Collections.Generic;
using System.Threading.Tasks;
public class UserGameItemCatalogService : IUserGameItemCatalogService
{
    private readonly IUserGameItemCatalogRepository _userGameItemCatalogRepository;

    public UserGameItemCatalogService(IUserGameItemCatalogRepository userGameItemCatalogRepository)
    {
        _userGameItemCatalogRepository = userGameItemCatalogRepository;
    }

    public static IUserGameItemCatalogService Create() => ServiceContainer.GetService<IUserGameItemCatalogService>();

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogAsync(string userId, string search, string objectType, string rare, int pageSize, int offset)
    {
        return _userGameItemCatalogRepository.GetUserGameItemCatalogAsync(userId, search, objectType, rare, pageSize, offset);
    }

    public async Task<int> GetUserGameItemCatalogCountAsync(string userId, string search, string objectType, string rare)
    {
        return await _userGameItemCatalogRepository.GetUserGameItemCatalogCountAsync(userId, search, objectType, rare);
    }

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogSimpleAsync()
    {
        return _userGameItemCatalogRepository.GetUserGameItemCatalogSimpleAsync();
    }

    public Task<List<UserGameItemCatalog>> GetUserGameItemCatalogWithoutLimitAsync()
    {
        return _userGameItemCatalogRepository.GetUserGameItemCatalogWithoutLimitAsync();
    }

    Task<UserGameItemCatalog> IUserGameItemCatalogService.GetUserGameItemCatalogByIdAsync(string objectId, string objectType)
    {
        return _userGameItemCatalogRepository.GetUserGameItemCatalogByIdAsync(objectId, objectType);
    }
}