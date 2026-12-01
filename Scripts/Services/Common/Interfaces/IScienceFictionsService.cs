using System.Collections.Generic;
using System.Threading.Tasks;
public interface IScienceFictionsService
{ 
    Task<ScienceFictions> GetScienceFictionByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertScienceFictionAsync(ScienceFictionCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateScienceFictionAsync(ScienceFictionUpdateDTO dto);
}