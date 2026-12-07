using System.Threading.Tasks;

public interface IUpgradesService
{
    Task<Upgrades> GetUpgradeByIdAsync(string id);
    Task<DatabaseResponseResultDTO<bool>> InsertUpgradeAsync(UpgradeCreateDTO dto);
    Task<DatabaseResponseResultDTO<bool>> UpdateUpgradeAsync(UpgradeUpdateDTO dto);
    // Task<UpgradeResultDTO> UpgradeOneLevelAsync(string featureName, int currentLevel, int maxLevel, string userId);
    // Task<UpgradeResultDTO> UpgradeMaxLevelAsync(string featureName,int currentLevel,int maxLevel,string userId);
}