using System.Collections.Generic;
using System.Threading.Tasks;
public interface IScienceFictionsService
{ 
    Task<ScienceFictions> GetScienceFictionByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertScienceFictionAsync(ScienceFictionCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateScienceFictionAsync(ScienceFictionUpdateDTO dto);
}