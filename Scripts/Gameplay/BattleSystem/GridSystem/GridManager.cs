using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-198)]
public class GridManager : MonoBehaviour
{
    public static GridManager Instance { get; private set; }

    [Header("Grid Settings")]
    public int Width = 12;
    public int Height = 12;
    public float CellSize = 1.1f;
    public GameObject CellPrefab;
    public Transform GridParent;

    [Header("Palette")]
    public GridPaletteSettings Palette = new GridPaletteSettings();

    [Header("Spawn Positions")]
    public List<GridCell> PlayerSpawnCells = new List<GridCell>();
    public List<GridCell> EnemySpawnCells = new List<GridCell>();

    private readonly Dictionary<Vector2Int, GridCell> _gridDict = new Dictionary<Vector2Int, GridCell>();
    private readonly GridGenerator _generator = new GridGenerator();
    private readonly GridPathfinder _pathfinder = new GridPathfinder();
    private readonly GridTargetingService _targeting = new GridTargetingService();
    private readonly DamagePopupSpawner _popupSpawner = new DamagePopupSpawner();

    private bool _isGridReady;
    private Action _onGridReadyCallback;
    private List<GridCell> _currentPath = new List<GridCell>();
    private GridCell _selectedCell;
    private GridCell _destinationCell;
    private Skills _selectedActiveSkill;
    private CardBase _activeSkillCaster;
    private GridCell _activeSkillCasterCell;

    public List<GridCell> GetCurrentPath() => _currentPath;
    public void ClearCurrentPathData() => _currentPath.Clear();
    public bool IsGridReady() => _isGridReady;
    public GridCell SelectedCell => _selectedCell;
    public string SelectedSkillCode => _selectedActiveSkill?.SkillSubType?.SubTypeCode;
    public void SetOriginCell(GridCell newOrigin) => _selectedCell = newOrigin;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void InitializeGridAsync(Action onComplete)
    {
        if (_isGridReady) { onComplete?.Invoke(); return; }
        _onGridReadyCallback = onComplete;

        if (_gridDict.Count == 0 && GridParent != null) GenerateGrid();
        else if (_gridDict.Count > 0) FinishInitialization();
    }

    public void GenerateGrid()
    {
        _generator.Generate(
            Width, Height, CellSize, CellPrefab, GridParent,
            Palette, new CenteredDoubleRowSpawnStrategy(),
            _gridDict, PlayerSpawnCells, EnemySpawnCells);
        FinishInitialization();
    }

    private void FinishInitialization()
    {
        _isGridReady = true;
        _onGridReadyCallback?.Invoke();
        _onGridReadyCallback = null;
    }

    public GridCell GetCellAt(int x, int z)
        => _gridDict.TryGetValue(new Vector2Int(x, z), out GridCell cell) ? cell : null;

    public bool TryGetCellOfCard(CardBase card, out GridCell cell)
    {
        cell = null;
        if (card == null || _gridDict == null) return false;

        foreach (var candidate in _gridDict.Values)
        {
            if (candidate != null && candidate.OccupiedCard == card)
            {
                cell = candidate;
                return true;
            }
        }
        return false;
    }

    public GridCell GetCellOfCard(CardBase card, bool logIfMissing = false)
    {
        if (TryGetCellOfCard(card, out GridCell cell))
            return cell;

        if (logIfMissing && card != null)
            Debug.LogWarning($"[GridManager] Card {card.Name} (Id={card.Id}) not found on grid (cells={_gridDict?.Count ?? 0}).");

        return null;
    }

    public void SelectCell(GridCell targetCell)
    {
        if (_selectedCell != null && _selectedCell != targetCell)
            _selectedCell.ResetToDefaultMaterial();

        _selectedCell = targetCell;
        _selectedCell?.ChangeRuntimeMaterial(Palette.SelectedPositionMaterial);
    }

    public void HandleCardClick(GridCell cardCell, int maxRange)
    {
        if (cardCell?.OccupiedCard == null) return;
        SelectCell(cardCell);
    }

    public void ClearAllMovementRanges()
    {
        _selectedActiveSkill = null;
        _activeSkillCaster = null;
        _activeSkillCasterCell = null;

        foreach (var cell in _gridDict.Values)
        {
            cell.HideMovementRange();
            cell.HideAttackRange();

            if (cell.TryGetComponent(out TargetUI ui))
            {
                ui.HideDamageTargetPanelUI();
                ui.HideHealTargetPanelUI();
                ui.HideBuffTargetPanelUI();
                ui.HideDebuffTargetPanelUI();
                ui.HideCleanseTargetPanelUI();
                ui.HideSummonTargetPanelUI();
                ui.HideControlTargetPanelUI();
            }
        }
    }

    public void ShowMovementRangeAt(Vector2Int centerPos, int maxRange, int movementPoint)
    {
        ClearAllMovementRanges();
        var distances = _pathfinder.ComputeReachableDistances(_gridDict, centerPos, maxRange, movementPoint);

        foreach (var cell in _gridDict.Values)
        {
            if (cell.GridPosition == centerPos)
            {
                if (movementPoint <= 0) cell.GetComponent<MovementWarningUI>()?.ShowUI();
                continue;
            }

            int manhattan = GridPathfinder.ManhattanDistance(centerPos, cell.GridPosition);
            if (manhattan > maxRange) { cell.HideMovementRange(); continue; }

            bool hasPath = distances.TryGetValue(cell.GridPosition, out int realDist);
            bool straightClear = _pathfinder.IsStraightPathClear(_gridDict, centerPos, cell.GridPosition);

            if (hasPath && realDist <= movementPoint && movementPoint > 0)
                cell.ShowMovementRange(Palette.WalkableRangeMaterial, true);
            else if (!straightClear && manhattan <= movementPoint && movementPoint > 0)
                cell.ShowMovementRange(Palette.OutOfPointsMaterial, false);
            else
            {
                cell.HideMovementRange();
                cell.GetComponent<MovementWarningUI>()?.ShowUI();
            }
        }
    }

    public List<GridCell> FindPath(Vector2Int startPos, Vector2Int endPos)
        => _pathfinder.FindPath(_gridDict, startPos, endPos);

    public void HandleCellClick(GridCell clickedCell)
    {
        if (clickedCell == null) return;

        if (_selectedActiveSkill != null)
        {
            HandleActiveSkillTargetClick(clickedCell);
            return;
        }

        if (_selectedCell?.OccupiedCard?.Class == null) return;
        int maxMoveRange = _selectedCell.OccupiedCard.Class.MovementRange;

        if (clickedCell.IsWalkableRange)
        {
            if (_currentPath.Count > 0) HighlightPath(false);
            _destinationCell = clickedCell;
            _currentPath = FindPath(_selectedCell.GridPosition, _destinationCell.GridPosition);
            if (_currentPath.Count > 0)
            {
                HighlightPath(true);
                // _destinationCell.GetComponent<MovementConfirmUI>()?.ShowUI(true);
            }
        }
        else if (clickedCell.IsAttackRange && clickedCell.OccupiedCard != null
                 && clickedCell.IsPlayerSpawnCell != _selectedCell.IsPlayerSpawnCell)
        {
            clickedCell.GetComponent<AttackConfirmUI>()?.ShowUI(true, _selectedCell, clickedCell);
        }
        else if (clickedCell.MovementPlatform != null && clickedCell.MovementPlatform.gameObject.activeSelf
                 && clickedCell.MovementPlatform.sharedMaterial == Palette.OutOfPointsMaterial)
        {
            MovementWarningUI.Instance?.ShowUI("Không đủ Điểm Di Chuyển!");
        }
        else if (GridPathfinder.ManhattanDistance(_selectedCell.GridPosition, clickedCell.GridPosition) <= maxMoveRange)
        {
            MovementWarningUI.Instance?.ShowUI($"Ô này nằm trong tầm đi {maxMoveRange} ô nhưng lộ trình đã bị chặn!");
        }
    }

    private void HandleActiveSkillTargetClick(GridCell clickedCell)
    {
        string subType = _selectedActiveSkill.SkillSubType?.SubTypeCode ?? string.Empty;
        if (!clickedCell.IsAttackRange || !GridTargetingService.IsValidSkillTarget(subType, _activeSkillCaster, clickedCell.OccupiedCard))
            return;

        if (CombatEngagementEngine.Instance?.ExecuteActiveSkill(_activeSkillCaster, _activeSkillCasterCell, clickedCell, _selectedActiveSkill) == true)
            ClearAllMovementRanges();
    }

    public bool SelectActiveSkill(Skills skill, CardBase caster, int attackRange)
    {
        ClearAllMovementRanges();
        if (skill?.Effects == null || skill.Effects.Count == 0 || caster == null) return false;

        GridCell casterCell = GetCellOfCard(caster);
        if (casterCell == null) return false;

        if (skill.Pattern != null && !string.IsNullOrWhiteSpace(skill.Pattern.Id))
        {
            Patterns cached = PatternsService.Create().GetPatternFromCache(skill.Pattern.Id);
            if (cached != null) skill.Pattern = cached;
        }

        bool casterOnly = true;
        foreach (var e in skill.Effects)
        {
            string targetId = e?.Target?.Id?.Trim() ?? string.Empty;
            if (!string.Equals(targetId, AppConstants.Target.CASTER, StringComparison.OrdinalIgnoreCase)
                && !string.Equals(targetId, AppConstants.Target.SELF, StringComparison.OrdinalIgnoreCase))
            { casterOnly = false; break; }
        }

        if (casterOnly)
            return CombatEngagementEngine.Instance?.ExecuteActiveSkill(caster, casterCell, casterCell, skill) == true;

        ShowSkillAttackRange(casterCell.GridPosition, attackRange, skill.SkillSubType?.SubTypeCode ?? string.Empty, caster);
        if (attackRange <= 0) return false;

        _selectedActiveSkill = skill;
        _activeSkillCaster = caster;
        _activeSkillCasterCell = casterCell;
        return true;
    }

    public void HighlightPath(bool state)
    {
        if (_currentPath.Count == 0) return;

        for (int i = 0; i < _currentPath.Count; i++)
        {
            GridCell cell = _currentPath[i];
            if (!state) { cell.ResetToRangeMaterial(); continue; }

            if (i == _currentPath.Count - 1) cell.SetAsDestination(Palette.DestinationMaterial);
            else if (i > 0) cell.SetAsPathNode(Palette.PathNodeMaterial);
        }

        if (!state) _currentPath.Clear();
    }

    public void ExecuteAttack(CardBase attacker, GridCell targetCell)
    {
        if (targetCell?.OccupiedCard == null || attacker == null || attacker.Type.Equals(targetCell.OccupiedCard.Type)) return;

        var normalAttack = new Effects
        {
            Name = "Normal Attack",
            EffectAction = new EffectAction { ActionCode = AppConstants.EffectAction.DAMAGE, ActionName = "DAMAGE" },
            TriggerPhase = "MAIN",
            TriggerCondition = AppConstants.TriggerCondition.ON_ATTACK,
            Target = new Targets { Id = "CAST_TARGET" }
        };

        CombatEffectProcessor.ApplyEffects(new List<Effects> { normalAttack }, attacker, targetCell.OccupiedCard);
        ClearAllMovementRanges();
    }

    public void ShowAttackRangeAt(Vector2Int centerPos, int attackRange, bool isPlayerAttacking)
    {
        ClearAllMovementRanges();
        _targeting.ShowAttackRange(_gridDict, centerPos, attackRange, isPlayerAttacking, Palette.AttackRangeMaterial);
    }

    public void ShowSkillAttackRange(Vector2Int centerPos, int attackRange, string skillSubType, CardBase caster)
    {
        ClearAllMovementRanges();
        _targeting.ShowSkillRange(_gridDict, centerPos, attackRange, skillSubType, caster, Palette.AttackRangeMaterial);
    }

    public void SpawnDamagePopup(CardBase target, double amount, DamageTextType type = DamageTextType.Default, bool healing = false, float factor = 1f)
        => _popupSpawner.Spawn(target, GetCellOfCard(target), GridParent != null ? GridParent : transform, amount, type, healing, factor);
}
