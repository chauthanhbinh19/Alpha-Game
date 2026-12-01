using System.Threading.Tasks;

public interface IHIDCsService
{
    Task<HIDCs> GetHIDCByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertHIDCAsync(HIDCCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateHIDCAsync(HIDCUpdateDTO dto);
}