using TMPro;
using UnityEngine;

public class GridCell : MonoBehaviour
{
    public int CellId { get; private set; }
    public Vector2Int GridPosition { get; private set; }
    public bool IsWalkable { get; set; } = true;
    public CellEnvironment EnvironmentType { get; private set; } = CellEnvironment.Normal;
    public int MainPosition { get; private set; }
    public bool IsPlayerSpawnCell { get; private set; }

    [Header("UI Components")]
    public Renderer Platform;
    public Renderer MovementPlatform;
    public Renderer AttackPlatform;
    public TextMeshProUGUI GridNumberText;
    public Transform DisplayCardPanel;
    public Transform DamagePopupAnchor;
    private CardBase _occupiedCard;

    public CardBase OccupiedCard
    {
        get => _occupiedCard;
        set
        {
            _occupiedCard = value;
            UpdateBorderRayVFX();
        }
    }

    [Header("VFX")]
    public Transform borderRayVFX;
    [SerializeField] private BorderRayTheme playerBorderTheme = BorderRayTheme.Sapphire;
    [SerializeField] private BorderRayTheme enemyBorderTheme = BorderRayTheme.Blood;
    private BorderRayVFX _borderRayComponent;

    [HideInInspector] public GridCell ParentNode;

    private Material _defaultMaterial;
    private Material _currentRangeMaterial;
    public bool IsWalkableRange { get; private set; }
    public bool IsAttackRange { get; private set; }

    private void Awake()
    {
        if (GridNumberText != null) GridNumberText.gameObject.SetActive(false);
        UpdateBorderRayVFX();
    }

    public void Setup(int id, Vector2Int position)
    {
        CellId = id;
        GridPosition = position;
        HideMovementRange();
        HideAttackRange();
        UpdateBorderRayVFX();
    }

    private void CacheBorderRayVFX()
    {
        if (_borderRayComponent == null && borderRayVFX != null)
        {
            _borderRayComponent = borderRayVFX.GetComponent<BorderRayVFX>();
        }
    }

    public void UpdateBorderRayVFX()
    {
        if (borderRayVFX == null) return;

        bool hasCard = _occupiedCard != null;
        borderRayVFX.gameObject.SetActive(hasCard);

        if (!hasCard) return;

        CacheBorderRayVFX();
        if (_borderRayComponent != null)
        {
            _borderRayComponent.Theme = IsPlayerSpawnCell ? playerBorderTheme : enemyBorderTheme;
        }
    }

    public void SetDefaultMaterial(Material defaultMat)
    {
        if (Platform == null || defaultMat == null) return;
        Platform.material = defaultMat;
        _defaultMaterial = defaultMat;
    }

    public void SetAsSpawnCell(int positionIndex, bool isPlayer, Material spawnMat)
    {
        MainPosition = positionIndex;
        IsPlayerSpawnCell = isPlayer;
        SetDefaultMaterial(spawnMat);

        if (GridNumberText != null)
        {
            GridNumberText.gameObject.SetActive(true);
            GridNumberText.text = positionIndex.ToString();
        }
    }

    public void ChangeRuntimeMaterial(Material targetMat)
    {
        if (Platform != null && targetMat != null) Platform.material = targetMat;
    }

    public void ResetToDefaultMaterial()
    {
        if (Platform != null && _defaultMaterial != null) Platform.material = _defaultMaterial;
    }

    public void SetEnvironment(CellEnvironment type)
    {
        EnvironmentType = type;
        if (type == CellEnvironment.Structure) IsWalkable = false;
    }

    public void ShowMovementRange(Material rangeMat, bool isWalkableRange)
    {
        if (MovementPlatform == null) return;
        MovementPlatform.gameObject.SetActive(true);
        MovementPlatform.material = rangeMat;
        _currentRangeMaterial = rangeMat;
        IsWalkableRange = isWalkableRange;
    }

    public void HideMovementRange()
    {
        if (MovementPlatform != null)
        {
            MovementPlatform.gameObject.SetActive(false);
            _currentRangeMaterial = null;
        }
        GetComponent<MovementWarningUI>()?.HideUI();
        IsWalkableRange = false;
    }

    public void SetAsDestination(Material destMat) => SetOverlayMaterial(destMat);
    public void SetAsPathNode(Material pathMat) => SetOverlayMaterial(pathMat);

    private void SetOverlayMaterial(Material mat)
    {
        if (MovementPlatform == null) return;
        MovementPlatform.gameObject.SetActive(true);
        MovementPlatform.material = mat;
    }

    public void ResetToRangeMaterial()
    {
        if (MovementPlatform != null && _currentRangeMaterial != null)
            MovementPlatform.material = _currentRangeMaterial;
    }

    public void ShowAttackRange(Material attackMat)
    {
        if (AttackPlatform == null) return;
        AttackPlatform.gameObject.SetActive(true);
        AttackPlatform.material = attackMat;
        IsAttackRange = true;
    }

    public void HideAttackRange()
    {
        if (AttackPlatform != null) AttackPlatform.gameObject.SetActive(false);
        IsAttackRange = false;
    }
}
