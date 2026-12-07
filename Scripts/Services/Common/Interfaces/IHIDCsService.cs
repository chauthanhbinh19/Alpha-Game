using System.Threading.Tasks;

public interface IHIDCsService
{
    Task<HIDCs> GetHIDCByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertHIDCAsync(HIDCCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateHIDCAsync(HIDCUpdateDTO dto);
}