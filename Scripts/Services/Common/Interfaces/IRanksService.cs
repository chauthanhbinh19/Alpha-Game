using System.Threading.Tasks;

public interface IRanksService
{
    Task<Ranks> GetRankByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertRankAsync(RankCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateRankAsync(RankUpdateDTO dto);
}