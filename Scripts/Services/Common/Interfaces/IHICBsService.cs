using System.Threading.Tasks;

public interface IHICBsService
{
    Task<HICBs> GetHICBByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHICBAsync(HICBCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHICBAsync(HICBUpdateDTO dto);
}