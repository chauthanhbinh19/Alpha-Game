using System.Threading.Tasks;

public interface IRanksService
{
    Task<Ranks> GetRankByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertRankAsync(RankCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateRankAsync(RankUpdateDTO dto);
}