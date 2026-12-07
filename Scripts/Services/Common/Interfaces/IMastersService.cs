using System.Threading.Tasks;

public interface IMastersService
{
    Task<Masters> GetMasterByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertMasterAsync(MasterCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateMasterAsync(MasterUpdateDTO dto);
}