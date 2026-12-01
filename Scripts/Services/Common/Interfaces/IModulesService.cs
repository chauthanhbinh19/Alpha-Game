using System.Threading.Tasks;

public interface IModulesService
{
    Task<Modules> GetModuleByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertModuleAsync(ModuleCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateModuleAsync(ModuleUpdateDTO dto);
}