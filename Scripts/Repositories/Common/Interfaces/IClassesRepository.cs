using System.Collections.Generic;
using System.Threading.Tasks;

public interface IClassesRepository
{
    Task<List<Classes>> GetClassesAsync();
    Task<Classes> GetClassesByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Classes>> InsertClassesAsync(Classes entity);
    Task<DatabaseResponseResultDTO<Classes>> UpdateClassesAsync(Classes entity);
    Task<bool> DeleteClassesAsync(string id);
}