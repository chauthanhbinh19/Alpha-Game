using System.Threading.Tasks;

public interface IHICBsRepository
{
    Task<HICBs> GetHICBByIdAsync(string id);
    Task<DatabaseResponseResultDTO<HICBs>> InsertHICBAsync(HICBs hicb);
    Task<DatabaseResponseResultDTO<HICBs>> UpdateHICBAsync(HICBs hicb);
}