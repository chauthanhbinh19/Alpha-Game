using System.Threading.Tasks;

public interface IMastersRepository
{
    Task<Masters> GetMasterByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Masters>> InsertMasterAsync(Masters master);
    Task<DatabaseResponseResultDTO<Masters>> UpdateMasterAsync(Masters master);
}