using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class CharacterAnimator : MonoBehaviour
{
    [SerializeField] CharacterSkin skin;
    [SerializeField] AnimationTimings timings;

    public event Action<CharacterAction> Impact;   // gay sat thuong, sinh VFX...
    public event Action<CharacterAction> Finished; // hanh dong khong lap da xong

    public CharacterAction Current { get; private set; }

    SpriteRenderer spriteRenderer;
    CharacterSkin.Clip clip;
    AnimationTimings.Timing timing;
    float time;
    bool impactSent, done;
    int version; // tang moi lan doi hanh dong

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        Begin(CharacterAction.Idle);
    }

    public void SetSkin(CharacterSkin newSkin)
    {
        skin = newSkin;
        Begin(CharacterAction.Idle);
    }

    public void Play(CharacterAction action)
    {
        if (Current == CharacterAction.Defeat) return; // da guc thi can Revive()
        if (action == Current && timing != null && timing.loop) return; // Walk/Run goi lien tuc khong bi giat
        Begin(action);
    }

    public void Revive()
    {
        Begin(CharacterAction.Idle);
    }

    void Begin(CharacterAction action)
    {
        var newClip = skin != null ? skin.Get(action) : null;
        var newTiming = timings != null ? timings.Get(action) : null;
        if (newClip == null || newTiming == null || newClip.frames.Length == 0)
        {
            Debug.LogWarning($"{name}: thieu du lieu cho {action}", this);
            return;
        }
        Current = action;
        clip = newClip;
        timing = newTiming;
        time = 0f;
        impactSent = false;
        done = false;
        version++;
        spriteRenderer.sprite = clip.frames[0];
    }

    void Update()
    {
        if (clip == null || done) return;

        time += Time.deltaTime;
        float progress = time / Mathf.Max(timing.duration, 0.01f);

        // chia theo % thoi gian nen so frame khac nhau van khop nhip
        float p = timing.loop ? progress % 1f : Mathf.Clamp01(progress);
        int index = Mathf.Min((int)(p * clip.frames.Length), clip.frames.Length - 1);
        spriteRenderer.sprite = clip.frames[index];

        if (timing.loop) return;

        int started = version;
        if (!impactSent && progress >= clip.impactTime)
        {
            impactSent = true;
            Impact?.Invoke(Current);
            if (started != version) return;
        }
        if (progress < 1f) return;

        done = true;
        Finished?.Invoke(Current);
        if (started != version) return;
        if (Current != CharacterAction.Defeat) Begin(CharacterAction.Idle);
    }
}
