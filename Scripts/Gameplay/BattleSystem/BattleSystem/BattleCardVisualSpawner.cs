using System.Collections.Generic;
using UnityEngine;

public class BattleCardVisualSpawner : MonoBehaviour
{
    [Header("Card Visual Prefab")]
    [SerializeField] private GameObject cardVisualPrefab;

    [Header("Optional Team Overrides")]
    [SerializeField] private GameObject playerCardPrefab;
    [SerializeField] private GameObject enemyCardPrefab;

    private readonly Dictionary<CardBase, CardVisual> _spawnedVisuals = new Dictionary<CardBase, CardVisual>();
    private BattleManager _subscribedBattleManager;

    private void OnEnable()
    {
        BindBattleManager(BattleManager.Instance);
    }

    private void Start()
    {
        BindBattleManager(BattleManager.Instance);
    }

    private void OnDisable()
    {
        UnbindBattleManager();
    }

    private void BindBattleManager(BattleManager manager)
    {
        if (manager == null) return;

        if (_subscribedBattleManager != manager)
        {
            UnbindBattleManager();
            _subscribedBattleManager = manager;
            _subscribedBattleManager.OnCardDeployed += HandleCardDeployed;
            _subscribedBattleManager.OnBattleReset += ClearSpawnedVisuals;
        }

        manager.ReplayDeployedCards(HandleCardDeployed);
    }

    private void UnbindBattleManager()
    {
        if (_subscribedBattleManager == null) return;

        _subscribedBattleManager.OnCardDeployed -= HandleCardDeployed;
        _subscribedBattleManager.OnBattleReset -= ClearSpawnedVisuals;
        _subscribedBattleManager = null;
    }

    private void HandleCardDeployed(CardBase card, GridCell cell)
    {
        if (card == null || cell == null) return;

        if (_spawnedVisuals.TryGetValue(card, out CardVisual existing) && existing != null)
        {
            return;
        }

        GameObject prefabToSpawn = ResolvePrefab(cell);
        if (prefabToSpawn == null)
        {
            Debug.LogError("[BattleCardVisualSpawner] Chưa gán Card Visual Prefab.");
            return;
        }

        Transform parent = cell.DisplayCardPanel != null ? cell.DisplayCardPanel : cell.transform;
        GameObject visualObj = Instantiate(prefabToSpawn, parent, false);
        
        if (visualObj.TryGetComponent<RectTransform>(out var rect))
        {
            rect.anchoredPosition3D = Vector3.zero;
            rect.localRotation = Quaternion.identity;
            rect.localScale = Vector3.one;
        }
        else
        {
            visualObj.transform.localPosition = Vector3.zero;
            visualObj.transform.localRotation = Quaternion.identity;
        }

        CardVisual visual = visualObj.GetComponentInChildren<CardVisual>();
        if (visual == null)
        {
            Debug.LogError($"[BattleCardVisualSpawner] Prefab '{prefabToSpawn.name}' không có component CardVisual.");
            return;
        }

        visual.SetupVisual(card);
        _spawnedVisuals[card] = visual;
        Debug.Log($"[BattleCardVisualSpawner] Spawned {card.Name} at {cell.GridPosition}");
    }

    private GameObject ResolvePrefab(GridCell cell)
    {
        if (cell.IsPlayerSpawnCell && playerCardPrefab != null)
            return playerCardPrefab;

        if (!cell.IsPlayerSpawnCell && enemyCardPrefab != null)
            return enemyCardPrefab;

        return cardVisualPrefab;
    }

    private void ClearSpawnedVisuals()
    {
        foreach (var pair in _spawnedVisuals)
        {
            if (pair.Value != null)
            {
                Destroy(pair.Value.gameObject);
            }
        }
        _spawnedVisuals.Clear();
    }

    public bool TryGetVisual(CardBase card, out CardVisual visual)
        => _spawnedVisuals.TryGetValue(card, out visual);
}
