using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class CardVisual : MonoBehaviour, IPointerClickHandler, IGameplayObserver<HealthChangedEvent>
{
    [Header("Status UI")]
    [SerializeField] private CardStatusViewBindings statusBindings = new CardStatusViewBindings();

    [Header("Combat Feedback")]
    [SerializeField] private Animator combatAnimator;
    [SerializeField] private CardFeedbackCue damageFeedback = new CardFeedbackCue { AnimationTrigger = "Hit" };
    [SerializeField] private CardFeedbackCue healFeedback = new CardFeedbackCue { AnimationTrigger = "Heal" };
    [SerializeField] private CardFeedbackCue deathFeedback = new CardFeedbackCue { AnimationTrigger = "Death" };
    [SerializeField] private Transform effectSpawnPoint;
    [SerializeField] private Vector3 effectSpawnOffset;

    private MeshRenderer _meshRenderer;
    private CardBase _cardData;
    private IDisposable _healthChangedSubscription;

    private readonly CardTextureLoader _textureLoader = new CardTextureLoader();
    private CardStatusBarPresenter _statusPresenter;
    private CardCombatFeedbackPlayer _feedbackPlayer;

    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        if (combatAnimator == null)
        {
            combatAnimator = GetComponentInChildren<Animator>();
        }

        if (_meshRenderer == null)
        {
            Debug.LogError($"GameObject {gameObject.name} không có MeshRenderer! Hãy chắc chắn đây là một Plane.");
        }

        _statusPresenter = new CardStatusBarPresenter(statusBindings);
        _feedbackPlayer = new CardCombatFeedbackPlayer(combatAnimator, transform, effectSpawnPoint, effectSpawnOffset);
    }

    private void OnEnable()
    {
        _healthChangedSubscription = GameplayEventHub.HealthChanged.Subscribe(this);
    }

    private void OnDisable()
    {
        _healthChangedSubscription?.Dispose();
        _healthChangedSubscription = null;
    }

    public void SetupVisual(CardBase cardData)
    {
        if (cardData == null || _meshRenderer == null) return;

        _cardData = cardData;
        _textureLoader.ApplyTexture(_meshRenderer, _cardData);
        _statusPresenter.Render(_cardData);
    }

    public void OnEvent(HealthChangedEvent eventData)
    {
        if (eventData == null || _cardData == null || eventData.Target != _cardData) return;

        _statusPresenter.Render(_cardData);

        CardFeedbackCue cue = eventData.ChangeType switch
        {
            HealthChangeType.Damage => damageFeedback,
            HealthChangeType.Heal => healFeedback,
            HealthChangeType.Death => deathFeedback,
            _ => null
        };

        _feedbackPlayer.Play(cue);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_cardData == null || _cardData.Class == null) return;

        int movementRange = _cardData.Class.MovementRange;
        int movementPoint = _cardData.CurrentMovementPoint;
        int attackRange = _cardData.Class.AttackRange;

        AudioManager.Instance?.PlaySFX(AudioConstants.SFX.SWITCH_CLICK_SOUND);

        GridCell currentCell = GetComponentInParent<GridCell>();
        if (currentCell == null) return;

        // if (ActionMenuUI.Instance != null)
        // {
        //     GridManager.Instance?.ClearAllMovementRanges();
        //     GridManager.Instance?.SelectCell(currentCell);
        //     ActionMenuUI.Instance.ShowMenu(currentCell, movementRange, movementPoint, attackRange, eventData.position, _cardData);
        // }
        // else
        // {
        //     Debug.LogError("Chưa đặt ActionMenuUI vào Scene hoặc chưa bật Instance!");
        // }
    }
}
