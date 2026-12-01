using System.Threading.Tasks;

public interface IMastersService
{
    Task<Masters> GetMasterByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertMasterAsync(MasterCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateMasterAsync(MasterUpdateDTO dto);
}