using System.Threading.Tasks;

public interface IRanksRepository
{
    Task<Ranks> GetRankByIdAsync(string id);
    Task<DatabaseResponseResultDTO<Ranks>> InsertRankAsync(Ranks rank);
    Task<DatabaseResponseResultDTO<Ranks>> UpdateRankAsync(Ranks rank);
}