using System;
using System.Linq;
using UnityEngine;

public static class EffectLifecycleManager
{
    public static void RegisterEffectInstance(Effects effect, CardBase caster, CardBase target)
    {
        if (effect == null || target == null || effect.Duration <= 0) return;

        var existingEffect = target.FriendlyEffects.Concat(target.HostileEffects)
            .FirstOrDefault(e =>
                e.SourceEffect != null
                && e.SourceEffect.Id == effect.Id
                && string.Equals(e.SourceEffect.EffectAction?.ActionCode, effect.EffectAction?.ActionCode, StringComparison.OrdinalIgnoreCase)
                && string.Equals(e.SourceEffect.EffectProperty?.PropertyCode, effect.EffectProperty?.PropertyCode, StringComparison.OrdinalIgnoreCase)
                && e.IsActive);

        if (existingEffect != null && !effect.IsStackable)
        {
            existingEffect.RemainingDuration = effect.Duration;
            existingEffect.Caster = caster;
            existingEffect.HasPassedInitialCleanup = false;
            Debug.Log($"<color=yellow>[Effect Refreshed]</color> Làm mới thời gian hiệu ứng {effect.Name} lên {effect.Duration} lượt.");
            return;
        }

        RuntimeEffectInstance instance = new RuntimeEffectInstance(effect, effect.Duration, caster);
        if (caster != null && caster.TeamId == target.TeamId)
            target.FriendlyEffects.Add(instance);
        else
            target.HostileEffects.Add(instance);
    }

    public static void RevertExpiredEffect(CardBase target, Effects effect)
    {
        if (target == null || effect == null) return;
        // Mở rộng logic hoàn trả chỉ số tại đây khi cần
    }
}
