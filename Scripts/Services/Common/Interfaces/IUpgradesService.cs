using System.Threading.Tasks;

public interface IUpgradesService
{
    Task<Upgrades> GetUpgradeByIdAsync(string id);
    Task<InsertOrUpdateResult<bool>> InsertUpgradeAsync(UpgradeCreateDTO dto);
    Task<InsertOrUpdateResult<bool>> UpdateUpgradeAsync(UpgradeUpdateDTO dto);
    // Task<UpgradeResultDTO> UpgradeOneLevelAsync(string featureName, int currentLevel, int maxLevel, string userId);
    // Task<UpgradeResultDTO> UpgradeMaxLevelAsync(string featureName,int currentLevel,int maxLevel,string userId);
}