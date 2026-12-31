using System.Collections.Generic;
using System.Threading.Tasks;

public interface IClassesService
{
    Task<List<Classes>> GetClassesAsync();
    Task<Classes> GetClassesByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertClassesAsync(ClassCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateClassesAsync(ClassUpdateDTO dto);
    Task<bool> DeleteClassesAsync(string id);
}