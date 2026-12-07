using System.Threading.Tasks;

public interface IModulesService
{
    Task<Modules> GetModuleByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertModuleAsync(ModuleCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateModuleAsync(ModuleUpdateDTO dto);
}