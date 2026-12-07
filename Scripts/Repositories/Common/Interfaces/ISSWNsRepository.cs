using System.Threading.Tasks;

public interface ISSWNsRepository
{
    Task<SSWNs> GetSSWNByIdAsync(string id);
    Task<DatabaseResponseResultDTO<SSWNs>> InsertSSWNAsync(SSWNs sswn);
    Task<DatabaseResponseResultDTO<SSWNs>> UpdateSSWNAsync(SSWNs sswn);
}