using System.Threading.Tasks;

public interface IModulesRepository
{
    Task<Modules> GetModuleByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Modules>> InsertModuleAsync(Modules module);
    Task<DatabaseResponseResultDTO<Modules>> UpdateModuleAsync(Modules module);
}