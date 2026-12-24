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
    private bool _isStarting;

    private async void Start()
    {
        await StartBattleAsync(playerUserId, playerTeamId, enemyUserId, enemyTeamId);
    }

    public async Task StartBattleAsync(
        string pUserId, string pTeamId,
        string eUserId, string eTeamId)
    {
        if (_isStarting) return;
        _isStarting = true;

        try
        {
            // 1. Load & khởi tạo Grid trước
            bool gridReady = await WaitForGridReadyAsync();
            if (this == null) return;

            if (!gridReady)
            {
                Debug.LogError("[BattleBootstrap] Grid initialization failed; skipping team loading.");
                return;
            }

            // 2. Sau khi Grid đã sẵn sàng mới gọi LoadTeams
            Task<TeamDeploymentResult> playerTask = _loadTeams.LoadAndSortTeamAsync(pUserId, pTeamId);
            Task<TeamDeploymentResult> enemyTask = _loadTeams.LoadAndSortTeamAsync(eUserId, eTeamId);

            await Task.WhenAll(playerTask, enemyTask);
            if (this == null) return;

            List<CardBase> playerCards = OrderFieldCards(playerTask.Result);
            List<CardBase> enemyCards = OrderFieldCards(enemyTask.Result);

            if (BattleManager.Instance == null)
            {
                Debug.LogError("[BattleBootstrap] BattleManager.Instance is null.");
                return;
            }

            BattleManager.Instance.StartBattle(playerCards, enemyCards);
        }
        finally
        {
            if (this != null)
            {
                _isStarting = false;
            }
        }
    }

    private static Task<bool> WaitForGridReadyAsync()
    {
        var tcs = new TaskCompletionSource<bool>();

        if (GridManager.Instance == null)
        {
            Debug.LogError("[BattleBootstrap] GridManager.Instance is null.");
            tcs.SetResult(false);
            return tcs.Task;
        }

        GridManager.Instance.InitializeGridAsync(() =>
        {
            tcs.TrySetResult(GridManager.Instance != null && GridManager.Instance.IsGridReady());
        });

        return tcs.Task;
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
