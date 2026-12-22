using UnityEngine;

public class CardCombatFeedbackPlayer
{
    private readonly Animator _animator;
    private readonly Transform _ownerTransform;
    private readonly Transform _spawnPoint;
    private readonly Vector3 _spawnOffset;

    public CardCombatFeedbackPlayer(
        Animator animator,
        Transform ownerTransform,
        Transform spawnPoint,
        Vector3 spawnOffset)
    {
        _animator = animator;
        _ownerTransform = ownerTransform;
        _spawnPoint = spawnPoint;
        _spawnOffset = spawnOffset;
    }

    public void Play(CardFeedbackCue cue)
    {
        if (cue == null) return;

        if (_animator != null && !string.IsNullOrWhiteSpace(cue.AnimationTrigger))
        {
            _animator.SetTrigger(cue.AnimationTrigger);
        }

        if (AudioManager.Instance != null && !string.IsNullOrWhiteSpace(cue.SfxName))
        {
            AudioManager.Instance.PlaySFX(cue.SfxName);
        }

        if (cue.EffectPrefab != null && _ownerTransform != null)
        {
            Vector3 spawnPosition = _spawnPoint != null ? _spawnPoint.position : _ownerTransform.position;
            Object.Instantiate(cue.EffectPrefab, spawnPosition + _spawnOffset, _ownerTransform.rotation);
        }
    }
}
