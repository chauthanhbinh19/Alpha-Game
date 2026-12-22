using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public class BattleBootstrap : MonoBehaviour
{
    [Header("Team Query")]
    [SerializeField] private string playerUserId;
    [SerializeField] private string playerTeamId;
    [SerializeField] private string enemyUserId;
    [SerializeField] private string enemyTeamId;

    private readonly LoadTeams _loadTeams = new LoadTeams();
    private bool _isLoading;

    private async void Start()
    {
        await StartBattleFromTeamsAsync(playerUserId, playerTeamId, enemyUserId, enemyTeamId);
    }

    public async Task StartBattleFromTeamsAsync(
        string pUserId, string pTeamId,
        string eUserId, string eTeamId)
    {
        if (_isLoading) return;
        _isLoading = true;

        try
        {
            Task<TeamDeploymentResult> playerTask = _loadTeams.LoadAndSortTeamAsync(pUserId, pTeamId);
            Task<TeamDeploymentResult> enemyTask = _loadTeams.LoadAndSortTeamAsync(eUserId, eTeamId);

            await Task.WhenAll(playerTask, enemyTask);

            List<CardBase> playerCards = OrderFieldCards(playerTask.Result);
            List<CardBase> enemyCards = OrderFieldCards(enemyTask.Result);

            if (BattleManager.Instance == null)
            {
                Debug.LogError("[BattleBootstrap] BattleManager.Instance is null.");
                return;
            }

            // Nếu muốn giữ bench để đổi quân sau này, lưu lại ở tầng game/session riêng
            BattleManager.Instance.StartBattle(playerCards, enemyCards);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private static List<CardBase> OrderFieldCards(TeamDeploymentResult result)
    {
        if (result == null || result.OnFieldCards == null)
            return new List<CardBase>();

        return result.OnFieldCards
            .Where(card => card != null)
            .OrderBy(card => card.MainPosition)
            .ToList();
    }
}
