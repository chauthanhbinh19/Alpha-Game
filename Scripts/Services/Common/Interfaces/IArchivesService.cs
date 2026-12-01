using System.Threading.Tasks;

public interface IArchivesService
{
    Task<Archives> GetArchiveByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertArchiveAsync(ArchiveCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateArchiveAsync(ArchiveUpdateDTO dto);
}